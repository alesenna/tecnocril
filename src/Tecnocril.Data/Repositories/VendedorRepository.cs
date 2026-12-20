using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class VendedorRepository
    {
        private readonly DbConnectionFactory _factory;

        public VendedorRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<Vendedor>> ListarAsync(string filtro = "")
        {
            const string sql = @"
SELECT codvendedor AS CodVendedor, nomevendedor AS NomeVendedor, sobrenome AS Sobrenome,
       endereco AS Endereco, numero AS Numero, bairro AS Bairro, cidade AS Cidade, estado AS Estado,
       cep AS Cep, cpf AS Cpf, cartident AS CartIdent, orgaoemissor AS OrgaoEmissor,
       dataemissao AS DataEmissao, ufemissor AS UfEmissor, comissao AS Comissao,
       dataadmissao AS DataAdmissao, datademissao AS DataDemissao, email AS Email,
       tel AS Tel, celular AS Celular, ativo AS Ativo, silga AS Sigla, obs AS Obs
FROM cad_vendedores
WHERE (@Filtro = '' OR nomevendedor LIKE @Like OR sobrenome LIKE @Like OR cpf LIKE @Like OR silga LIKE @Like)
ORDER BY nomevendedor, sobrenome;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Vendedor>(sql, new { Filtro = f, Like = "%" + f + "%" });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(Vendedor v)
        {
            const string sql = @"
INSERT INTO cad_vendedores
  (nomevendedor, sobrenome, endereco, numero, bairro, cidade, estado, cep,
   cpf, cartident, orgaoemissor, dataemissao, ufemissor, comissao,
   dataadmissao, datademissao, email, tel, celular, ativo, silga, obs)
VALUES
  (@NomeVendedor, @Sobrenome, @Endereco, @Numero, @Bairro, @Cidade, @Estado, @Cep,
   @Cpf, @CartIdent, @OrgaoEmissor, @DataEmissao, @UfEmissor, @Comissao,
   @DataAdmissao, @DataDemissao, @Email, @Tel, @Celular, @Ativo, @Sigla, @Obs);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, v);
            }
        }

        public async Task AtualizarAsync(Vendedor v)
        {
            const string sql = @"
UPDATE cad_vendedores SET
  nomevendedor=@NomeVendedor, sobrenome=@Sobrenome, endereco=@Endereco, numero=@Numero,
  bairro=@Bairro, cidade=@Cidade, estado=@Estado, cep=@Cep, cpf=@Cpf, cartident=@CartIdent,
  orgaoemissor=@OrgaoEmissor, dataemissao=@DataEmissao, ufemissor=@UfEmissor, comissao=@Comissao,
  dataadmissao=@DataAdmissao, datademissao=@DataDemissao, email=@Email, tel=@Tel, celular=@Celular,
  ativo=@Ativo, silga=@Sigla, obs=@Obs
WHERE codvendedor=@CodVendedor;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, v);
            }
        }

        public async Task ExcluirAsync(int codVendedor)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_vendedores WHERE codvendedor=@Id;", new { Id = codVendedor });
            }
        }
    }
}
