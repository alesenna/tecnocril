using System.Threading.Tasks;
using Dapper;

namespace Tecnocril.Data.Repositories
{
    public sealed class SequenciadorRepository
    {
        private readonly DbConnectionFactory _factory;

        public SequenciadorRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<long> ObterValorAtualAsync(string chave)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                long? val = await conn.ExecuteScalarAsync<long?>(
                    "SELECT ultimo_valor FROM sys_sequenciadores WHERE chave = @Chave;",
                    new { Chave = chave });
                return val ?? 0;
            }
        }

        public async Task<long> ProximoValorAsync(string chave, string origemParadox = "tabcodigos.DB", string descricao = null)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    long? atual = await conn.ExecuteScalarAsync<long?>(
                        "SELECT ultimo_valor FROM sys_sequenciadores WHERE chave = @Chave FOR UPDATE;",
                        new { Chave = chave }, tx);

                    long proximo = (atual ?? 0) + 1;
                    if (atual.HasValue)
                    {
                        await conn.ExecuteAsync(
                            "UPDATE sys_sequenciadores SET ultimo_valor = @Val WHERE chave = @Chave;",
                            new { Val = proximo, Chave = chave }, tx);
                    }
                    else
                    {
                        await conn.ExecuteAsync(
                            "INSERT INTO sys_sequenciadores (chave, origem_paradox, ultimo_valor, descricao) VALUES (@Chave, @Origem, @Val, @Desc);",
                            new { Chave = chave, Origem = origemParadox, Val = proximo, Desc = descricao }, tx);
                    }

                    tx.Commit();
                    return proximo;
                }
            }
        }

        public async Task AtualizarValorAsync(string chave, long novoValor, string origemParadox = "tabcodigos.DB")
        {
            const string sql = @"
INSERT INTO sys_sequenciadores (chave, origem_paradox, ultimo_valor)
VALUES (@Chave, @Origem, @Val)
ON DUPLICATE KEY UPDATE ultimo_valor = VALUES(ultimo_valor);";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, new { Chave = chave, Origem = origemParadox, Val = novoValor });
            }
        }
    }
}
