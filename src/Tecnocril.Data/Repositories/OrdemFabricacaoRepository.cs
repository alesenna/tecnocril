using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class OrdemFabricacaoRepository
    {
        private readonly DbConnectionFactory _factory;

        public OrdemFabricacaoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<OrdemFabricacao>> ListarAsync(
            string filtroPedidoN = "",
            string filtroRazao = "",
            string filtroPropN = "",
            string filtroObra = "",
            bool incluirArquivo = false,
            int limit = 500)
        {
            const string sql = @"
SELECT codigoof AS CodigoOf, data AS Data, codpedido AS CodPedido,
       lancado AS Lancado, obs AS Obs, razaocliente AS RazaoCliente,
       propn AS PropN, obra AS Obra, pedidon AS PedidoN,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM prod_ordens_fabricacao
WHERE (@Arq = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@Ped = '' OR pedidon LIKE @PedLike OR CAST(codigoof AS CHAR) = @Ped)
  AND (@Razao = '' OR razaocliente LIKE @RazaoLike)
  AND (@Prop = '' OR propn LIKE @PropLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
ORDER BY data DESC, codigoof DESC
LIMIT @Limit;";
            string pd = (filtroPedidoN ?? string.Empty).Trim();
            string rz = (filtroRazao ?? string.Empty).Trim();
            string pr = (filtroPropN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<OrdemFabricacao>(sql, new
                {
                    Arq = incluirArquivo ? 1 : 0,
                    Ped = pd,
                    PedLike = "%" + pd + "%",
                    Razao = rz,
                    RazaoLike = "%" + rz + "%",
                    Prop = pr,
                    PropLike = "%" + pr + "%",
                    Obra = ob,
                    ObraLike = "%" + ob + "%",
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<PedidoItemOfLookup>> ListarProdutosDoPedidoAsync(int codPedido)
        {
            const string sql = @"
SELECT i.codigomat AS CodigoMat, i.codproposta AS CodProposta,
       COALESCE(i.metros, 0) AS Metros, COALESCE(i.totalkilos, 0) AS TotalKilos,
       i.material AS Material, i.cor AS Cor,
       COALESCE(NULLIF(i.unidpedido, ''), NULLIF(i.unid, ''), 'Kgr') AS Unid,
       i.codprod AS CodProd,
       p.codformulacao AS CodFormProd,
       i.codcor AS CodCorTexto,
       c.codformulacao AS CodFormCor
FROM com_pedido_itens i
LEFT JOIN cad_produtos p ON p.codigomat = i.codprod
LEFT JOIN cad_cores c ON CAST(c.codcor AS CHAR) COLLATE utf8mb4_unicode_ci = TRIM(i.codcor)
WHERE i.codproposta = @Cod
ORDER BY i.codigomat;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PedidoItemOfLookup>(sql, new { Cod = codPedido })).ToList();
            }
        }

        public async Task<List<OfProduto>> ListarProdutosOfAsync(int codOf)
        {
            const string sql = @"
SELECT p.codprodof AS CodProdOf, p.codof AS CodOf, p.codmaterial AS CodMaterial,
       COALESCE(NULLIF(p.descricao, ''), fm.descricaoproduto, '') AS Descricao,
       COALESCE(p.qude, 0) AS Qude, COALESCE(NULLIF(p.unidade, ''), 'Kgr') AS Unidade,
       p.codcor AS CodCor,
       COALESCE(NULLIF(p.cor, ''), fc.descricaoproduto, '') AS Cor,
       COALESCE(p.atualizado, 'N') AS Atualizado,
       p.codproposta AS CodProposta,
       COALESCE(p.origem_arquivo, 0) AS OrigemArquivo
FROM prod_of_produtos p
LEFT JOIN prod_formulacoes fm ON fm.codformulacao = p.codmaterial
LEFT JOIN prod_formulacoes fc ON fc.codformulacao = p.codcor
WHERE p.codof = @Cod
ORDER BY p.codprodof;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<OfProduto>(sql, new { Cod = codOf })).ToList();
            }
        }

        public async Task<List<OfMateriaPrima>> ListarMateriasPrimasOfAsync(int codOf)
        {
            const string sql = @"
SELECT m.codprodform AS CodProdForm, m.codof AS CodOf, m.codmateriaprima AS CodMateriaPrima,
       COALESCE(NULLIF(m.nomemateriap, ''), mp.descricao, '') AS NomeMateriaP,
       COALESCE(NULLIF(m.unidade, ''), mp.unidade, '') AS Unidade,
       COALESCE(m.quantidade, 0) AS Quantidade,
       COALESCE(m.quantidadepedido, 0) AS QuantidadePedido,
       COALESCE(m.quantidadetotalfab, 0) AS QuantidadeTotalFab,
       COALESCE(m.traco, 0) AS Traco,
       m.codprodof AS CodProdOf, m.codprodoffab AS CodProdOfFab,
       COALESCE(m.atualizado, 'N') AS Atualizado,
       m.codprop AS CodProp,
       COALESCE(m.origem_arquivo, 0) AS OrigemArquivo
FROM prod_of_materias_primas m
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = m.codmateriaprima
WHERE m.codof = @Cod
ORDER BY m.codprodoffab, m.codprodform;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<OfMateriaPrima>(sql, new { Cod = codOf })).ToList();
            }
        }

        public async Task<int> SalvarCabecalhoAsync(OrdemFabricacao of)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (of.CodigoOf <= 0)
                {
                    const string ins = @"
INSERT INTO prod_ordens_fabricacao
  (data, codpedido, lancado, obs, razaocliente, propn, obra, pedidon, origem_arquivo)
VALUES
  (@Data, @CodPedido, @Lancado, @Obs, @RazaoCliente, @PropN, @Obra, @PedidoN, 0);
SELECT LAST_INSERT_ID();";
                    of.CodigoOf = await conn.ExecuteScalarAsync<int>(ins, of);
                    return of.CodigoOf;
                }
                else
                {
                    const string upd = @"
UPDATE prod_ordens_fabricacao SET
  data=@Data, codpedido=@CodPedido, lancado=@Lancado, obs=@Obs,
  razaocliente=@RazaoCliente, propn=@PropN, obra=@Obra, pedidon=@PedidoN
WHERE codigoof=@CodigoOf;";
                    await conn.ExecuteAsync(upd, of);
                    return of.CodigoOf;
                }
            }
        }

        public async Task<int> SalvarProdutoOfAsync(OfProduto item)
        {
            if (item.Qude <= 0) throw new InvalidOperationException("Informe a quantidade a fabricar (> 0).");
            if (!item.CodMaterial.HasValue || item.CodMaterial.Value <= 0)
                throw new InvalidOperationException("Selecione a formulação do produto a fabricar.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (string.IsNullOrWhiteSpace(item.Descricao))
                {
                    item.Descricao = await conn.ExecuteScalarAsync<string>(
                        "SELECT descricaoproduto FROM prod_formulacoes WHERE codformulacao = @Cod;",
                        new { Cod = item.CodMaterial.Value });
                }
                if (item.CodCor.HasValue && item.CodCor.Value > 0 && string.IsNullOrWhiteSpace(item.Cor))
                {
                    item.Cor = await conn.ExecuteScalarAsync<string>(
                        "SELECT descricaoproduto FROM prod_formulacoes WHERE codformulacao = @Cod;",
                        new { Cod = item.CodCor.Value });
                }

                if (item.CodProdOf <= 0)
                {
                    item.Atualizado = "N";
                    const string ins = @"
INSERT INTO prod_of_produtos
  (codmaterial, descricao, qude, unidade, codcor, cor, codof, atualizado, codproposta, origem_arquivo)
VALUES
  (@CodMaterial, @Descricao, @Qude, @Unidade, @CodCor, @Cor, @CodOf, 'N', @CodProposta, 0);
SELECT LAST_INSERT_ID();";
                    item.CodProdOf = await conn.ExecuteScalarAsync<int>(ins, item);
                    return item.CodProdOf;
                }
                else
                {
                    if (string.Equals(item.Atualizado, "S", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Estorne o produto acabado do estoque antes de alterar este item.");
                    const string upd = @"
UPDATE prod_of_produtos SET
  codmaterial=@CodMaterial, descricao=@Descricao, qude=@Qude, unidade=@Unidade,
  codcor=@CodCor, cor=@Cor, codproposta=@CodProposta
WHERE codprodof=@CodProdOf;";
                    await conn.ExecuteAsync(upd, item);
                    return item.CodProdOf;
                }
            }
        }

        public async Task ExcluirProdutoOfAsync(int codProdOf, int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var item = await conn.QueryFirstOrDefaultAsync<OfProduto>(
                    "SELECT codprodof AS CodProdOf, COALESCE(atualizado,'N') AS Atualizado FROM prod_of_produtos WHERE codprodof = @Id;",
                    new { Id = codProdOf });
                if (item == null) return;
                if (string.Equals(item.Atualizado, "S", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Este produto já deu entrada no Estoque de Produtos Prontos. Estorne antes de excluir.");

                int mpBaixada = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM prod_of_materias_primas WHERE codof = @CodOf AND codprodoffab = @Id AND COALESCE(atualizado,'N') = 'S';",
                    new { CodOf = codOf, Id = codProdOf });
                if (mpBaixada > 0)
                    throw new InvalidOperationException("Existem matérias-primas já baixadas no estoque para este item. Estorne a OF antes de excluir.");

                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM prod_of_materias_primas WHERE codof = @CodOf AND codprodoffab = @Id;", new { CodOf = codOf, Id = codProdOf }, tx);
                    await conn.ExecuteAsync("DELETE FROM prod_of_produtos WHERE codprodof = @Id;", new { Id = codProdOf }, tx);
                    tx.Commit();
                }
            }
        }

        /// <summary>
        /// Explode formulações de Produto e de Cor com 4 casas decimais exatas (corrigindo arredondamento de 1 casa em pigmentos!).
        /// Bloqueia regeneração caso já haja matérias-primas baixadas no estoque.
        /// </summary>
        public async Task<int> ExplodirMateriasPrimasAsync(int codOf, int? codPedido)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int jaBaixadas = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM prod_of_materias_primas WHERE codof = @CodOf AND COALESCE(atualizado,'N') = 'S';",
                    new { CodOf = codOf });
                if (jaBaixadas > 0)
                    throw new InvalidOperationException("Esta OF já possui matérias-primas baixadas no estoque. Clique em 'Retornar OF p/ Estoque' antes de regenerar o relatório.");

                var produtos = (await ListarProdutosOfAsync(codOf));
                if (produtos.Count == 0)
                    throw new InvalidOperationException("Inclua pelo menos um produto na aba 'Fabricação de Produtos' antes de gerar o relatório de matéria-prima.");

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync("DELETE FROM prod_of_materias_primas WHERE codof = @CodOf;", new { CodOf = codOf }, tx);

                        const string sqlForm = "SELECT codformulacao AS CodFormulacao, COALESCE(traco, 0) AS Traco, descricaoproduto AS DescricaoProduto FROM prod_formulacoes WHERE codformulacao = @Cod;";
                        const string sqlItens = @"
SELECT i.codmateriaprima AS CodMateriaPrima,
       COALESCE(NULLIF(mp.descricao, ''), i.nomemateriap, '') AS NomeMateriaP,
       COALESCE(NULLIF(mp.unidade, ''), i.unidade, '') AS Unidade,
       COALESCE(i.quantidade, 0) AS Quantidade
FROM prod_formulacao_itens i
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = i.codmateriaprima
WHERE i.codformulacao = @Cod
ORDER BY i.codprodform;";
                        const string insMp = @"
INSERT INTO prod_of_materias_primas
  (codmateriaprima, nomemateriap, unidade, quantidade, quantidadepedido, quantidadetotalfab,
   traco, codof, codprodof, atualizado, codprop, codprodoffab, origem_arquivo)
VALUES
  (@CodMateriaPrima, @NomeMateriaP, @Unidade, @Quantidade, @QuantidadePedido, @QuantidadeTotalFab,
   @Traco, @CodOf, @CodProdOf, 'N', @CodProp, @CodProdOfFab, 0);";

                        int totalGerado = 0;
                        foreach (var prod in produtos)
                        {
                            // 1. Formulação do Produto
                            if (prod.CodMaterial.HasValue && prod.CodMaterial.Value > 0)
                            {
                                var formProd = await conn.QueryFirstOrDefaultAsync<Formulacao>(sqlForm, new { Cod = prod.CodMaterial.Value }, tx);
                                if (formProd == null)
                                    throw new InvalidOperationException($"Formulação do produto #{prod.CodMaterial.Value} ({prod.Descricao}) não encontrada.");
                                if (formProd.Traco <= 0)
                                    throw new InvalidOperationException($"A formulação '{formProd.DescricaoProduto}' possui Traço igual a zero. Ajuste o Traço antes de explodir a OF.");

                                var itensProd = (await conn.QueryAsync<FormulacaoItem>(sqlItens, new { Cod = formProd.CodFormulacao }, tx)).ToList();
                                foreach (var it in itensProd)
                                {
                                    decimal totalFab = Math.Round((it.Quantidade * prod.Qude) / formProd.Traco, 4, MidpointRounding.AwayFromZero);
                                    await conn.ExecuteAsync(insMp, new
                                    {
                                        it.CodMateriaPrima,
                                        it.NomeMateriaP,
                                        it.Unidade,
                                        it.Quantidade,
                                        QuantidadePedido = prod.Qude,
                                        QuantidadeTotalFab = totalFab,
                                        formProd.Traco,
                                        CodOf = codOf,
                                        CodProdOf = prod.CodMaterial,
                                        CodProp = codPedido,
                                        CodProdOfFab = prod.CodProdOf
                                    }, tx);
                                    totalGerado++;
                                }
                            }

                            // 2. Formulação da Cor (4 casas decimais exatas para preservar pigmentos em gramas!)
                            if (prod.CodCor.HasValue && prod.CodCor.Value > 0)
                            {
                                var formCor = await conn.QueryFirstOrDefaultAsync<Formulacao>(sqlForm, new { Cod = prod.CodCor.Value }, tx);
                                if (formCor != null)
                                {
                                    if (formCor.Traco <= 0)
                                        throw new InvalidOperationException($"A formulação de cor '{formCor.DescricaoProduto}' possui Traço igual a zero.");

                                    var itensCor = (await conn.QueryAsync<FormulacaoItem>(sqlItens, new { Cod = formCor.CodFormulacao }, tx)).ToList();
                                    foreach (var it in itensCor)
                                    {
                                        decimal totalFab = Math.Round((it.Quantidade * prod.Qude) / formCor.Traco, 4, MidpointRounding.AwayFromZero);
                                        await conn.ExecuteAsync(insMp, new
                                        {
                                            it.CodMateriaPrima,
                                            it.NomeMateriaP,
                                            it.Unidade,
                                            it.Quantidade,
                                            QuantidadePedido = prod.Qude,
                                            QuantidadeTotalFab = totalFab,
                                            formCor.Traco,
                                            CodOf = codOf,
                                            CodProdOf = prod.CodMaterial,
                                            CodProp = codPedido,
                                            CodProdOfFab = prod.CodProdOf
                                        }, tx);
                                        totalGerado++;
                                    }
                                }
                            }
                        }

                        tx.Commit();
                        return totalGerado;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task ExcluirMateriasPrimasOfAsync(int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int baixadas = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM prod_of_materias_primas WHERE codof = @CodOf AND COALESCE(atualizado,'N') = 'S';",
                    new { CodOf = codOf });
                if (baixadas > 0)
                    throw new InvalidOperationException("Existem matérias-primas baixadas no estoque. Retorne a OF para o estoque antes de excluir o relatório.");

                await conn.ExecuteAsync("DELETE FROM prod_of_materias_primas WHERE codof = @CodOf;", new { CodOf = codOf });
            }
        }

        public async Task<int> BaixarMateriasPrimasEstoqueAsync(int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var pendentes = (await conn.QueryAsync<OfMateriaPrima>(
                            "SELECT codprodform AS CodProdForm, codmateriaprima AS CodMateriaPrima, COALESCE(quantidadetotalfab,0) AS QuantidadeTotalFab FROM prod_of_materias_primas WHERE codof = @CodOf AND COALESCE(atualizado,'N') <> 'S';",
                            new { CodOf = codOf }, tx)).ToList();

                        foreach (var mp in pendentes)
                        {
                            if (mp.CodMateriaPrima.HasValue && mp.CodMateriaPrima.Value > 0)
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codmateriaprima = @Cod;",
                                    new { Qde = mp.QuantidadeTotalFab, Cod = mp.CodMateriaPrima.Value }, tx);
                            }
                            await conn.ExecuteAsync(
                                "UPDATE prod_of_materias_primas SET atualizado = 'S' WHERE codprodform = @Id;",
                                new { Id = mp.CodProdForm }, tx);
                        }

                        tx.Commit();
                        return pendentes.Count;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<int> EstornarMateriasPrimasEstoqueAsync(int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var baixadas = (await conn.QueryAsync<OfMateriaPrima>(
                            "SELECT codprodform AS CodProdForm, codmateriaprima AS CodMateriaPrima, COALESCE(quantidadetotalfab,0) AS QuantidadeTotalFab FROM prod_of_materias_primas WHERE codof = @CodOf AND COALESCE(atualizado,'N') = 'S';",
                            new { CodOf = codOf }, tx)).ToList();

                        foreach (var mp in baixadas)
                        {
                            if (mp.CodMateriaPrima.HasValue && mp.CodMateriaPrima.Value > 0)
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codmateriaprima = @Cod;",
                                    new { Qde = mp.QuantidadeTotalFab, Cod = mp.CodMateriaPrima.Value }, tx);
                            }
                            await conn.ExecuteAsync(
                                "UPDATE prod_of_materias_primas SET atualizado = 'N' WHERE codprodform = @Id;",
                                new { Id = mp.CodProdForm }, tx);
                        }

                        tx.Commit();
                        return baixadas.Count;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<int> AcrescentarProdutosProntosEstoqueAsync(int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var pendentes = (await conn.QueryAsync<OfProduto>(@"
SELECT p.codprodof AS CodProdOf, p.codmaterial AS CodMaterial,
       COALESCE(NULLIF(p.descricao, ''), fm.descricaoproduto, '') AS Descricao,
       COALESCE(p.qude, 0) AS Qude, COALESCE(NULLIF(p.unidade, ''), 'Kgr') AS Unidade,
       p.codcor AS CodCor,
       COALESCE(NULLIF(p.cor, ''), fc.descricaoproduto, '') AS Cor
FROM prod_of_produtos p
LEFT JOIN prod_formulacoes fm ON fm.codformulacao = p.codmaterial
LEFT JOIN prod_formulacoes fc ON fc.codformulacao = p.codcor
WHERE p.codof = @CodOf AND COALESCE(p.atualizado,'N') <> 'S';", new { CodOf = codOf }, tx)).ToList();

                        foreach (var p in pendentes)
                        {
                            int? codEst = await conn.ExecuteScalarAsync<int?>(@"
SELECT codestoque FROM est_produtos_prontos
WHERE codmaterial = @CodMat AND ((@CodCor IS NULL AND codcor IS NULL) OR codcor = @CodCor)
LIMIT 1;", new { CodMat = p.CodMaterial, CodCor = p.CodCor }, tx);

                            if (codEst.HasValue)
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE est_produtos_prontos SET estoque = COALESCE(estoque, 0) + @Qde WHERE codestoque = @Id;",
                                    new { Qde = p.Qude, Id = codEst.Value }, tx);
                            }
                            else
                            {
                                await conn.ExecuteAsync(@"
INSERT INTO est_produtos_prontos (codmaterial, descricao, estoque, unidade, codcor, cor)
VALUES (@CodMaterial, @Descricao, @Qude, @Unidade, @CodCor, @Cor);", p, tx);
                            }

                            await conn.ExecuteAsync("UPDATE prod_of_produtos SET atualizado = 'S' WHERE codprodof = @Id;", new { Id = p.CodProdOf }, tx);
                        }

                        tx.Commit();
                        return pendentes.Count;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<int> EstornarProdutosProntosEstoqueAsync(int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Corrigido do legado: estorna SOMENTE itens com atualizado = 'S' (nunca <> 'N'!)
                        var lancados = (await conn.QueryAsync<OfProduto>(
                            "SELECT codprodof AS CodProdOf, codmaterial AS CodMaterial, codcor AS CodCor, COALESCE(qude,0) AS Qude FROM prod_of_produtos WHERE codof = @CodOf AND COALESCE(atualizado,'N') = 'S';",
                            new { CodOf = codOf }, tx)).ToList();

                        foreach (var p in lancados)
                        {
                            await conn.ExecuteAsync(@"
UPDATE est_produtos_prontos
SET estoque = COALESCE(estoque, 0) - @Qde
WHERE codmaterial = @CodMat AND ((@CodCor IS NULL AND codcor IS NULL) OR codcor = @CodCor);",
                                new { Qde = p.Qude, CodMat = p.CodMaterial, CodCor = p.CodCor }, tx);

                            await conn.ExecuteAsync("UPDATE prod_of_produtos SET atualizado = 'N' WHERE codprodof = @Id;", new { Id = p.CodProdOf }, tx);
                        }

                        tx.Commit();
                        return lancados.Count;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Exclui a OF estornando atomicamente TANTO matérias-primas ('S') QUANTO produtos prontos ('S')!
        /// </summary>
        public async Task ExcluirAsync(int codOf)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Estornar matérias-primas baixadas
                        var mps = (await conn.QueryAsync<OfMateriaPrima>(
                            "SELECT codmateriaprima AS CodMateriaPrima, COALESCE(quantidadetotalfab,0) AS QuantidadeTotalFab FROM prod_of_materias_primas WHERE codof = @CodOf AND COALESCE(atualizado,'N') = 'S';",
                            new { CodOf = codOf }, tx)).ToList();
                        foreach (var mp in mps.Where(x => x.CodMateriaPrima.HasValue))
                        {
                            await conn.ExecuteAsync(
                                "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codmateriaprima = @Cod;",
                                new { Qde = mp.QuantidadeTotalFab, Cod = mp.CodMateriaPrima.Value }, tx);
                        }

                        // 2. Estornar produtos prontos creditados (bug corrigido do legado!)
                        var prods = (await conn.QueryAsync<OfProduto>(
                            "SELECT codmaterial AS CodMaterial, codcor AS CodCor, COALESCE(qude,0) AS Qude FROM prod_of_produtos WHERE codof = @CodOf AND COALESCE(atualizado,'N') = 'S';",
                            new { CodOf = codOf }, tx)).ToList();
                        foreach (var p in prods.Where(x => x.CodMaterial.HasValue))
                        {
                            await conn.ExecuteAsync(@"
UPDATE est_produtos_prontos SET estoque = COALESCE(estoque, 0) - @Qde
WHERE codmaterial = @CodMat AND ((@CodCor IS NULL AND codcor IS NULL) OR codcor = @CodCor);",
                                new { Qde = p.Qude, CodMat = p.CodMaterial, CodCor = p.CodCor }, tx);
                        }

                        await conn.ExecuteAsync("DELETE FROM prod_of_materias_primas WHERE codof = @CodOf;", new { CodOf = codOf }, tx);
                        await conn.ExecuteAsync("DELETE FROM prod_of_produtos WHERE codof = @CodOf;", new { CodOf = codOf }, tx);
                        await conn.ExecuteAsync("DELETE FROM prod_ordens_fabricacao WHERE codigoof = @CodOf;", new { CodOf = codOf }, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
