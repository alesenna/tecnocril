using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class ClienteRepository
    {
        private readonly DbConnectionFactory _factory;

        public ClienteRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<Cliente>> ListarAsync(string filtro = "", int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, razaosocial AS RazaoSocial, nomefantasia AS NomeFantasia,
       endereco AS Endereco, numero AS Numero, complemento AS Complemento,
       bairro AS Bairro, cidade AS Cidade, estado AS Estado,
       telefone AS Telefone, fax AS Fax, contato AS Contato,
       cgc AS Cgc, insc AS Insc, cep AS Cep, email AS Email,
       datacadastro AS DataCadastro, obs AS Obs, vendedor AS Vendedor, codvendedor AS CodVendedor
FROM cad_clientes
WHERE (@Filtro = '' OR razaosocial LIKE @Like OR nomefantasia LIKE @Like OR cgc LIKE @Like OR cidade LIKE @Like OR CAST(codigo AS CHAR) = @Filtro)
ORDER BY razaosocial
LIMIT @Limit;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Cliente>(sql, new { Filtro = f, Like = "%" + f + "%", Limit = limit });
                return rows.ToList();
            }
        }

        public async Task<Cliente> ObterPorIdAsync(int codigo)
        {
            const string sql = @"
SELECT codigo AS Codigo, razaosocial AS RazaoSocial, nomefantasia AS NomeFantasia,
       endereco AS Endereco, numero AS Numero, complemento AS Complemento,
       bairro AS Bairro, cidade AS Cidade, estado AS Estado,
       telefone AS Telefone, fax AS Fax, contato AS Contato,
       cgc AS Cgc, insc AS Insc, cep AS Cep, email AS Email,
       datacadastro AS DataCadastro, obs AS Obs, vendedor AS Vendedor, codvendedor AS CodVendedor
FROM cad_clientes
WHERE codigo = @Codigo
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<Cliente>(sql, new { Codigo = codigo });
            }
        }

        public async Task<int> InserirAsync(Cliente c)
        {
            const string sql = @"
INSERT INTO cad_clientes
  (razaosocial, nomefantasia, endereco, numero, complemento, bairro, cidade, estado,
   telefone, fax, contato, cgc, insc, cep, email, datacadastro, obs, vendedor, codvendedor)
VALUES
  (@RazaoSocial, @NomeFantasia, @Endereco, @Numero, @Complemento, @Bairro, @Cidade, @Estado,
   @Telefone, @Fax, @Contato, @Cgc, @Insc, @Cep, @Email, @DataCadastro, @Obs, @Vendedor, @CodVendedor);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, c);
            }
        }

        public async Task AtualizarAsync(Cliente c)
        {
            const string sql = @"
UPDATE cad_clientes SET
  razaosocial=@RazaoSocial, nomefantasia=@NomeFantasia, endereco=@Endereco, numero=@Numero,
  complemento=@Complemento, bairro=@Bairro, cidade=@Cidade, estado=@Estado,
  telefone=@Telefone, fax=@Fax, contato=@Contato, cgc=@Cgc, insc=@Insc, cep=@Cep,
  email=@Email, datacadastro=@DataCadastro, obs=@Obs, vendedor=@Vendedor, codvendedor=@CodVendedor
WHERE codigo=@Codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, c);
            }
        }

        public async Task ExcluirAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_clientes WHERE codigo=@Id;", new { Id = codigo });
            }
        }
    }
}
