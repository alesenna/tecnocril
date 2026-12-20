using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class ConferenciaPedidoRepository
    {
        private readonly DbConnectionFactory _factory;

        public ConferenciaPedidoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<CompraFornecedor>> ListarPedidosCompraAsync(
            string filtroPedido = "",
            string filtroFornecedor = "",
            string filtroPosicao = "PENDENTE", // "PENDENTE", "ENTREGUE", "" (Todos)
            int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, pedidon AS PedidoN, cod2pedido AS Cod2Pedido,
       codfornecedor AS CodFornecedor, nomefornecedor AS NomeFornecedor,
       nomevendped AS NomeVendPed, nometrans AS NomeTrans, nomeprazo AS NomePrazo,
       datapedido AS DataPedido, datasaida AS DataSaida, datafechamento AS DataFechamento,
       prevdescarga AS PrevDescarga,
       COALESCE(NULLIF(TRIM(nomefornf), ''), 'PENDENTE') AS NomeForNf,
       razaoclinota AS RazaoCliNota, obscliente1 AS ObsCliente1,
       COALESCE(valorbruto, 0) AS ValorBruto,
       COALESCE(NULLIF(valorliquido, 0),
                COALESCE(valorbruto, 0) + COALESCE(acrescimo1, 0) + COALESCE(acrescimo2, 0)
                - COALESCE(valordesc1, 0) - COALESCE(valordesc2, 0)) AS ValorLiquido
FROM fin_compras_fornecedor
WHERE (@Ped = '' OR pedidon LIKE @PedLike OR cod2pedido LIKE @PedLike OR CAST(codigo AS CHAR) = @Ped)
  AND (@Forn = '' OR nomefornecedor LIKE @FornLike)
  AND (@Pos = '' OR UPPER(COALESCE(NULLIF(TRIM(nomefornf), ''), 'PENDENTE')) = @Pos)
ORDER BY COALESCE(datapedido, datasaida) DESC, codigo DESC
LIMIT @Limit;";
            string p = (filtroPedido ?? string.Empty).Trim();
            string f = (filtroFornecedor ?? string.Empty).Trim();
            string pos = (filtroPosicao ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<CompraFornecedor>(sql, new
                {
                    Ped = p,
                    PedLike = "%" + p + "%",
                    Forn = f,
                    FornLike = "%" + f + "%",
                    Pos = pos,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<CompraFornecedorItem>> ListarItensPedidoCompraAsync(int codPedido)
        {
            const string sql = @"
SELECT codigoprodped AS CodigoProdPed, codpedido1 AS CodPedido1, cod2pedido AS Cod2Pedido,
       produto AS Produto, descprod AS DescProd,
       COALESCE(quant, 0) AS Quant, COALESCE(valorfor, 0) AS ValorFor,
       COALESCE(NULLIF(totalfor, 0), ROUND(COALESCE(quant,0) * COALESCE(valorfor,0), 2)) AS TotalFor,
       obsproduto AS ObsProduto, COALESCE(comp, 'N') AS Comp, dataentrada AS DataEntrada
FROM fin_compra_fornecedor_itens
WHERE codpedido1 = @Cod
ORDER BY codigoprodped;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<CompraFornecedorItem>(sql, new { Cod = codPedido })).ToList();
            }
        }

        public async Task SalvarConferenciaAsync(CompraFornecedor pedido)
        {
            bool entregue = string.Equals((pedido.NomeForNf ?? string.Empty).Trim(), "ENTREGUE", StringComparison.OrdinalIgnoreCase);
            if (entregue && !pedido.DataSaida.HasValue)
                throw new InvalidOperationException("Favor preencher a Data de Chegada do pedido antes de marcar como ENTREGUE.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string updCab = @"
UPDATE fin_compras_fornecedor SET
  datasaida = @DataSaida,
  cod2pedido = @Cod2Pedido,
  datafechamento = @DataFechamento,
  nomefornf = @NomeForNf,
  razaoclinota = @RazaoCliNota,
  obscliente1 = @ObsCliente1
WHERE codigo = @Codigo;";
                        pedido.NomeForNf = entregue ? "ENTREGUE" : "PENDENTE";
                        await conn.ExecuteAsync(updCab, pedido, tx);

                        if (entregue)
                        {
                            var itens = (await conn.QueryAsync<CompraFornecedorItem>(
                                "SELECT codigoprodped AS CodigoProdPed, produto AS Produto, COALESCE(quant,0) AS Quant, COALESCE(valorfor,0) AS ValorFor, COALESCE(comp,'N') AS Comp FROM fin_compra_fornecedor_itens WHERE codpedido1 = @Cod;",
                                new { Cod = pedido.Codigo }, tx)).ToList();

                            foreach (var it in itens.Where(x => !string.Equals(x.Comp, "S", StringComparison.OrdinalIgnoreCase)))
                            {
                                if (it.Produto.HasValue && it.Produto.Value > 0)
                                {
                                    await MateriaPrimaRepository.AplicarEstoqueEPrecoMpAsync(conn, tx, it.Produto.Value, it.Quant, it.ValorFor);
                                }
                                await conn.ExecuteAsync(@"
UPDATE fin_compra_fornecedor_itens SET
  comp = 'S',
  dataentrada = @DataEntrada,
  cod2pedido = @PedidoN
WHERE codigoprodped = @Id;",
                                    new { DataEntrada = pedido.DataSaida, PedidoN = pedido.PedidoN, Id = it.CodigoProdPed }, tx);
                            }
                        }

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

        /// <summary>
        /// Estorno explícito e seguro (substitui o estorno silencioso destrutivo de TabSheet1Show do legado).
        /// </summary>
        public async Task EstornarRecebimentoAsync(int codPedido)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var itens = (await conn.QueryAsync<CompraFornecedorItem>(
                            "SELECT codigoprodped AS CodigoProdPed, produto AS Produto, COALESCE(quant,0) AS Quant, COALESCE(comp,'N') AS Comp FROM fin_compra_fornecedor_itens WHERE codpedido1 = @Cod;",
                            new { Cod = codPedido }, tx)).ToList();

                        foreach (var it in itens.Where(x => string.Equals(x.Comp, "S", StringComparison.OrdinalIgnoreCase)))
                        {
                            if (it.Produto.HasValue && it.Produto.Value > 0)
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE prod_materias_primas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codmateriaprima = @Cod;",
                                    new { Qde = it.Quant, Cod = it.Produto.Value }, tx);
                            }
                            await conn.ExecuteAsync(
                                "UPDATE fin_compra_fornecedor_itens SET comp = 'N' WHERE codigoprodped = @Id;",
                                new { Id = it.CodigoProdPed }, tx);
                        }

                        await conn.ExecuteAsync(
                            "UPDATE fin_compras_fornecedor SET nomefornf = 'PENDENTE' WHERE codigo = @Cod;",
                            new { Cod = codPedido }, tx);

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
