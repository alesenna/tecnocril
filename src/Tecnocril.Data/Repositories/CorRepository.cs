using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class CorRepository
    {
        private readonly DbConnectionFactory _factory;

        public CorRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<CorProduto>> ListarAsync(string filtro = "")
        {
            const string sql = @"
SELECT codcor AS CodCor, nome AS Nome, constru AS Constru, endrefere AS EndRefere,
       formula AS Formula, `desc` AS Descricao, traco AS Traco, codtec AS CodTec,
       codformulacao AS CodFormulacao
FROM cad_cores
WHERE (@Filtro = '' OR nome LIKE @Like OR constru LIKE @Like OR endrefere LIKE @Like OR codtec LIKE @Like OR CAST(codcor AS CHAR) = @Filtro)
ORDER BY nome;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<CorProduto>(sql, new { Filtro = f, Like = "%" + f + "%" });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(CorProduto c)
        {
            const string sql = @"
INSERT INTO cad_cores (nome, constru, endrefere, formula, `desc`, traco, codtec, codformulacao)
VALUES (@Nome, @Constru, @EndRefere, @Formula, @Descricao, @Traco, @CodTec, @CodFormulacao);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, c);
            }
        }

        public async Task AtualizarAsync(CorProduto c)
        {
            const string sql = @"
UPDATE cad_cores SET
  nome=@Nome, constru=@Constru, endrefere=@EndRefere, formula=@Formula, `desc`=@Descricao,
  traco=@Traco, codtec=@CodTec, codformulacao=@CodFormulacao
WHERE codcor=@CodCor;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, c);
            }
        }

        public async Task ExcluirAsync(int codCor)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_cores WHERE codcor=@Id;", new { Id = codCor });
            }
        }
    }
}
