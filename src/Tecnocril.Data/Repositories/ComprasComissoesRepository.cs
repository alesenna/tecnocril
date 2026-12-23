using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class ComprasComissoesRepository
    {
        private readonly DbConnectionFactory _factory;

        public ComprasComissoesRepository(DbConnectionFactory factory) => _factory = factory;

        // =====================================================================
        // 1. COMPRAS DE FORNECEDOR (fin_compras_fornecedor + itens + dupPAGAR)
        // =====================================================================
        public async Task<List<CompraFornecedor>> ListarComprasAsync(
            string filtroFornecedor = "",
            string filtroDoc = "",
            string statusFiltro = "", // "", "PENDENTE", "ENTREGUE", "LIBERADO"
            int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, COALESCE(cod2pedido,'') AS Cod2Pedido, codfornecedor AS CodFornecedor,
       COALESCE(nomefornecedor,'') AS NomeFornecedor, codcondpag AS CodCondPag,
       COALESCE(nomecondpagto,'') AS NomeCondPagto, COALESCE(pedidon,'') AS PedidoN,
       COALESCE(nffornecedor,'') AS NfFornecedor, datapedido AS DataPedido,
       datasaida AS DataSaida, datafechamento AS DataFechamento, datavencimento AS DataVencimento,
       COALESCE(txicms,'') AS TxIcms, COALESCE(frete,0) AS Frete, COALESCE(ipi,0) AS Ipi,
       COALESCE(acrescimo1,0) AS Acrescimo1, COALESCE(acrescimo2,0) AS Acrescimo2,
       COALESCE(descacres1,'') AS DescAcres1, COALESCE(descacres2,'') AS DescAcres2,
       COALESCE(totalacrescimo,0) AS TotalAcrescimo,
       COALESCE(valordesc1,0) AS ValorDesc1, COALESCE(valordesc2,0) AS ValorDesc2, COALESCE(valordesc3,0) AS ValorDesc3,
       COALESCE(descdesc1,'') AS DescDesc1, COALESCE(descdesc2,'') AS DescDesc2,
       COALESCE(totaldesconto,0) AS TotalDesconto,
       COALESCE(valorbruto,0) AS ValorBruto, COALESCE(valorliquido,0) AS ValorLiquido,
       COALESCE(nometrans,'') AS NomeTrans, COALESCE(prazoentforn,'') AS PrazoEntForn,
       COALESCE(obsfornecedor,'') AS ObsFornecedor,
       UPPER(COALESCE(NULLIF(TRIM(nomefornf),''), 'PENDENTE')) AS StatusCompra
FROM fin_compras_fornecedor
WHERE (@Forn = '' OR nomefornecedor LIKE @FornLike OR obsfornecedor LIKE @FornLike)
  AND (@Doc = '' OR pedidon LIKE @DocLike OR nffornecedor LIKE @DocLike OR CAST(codigo AS CHAR) = @Doc)
  AND (@St = '' OR UPPER(COALESCE(NULLIF(TRIM(nomefornf),''), 'PENDENTE')) = @St)
ORDER BY codigo DESC
LIMIT @Limit;";
            string fn = (filtroFornecedor ?? string.Empty).Trim();
            string dc = (filtroDoc ?? string.Empty).Trim();
            string st = (statusFiltro ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<CompraFornecedor>(sql, new
                {
                    Forn = fn, FornLike = "%" + fn + "%",
                    Doc = dc, DocLike = "%" + dc + "%",
                    St = st, Limit = limit
                })).ToList();
            }
        }

        public async Task<List<CompraFornecedorItem>> ListarItensCompraAsync(int codCompra)
        {
            const string sql = @"
SELECT codigoprodped AS CodigoProdPed, codpedido1 AS CodPedido1, COALESCE(cod2pedido,'') AS Cod2Pedido,
       produto AS Produto, COALESCE(descprod,'') AS DescProd,
       COALESCE(quant,0) AS Quant, COALESCE(valorfor,0) AS ValorFor,
       COALESCE(NULLIF(totalfor,0), ROUND(COALESCE(quant,0)*COALESCE(valorfor,0), 2)) AS TotalFor,
       COALESCE(obsproduto,'') AS ObsProduto, COALESCE(NULLIF(TRIM(comp),''), 'N') AS Comp,
       dataentrada AS DataEntrada
FROM fin_compra_fornecedor_itens
WHERE codpedido1 = @Cod
ORDER BY codigoprodped;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<CompraFornecedorItem>(sql, new { Cod = codCompra })).ToList();
            }
        }

        public async Task<List<ContaPagar>> ListarDuplicatasCompraAsync(int codCompra)
        {
            const string sql = @"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, COALESCE(codpedido2,'') AS CodPedido2,
       codcliente AS CodCliente, COALESCE(razaosocial,'') AS RazaoSocial,
       dataemissaoped AS DataEmissaoPed, parcelamento AS Parcelamento, vencimento AS Vencimento,
       COALESCE(valor,0) AS Valor, COALESCE(obs,'') AS Obs, COALESCE(dupnumero,'') AS DupNumero,
       datapgto AS DataPgto, COALESCE(local,'') AS Local,
       UPPER(COALESCE(NULLIF(TRIM(posicao),''), 'A')) AS Posicao,
       COALESCE(totalpago,0) AS TotalPago, COALESCE(faltapagar,0) AS FaltaPagar,
       COALESCE(formapgto,'Boleto') AS FormaPgto
FROM fin_contas_pagar
WHERE codigopedido = @Cod
ORDER BY parcelamento, vencimento, codigodup;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<ContaPagar>(sql, new { Cod = codCompra })).ToList();
            }
        }

        public async Task<int> SalvarCompraAsync(CompraFornecedor c, IEnumerable<CompraFornecedorItem> itens)
        {
            if (string.IsNullOrWhiteSpace(c.NomeFornecedor))
                throw new InvalidOperationException("Informe o fornecedor do pedido de compra.");

            var list = (itens ?? Enumerable.Empty<CompraFornecedorItem>()).ToList();
            foreach (var it in list) it.Recalcular();
            if (list.Count > 0) c.ValorBruto = list.Sum(x => x.TotalFor);
            c.Recalcular();
            if (string.IsNullOrWhiteSpace(c.StatusCompra)) c.StatusCompra = "PENDENTE"; // Bug corrigido do legado!

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (c.Codigo <= 0)
                        {
                            const string ins = @"
INSERT INTO fin_compras_fornecedor
  (cod2pedido, codfornecedor, nomefornecedor, codcondpag, nomecondpagto, pedidon, nffornecedor,
   datapedido, datasaida, datafechamento, datavencimento, txicms, frete, ipi,
   acrescimo1, acrescimo2, descacres1, descacres2, totalacrescimo,
   valordesc1, valordesc2, valordesc3, descdesc1, descdesc2, totaldesconto,
   valorbruto, valorliquido, totalfornecedor, nometrans, prazoentforn, obsfornecedor, nomefornf)
VALUES
  (@Cod2Pedido, @CodFornecedor, @NomeFornecedor, @CodCondPag, @NomeCondPagto, @PedidoN, @NfFornecedor,
   @DataPedido, @DataSaida, @DataFechamento, @DataVencimento, @TxIcms, @Frete, @Ipi,
   @Acrescimo1, @Acrescimo2, @DescAcres1, @DescAcres2, @TotalAcrescimo,
   @ValorDesc1, @ValorDesc2, @ValorDesc3, @DescDesc1, @DescDesc2, @TotalDesconto,
   @ValorBruto, @ValorLiquido, @ValorLiquido, @NomeTrans, @PrazoEntForn, @ObsFornecedor, @StatusCompra);
SELECT LAST_INSERT_ID();";
                            c.Codigo = await conn.ExecuteScalarAsync<int>(ins, c, tx);
                            if (string.IsNullOrWhiteSpace(c.PedidoN))
                            {
                                c.PedidoN = c.Codigo.ToString();
                                await conn.ExecuteAsync("UPDATE fin_compras_fornecedor SET pedidon = @P WHERE codigo = @C;", new { P = c.PedidoN, C = c.Codigo }, tx);
                            }
                        }
                        else
                        {
                            const string upd = @"
UPDATE fin_compras_fornecedor SET
  codfornecedor=@CodFornecedor, nomefornecedor=@NomeFornecedor, codcondpag=@CodCondPag,
  nomecondpagto=@NomeCondPagto, pedidon=@PedidoN, nffornecedor=@NfFornecedor,
  datapedido=@DataPedido, datasaida=@DataSaida, datafechamento=@DataFechamento,
  datavencimento=@DataVencimento, txicms=@TxIcms, frete=@Frete, ipi=@Ipi,
  acrescimo1=@Acrescimo1, acrescimo2=@Acrescimo2, descacres1=@DescAcres1, descacres2=@DescAcres2,
  totalacrescimo=@TotalAcrescimo, valordesc1=@ValorDesc1, valordesc2=@ValorDesc2, valordesc3=@ValorDesc3,
  descdesc1=@DescDesc1, descdesc2=@DescDesc2, totaldesconto=@TotalDesconto,
  valorbruto=@ValorBruto, valorliquido=@ValorLiquido, totalfornecedor=@ValorLiquido,
  nometrans=@NomeTrans, prazoentforn=@PrazoEntForn, obsfornecedor=@ObsFornecedor, nomefornf=@StatusCompra
WHERE codigo=@Codigo;";
                            await conn.ExecuteAsync(upd, c, tx);
                            await conn.ExecuteAsync("DELETE FROM fin_compra_fornecedor_itens WHERE codpedido1 = @Cod;", new { Cod = c.Codigo }, tx);
                        }

                        const string insItem = @"
INSERT INTO fin_compra_fornecedor_itens
  (codpedido1, cod2pedido, produto, descprod, quant, valorfor, totalfor, obsproduto, comp, dataentrada)
VALUES
  (@CodPedido1, @Cod2Pedido, @Produto, @DescProd, @Quant, @ValorFor, @TotalFor, @ObsProduto, @Comp, @DataEntrada);";
                        foreach (var it in list)
                        {
                            it.CodPedido1 = c.Codigo;
                            it.Cod2Pedido = c.PedidoN;
                            await conn.ExecuteAsync(insItem, it, tx);
                        }

                        tx.Commit();
                        return c.Codigo;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task GerarDuplicatasCompraAsync(CompraFornecedor compra, List<(int Numero, DateTime Vencimento, decimal Valor)> parcelas, string formaPgto)
        {
            if (compra == null || compra.Codigo <= 0)
                throw new InvalidOperationException("Salve o pedido de compra antes de gerar duplicatas.");
            if (parcelas == null || parcelas.Count == 0)
                throw new InvalidOperationException("Nenhuma parcela informada.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Bug corrigido do legado: protege duplicatas já pagas contra exclusão silenciosa!
                        int pagas = await conn.ExecuteScalarAsync<int>(
                            "SELECT COUNT(*) FROM fin_contas_pagar WHERE codigopedido = @Cod AND UPPER(COALESCE(posicao,'A')) = 'P';",
                            new { Cod = compra.Codigo }, tx);
                        if (pagas > 0)
                            throw new InvalidOperationException($"Este pedido já possui {pagas} duplicata(s) PAGA(S) em Contas a Pagar. Estorne os pagamentos antes de regerar.");

                        await conn.ExecuteAsync("DELETE FROM fin_contas_pagar WHERE codigopedido = @Cod;", new { Cod = compra.Codigo }, tx);

                        DateTime dtBase = compra.DataFechamento ?? compra.DataSaida ?? compra.DataPedido ?? DateTime.Today;
                        string baseDoc = !string.IsNullOrWhiteSpace(compra.NfFornecedor) ? compra.NfFornecedor.Trim() : $"PC{compra.Codigo}";
                        if (baseDoc.Length > 7) baseDoc = baseDoc.Substring(0, 7);

                        const string insDup = @"
INSERT INTO fin_contas_pagar
  (codigopedido, codpedido2, codcliente, razaosocial, dataemissaoped, condpagto,
   parcelamento, vencimento, valor, obs, dupnumero, datapgto, local, posicao, ultima,
   juros, desconto, totalpago, faltapagar, formapgto)
VALUES
  (@CodPed, @CodPed2, @CodForn, @Razao, @DtEmi, @Cond, @Parc, @Venc, @Val, @Obs, @Dup, NULL, 'Caixa Interno', 'A', 'N', 0, 0, 0, @Val, @Forma);";

                        foreach (var p in parcelas)
                        {
                            string dupNum = parcelas.Count == 1 ? baseDoc : $"{baseDoc}/{p.Numero}";
                            if (dupNum.Length > 10) dupNum = dupNum.Substring(0, 10);
                            await conn.ExecuteAsync(insDup, new
                            {
                                CodPed = compra.Codigo,
                                CodPed2 = compra.PedidoN,
                                CodForn = compra.CodFornecedor,
                                Razao = compra.NomeFornecedor,
                                DtEmi = dtBase,
                                Cond = (decimal)(compra.CodCondPag ?? 0),
                                Parc = p.Numero,
                                Venc = p.Vencimento.Date,
                                Val = p.Valor,
                                Obs = $"Compra #{compra.Codigo} NF {compra.NfFornecedor}".Trim(),
                                Dup = dupNum,
                                Forma = string.IsNullOrWhiteSpace(formaPgto) ? "Boleto" : formaPgto.Trim()
                            }, tx);
                        }

                        await conn.ExecuteAsync(
                            "UPDATE fin_compras_fornecedor SET nomefornf = 'LIBERADO', datafechamento = @Dt WHERE codigo = @Cod;",
                            new { Dt = dtBase, Cod = compra.Codigo }, tx);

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

        public async Task ExcluirCompraAsync(int codCompra)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int pagas = await conn.ExecuteScalarAsync<int>(
                            "SELECT COUNT(*) FROM fin_contas_pagar WHERE codigopedido = @Cod AND UPPER(COALESCE(posicao,'A')) = 'P';",
                            new { Cod = codCompra }, tx);
                        if (pagas > 0)
                            throw new InvalidOperationException("Não é possível excluir compra com duplicata(s) já PAGA(S).");

                        await conn.ExecuteAsync("DELETE FROM fin_contas_pagar WHERE codigopedido = @Cod;", new { Cod = codCompra }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_compra_fornecedor_itens WHERE codpedido1 = @Cod;", new { Cod = codCompra }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_compras_fornecedor WHERE codigo = @Cod;", new { Cod = codCompra }, tx);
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

        // =====================================================================
        // 2. COMISSÕES E DESPESAS DE VENDEDORES (bugs de 2001/2002/Integer corrigidos!)
        // =====================================================================
        public async Task<List<ComissaoMes>> ListarFechamentosComissaoAsync(int? codVend = null)
        {
            const string sql = @"
SELECT m.codigo AS Codigo, COALESCE(m.codmes,'') AS CodMes, m.codvend AS CodVend,
       COALESCE(NULLIF(TRIM(CONCAT(COALESCE(v.nomevendedor,''), ' ', COALESCE(v.sobrenome,''))), ''), CONCAT('Vendedor #', COALESCE(m.codvend, 0))) AS NomeVendedor,
       COALESCE(m.obs,'') AS Obs,
       COALESCE((SELECT SUM(COALESCE(i.totalcomissao,0)) FROM fin_comissao_itens i WHERE i.codmes = m.codmes), 0) AS TotalComissao,
       COALESCE((SELECT SUM(COALESCE(d.valor,0)) FROM fin_vendedor_despesas d WHERE d.codmes = m.codmes), 0) AS TotalDespesas
FROM fin_comissao_meses m
LEFT JOIN cad_vendedores v ON v.codvendedor = m.codvend
WHERE (@Vend IS NULL OR m.codvend = @Vend)
ORDER BY m.codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<ComissaoMes>(sql, new { Vend = codVend })).ToList();
            }
        }

        public async Task<List<ComissaoItem>> ListarItensComissaoAsync(string codMes)
        {
            const string sql = @"
SELECT codigofichavendedor AS CodigoFichaVendedor, COALESCE(codmes,'') AS CodMes,
       COALESCE(codvendedor,'') AS CodVendedor, COALESCE(nomevendedor,'') AS NomeVendedor,
       COALESCE(codpedido,'') AS CodPedido, codprod AS CodProd, cod2pedido AS Cod2Pedido,
       datasaidaprod AS DataSaidaProd, dataliquidado AS DataLiquidado,
       COALESCE(totalpedido,0) AS TotalPedido, COALESCE(frete,0) AS Frete,
       COALESCE(comissao,0) AS Comissao, COALESCE(totalcomissao,0) AS TotalComissao,
       COALESCE(liquido,0) AS Liquido
FROM fin_comissao_itens
WHERE codmes = @CodMes
ORDER BY dataliquidado, codigofichavendedor;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<ComissaoItem>(sql, new { CodMes = codMes })).ToList();
            }
        }

        public async Task<List<VendedorDespesa>> ListarDespesasVendedorAsync(int? codVend = null, string codMes = "")
        {
            const string sql = @"
SELECT d.codigo AS Codigo, d.codigovendedor AS CodigoVendedor,
       TRIM(CONCAT(COALESCE(v.nomevendedor,''), ' ', COALESCE(v.sobrenome,''))) AS NomeVendedor, d.data AS Data,
       COALESCE(d.descricao,'') AS Descricao, COALESCE(d.valor,0) AS Valor,
       COALESCE(d.pago,'N') AS Pago, COALESCE(d.codmes,'') AS CodMes, COALESCE(d.mes,'') AS Mes
FROM fin_vendedor_despesas d
LEFT JOIN cad_vendedores v ON v.codvendedor = d.codigovendedor
WHERE (@Vend IS NULL OR d.codigovendedor = @Vend)
  AND (@CodMes = '' OR d.codmes = @CodMes)
ORDER BY d.data DESC, d.codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<VendedorDespesa>(sql, new { Vend = codVend, CodMes = (codMes ?? "").Trim() })).ToList();
            }
        }

        public async Task<(string CodMes, int QtdeTitulos, decimal TotalComissao)> GerarComissaoVendedorAsync(
            Vendedor vendedor,
            string mesAno, // "MM/yyyy"
            DateTime pgtoDe,
            DateTime pgtoAte,
            decimal percentualComissao,
            string obs)
        {
            if (vendedor == null || vendedor.CodVendedor <= 0)
                throw new InvalidOperationException("Selecione um vendedor válido.");
            if (percentualComissao <= 0)
                throw new InvalidOperationException("Informe um percentual de comissão maior que zero.");

            string codMes = $"V{vendedor.CodVendedor}-{mesAno.Trim()}";
            if (codMes.Length > 20) codMes = codMes.Substring(0, 20);

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Busca títulos EFETIVAMENTE PAGOS do vendedor no período (corrigindo bugs do legado!)
                        var titulos = (await conn.QueryAsync<ContaReceberItem>(@"
SELECT r.codigodup AS CodigoDup, r.codigopedido AS CodigoPedido,
       COALESCE(NULLIF(r.dupnumero,''), NULLIF(r.codpedido2,''), CAST(r.codigodup AS CHAR) COLLATE utf8mb4_unicode_ci) AS DupNumero,
       r.dataemissaoped AS DataEmissaoPed, r.datapgto AS DataPgto,
       CASE WHEN COALESCE(r.totalpago, 0) > 0 THEN r.totalpago ELSE COALESCE(r.valor, 0) END AS TotalPago
FROM fin_contas_receber r
LEFT JOIN com_pedidos p ON p.codigo = r.codigopedido
WHERE UPPER(COALESCE(NULLIF(TRIM(r.posicao),''), 'A')) = 'P'
  AND r.datapgto >= @De AND r.datapgto <= @Ate
  AND (
       TRIM(COALESCE(r.codvendedor, '')) = @CodStr
       OR UPPER(TRIM(COALESCE(r.codvendedor, ''))) = UPPER(@Sigla)
       OR UPPER(TRIM(COALESCE(r.codvendedor, ''))) = UPPER(@Nome)
       OR p.codvendedor = @CodVend
       OR UPPER(TRIM(COALESCE(p.vendedor, ''))) = UPPER(@Nome)
      )
ORDER BY r.datapgto, r.codigodup;",
                            new
                            {
                                De = pgtoDe.Date,
                                Ate = pgtoAte.Date,
                                CodStr = vendedor.CodVendedor.ToString(),
                                Sigla = (vendedor.Sigla ?? string.Empty).Trim(),
                                Nome = (vendedor.NomeCompleto ?? string.Empty).Trim(),
                                CodVend = vendedor.CodVendedor
                            }, tx)).ToList();

                        // Remove geração anterior do mesmo codMes para evitar duplicação
                        await conn.ExecuteAsync("DELETE FROM fin_comissao_itens WHERE codmes = @Cm;", new { Cm = codMes }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_comissao_meses WHERE codmes = @Cm;", new { Cm = codMes }, tx);

                        await conn.ExecuteAsync(
                            "INSERT INTO fin_comissao_meses (codmes, obs, codvend) VALUES (@Cm, @Obs, @Vend);",
                            new { Cm = codMes, Obs = obs ?? $"Apuração {pgtoDe:dd/MM/yyyy} a {pgtoAte:dd/MM/yyyy}", Vend = vendedor.CodVendedor }, tx);

                        decimal totalCom = 0m;
                        const string insItem = @"
INSERT INTO fin_comissao_itens
  (codmes, codvendedor, nomevendedor, codpedido, codprod, cod2pedido,
   datasaidaprod, dataliquidado, totalpedido, frete, comissao, totalcomissao, liquido)
VALUES
  (@CodMes, @CodVendedor, @NomeVendedor, @CodPedido, @CodProd, @Cod2Pedido,
   @DataSaidaProd, @DataLiquidado, @TotalPedido, @Frete, @Comissao, @TotalComissao, @Liquido);";

                        foreach (var t in titulos)
                        {
                            var it = new ComissaoItem
                            {
                                CodMes = codMes,
                                CodVendedor = vendedor.CodVendedor.ToString(),
                                NomeVendedor = vendedor.NomeCompleto,
                                CodPedido = t.DupNumero,
                                CodProd = t.CodigoDup,
                                Cod2Pedido = t.CodigoPedido,
                                DataSaidaProd = t.DataEmissaoPed,
                                DataLiquidado = t.DataPgto,
                                TotalPedido = t.TotalPago,
                                Frete = 0m,
                                Comissao = percentualComissao
                            };
                            it.Recalcular();
                            totalCom += it.TotalComissao;
                            await conn.ExecuteAsync(insItem, it, tx);
                        }

                        // Vincula despesas soltas daquele vendedor + mês ao fechamento
                        await conn.ExecuteAsync(
                            "UPDATE fin_vendedor_despesas SET codmes = @Cm WHERE codigovendedor = @Vend AND mes = @Mes AND (codmes IS NULL OR codmes = '');",
                            new { Cm = codMes, Vend = vendedor.CodVendedor, Mes = mesAno.Trim() }, tx);

                        tx.Commit();
                        return (codMes, titulos.Count, Math.Round(totalCom, 2));
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task AtualizarFreteItemComissaoAsync(ComissaoItem item)
        {
            item.Recalcular();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(@"
UPDATE fin_comissao_itens SET
  frete = @Frete, comissao = @Comissao, liquido = @Liquido, totalcomissao = @TotalComissao
WHERE codigofichavendedor = @CodigoFichaVendedor;", item);
            }
        }

        public async Task SalvarDespesaVendedorAsync(VendedorDespesa d)
        {
            if (string.IsNullOrWhiteSpace(d.Descricao) || d.Valor <= 0)
                throw new InvalidOperationException("Informe a descrição e um valor maior que zero.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (d.Codigo <= 0)
                {
                    await conn.ExecuteAsync(@"
INSERT INTO fin_vendedor_despesas (codigovendedor, data, descricao, valor, pago, codmes, mes)
VALUES (@CodigoVendedor, @Data, @Descricao, @Valor, 'N', @CodMes, @Mes);", d);
                }
                else
                {
                    await conn.ExecuteAsync(@"
UPDATE fin_vendedor_despesas SET data=@Data, descricao=@Descricao, valor=@Valor, mes=@Mes, codmes=@CodMes
WHERE codigo=@Codigo;", d);
                }
            }
        }

        public async Task ExcluirDespesaVendedorAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM fin_vendedor_despesas WHERE codigo = @Id;", new { Id = codigo });
            }
        }

        public async Task ExcluirFechamentoComissaoAsync(string codMes)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync("DELETE FROM fin_comissao_itens WHERE codmes = @Cm;", new { Cm = codMes }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_comissao_meses WHERE codmes = @Cm;", new { Cm = codMes }, tx);
                        await conn.ExecuteAsync("UPDATE fin_vendedor_despesas SET codmes = '' WHERE codmes = @Cm;", new { Cm = codMes }, tx);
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
