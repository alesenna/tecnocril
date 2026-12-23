using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class CompraFornecedor
    {
        public int Codigo { get; set; }
        public string Cod2Pedido { get; set; } = string.Empty;
        public int? CodFornecedor { get; set; }
        public string NomeFornecedor { get; set; } = string.Empty;
        public int? CodCondPag { get; set; }
        public string NomeCondPagto { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string NfFornecedor { get; set; } = string.Empty;
        public DateTime? DataPedido { get; set; }
        public DateTime? DataSaida { get; set; }        // Data de recebimento/entrega
        public DateTime? DataFechamento { get; set; }   // Data base financeira
        public DateTime? DataVencimento { get; set; }
        public string TxIcms { get; set; } = string.Empty;
        public decimal Frete { get; set; }
        public decimal Ipi { get; set; }
        public decimal Acrescimo1 { get; set; }
        public decimal Acrescimo2 { get; set; }
        public string DescAcres1 { get; set; } = string.Empty;
        public string DescAcres2 { get; set; } = string.Empty;
        public decimal TotalAcrescimo { get; set; }
        public decimal ValorDesc1 { get; set; }
        public decimal ValorDesc2 { get; set; }
        public decimal ValorDesc3 { get; set; }
        public string DescDesc1 { get; set; } = string.Empty;
        public string DescDesc2 { get; set; } = string.Empty;
        public decimal TotalDesconto { get; set; }
        public decimal ValorBruto { get; set; }
        public decimal ValorLiquido { get; set; }
        public string NomeTrans { get; set; } = string.Empty;
        public string NomeVendPed { get; set; } = string.Empty;
        public string NomePrazo { get; set; } = string.Empty;
        public DateTime? PrevDescarga { get; set; }
        public string RazaoCliNota { get; set; } = string.Empty; // Nº Conhecimento de Embarque na conferência
        public string ObsCliente1 { get; set; } = string.Empty;  // Obs. Compra (Conferência)
        public string PrazoEntForn { get; set; } = string.Empty;
        public string ObsFornecedor { get; set; } = string.Empty;
        public string StatusCompra { get; set; } = "PENDENTE"; // coluna nomefornf: PENDENTE, ENTREGUE, LIBERADO
        public string NomeForNf
        {
            get => StatusCompra;
            set => StatusCompra = string.IsNullOrWhiteSpace(value) ? "PENDENTE" : value;
        }

        public void Recalcular()
        {
            TotalAcrescimo = Math.Round(Frete + Ipi + Acrescimo1 + Acrescimo2, 2);
            TotalDesconto = Math.Round(ValorDesc1 + ValorDesc2 + ValorDesc3, 2);
            ValorLiquido = Math.Max(0m, Math.Round(ValorBruto + TotalAcrescimo - TotalDesconto, 2));
        }
    }

    public sealed class CompraFornecedorItem
    {
        public int CodigoProdPed { get; set; }
        public int CodPedido1 { get; set; }
        public string Cod2Pedido { get; set; } = string.Empty;
        public int? Produto { get; set; }        // FK prod_materias_primas.codmateriaprima (opcional)
        public string DescProd { get; set; } = string.Empty;
        public decimal Quant { get; set; }
        public decimal ValorFor { get; set; }
        public decimal TotalFor { get; set; }
        public string ObsProduto { get; set; } = string.Empty;
        public string Comp { get; set; } = "N";  // S = já deu entrada no estoque
        public DateTime? DataEntrada { get; set; }

        public void Recalcular() => TotalFor = Math.Round(Quant * ValorFor, 2, MidpointRounding.AwayFromZero);
    }

    public sealed class ComissaoMes
    {
        public int Codigo { get; set; }
        public string CodMes { get; set; } = string.Empty; // ex.: "V01-12/2026"
        public int? CodVend { get; set; }
        public string NomeVendedor { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
        public decimal TotalComissao { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal ValorLiquido => Math.Round(TotalComissao - TotalDespesas, 2);
    }

    public sealed class ComissaoItem
    {
        public int CodigoFichaVendedor { get; set; }
        public string CodMes { get; set; } = string.Empty;
        public string CodVendedor { get; set; } = string.Empty;
        public string NomeVendedor { get; set; } = string.Empty;
        public string CodPedido { get; set; } = string.Empty; // Duplicata / Fatura
        public int? CodProd { get; set; }                     // CodigoDup origem
        public int? Cod2Pedido { get; set; }                  // CodigoPedido
        public DateTime? DataSaidaProd { get; set; }          // Emissão
        public DateTime? DataLiquidado { get; set; }          // Data Pgto
        public decimal TotalPedido { get; set; }              // Valor pago base
        public decimal Frete { get; set; }
        public decimal Comissao { get; set; }                 // Percentual (%)
        public decimal TotalComissao { get; set; }            // Valor R$
        public decimal Liquido { get; set; }                  // Base líquida (TotalPedido - Frete)

        public void Recalcular()
        {
            Liquido = Math.Max(0m, Math.Round(TotalPedido - Frete, 2));
            TotalComissao = Math.Round(Liquido * (Comissao / 100m), 2, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class VendedorDespesa
    {
        public int Codigo { get; set; }
        public int? CodigoVendedor { get; set; }
        public string NomeVendedor { get; set; } = string.Empty;
        public DateTime? Data { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string Pago { get; set; } = "N";
        public string CodMes { get; set; } = string.Empty;
        public string Mes { get; set; } = string.Empty; // MM/yyyy
    }
}
