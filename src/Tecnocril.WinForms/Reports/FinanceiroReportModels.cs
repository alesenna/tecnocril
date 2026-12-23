namespace Tecnocril.WinForms.Reports
{
    public sealed class ContaFinanceiraReportRow
    {
        public string Situacao { get; set; } = string.Empty;
        public string DupNumero { get; set; } = string.Empty;
        public string Referencia { get; set; } = string.Empty;
        public string Parceiro { get; set; } = string.Empty;
        public string Emissao { get; set; } = string.Empty;
        public string Vencimento { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public decimal Juros { get; set; }
        public decimal Desconto { get; set; }
        public decimal TotalPago { get; set; }
        public decimal FaltaPagar { get; set; }
        public string DataPgto { get; set; } = string.Empty;
        public string PortadorForma { get; set; } = string.Empty;
    }

    public sealed class FluxoCaixaReportRow
    {
        public string DataTexto { get; set; } = string.Empty;
        public string Origem { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Entrada { get; set; }
        public decimal Saida { get; set; }
        public decimal SaldoAcumulado { get; set; }
        public string Usuario { get; set; } = string.Empty;
    }
}
