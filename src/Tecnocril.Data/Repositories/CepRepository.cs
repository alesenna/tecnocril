using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class CepRepository
    {
        private readonly DbConnectionFactory _factory;

        public CepRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<CepItem> BuscarPorCepAsync(string cepDigitos)
        {
            const string sql = @"
SELECT id AS Id, regconta AS RegConta, tipolog AS TipoLog, logradouro AS Logradouro,
       bairro AS Bairro, cidade AS Cidade, uf AS Uf, cep AS Cep
FROM cad_ceps WHERE cep = @Cep LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<CepItem>(sql, new { Cep = cepDigitos });
            }
        }

        public async Task<List<CepItem>> ListarAsync(string filtro = "", int limit = 300)
        {
            string f = (filtro ?? string.Empty).Trim();
            string dig = new string(f.Where(char.IsDigit).ToArray());
            bool buscaCep = dig.Length >= 5 && dig.Length == f.Replace("-", "").Length;

            string sql = buscaCep
                ? @"SELECT id AS Id, regconta AS RegConta, tipolog AS TipoLog, logradouro AS Logradouro,
                           bairro AS Bairro, cidade AS Cidade, uf AS Uf, cep AS Cep
                    FROM cad_ceps WHERE cep LIKE @CepPrefix ORDER BY cep LIMIT @Limit;"
                : @"SELECT id AS Id, regconta AS RegConta, tipolog AS TipoLog, logradouro AS Logradouro,
                           bairro AS Bairro, cidade AS Cidade, uf AS Uf, cep AS Cep
                    FROM cad_ceps
                    WHERE (@Filtro = '' OR logradouro LIKE @Like OR bairro LIKE @Like OR cidade LIKE @Like OR cep LIKE @Like)
                    ORDER BY cidade, logradouro LIMIT @Limit;";

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<CepItem>(sql, new { Filtro = f, Like = "%" + f + "%", CepPrefix = dig + "%", Limit = limit });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(CepItem c)
        {
            const string sql = @"
INSERT INTO cad_ceps (tipolog, logradouro, bairro, cidade, uf, cep)
VALUES (@TipoLog, @Logradouro, @Bairro, @Cidade, @Uf, @Cep);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, c);
            }
        }

        public async Task AtualizarAsync(CepItem c)
        {
            const string sql = @"
UPDATE cad_ceps SET tipolog=@TipoLog, logradouro=@Logradouro, bairro=@Bairro, cidade=@Cidade, uf=@Uf, cep=@Cep
WHERE id=@Id;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, c);
            }
        }

        public async Task ExcluirAsync(int id)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_ceps WHERE id=@Id;", new { Id = id });
            }
        }
    }
}
