using System;
using System.Collections.Generic;

namespace TecnocrilMigrador
{
    public class MigratorConfig
    {
        public string ConnectionString { get; set; }
        public string BancosDir { get; set; }
        public string ArquivoDir { get; set; }
        public string MappingPath { get; set; }
        public string SchemaSqlPath { get; set; }
        public int BatchSize { get; set; } = 500;
    }

    public class TableMapping
    {
        public string ParadoxFile { get; set; }
        public string MySqlTable { get; set; }
        public string Domain { get; set; }
        public bool MergeArquivo { get; set; }
        public bool HasNaturalPK { get; set; }
        public List<string> PrimaryKeys { get; set; } = new List<string>();
        public string Description { get; set; }
        public List<ColumnMapping> Columns { get; set; } = new List<ColumnMapping>();
    }

    public class ColumnMapping
    {
        public string ParadoxName { get; set; }
        public string ParadoxType { get; set; }
        public int ParadoxSize { get; set; }
        public string MySqlName { get; set; }
        public string MySqlType { get; set; }
        public bool IsPK { get; set; }
    }

    public class TableMigrationStats
    {
        public string ParadoxFile { get; set; }
        public string MySqlTable { get; set; }
        public int BancosRead { get; set; }
        public int BancosInserted { get; set; }
        public int ArquivoRead { get; set; }
        public int ArquivoInserted { get; set; }
        public int ArquivoSkippedDuplicates { get; set; }
        public int NullPkFixed { get; set; }
        public int Warnings { get; set; }
        public List<string> SampleWarnings { get; } = new List<string>();
        public TimeSpan Elapsed { get; set; }

        public void AddWarning(string msg)
        {
            Warnings++;
            if (SampleWarnings.Count < 8)
                SampleWarnings.Add(msg);
        }
    }
}
