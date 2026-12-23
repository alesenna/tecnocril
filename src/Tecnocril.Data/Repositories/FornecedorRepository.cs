using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FornecedorRepository
    {
        private readonly DbConnectionFactory _factory;

        public FornecedorRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<Fornecedor>> ListarAsync(string filtro = "", int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, razaosocial AS RazaoSocial, nomefantasia AS NomeFantasia,
       endereco AS Endereco, numero AS Numero, complemento AS Complemento,
       bairro AS Bairro, cidade AS Cidade, estado AS Estado, cep AS Cep,
       telefone AS Telefone, fax AS Fax, contato AS Contato,
       cgc AS Cgc, insc AS Insc, email AS Email, datacadastro AS DataCadastro, obs AS Obs
FROM cad_fornecedores
WHERE (@Filtro = '' OR razaosocial LIKE @Like OR nomefantasia LIKE @Like OR cgc LIKE @Like OR cidade LIKE @Like OR CAST(codigo AS CHAR) = @Filtro)
ORDER BY razaosocial
LIMIT @Limit;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Fornecedor>(sql, new { Filtro = f, Like = "%" + f + "%", Limit = limit });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(Fornecedor f)
        {
            const string sql = @"
INSERT INTO cad_fornecedores
  (razaosocial, nomefantasia, endereco, numero, complemento, bairro, cidade, estado, cep,
   telefone, fax, contato, cgc, insc, email, datacadastro, obs)
VALUES
  (@RazaoSocial, @NomeFantasia, @Endereco, @Numero, @Complemento, @Bairro, @Cidade, @Estado, @Cep,
   @Telefone, @Fax, @Contato, @Cgc, @Insc, @Email, @DataCadastro, @Obs);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, f);
            }
        }

        public async Task AtualizarAsync(Fornecedor f)
        {
            const string sql = @"
UPDATE cad_fornecedores SET
  razaosocial=@RazaoSocial, nomefantasia=@NomeFantasia, endereco=@Endereco, numero=@Numero,
  complemento=@Complemento, bairro=@Bairro, cidade=@Cidade, estado=@Estado, cep=@Cep,
  telefone=@Telefone, fax=@Fax, contato=@Contato, cgc=@Cgc, insc=@Insc, email=@Email,
  datacadastro=@DataCadastro, obs=@Obs
WHERE codigo=@Codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, f);
            }
        }

        public async Task ExcluirAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_fornecedores WHERE codigo=@Id;", new { Id = codigo });
            }
        }
    }
}
