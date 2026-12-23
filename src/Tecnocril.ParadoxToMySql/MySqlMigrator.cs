using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using MySqlConnector;

namespace TecnocrilMigrador
{
    public class MySqlMigrator
    {
        private readonly MigratorConfig _config;
        private readonly List<TableMapping> _mappings;

        public MySqlMigrator(MigratorConfig config, List<TableMapping> mappings)
        {
            _config = config;
            _mappings = mappings;
        }

        public void InitializeSchema(MySqlConnection conn)
        {
            Console.WriteLine($"[DDL] Executando script de criacao do banco: {_config.SchemaSqlPath}");
            string sql = File.ReadAllText(_config.SchemaSqlPath, Encoding.UTF8);
            int executed = 0;
            var current = new StringBuilder();
            foreach (string rawLine in sql.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
            {
                string trimmed = rawLine.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("--")) continue;
                current.AppendLine(rawLine);
                if (trimmed.EndsWith(";"))
                {
                    string stmt = current.ToString().Trim();
                    current.Clear();
                    if (stmt.Length > 0)
                    {
                        ExecNonQuery(conn, stmt);
                        executed++;
                    }
                }
            }
            if (current.Length > 0)
            {
                string tail = current.ToString().Trim();
                if (tail.Length > 0)
                {
                    ExecNonQuery(conn, tail);
                    executed++;
                }
            }
            Console.WriteLine($"[DDL] Concluido ({executed} comandos executados).");
        }

        public List<TableMigrationStats> RunAll(bool dryRun, bool truncateBeforeLoad, string onlyTable, string exportSqlDir)
        {
            var results = new List<TableMigrationStats>();
            MySqlConnection conn = null;

            if (!dryRun && string.IsNullOrEmpty(exportSqlDir))
            {
                conn = new MySqlConnection(_config.ConnectionString);
                conn.Open();
                ExecNonQuery(conn, "SET NAMES utf8mb4;");
                ExecNonQuery(conn, "SET FOREIGN_KEY_CHECKS = 0;");
                ExecNonQuery(conn, "SET UNIQUE_CHECKS = 0;");
                ExecNonQuery(conn, "SET SQL_MODE = 'NO_AUTO_VALUE_ON_ZERO';");
            }

            if (!string.IsNullOrEmpty(exportSqlDir))
                Directory.CreateDirectory(exportSqlDir);

            try
            {
                foreach (var map in _mappings)
                {
                    if (!string.IsNullOrEmpty(onlyTable) &&
                        !map.MySqlTable.Equals(onlyTable, StringComparison.OrdinalIgnoreCase) &&
                        !map.ParadoxFile.Equals(onlyTable, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var stats = MigrateTable(map, conn, dryRun, truncateBeforeLoad, exportSqlDir);
                    results.Add(stats);

                    string arqTag = map.MergeArquivo
                        ? $" | Arq: +{stats.ArquivoInserted} (dup:{stats.ArquivoSkippedDuplicates})"
                        : "";
                    string warnTag = stats.Warnings > 0 ? $" | WARN:{stats.Warnings}" : "";
                    Console.WriteLine(
                        $"  {map.MySqlTable,-30} <- {map.ParadoxFile,-24} | BANCOS: {stats.BancosInserted,6}/{stats.BancosRead,6}{arqTag}{warnTag} ({stats.Elapsed.TotalSeconds:F2}s)");
                }

                // Migrate tabcodigos.DB + codigos.DB into sys_sequenciadores
                if (string.IsNullOrEmpty(onlyTable) || onlyTable.Equals("sys_sequenciadores", StringComparison.OrdinalIgnoreCase))
                {
                    var seqStats = MigrateSequenciadores(conn, dryRun, truncateBeforeLoad, exportSqlDir);
                    results.Add(seqStats);
                    Console.WriteLine($"  {"sys_sequenciadores",-30} <- {"tabcodigos+codigos",-24} | Contadores: {seqStats.BancosInserted}");
                }

                // Adjust AUTO_INCREMENT on all tables with integer single PK
                if (conn != null)
                {
                    AdjustAutoIncrements(conn, onlyTable);
                    ExecNonQuery(conn, "SET UNIQUE_CHECKS = 1;");
                    ExecNonQuery(conn, "SET FOREIGN_KEY_CHECKS = 1;");
                }
            }
            finally
            {
                conn?.Dispose();
            }

            return results;
        }

        private TableMigrationStats MigrateTable(TableMapping map, MySqlConnection conn, bool dryRun, bool truncate, string exportSqlDir)
        {
            var sw = Stopwatch.StartNew();
            var stats = new TableMigrationStats
            {
                ParadoxFile = map.ParadoxFile,
                MySqlTable = map.MySqlTable
            };

            if (conn != null && truncate)
                ExecNonQuery(conn, $"TRUNCATE TABLE `{map.MySqlTable}`;");

            var targetCols = map.Columns.Select(c => c.MySqlName).ToList();
            if (map.MergeArquivo)
                targetCols.Add("origem_arquivo");

            string bancosPath = Path.Combine(_config.BancosDir, map.ParadoxFile);
            string arquivoPath = Path.Combine(_config.ArquivoDir, map.ParadoxFile);

            var seenPks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int maxIntPk = 0;

            StreamWriter sqlWriter = null;
            if (!string.IsNullOrEmpty(exportSqlDir))
            {
                sqlWriter = new StreamWriter(Path.Combine(exportSqlDir, map.MySqlTable + ".sql"), false, new UTF8Encoding(false));
                sqlWriter.WriteLine("USE `tecnocril`;");
                sqlWriter.WriteLine("SET NAMES utf8mb4; SET FOREIGN_KEY_CHECKS = 0;");
                if (truncate) sqlWriter.WriteLine($"TRUNCATE TABLE `{map.MySqlTable}`;");
            }

            try
            {
                // 1) Process BANCOS (origem_arquivo = 0)
                if (File.Exists(bancosPath))
                {
                    var batch = new List<object[]>(_config.BatchSize);
                    int rowIdx = 0;
                    foreach (var rawRow in ParadoxReader.ReadRows(bancosPath, w => stats.AddWarning("[BANCOS] " + w)))
                    {
                        stats.BancosRead++;
                        object[] vals = ConvertRow(map, rawRow, 0, rowIdx++, stats, ref maxIntPk, seenPks, isArquivo: false, out bool skipRow);
                        if (skipRow) continue;

                        batch.Add(vals);
                        if (batch.Count >= _config.BatchSize)
                        {
                            FlushBatch(conn, sqlWriter, map.MySqlTable, targetCols, batch, ignoreDuplicates: false, dryRun);
                            stats.BancosInserted += batch.Count;
                            batch.Clear();
                        }
                    }
                    if (batch.Count > 0)
                    {
                        FlushBatch(conn, sqlWriter, map.MySqlTable, targetCols, batch, ignoreDuplicates: false, dryRun);
                        stats.BancosInserted += batch.Count;
                        batch.Clear();
                    }
                }
                else
                {
                    stats.AddWarning("Arquivo nao encontrado em BANCOS: " + bancosPath);
                }

                // 2) Process Arquivo (origem_arquivo = 1) for active archived tables
                if (map.MergeArquivo && File.Exists(arquivoPath))
                {
                    var batch = new List<object[]>(_config.BatchSize);
                    int rowIdx = 0;
                    foreach (var rawRow in ParadoxReader.ReadRows(arquivoPath, w => stats.AddWarning("[ARQUIVO] " + w)))
                    {
                        stats.ArquivoRead++;
                        object[] vals = ConvertRow(map, rawRow, 1, rowIdx++, stats, ref maxIntPk, seenPks, isArquivo: true, out bool skipRow);
                        if (skipRow)
                        {
                            stats.ArquivoSkippedDuplicates++;
                            continue;
                        }

                        batch.Add(vals);
                        if (batch.Count >= _config.BatchSize)
                        {
                            FlushBatch(conn, sqlWriter, map.MySqlTable, targetCols, batch, ignoreDuplicates: true, dryRun);
                            stats.ArquivoInserted += batch.Count;
                            batch.Clear();
                        }
                    }
                    if (batch.Count > 0)
                    {
                        FlushBatch(conn, sqlWriter, map.MySqlTable, targetCols, batch, ignoreDuplicates: true, dryRun);
                        stats.ArquivoInserted += batch.Count;
                        batch.Clear();
                    }
                }
            }
            finally
            {
                if (sqlWriter != null)
                {
                    sqlWriter.WriteLine("SET FOREIGN_KEY_CHECKS = 1;");
                    sqlWriter.Dispose();
                }
            }

            sw.Stop();
            stats.Elapsed = sw.Elapsed;
            return stats;
        }

        private object[] ConvertRow(
            TableMapping map,
            Dictionary<string, object> rawRow,
            byte origemArquivo,
            int rowIdx,
            TableMigrationStats stats,
            ref int maxIntPk,
            HashSet<string> seenPks,
            bool isArquivo,
            out bool skipRow)
        {
            skipRow = false;
            int totalCols = map.Columns.Count + (map.MergeArquivo ? 1 : 0);
            object[] values = new object[totalCols];

            for (int i = 0; i < map.Columns.Count; i++)
            {
                var col = map.Columns[i];
                rawRow.TryGetValue(col.ParadoxName, out object rawVal);
                values[i] = CoerceValue(rawVal, col, rowIdx, stats);
            }

            if (map.MergeArquivo)
                values[map.Columns.Count] = origemArquivo;

            // Handle natural PK validation & deduplication across BANCOS + Arquivo
            if (map.HasNaturalPK && map.PrimaryKeys.Count == 1)
            {
                int pkIdx = map.Columns.FindIndex(c => c.IsPK);
                if (pkIdx >= 0)
                {
                    object pkVal = values[pkIdx];
                    if (pkVal == null || pkVal == DBNull.Value)
                    {
                        if (map.Columns[pkIdx].MySqlType == "INT")
                        {
                            // Assign 0 if unused, otherwise next synthetic id
                            int syntheticPk = !seenPks.Contains("0") ? 0 : ++maxIntPk;
                            values[pkIdx] = syntheticPk;
                            pkVal = syntheticPk;
                            stats.NullPkFixed++;
                            stats.AddWarning($"Row {rowIdx} [{(isArquivo ? "ARQ" : "BANCOS")}]: PK '{map.Columns[pkIdx].MySqlName}' era NULL -> atribuido {syntheticPk}.");
                        }
                        else
                        {
                            string synStr = "NULL_" + rowIdx;
                            values[pkIdx] = synStr;
                            pkVal = synStr;
                            stats.NullPkFixed++;
                        }
                    }
                    else if (pkVal is int intPk && intPk > maxIntPk)
                    {
                        maxIntPk = intPk;
                    }

                    string pkKey = Convert.ToString(pkVal, CultureInfo.InvariantCulture);
                    if (seenPks.Contains(pkKey))
                    {
                        if (isArquivo)
                        {
                            // Registro ja existe em BANCOS (mais atual) -> ignorar duplicata do Arquivo
                            skipRow = true;
                            return null;
                        }
                        if (map.Columns[pkIdx].MySqlType == "INT")
                        {
                            // Em BANCOS, colisao de PK (ex: 8.6 arredondado para 9) -> realocar PK para nao perder registro
                            int newPk = Math.Max(maxIntPk, 1000000) + 1;
                            while (seenPks.Contains(newPk.ToString(CultureInfo.InvariantCulture))) newPk++;
                            maxIntPk = newPk;
                            values[pkIdx] = newPk;
                            pkKey = newPk.ToString(CultureInfo.InvariantCulture);
                            stats.NullPkFixed++;
                            stats.AddWarning($"Row {rowIdx} [BANCOS]: PK duplicada '{pkVal}' realocada para {newPk} (zero perda).");
                        }
                        else
                        {
                            stats.AddWarning($"Row {rowIdx} [BANCOS]: PK duplicada '{pkKey}' ignorada.");
                            skipRow = true;
                            return null;
                        }
                    }
                    seenPks.Add(pkKey);
                }
            }

            return values;
        }

        private object CoerceValue(object rawVal, ColumnMapping col, int rowIdx, TableMigrationStats stats)
        {
            if (rawVal == null || rawVal == DBNull.Value)
                return DBNull.Value;

            string targetType = col.MySqlType.ToUpperInvariant();

            if (targetType == "INT" || targetType == "SMALLINT")
            {
                if (rawVal is int iv) return iv;
                if (rawVal is short sv) return sv;
                if (rawVal is double dv)
                {
                    if (Math.Abs(dv - Math.Round(dv)) > 0.0001)
                        stats.AddWarning($"Row {rowIdx} [{col.MySqlName}]: Valor decimal {dv.ToString(CultureInfo.InvariantCulture)} arredondado para INT.");
                    if (dv > int.MaxValue || dv < int.MinValue)
                    {
                        stats.AddWarning($"Row {rowIdx} [{col.MySqlName}]: Overflow INT ({dv}) -> NULL.");
                        return DBNull.Value;
                    }
                    return (int)Math.Round(dv);
                }
                if (int.TryParse(rawVal.ToString().Trim(), out int parsed)) return parsed;
                return DBNull.Value;
            }

            if (targetType.StartsWith("DECIMAL"))
            {
                int scale = targetType.Contains(",4)") ? 4 : 2;
                if (rawVal is double dv)
                {
                    if (Math.Abs(dv) > 99999999999.0)
                    {
                        stats.AddWarning($"Row {rowIdx} [{col.MySqlName}]: Overflow DECIMAL ({dv}) -> NULL.");
                        return DBNull.Value;
                    }
                    return Math.Round((decimal)dv, scale, MidpointRounding.AwayFromZero);
                }
                if (rawVal is int iv) return (decimal)iv;
                if (decimal.TryParse(rawVal.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal dec))
                    return Math.Round(dec, scale, MidpointRounding.AwayFromZero);
                return DBNull.Value;
            }

            if (targetType == "TINYINT(1)")
            {
                if (rawVal is byte b) return b;
                if (rawVal is bool bo) return bo ? (byte)1 : (byte)0;
                return DBNull.Value;
            }

            if (targetType == "DATE" || targetType == "DATETIME")
            {
                if (rawVal is DateTime dt) return dt;
                return DBNull.Value;
            }

            if (targetType == "TIME")
            {
                if (rawVal is TimeSpan ts) return ts;
                return DBNull.Value;
            }

            if (targetType == "LONGBLOB")
            {
                if (rawVal is byte[] bytes) return bytes;
                return DBNull.Value;
            }

            if (targetType == "LONGTEXT")
            {
                return rawVal.ToString();
            }

            if (targetType.StartsWith("VARCHAR("))
            {
                string s = rawVal.ToString();
                int open = targetType.IndexOf('(');
                int close = targetType.IndexOf(')');
                if (open > 0 && close > open && int.TryParse(targetType.Substring(open + 1, close - open - 1), out int maxLen))
                {
                    if (s.Length > maxLen)
                    {
                        stats.AddWarning($"Row {rowIdx} [{col.MySqlName}]: Texto truncado de {s.Length} para {maxLen} chars.");
                        s = s.Substring(0, maxLen);
                    }
                }
                return s;
            }

            return rawVal;
        }

        private void FlushBatch(
            MySqlConnection conn,
            StreamWriter sqlWriter,
            string tableName,
            List<string> cols,
            List<object[]> batch,
            bool ignoreDuplicates,
            bool dryRun)
        {
            if (dryRun || batch.Count == 0) return;

            string insertVerb = ignoreDuplicates ? "INSERT IGNORE INTO" : "INSERT INTO";
            string colList = string.Join(", ", cols.Select(c => $"`{c}`"));

            if (sqlWriter != null)
            {
                var sb = new StringBuilder();
                sb.Append($"{insertVerb} `{tableName}` ({colList}) VALUES ");
                for (int r = 0; r < batch.Count; r++)
                {
                    if (r > 0) sb.Append(",");
                    sb.Append("(");
                    var row = batch[r];
                    for (int c = 0; c < row.Length; c++)
                    {
                        if (c > 0) sb.Append(",");
                        sb.Append(FormatSqlLiteral(row[c]));
                    }
                    sb.Append(")");
                }
                sb.Append(";");
                sqlWriter.WriteLine(sb.ToString());
                return;
            }

            if (conn == null) return;

            using (var tx = conn.BeginTransaction())
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandTimeout = 300;
                var sb = new StringBuilder();
                sb.Append($"{insertVerb} `{tableName}` ({colList}) VALUES ");
                int pIdx = 0;
                for (int r = 0; r < batch.Count; r++)
                {
                    if (r > 0) sb.Append(",");
                    sb.Append("(");
                    var row = batch[r];
                    for (int c = 0; c < row.Length; c++)
                    {
                        if (c > 0) sb.Append(",");
                        string pName = "@p" + (pIdx++);
                        sb.Append(pName);
                        cmd.Parameters.AddWithValue(pName, row[c] ?? DBNull.Value);
                    }
                    sb.Append(")");
                }
                cmd.CommandText = sb.ToString();
                cmd.ExecuteNonQuery();
                tx.Commit();
            }
        }

        private TableMigrationStats MigrateSequenciadores(MySqlConnection conn, bool dryRun, bool truncate, string exportSqlDir)
        {
            var sw = Stopwatch.StartNew();
            var stats = new TableMigrationStats { ParadoxFile = "tabcodigos+codigos", MySqlTable = "sys_sequenciadores" };
            var rows = new List<Tuple<string, string, long>>();

            foreach (string fn in new[] { "tabcodigos.DB", "codigos.DB" })
            {
                string path = Path.Combine(_config.BancosDir, fn);
                if (!File.Exists(path)) continue;
                var firstRow = ParadoxReader.ReadRows(path).FirstOrDefault();
                if (firstRow == null) continue;
                foreach (var kv in firstRow)
                {
                    long val = 0;
                    if (kv.Value is double d) val = (long)Math.Round(d);
                    else if (kv.Value is int iv) val = iv;
                    string key = (fn == "codigos.DB" ? "codigos_" : "") + kv.Key.ToLowerInvariant();
                    rows.Add(Tuple.Create(key, fn, val));
                }
            }

            stats.BancosRead = rows.Count;
            if (!dryRun)
            {
                if (conn != null)
                {
                    if (truncate) ExecNonQuery(conn, "TRUNCATE TABLE `sys_sequenciadores`;");
                    using (var tx = conn.BeginTransaction())
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO `sys_sequenciadores` (`chave`, `origem_paradox`, `ultimo_valor`) VALUES (@k, @o, @v) ON DUPLICATE KEY UPDATE `ultimo_valor` = VALUES(`ultimo_valor`);";
                        var pk = cmd.Parameters.Add("@k", MySqlDbType.VarChar);
                        var po = cmd.Parameters.Add("@o", MySqlDbType.VarChar);
                        var pv = cmd.Parameters.Add("@v", MySqlDbType.Int64);
                        foreach (var r in rows)
                        {
                            pk.Value = r.Item1;
                            po.Value = r.Item2;
                            pv.Value = r.Item3;
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                }
                else if (!string.IsNullOrEmpty(exportSqlDir))
                {
                    using (var w = new StreamWriter(Path.Combine(exportSqlDir, "sys_sequenciadores.sql"), false, new UTF8Encoding(false)))
                    {
                        w.WriteLine("USE `tecnocril`;");
                        foreach (var r in rows)
                            w.WriteLine($"INSERT INTO `sys_sequenciadores` (`chave`, `origem_paradox`, `ultimo_valor`) VALUES ({FormatSqlLiteral(r.Item1)}, {FormatSqlLiteral(r.Item2)}, {r.Item3}) ON DUPLICATE KEY UPDATE `ultimo_valor` = VALUES(`ultimo_valor`);");
                    }
                }
            }
            stats.BancosInserted = rows.Count;
            sw.Stop();
            stats.Elapsed = sw.Elapsed;
            return stats;
        }

        private void AdjustAutoIncrements(MySqlConnection conn, string onlyTable)
        {
            Console.WriteLine("\n[AUTO_INCREMENT] Ajustando proximo ID de todas as tabelas...");
            foreach (var map in _mappings)
            {
                if (!string.IsNullOrEmpty(onlyTable) && !map.MySqlTable.Equals(onlyTable, StringComparison.OrdinalIgnoreCase))
                    continue;

                string pkCol = null;
                if (!map.HasNaturalPK)
                    pkCol = "id";
                else if (map.PrimaryKeys.Count == 1)
                {
                    var pkDef = map.Columns.FirstOrDefault(c => c.IsPK);
                    if (pkDef != null && pkDef.MySqlType == "INT") pkCol = pkDef.MySqlName;
                }

                if (pkCol == null) continue;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"SELECT COALESCE(MAX(`{pkCol}`), 0) + 1 FROM `{map.MySqlTable}`;";
                    long nextId = Convert.ToInt64(cmd.ExecuteScalar());
                    if (nextId < 1) nextId = 1;
                    ExecNonQuery(conn, $"ALTER TABLE `{map.MySqlTable}` AUTO_INCREMENT = {nextId};");
                }
            }
        }

        private static string FormatSqlLiteral(object val)
        {
            if (val == null || val == DBNull.Value) return "NULL";
            if (val is int || val is long || val is short || val is byte)
                return Convert.ToString(val, CultureInfo.InvariantCulture);
            if (val is decimal dec)
                return dec.ToString(CultureInfo.InvariantCulture);
            if (val is double dbl)
                return dbl.ToString(CultureInfo.InvariantCulture);
            if (val is DateTime dt)
                return "'" + dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "'";
            if (val is TimeSpan ts)
                return "'" + ts.ToString(@"hh\:mm\:ss") + "'";
            if (val is byte[] bytes)
                return "0x" + BitConverter.ToString(bytes).Replace("-", "");

            string s = val.ToString()
                .Replace("\\", "\\\\")
                .Replace("'", "\\'")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\0", "");
            return "'" + s + "'";
        }

        private static void ExecNonQuery(MySqlConnection conn, string sql)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandTimeout = 300;
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
