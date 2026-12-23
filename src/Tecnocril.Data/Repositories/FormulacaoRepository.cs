using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FormulacaoRepository
    {
        private readonly DbConnectionFactory _factory;

        public FormulacaoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<Formulacao>> ListarAsync(
            string filtroProduto = "",
            string filtroTraco = "",
            string filtroAmostra = "",
            string filtroTipo = "",
            bool somenteCor = false,
            int limit = 1000)
        {
            const string sql = @"
SELECT codformulacao AS CodFormulacao, elaborada AS Elaborada, codproduto AS CodProduto,
       descricaoproduto AS DescricaoProduto, obs AS Obs, COALESCE(traco, 0) AS Traco,
       COALESCE(amostra, 'N') AS Amostra, COALESCE(valorcustoprod, 0) AS ValorCustoProd,
       COALESCE(prodoucor, 'P') AS ProdOuCor
FROM prod_formulacoes
WHERE (@Prod = '' OR descricaoproduto LIKE @ProdLike OR CAST(codformulacao AS CHAR) = @Prod)
  AND (@Traco = '' OR CAST(traco AS CHAR) LIKE @TracoLike)
  AND (@Amostra = '' OR UPPER(COALESCE(amostra, '')) LIKE @AmostraLike)
  AND (@Tipo = '' OR UPPER(COALESCE(prodoucor, '')) LIKE @TipoLike)
  AND (@SomenteCor = 0 OR UPPER(COALESCE(prodoucor, '')) = 'C')
ORDER BY descricaoproduto
LIMIT @Limit;";
            string p = (filtroProduto ?? string.Empty).Trim();
            string t = (filtroTraco ?? string.Empty).Trim();
            string a = (filtroAmostra ?? string.Empty).Trim().ToUpperInvariant();
            string tp = (filtroTipo ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Formulacao>(sql, new
                {
                    Prod = p,
                    ProdLike = "%" + p + "%",
                    Traco = t,
                    TracoLike = "%" + t + "%",
                    Amostra = a,
                    AmostraLike = "%" + a + "%",
                    Tipo = tp,
                    TipoLike = "%" + tp + "%",
                    SomenteCor = somenteCor ? 1 : 0,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<Formulacao> ObterPorIdAsync(int codFormulacao)
        {
            const string sql = @"
SELECT codformulacao AS CodFormulacao, elaborada AS Elaborada, codproduto AS CodProduto,
       descricaoproduto AS DescricaoProduto, obs AS Obs, COALESCE(traco, 0) AS Traco,
       COALESCE(amostra, 'N') AS Amostra, COALESCE(valorcustoprod, 0) AS ValorCustoProd,
       COALESCE(prodoucor, 'P') AS ProdOuCor
FROM prod_formulacoes
WHERE codformulacao = @Cod
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<Formulacao>(sql, new { Cod = codFormulacao });
            }
        }

        public async Task<List<FormulacaoItem>> ListarItensAsync(int codFormulacao)
        {
            const string sql = @"
SELECT i.codprodform AS CodProdForm, i.codformulacao AS CodFormulacao,
       i.codmateriaprima AS CodMateriaPrima,
       COALESCE(NULLIF(mp.descricao, ''), i.nomemateriap, '') AS NomeMateriaP,
       COALESCE(NULLIF(mp.unidade, ''), i.unidade, '') AS Unidade,
       COALESCE(i.quantidade, 0) AS Quantidade,
       COALESCE(NULLIF(mp.valortotalproduto, 0),
                ROUND(COALESCE(mp.preco,0) + COALESCE(mp.valoripi,0) + COALESCE(mp.valorfrete,0) - COALESCE(mp.valoricms,0), 2), 0) AS PrecoCustoUnit
FROM prod_formulacao_itens i
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = i.codmateriaprima
WHERE i.codformulacao = @Cod
ORDER BY i.codprodform;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FormulacaoItem>(sql, new { Cod = codFormulacao })).ToList();
            }
        }

        public async Task<int> SalvarAsync(Formulacao form, List<FormulacaoItem> itens)
        {
            if (string.IsNullOrWhiteSpace(form.DescricaoProduto))
                throw new InvalidOperationException("Informe o Nome do Produto / Cor da formulação.");
            if (form.Traco <= 0)
                throw new InvalidOperationException("O Traço da formulação deve ser maior que zero.");

            decimal somaCusto = itens.Sum(x => x.CustoTotalItem);
            form.ValorCustoProd = Math.Round(somaCusto / form.Traco, 2, MidpointRounding.AwayFromZero);

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (form.CodFormulacao <= 0)
                        {
                            const string insCab = @"
INSERT INTO prod_formulacoes
  (elaborada, codproduto, descricaoproduto, obs, traco, amostra, valorcustoprod, prodoucor)
VALUES
  (@Elaborada, @CodProduto, @DescricaoProduto, @Obs, @Traco, @Amostra, @ValorCustoProd, @ProdOuCor);
SELECT LAST_INSERT_ID();";
                            form.CodFormulacao = await conn.ExecuteScalarAsync<int>(insCab, form, tx);
                        }
                        else
                        {
                            const string updCab = @"
UPDATE prod_formulacoes SET
  elaborada=@Elaborada, codproduto=@CodProduto, descricaoproduto=@DescricaoProduto,
  obs=@Obs, traco=@Traco, amostra=@Amostra, valorcustoprod=@ValorCustoProd, prodoucor=@ProdOuCor
WHERE codformulacao=@CodFormulacao;";
                            await conn.ExecuteAsync(updCab, form, tx);
                            await conn.ExecuteAsync("DELETE FROM prod_formulacao_itens WHERE codformulacao = @Cod;", new { Cod = form.CodFormulacao }, tx);
                        }

                        const string insIt = @"
INSERT INTO prod_formulacao_itens
  (codmateriaprima, nomemateriap, unidade, quantidade, quantidadetotalfab, codformulacao)
VALUES
  (@CodMateriaPrima, @NomeMateriaP, @Unidade, @Quantidade, 0, @CodFormulacao);";

                        foreach (var it in itens.Where(x => x.CodMateriaPrima.HasValue && x.CodMateriaPrima.Value > 0))
                        {
                            it.CodFormulacao = form.CodFormulacao;
                            await conn.ExecuteAsync(insIt, it, tx);
                        }

                        tx.Commit();
                        return form.CodFormulacao;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task ExcluirAsync(int codFormulacao)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int usoProd = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM cad_produtos WHERE codformulacao = @Cod;", new { Cod = codFormulacao });
                if (usoProd > 0)
                    throw new InvalidOperationException($"Esta formulação está vinculada a {usoProd} produto(s) no catálogo e não pode ser excluída.");

                int usoCor = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM cad_cores WHERE codformulacao = @Cod;", new { Cod = codFormulacao });
                if (usoCor > 0)
                    throw new InvalidOperationException($"Esta formulação está vinculada a {usoCor} cor(es) cadastrada(s) e não pode ser excluída.");

                int usoOf = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM prod_of_produtos WHERE codmaterial = @Cod OR codcor = @Cod;", new { Cod = codFormulacao });
                if (usoOf > 0)
                    throw new InvalidOperationException($"Esta formulação já foi utilizada em {usoOf} Ordem(ns) de Fabricação e não pode ser excluída.");

                int usoEst = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM est_produtos_prontos WHERE codmaterial = @Cod OR codcor = @Cod;", new { Cod = codFormulacao });
                if (usoEst > 0)
                    throw new InvalidOperationException("Esta formulação possui saldo em Estoque de Produtos Prontos e não pode ser excluída.");

                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM prod_formulacao_itens WHERE codformulacao = @Cod;", new { Cod = codFormulacao }, tx);
                    await conn.ExecuteAsync("DELETE FROM prod_formulacoes WHERE codformulacao = @Cod;", new { Cod = codFormulacao }, tx);
                    tx.Commit();
                }
            }
        }
    }
}
