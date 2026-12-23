using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class LogSistemaRepository
    {
        private readonly DbConnectionFactory _factory;

        public LogSistemaRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<LogSistema>> ListarAsync(DateTime? de, DateTime? ate, string usuario, int limit = 500)
        {
            const string sql = @"
SELECT id AS Id, data_hora AS DataHora, usuario AS Usuario, modulo AS Modulo, acao AS Acao, detalhes AS Detalhes
FROM sys_audit_log
WHERE (@De IS NULL OR data_hora >= @De)
  AND (@Ate IS NULL OR data_hora <= @Ate)
  AND (@User = '' OR usuario LIKE @UserLike OR modulo LIKE @UserLike OR acao LIKE @UserLike)
ORDER BY id DESC
LIMIT @Limit;";
            string u = (usuario ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<LogSistema>(sql, new
                {
                    De = de?.Date,
                    Ate = ate?.Date.AddDays(1).AddSeconds(-1),
                    User = u,
                    UserLike = "%" + u + "%",
                    Limit = limit
                });
                return rows.ToList();
            }
        }
    }
}
