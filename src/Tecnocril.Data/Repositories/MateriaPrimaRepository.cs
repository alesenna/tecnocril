using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using MySqlConnector;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class MateriaPrimaRepository
    {
        private readonly DbConnectionFactory _factory;

        public MateriaPrimaRepository(DbConnectionFactory factory) => _factory = factory;

        private const string SelectCols = @"
mp.codmateriaprima AS CodMateriaPrima,
mp.descricao AS Descricao,
mp.codfornecedor AS CodFornecedor,
COALESCE(NULLIF(mp.nomefornecedor, ''), f.razaosocial, '') AS NomeFornecedor,
COALESCE(mp.preco, 0) AS Preco,
mp.condpgto AS CondPgto,
mp.laudotecnico AS LaudoTecnico,
mp.unidade AS Unidade,
COALESCE(mp.estoque, 0) AS Estoque,
COALESCE(mp.estoqueminimo, 0) AS EstoqueMinimo,
COALESCE(mp.valoripi, 0) AS ValorIpi,
COALESCE(mp.ipi, 0) AS Ipi,
COALESCE(mp.valorfrete, 0) AS ValorFrete,
COALESCE(mp.valoricms, 0) AS ValorIcms,
COALESCE(NULLIF(mp.valortotalproduto, 0),
         ROUND(COALESCE(mp.preco,0) + COALESCE(mp.valoripi,0) + COALESCE(mp.valorfrete,0) - COALESCE(mp.valoricms,0), 2)) AS ValorTotalProduto,
COALESCE(mp.icms, 0) AS Icms,
COALESCE(mp.origem_arquivo, 0) AS OrigemArquivo";

        public async Task<List<MateriaPrima>> ListarAsync(
            string filtroDescricao = "",
            string filtroFornecedor = "",
            int? codFornecedor = null,
            bool somenteEstoqueBaixo = false,
            bool ordenarPorFornecedor = false,
            int limit = 1000)
        {
            string order = ordenarPorFornecedor ? "NomeFornecedor, mp.descricao" : "mp.descricao";
            string sql = $@"
SELECT {SelectCols}
FROM prod_materias_primas mp
LEFT JOIN cad_fornecedores f ON f.codigo = mp.codfornecedor
WHERE COALESCE(mp.origem_arquivo, 0) = 0
  AND (@Desc = '' OR mp.descricao LIKE @DescLike OR CAST(mp.codmateriaprima AS CHAR) = @Desc)
  AND (@Forn = '' OR COALESCE(mp.nomefornecedor, f.razaosocial, '') LIKE @FornLike)
  AND (@CodForn IS NULL OR mp.codfornecedor = @CodForn)
  AND (@Baixo = 0 OR COALESCE(mp.estoque, 0) < COALESCE(mp.estoqueminimo, 0))
ORDER BY {order}
LIMIT @Limit;";
            string d = (filtroDescricao ?? string.Empty).Trim();
            string fn = (filtroFornecedor ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<MateriaPrima>(sql, new
                {
                    Desc = d,
                    DescLike = "%" + d + "%",
                    Forn = fn,
                    FornLike = "%" + fn + "%",
                    CodForn = codFornecedor,
                    Baixo = somenteEstoqueBaixo ? 1 : 0,
                    Limit = limit
                });
                return rows.ToList();
            }
        }

        public async Task<MateriaPrima> ObterPorIdAsync(int codMateriaPrima)
        {
            string sql = $@"
SELECT {SelectCols}
FROM prod_materias_primas mp
LEFT JOIN cad_fornecedores f ON f.codigo = mp.codfornecedor
WHERE mp.codmateriaprima = @Cod
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<MateriaPrima>(sql, new { Cod = codMateriaPrima });
            }
        }

        public async Task<int> SalvarAsync(MateriaPrima mp)
        {
            mp.RecalcularCustos();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (mp.CodFornecedor.HasValue && string.IsNullOrWhiteSpace(mp.NomeFornecedor))
                {
                    mp.NomeFornecedor = await conn.ExecuteScalarAsync<string>(
                        "SELECT razaosocial FROM cad_fornecedores WHERE codigo = @Cod;",
                        new { Cod = mp.CodFornecedor.Value });
                }

                if (mp.CodMateriaPrima <= 0)
                {
                    const string ins = @"
INSERT INTO prod_materias_primas
  (descricao, codfornecedor, nomefornecedor, preco, condpgto, laudotecnico, unidade,
   estoque, estoqueminimo, valoripi, ipi, valorfrete, valoricms, valortotalproduto, icms, origem_arquivo)
VALUES
  (@Descricao, @CodFornecedor, @NomeFornecedor, @Preco, @CondPgto, @LaudoTecnico, @Unidade,
   @Estoque, @EstoqueMinimo, @ValorIpi, @Ipi, @ValorFrete, @ValorIcms, @ValorTotalProduto, @Icms, 0);
SELECT LAST_INSERT_ID();";
                    mp.CodMateriaPrima = await conn.ExecuteScalarAsync<int>(ins, mp);
                    return mp.CodMateriaPrima;
                }
                else
                {
                    const string upd = @"
UPDATE prod_materias_primas SET
  descricao=@Descricao, codfornecedor=@CodFornecedor, nomefornecedor=@NomeFornecedor,
  preco=@Preco, condpgto=@CondPgto, laudotecnico=@LaudoTecnico, unidade=@Unidade,
  estoque=@Estoque, estoqueminimo=@EstoqueMinimo, valoripi=@ValorIpi, ipi=@Ipi,
  valorfrete=@ValorFrete, valoricms=@ValorIcms, valortotalproduto=@ValorTotalProduto, icms=@Icms
WHERE codmateriaprima=@CodMateriaPrima;";
                    await conn.ExecuteAsync(upd, mp);
                    return mp.CodMateriaPrima;
                }
            }
        }

        public async Task ExcluirAsync(int codMateriaPrima)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int usoForm = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM prod_formulacao_itens WHERE codmateriaprima = @Cod;", new { Cod = codMateriaPrima });
                if (usoForm > 0)
                    throw new InvalidOperationException($"Esta matéria-prima está vinculada a {usoForm} item(ns) de formulação e não pode ser excluída.");

                int usoOf = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM prod_of_materias_primas WHERE codmateriaprima = @Cod;", new { Cod = codMateriaPrima });
                if (usoOf > 0)
                    throw new InvalidOperationException($"Esta matéria-prima possui {usoOf} movimentação(ões) em Ordens de Fabricação e não pode ser excluída.");

                int usoEnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM est_entrada_materias_primas WHERE codmateriaprima = @Cod;", new { Cod = codMateriaPrima });
                if (usoEnt > 0)
                    throw new InvalidOperationException($"Esta matéria-prima possui {usoEnt} entrada(s)/saída(s) registradas no estoque e não pode ser excluída.");

                int usoComp = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM fin_compra_fornecedor_itens WHERE produto = @Cod;", new { Cod = codMateriaPrima });
                if (usoComp > 0)
                    throw new InvalidOperationException($"Esta matéria-prima está vinculada a {usoComp} pedido(s) de compra e não pode ser excluída.");

                await conn.ExecuteAsync("DELETE FROM prod_materias_primas WHERE codmateriaprima = @Cod;", new { Cod = codMateriaPrima });
            }
        }

        // ---------- Posição de Estoque: Ficha da Matéria-Prima ----------
        public async Task<List<FichaMpSaidaOfRow>> ListarSaidasOfMateriaPrimaAsync(int codMateriaPrima, bool incluirArquivo = false)
        {
            const string sql = @"
SELECT m.nomemateriap AS NomeMateriaP, m.unidade AS Unidade,
       COALESCE(m.quantidadetotalfab, 0) AS QuantidadeTotalFab,
       COALESCE(m.atualizado, 'N') AS Atualizado,
       m.codof AS CodOf, o.data AS DataOf, o.propn AS PropN, o.razaocliente AS RazaoCliente
FROM prod_of_materias_primas m
LEFT JOIN prod_ordens_fabricacao o ON o.codigoof = m.codof
WHERE m.codmateriaprima = @Cod
  AND (@Arq = 1 OR COALESCE(m.origem_arquivo, 0) = 0)
ORDER BY o.data DESC, m.codprodform DESC
LIMIT 500;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FichaMpSaidaOfRow>(sql, new { Cod = codMateriaPrima, Arq = incluirArquivo ? 1 : 0 })).ToList();
            }
        }

        public async Task<List<FichaMpEntradaManualRow>> ListarEntradasManuaisMateriaPrimaAsync(int codMateriaPrima)
        {
            const string sql = @"
SELECT COALESCE(NULLIF(i.descricao, ''), mp.descricao) AS Descricao,
       COALESCE(NULLIF(i.unidade, ''), mp.unidade) AS Unidade,
       COALESCE(i.qde, 0) AS Qde,
       i.codentrada AS CodEntrada,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       e.data AS Data,
       e.responsavel AS Responsavel
FROM est_entrada_materias_primas i
LEFT JOIN est_entradas e ON e.codigo = i.codentrada
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = i.codmateriaprima
WHERE i.codmateriaprima = @Cod
ORDER BY e.data DESC, i.codigo DESC
LIMIT 500;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FichaMpEntradaManualRow>(sql, new { Cod = codMateriaPrima })).ToList();
            }
        }

        public async Task<List<FichaMpEntradaCompraRow>> ListarEntradasComprasMateriaPrimaAsync(int codMateriaPrima)
        {
            const string sql = @"
SELECT descprod AS DescProd, COALESCE(quant, 0) AS Quant,
       cod2pedido AS Cod2Pedido, COALESCE(comp, 'N') AS Comp, dataentrada AS DataEntrada
FROM fin_compra_fornecedor_itens
WHERE produto = @Cod
ORDER BY dataentrada DESC, codigoprodped DESC
LIMIT 500;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FichaMpEntradaCompraRow>(sql, new { Cod = codMateriaPrima })).ToList();
            }
        }

        // ---------- Posição de Estoque: Produtos Prontos ----------
        public async Task<List<ProdutoProntoEstoque>> ListarProdutosProntosAsync(bool ordenarPorCor = false)
        {
            string order = ordenarPorCor ? "cor, descricao" : "descricao, cor";
            string sql = $@"
SELECT codestoque AS CodEstoque, codmaterial AS CodMaterial, descricao AS Descricao,
       COALESCE(estoque, 0) AS Estoque, unidade AS Unidade, codcor AS CodCor, cor AS Cor
FROM est_produtos_prontos
ORDER BY {order};";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<ProdutoProntoEstoque>(sql)).ToList();
            }
        }

        public async Task<List<FichaProdProntoSaidaRow>> ListarSaidasProdutoProntoAsync(int? codMaterial, int? codCor, bool incluirArquivo = false)
        {
            if (!codMaterial.HasValue) return new List<FichaProdProntoSaidaRow>();
            const string sql = @"
SELECT COALESCE(t.qudematentregue, 0) AS QdeSaida,
       t.data AS Data,
       COALESCE(
         (SELECT f.descricaoproduto FROM prod_formulacoes f WHERE f.codformulacao = t.codmaterial LIMIT 1),
         (SELECT p.material FROM cad_produtos p WHERE p.codigomat = t.codmaterial OR p.codformulacao = t.codmaterial LIMIT 1),
         ''
       ) AS Material,
       COALESCE(t.qudematdevol, 0) AS Devolvido,
       t.propn AS PropN,
       t.pedidonu AS PedidoNu
FROM est_transferencias_obra t
WHERE (t.codmaterial = @CodMat OR EXISTS (SELECT 1 FROM cad_produtos p WHERE p.codigomat = t.codmaterial AND p.codformulacao = @CodMat))
  AND (@CodCor IS NULL OR t.codcor IS NULL OR t.codcor = @CodCor)
  AND (@Arq = 1 OR COALESCE(t.origem_arquivo, 0) = 0)
ORDER BY t.data DESC, t.codigo DESC
LIMIT 500;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FichaProdProntoSaidaRow>(sql, new { CodMat = codMaterial.Value, CodCor = codCor, Arq = incluirArquivo ? 1 : 0 })).ToList();
            }
        }

        public async Task<List<FichaProdProntoEntradaOfRow>> ListarEntradasOfProdutoProntoAsync(int? codMaterial, int? codCor, bool incluirArquivo = false)
        {
            if (!codMaterial.HasValue) return new List<FichaProdProntoEntradaOfRow>();
            const string sql = @"
SELECT COALESCE(p.qude, 0) AS Qude, COALESCE(p.atualizado, 'N') AS Atualizado,
       p.unidade AS Unidade,
       COALESCE(NULLIF(p.descricao, ''), fm.descricaoproduto, '') AS Descricao,
       COALESCE(NULLIF(p.cor, ''), fc.descricaoproduto, '') AS Cor,
       p.codof AS CodOf,
       o.propn AS PropN
FROM prod_of_produtos p
LEFT JOIN prod_ordens_fabricacao o ON o.codigoof = p.codof
LEFT JOIN prod_formulacoes fm ON fm.codformulacao = p.codmaterial
LEFT JOIN prod_formulacoes fc ON fc.codformulacao = p.codcor
WHERE p.codmaterial = @CodMat
  AND ((@CodCor IS NULL AND p.codcor IS NULL) OR p.codcor = @CodCor)
  AND (@Arq = 1 OR COALESCE(p.origem_arquivo, 0) = 0)
ORDER BY p.codprodof DESC
LIMIT 500;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FichaProdProntoEntradaOfRow>(sql, new { CodMat = codMaterial.Value, CodCor = codCor, Arq = incluirArquivo ? 1 : 0 })).ToList();
            }
        }

        // ---------- Entrada / Saída de Matéria-Prima (est_entradas matepouferra='M') ----------
        public async Task<List<EntradaEstoque>> ListarEntradasMpAsync(string filtroFornecedor = "", string filtroPedido = "", DateTime? data = null, int limit = 500)
        {
            const string sql = @"
SELECT e.codigo AS Codigo, e.data AS Data, e.responsavel AS Responsavel,
       e.codfornecedor AS CodFornecedor,
       COALESCE(NULLIF(e.nomefornecedor, ''), f.razaosocial, '') AS NomeFornecedor,
       e.pedidon AS PedidoN, e.obs AS Obs, e.matepouferra AS MatePouFerra
FROM est_entradas e
LEFT JOIN cad_fornecedores f ON f.codigo = e.codfornecedor
WHERE COALESCE(e.matepouferra, 'M') = 'M'
  AND (@Forn = '' OR COALESCE(e.nomefornecedor, f.razaosocial, '') LIKE @FornLike)
  AND (@Ped = '' OR e.pedidon LIKE @PedLike OR CAST(e.codigo AS CHAR) = @Ped)
  AND (@Dt IS NULL OR e.data = @Dt)
ORDER BY e.data DESC, e.codigo DESC
LIMIT @Limit;";
            string fn = (filtroFornecedor ?? string.Empty).Trim();
            string pd = (filtroPedido ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<EntradaEstoque>(sql, new
                {
                    Forn = fn,
                    FornLike = "%" + fn + "%",
                    Ped = pd,
                    PedLike = "%" + pd + "%",
                    Dt = data?.Date,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<EntradaMateriaPrimaItem>> ListarItensEntradaMpAsync(int codEntrada)
        {
            const string sql = @"
SELECT i.codigo AS Codigo, i.codentrada AS CodEntrada, i.codmateriaprima AS CodMateriaPrima,
       COALESCE(NULLIF(i.descricao, ''), mp.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.unidade, ''), mp.unidade, '') AS Unidade,
       COALESCE(i.qde, 0) AS Qde,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       COALESCE(i.preco, 0) AS Preco,
       COALESCE(mp.preco, 0) AS PrecoAtual
FROM est_entrada_materias_primas i
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = i.codmateriaprima
WHERE i.codentrada = @Cod
ORDER BY i.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<EntradaMateriaPrimaItem>(sql, new { Cod = codEntrada })).ToList();
            }
        }

        /// <summary>
        /// Salva cabeçalho e itens em transação SQL única: estorna itens antigos já atualizados,
        /// persiste os novos itens e aplica deltas de estoque + atualização de preço/valortotalproduto.
        /// Nunca corrompe estoque se o usuário cancelar antes de salvar!
        /// </summary>
        public async Task<int> SalvarEntradaMpComEstoqueAsync(EntradaEstoque cab, List<EntradaMateriaPrimaItem> itens, bool atualizarEstoque)
        {
            cab.MatePouFerra = "M";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (cab.CodFornecedor.HasValue && string.IsNullOrWhiteSpace(cab.NomeFornecedor))
                {
                    cab.NomeFornecedor = await conn.ExecuteScalarAsync<string>(
                        "SELECT razaosocial FROM cad_fornecedores WHERE codigo = @Cod;",
                        new { Cod = cab.CodFornecedor.Value });
                }

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (cab.Codigo <= 0)
                        {
                            const string insCab = @"
INSERT INTO est_entradas (data, responsavel, codfornecedor, obs, matepouferra, nomefornecedor, pedidon)
VALUES (@Data, @Responsavel, @CodFornecedor, @Obs, 'M', @NomeFornecedor, @PedidoN);
SELECT LAST_INSERT_ID();";
                            cab.Codigo = await conn.ExecuteScalarAsync<int>(insCab, cab, tx);
                        }
                        else
                        {
                            // Estornar itens antigos já aplicados no estoque
                            var antigos = (await conn.QueryAsync<EntradaMateriaPrimaItem>(
                                "SELECT codmateriaprima AS CodMateriaPrima, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM est_entrada_materias_primas WHERE codentrada = @Cod;",
                                new { Cod = cab.Codigo }, tx)).ToList();

                            foreach (var ant in antigos.Where(a => a.CodMateriaPrima.HasValue && string.Equals(a.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codmateriaprima = @Cod;",
                                    new { Qde = ant.Qde, Cod = ant.CodMateriaPrima.Value }, tx);
                            }

                            const string updCab = @"
UPDATE est_entradas SET
  data=@Data, responsavel=@Responsavel, codfornecedor=@CodFornecedor,
  obs=@Obs, matepouferra='M', nomefornecedor=@NomeFornecedor, pedidon=@PedidoN
WHERE codigo=@Codigo;";
                            await conn.ExecuteAsync(updCab, cab, tx);
                            await conn.ExecuteAsync("DELETE FROM est_entrada_materias_primas WHERE codentrada = @Cod;", new { Cod = cab.Codigo }, tx);
                        }

                        const string insItem = @"
INSERT INTO est_entrada_materias_primas
  (codmateriaprima, descricao, unidade, qde, codentrada, atualizado, preco)
VALUES
  (@CodMateriaPrima, @Descricao, @Unidade, @Qde, @CodEntrada, @Atualizado, @Preco);";

                        foreach (var it in itens)
                        {
                            if (!it.CodMateriaPrima.HasValue || it.CodMateriaPrima.Value <= 0)
                                continue;

                            it.CodEntrada = cab.Codigo;
                            it.Atualizado = atualizarEstoque ? "S" : "N";
                            await conn.ExecuteAsync(insItem, it, tx);

                            if (atualizarEstoque)
                            {
                                await AplicarEstoqueEPrecoMpAsync(conn, tx, it.CodMateriaPrima.Value, it.Qde, it.Preco);
                            }
                        }

                        tx.Commit();
                        return cab.Codigo;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task ExcluirEntradaMpAsync(int codEntrada)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var antigos = (await conn.QueryAsync<EntradaMateriaPrimaItem>(
                            "SELECT codmateriaprima AS CodMateriaPrima, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM est_entrada_materias_primas WHERE codentrada = @Cod;",
                            new { Cod = codEntrada }, tx)).ToList();

                        foreach (var ant in antigos.Where(a => a.CodMateriaPrima.HasValue && string.Equals(a.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                        {
                            await conn.ExecuteAsync(
                                "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codmateriaprima = @Cod;",
                                new { Qde = ant.Qde, Cod = ant.CodMateriaPrima.Value }, tx);
                        }

                        await conn.ExecuteAsync("DELETE FROM est_entrada_materias_primas WHERE codentrada = @Cod;", new { Cod = codEntrada }, tx);
                        await conn.ExecuteAsync("DELETE FROM est_entradas WHERE codigo = @Cod AND COALESCE(matepouferra, 'M') = 'M';", new { Cod = codEntrada }, tx);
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

        internal static async Task AplicarEstoqueEPrecoMpAsync(MySqlConnection conn, MySqlTransaction tx, int codMp, decimal deltaQde, decimal novoPreco)
        {
            if (novoPreco > 0)
            {
                var mp = await conn.QueryFirstOrDefaultAsync<MateriaPrima>(
                    "SELECT codmateriaprima AS CodMateriaPrima, COALESCE(ipi,0) AS Ipi, COALESCE(icms,0) AS Icms, COALESCE(valorfrete,0) AS ValorFrete FROM prod_materias_primas WHERE codmateriaprima = @Cod;",
                    new { Cod = codMp }, tx);
                if (mp != null)
                {
                    mp.Preco = novoPreco;
                    mp.RecalcularCustos();
                    await conn.ExecuteAsync(@"
UPDATE prod_materias_primas SET
  estoque = COALESCE(estoque, 0) + @Delta,
  preco = @Preco,
  valoripi = @ValorIpi,
  valoricms = @ValorIcms,
  valortotalproduto = @ValorTotalProduto
WHERE codmateriaprima = @Cod;",
                        new { Delta = deltaQde, mp.Preco, mp.ValorIpi, mp.ValorIcms, mp.ValorTotalProduto, Cod = codMp }, tx);
                    return;
                }
            }

            await conn.ExecuteAsync(
                "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) + @Delta WHERE codmateriaprima = @Cod;",
                new { Delta = deltaQde, Cod = codMp }, tx);
        }
    }
}
