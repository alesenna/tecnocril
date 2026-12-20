using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using MySqlConnector;

namespace TecnocrilMigrador
{
    internal class Program
    {
        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("========================================================================");
            Console.WriteLine("  TECNOCRIL MIGRADOR - Paradox 7 (BANCOS + Arquivo) -> MySQL 8.0 (.NET 4.8)");
            Console.WriteLine("========================================================================\n");

            bool dryRun = false;
            bool initSchema = false;
            bool truncate = false;
            string onlyTable = null;
            string exportSqlDir = null;
            string connOverride = null;

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i].ToLowerInvariant();
                if (a == "--help" || a == "-h") { PrintHelp(); return 0; }
                else if (a == "--dry-run") dryRun = true;
                else if (a == "--init-schema") initSchema = true;
                else if (a == "--truncate") truncate = true;
                else if (a == "--only" && i + 1 < args.Length) onlyTable = args[++i];
                else if (a == "--export-sql" && i + 1 < args.Length) exportSqlDir = args[++i];
                else if (a == "--conn" && i + 1 < args.Length) connOverride = args[++i];
            }

            try
            {
                string cfgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                if (!File.Exists(cfgPath))
                    cfgPath = "appsettings.json";

                var json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                var config = json.Deserialize<MigratorConfig>(File.ReadAllText(cfgPath, Encoding.UTF8));
                if (!string.IsNullOrEmpty(connOverride))
                    config.ConnectionString = connOverride;

                var mappings = json.Deserialize<List<TableMapping>>(File.ReadAllText(config.MappingPath, Encoding.UTF8));

                Console.WriteLine($"  Modo            : {(dryRun ? "DRY-RUN (Validacao completa sem gravar no MySQL)" : (!string.IsNullOrEmpty(exportSqlDir) ? "EXPORTAR SQL -> " + exportSqlDir : "CARGA DIRETA NO MYSQL"))}");
                Console.WriteLine($"  BANCOS          : {config.BancosDir}");
                Console.WriteLine($"  Arquivo         : {config.ArquivoDir}");
                Console.WriteLine($"  Tabelas mapeadas: {mappings.Count} (+ sys_sequenciadores)");
                Console.WriteLine($"  Unificacao Arq. : {mappings.Count(m => m.MergeArquivo)} tabelas ativas unificadas via origem_arquivo=1\n");

                var migrator = new MySqlMigrator(config, mappings);
                var swTotal = Stopwatch.StartNew();

                if (initSchema && !dryRun && string.IsNullOrEmpty(exportSqlDir))
                {
                    // Connect without Database to ensure CREATE DATABASE succeeds
                    var csb = new MySqlConnectionStringBuilder(config.ConnectionString) { Database = "" };
                    using (var initConn = new MySqlConnection(csb.ConnectionString))
                    {
                        initConn.Open();
                        migrator.InitializeSchema(initConn);
                    }
                }

                var stats = migrator.RunAll(dryRun, truncate, onlyTable, exportSqlDir);
                swTotal.Stop();

                long totBancos = stats.Sum(s => (long)s.BancosInserted);
                long totArq = stats.Sum(s => (long)s.ArquivoInserted);
                long totArqDup = stats.Sum(s => (long)s.ArquivoSkippedDuplicates);
                long totNullPk = stats.Sum(s => (long)s.NullPkFixed);
                long totWarn = stats.Sum(s => (long)s.Warnings);

                Console.WriteLine("\n========================================================================");
                Console.WriteLine("  RESUMO DA MIGRACAO");
                Console.WriteLine("========================================================================");
                Console.WriteLine($"  Tabelas processadas            : {stats.Count}");
                Console.WriteLine($"  Registros de BANCOS            : {totBancos:N0}");
                Console.WriteLine($"  Registros exclusivos de Arquivo: {totArq:N0} (ignorados duplicados: {totArqDup:N0})");
                Console.WriteLine($"  Total unificado no MySQL       : {(totBancos + totArq):N0}");
                Console.WriteLine($"  PKs NULL corrigidas            : {totNullPk:N0}");
                Console.WriteLine($"  Total de avisos (warnings)     : {totWarn:N0}");
                Console.WriteLine($"  Tempo total                    : {swTotal.Elapsed.TotalSeconds:F2}s");

                var withWarnings = stats.Where(s => s.Warnings > 0).ToList();
                if (withWarnings.Count > 0)
                {
                    Console.WriteLine("\n--- AMOSTRA DE AVISOS DETECTADOS ---");
                    foreach (var s in withWarnings)
                    {
                        Console.WriteLine($"  [{s.MySqlTable}] ({s.Warnings} avisos):");
                        foreach (var w in s.SampleWarnings)
                            Console.WriteLine($"    - {w}");
                    }
                }

                // Write reconciliation report
                string repPath = Path.Combine(Path.GetDirectoryName(config.MappingPath), "relatorio_migracao.txt");
                WriteReport(repPath, stats, swTotal.Elapsed, dryRun);
                Console.WriteLine($"\nRelatorio salvo em: {repPath}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERRO FATAL] " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                Console.ResetColor();
                return 1;
            }
        }

        private static void WriteReport(string path, List<TableMigrationStats> stats, TimeSpan elapsed, bool dryRun)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"RELATORIO DE MIGRACAO TECNOCRIL ({(dryRun ? "DRY-RUN" : "EXECUCAO REAL")}) - {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine(new string('=', 115));
            sb.AppendLine(string.Format("{0,-30} | {1,-24} | {2,8} | {3,8} | {4,8} | {5,6}", "MySQL Table", "Paradox File", "BANCOS", "Arq(+)", "ArqDup", "Warn"));
            sb.AppendLine(new string('-', 115));
            foreach (var s in stats)
            {
                sb.AppendLine(string.Format("{0,-30} | {1,-24} | {2,8} | {3,8} | {4,8} | {5,6}",
                    s.MySqlTable, s.ParadoxFile, s.BancosInserted, s.ArquivoInserted, s.ArquivoSkippedDuplicates, s.Warnings));
            }
            sb.AppendLine(new string('=', 115));
            sb.AppendLine($"TOTAL BANCOS: {stats.Sum(x => (long)x.BancosInserted):N0} | TOTAL ARQUIVO(+): {stats.Sum(x => (long)x.ArquivoInserted):N0} | TEMPO: {elapsed.TotalSeconds:F2}s");
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        private static void PrintHelp()
        {
            Console.WriteLine("Uso: TecnocrilMigrador [opcoes]");
            Console.WriteLine("  --dry-run             Le e valida 100% de BANCOS + Arquivo sem conectar ao MySQL");
            Console.WriteLine("  --init-schema         Executa 01_schema_tecnocril.sql antes de migrar os dados");
            Console.WriteLine("  --truncate            Limpa as tabelas MySQL (TRUNCATE) antes da carga");
            Console.WriteLine("  --only <tabela>       Migra apenas uma tabela especifica (nome MySQL ou Paradox)");
            Console.WriteLine("  --export-sql <pasta>  Exporta arquivos .sql em vez de inserir diretamente no MySQL");
            Console.WriteLine("  --conn \"<str>\"        Sobrescreve a ConnectionString do appsettings.json");
        }
    }
}
