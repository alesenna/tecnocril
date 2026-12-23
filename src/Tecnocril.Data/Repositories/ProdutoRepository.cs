using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class ProdutoRepository
    {
        private readonly DbConnectionFactory _factory;

        public ProdutoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<Produto>> ListarAsync(string filtro = "")
        {
            const string sql = @"
SELECT codigomat AS CodigoMat, codcor AS CodCor, material AS Material, metros AS Metros,
       cor AS Cor, cartela AS Cartela, preco AS Preco, kgrm2 AS KgrM2, diahomem AS DiaHomem,
       boltecnico AS BolTecnico, faixa AS Faixa, codformulacao AS CodFormulacao, ativo AS Ativo
FROM cad_produtos
WHERE (@Filtro = '' OR material LIKE @Like OR cor LIKE @Like OR codcor LIKE @Like OR CAST(codigomat AS CHAR) = @Filtro)
ORDER BY material;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Produto>(sql, new { Filtro = f, Like = "%" + f + "%" });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(Produto p)
        {
            const string sql = @"
INSERT INTO cad_produtos
  (codcor, material, metros, cor, cartela, preco, kgrm2, diahomem, boltecnico, faixa, codformulacao, ativo)
VALUES
  (@CodCor, @Material, @Metros, @Cor, @Cartela, @Preco, @KgrM2, @DiaHomem, @BolTecnico, @Faixa, @CodFormulacao, @Ativo);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, p);
            }
        }

        public async Task AtualizarAsync(Produto p)
        {
            const string sql = @"
UPDATE cad_produtos SET
  codcor=@CodCor, material=@Material, metros=@Metros, cor=@Cor, cartela=@Cartela, preco=@Preco,
  kgrm2=@KgrM2, diahomem=@DiaHomem, boltecnico=@BolTecnico, faixa=@Faixa,
  codformulacao=@CodFormulacao, ativo=@Ativo
WHERE codigomat=@CodigoMat;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, p);
            }
        }

        public async Task ExcluirAsync(int codigoMat)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_produtos WHERE codigomat=@Id;", new { Id = codigoMat });
            }
        }

        public async Task<List<ProdutoAssociado>> ListarAssociadosAsync(int codProdPrincipal)
        {
            const string sql = @"
SELECT a.codigo AS Codigo, a.kgr_m2 AS KgrM2, a.codmaterial AS CodMaterial, a.codprod AS CodProd,
       COALESCE(p.material, '') AS NomeMaterialAssociado
FROM cad_produto_associados a
LEFT JOIN cad_produtos p ON p.codigomat = a.codmaterial
WHERE a.codprod = @CodProd
ORDER BY a.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<ProdutoAssociado>(sql, new { CodProd = codProdPrincipal });
                return rows.ToList();
            }
        }

        public async Task<int> AdicionarAssociadoAsync(int codProdPrincipal, int codMaterialAssociado, decimal kgrM2)
        {
            const string sql = "INSERT INTO cad_produto_associados (codprod, codmaterial, kgr_m2) VALUES (@CodProd, @CodMat, @Kgr); SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, new { CodProd = codProdPrincipal, CodMat = codMaterialAssociado, Kgr = kgrM2 });
            }
        }

        public async Task RemoverAssociadoAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM cad_produto_associados WHERE codigo=@Id;", new { Id = codigo });
            }
        }
    }
}
