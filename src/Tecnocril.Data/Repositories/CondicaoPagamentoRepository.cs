using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class CondicaoPagamentoRepository
    {
        private readonly DbConnectionFactory _factory;

        public CondicaoPagamentoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<CondicaoPagamento>> ListarAsync(string filtro = "")
        {
            const string sql = @"
SELECT codcondpag AS CodCondPag, descricao AS Descricao, nparcelas AS NParcelas,
       dias1 AS Dias1, dias2 AS Dias2, dias3 AS Dias3, dias4 AS Dias4, dias5 AS Dias5, dias6 AS Dias6
FROM cad_condicoes_pagamento
WHERE (@Filtro = '' OR descricao LIKE @Like)
ORDER BY descricao;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<CondicaoPagamento>(sql, new { Filtro = f, Like = "%" + f + "%" });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(CondicaoPagamento c)
        {
            const string sql = @"
INSERT INTO cad_condicoes_pagamento (descricao, nparcelas, dias1, dias2, dias3, dias4, dias5, dias6)
VALUES (@Descricao, @NParcelas, @Dias1, @Dias2, @Dias3, @Dias4, @Dias5, @Dias6);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, c);
            }
        }

        public async Task AtualizarAsync(CondicaoPagamento c)
        {
            const string sql = @"
UPDATE cad_condicoes_pagamento SET
  descricao=@Descricao, nparcelas=@NParcelas, dias1=@Dias1, dias2=@Dias2,
  dias3=@Dias3, dias4=@Dias4, dias5=@Dias5, dias6=@Dias6
WHERE codcondpag=@CodCondPag;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, c);
            }
        }

        public async Task ExcluirAsync(int codCondPag)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_condicoes_pagamento WHERE codcondpag=@Id;", new { Id = codCondPag });
            }
        }
    }
}
