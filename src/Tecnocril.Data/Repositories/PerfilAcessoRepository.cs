using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class PerfilAcessoRepository
    {
        private readonly DbConnectionFactory _factory;

        public PerfilAcessoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<PerfilAcesso> ObterPorIdAsync(int codNivel)
        {
            const string sql = @"
SELECT codnivel AS CodNivel, descricao AS Descricao,
       cadastro AS Cadastro, proposta AS Proposta, creceber AS CReceber, cpagar AS CPagar,
       utilitario AS Utilitario, produtividade AS Produtividade, estoque AS Estoque,
       consumo AS Consumo, formulacao AS Formulacao, financeiro AS Financeiro, folha AS Folha
FROM sys_niveis
WHERE codnivel = @Id LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<PerfilAcesso>(sql, new { Id = codNivel });
            }
        }

        public async Task<List<PerfilAcesso>> ListarAsync(string filtro = "")
        {
            const string sql = @"
SELECT codnivel AS CodNivel, descricao AS Descricao,
       cadastro AS Cadastro, proposta AS Proposta, creceber AS CReceber, cpagar AS CPagar,
       utilitario AS Utilitario, produtividade AS Produtividade, estoque AS Estoque,
       consumo AS Consumo, formulacao AS Formulacao, financeiro AS Financeiro, folha AS Folha
FROM sys_niveis
WHERE (@Filtro = '' OR descricao LIKE @Like)
ORDER BY codnivel;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<PerfilAcesso>(sql, new { Filtro = f, Like = "%" + f + "%" });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(PerfilAcesso p)
        {
            const string sql = @"
INSERT INTO sys_niveis (descricao, cadastro, proposta, creceber, cpagar, utilitario, produtividade, estoque, consumo, formulacao, financeiro, folha)
VALUES (@Descricao, @Cadastro, @Proposta, @CReceber, @CPagar, @Utilitario, @Produtividade, @Estoque, @Consumo, @Formulacao, @Financeiro, @Folha);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, p);
            }
        }

        public async Task AtualizarAsync(PerfilAcesso p)
        {
            const string sql = @"
UPDATE sys_niveis
SET descricao=@Descricao, cadastro=@Cadastro, proposta=@Proposta, creceber=@CReceber,
    cpagar=@CPagar, utilitario=@Utilitario, produtividade=@Produtividade, estoque=@Estoque,
    consumo=@Consumo, formulacao=@Formulacao, financeiro=@Financeiro, folha=@Folha
WHERE codnivel=@CodNivel;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, p);
            }
        }

        public async Task ExcluirAsync(int codNivel)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM sys_niveis WHERE codnivel=@Id;", new { Id = codNivel });
            }
        }
    }
}
