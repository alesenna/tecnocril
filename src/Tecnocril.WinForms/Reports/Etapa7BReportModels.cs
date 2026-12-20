namespace Tecnocril.WinForms.Reports
{
    public sealed class CompraHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string NfFornecedor { get; set; } = string.Empty;
        public string StatusCompra { get; set; } = string.Empty;
        public string DataPedido { get; set; } = string.Empty;
        public string DataEntrega { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public string CondPagto { get; set; } = string.Empty;
        public string Transportadora { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
        public decimal Frete { get; set; }
        public decimal Ipi { get; set; }
        public decimal TotalDesconto { get; set; }
        public decimal ValorLiquido { get; set; }
    }

    public sealed class CompraItemReportRow
    {
        public string DescProd { get; set; } = string.Empty;
        public decimal Quant { get; set; }
        public decimal ValorFor { get; set; }
        public decimal TotalFor { get; set; }
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class ComissaoHeaderRow
    {
        public byte[] Logo { get; set; }
        public string CodMes { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
        public decimal TotalComissao { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal ValorLiquido { get; set; }
    }

    public sealed class ComissaoItemReportRow
    {
        public string CodPedido { get; set; } = string.Empty;
        public string DataEmissao { get; set; } = string.Empty;
        public string DataPgto { get; set; } = string.Empty;
        public decimal TotalPedido { get; set; }
        public decimal Frete { get; set; }
        public decimal Liquido { get; set; }
        public decimal ComissaoPct { get; set; }
        public decimal TotalComissao { get; set; }
    }

    public sealed class ComissaoDespesaReportRow
    {
        public string DataTexto { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }

    public sealed class PontoReportRow
    {
        public string DataTexto { get; set; } = string.Empty;
        public string Chapa { get; set; } = string.Empty;
        public string Funcionario { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string CodObra { get; set; } = string.Empty;
        public string HorasTexto { get; set; } = string.Empty;
        public decimal HorasDecimais { get; set; }
        public string Confirmado { get; set; } = string.Empty;
    }

    public sealed class ContrachequeHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Competencia { get; set; } = string.Empty;
        public string PeriodoPonto { get; set; } = string.Empty;
        public string Chapa { get; set; } = string.Empty;
        public string Funcionario { get; set; } = string.Empty;
        public string Funcao { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string DataAdmissao { get; set; } = string.Empty;
        public decimal SalarioHora { get; set; }
        public decimal TotalVencimentos { get; set; }
        public decimal TotalDescontos { get; set; }
        public decimal SalarioLiquido { get; set; }
        public decimal TotalFinalReceber { get; set; }
        public decimal BaseInss { get; set; }
        public decimal BaseFgts { get; set; }
        public decimal DepositoFgts { get; set; }
    }

    public sealed class ContrachequeEventoRow
    {
        public string Codigo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Referencia { get; set; } = string.Empty;
        public decimal Vencimento { get; set; }
        public decimal Desconto { get; set; }
    }

    public sealed class FolhaGeralReportRow
    {
        public string Chapa { get; set; } = string.Empty;
        public string Funcionario { get; set; } = string.Empty;
        public string TipoEnt { get; set; } = string.Empty;
        public decimal HN { get; set; }
        public decimal SalarioHora { get; set; }
        public decimal Rsr { get; set; }
        public decimal Insalubridade { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal Inss { get; set; }
        public decimal AdiantSal { get; set; }
        public decimal TotDesconto { get; set; }
        public decimal SalFamilia { get; set; }
        public decimal SalarioLiquido { get; set; }
        public decimal ValorHe { get; set; }
        public decimal TotalReceberF { get; set; }
    }
}
