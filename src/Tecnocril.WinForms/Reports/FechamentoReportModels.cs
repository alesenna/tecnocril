namespace Tecnocril.WinForms.Reports
{
    public sealed class FechamentoHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Obra { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string DataInicio { get; set; } = string.Empty;
        public string DataTermino { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Posicao { get; set; } = string.Empty;
        public string PropostasTexto { get; set; } = string.Empty;
        public string SituacaoResultado { get; set; } = string.Empty;

        public decimal Previsao { get; set; }
        public decimal MetragemFinal { get; set; }
        public decimal PrevisaoKg { get; set; }
        public decimal ConsumoMat { get; set; }
        public decimal Kgrm2 { get; set; }
        public decimal Kgrm2Previsto { get; set; }
        public decimal TotalHorasHomem { get; set; }
        public decimal Prodm2Hora { get; set; }
        public decimal Prodm2Dia { get; set; }
        public decimal PorcMedido { get; set; }
        public decimal PorcFaturado { get; set; }
        public decimal PorcPago { get; set; }

        public decimal ValorTotalPrevisto { get; set; }
        public decimal TotalFaturado { get; set; }
        public decimal TotalPago { get; set; }
        public decimal SaldoAReceber { get; set; }
        public decimal TotalGastoMatPrima { get; set; }
        public decimal SalarioBase { get; set; }
        public decimal SalarioEncargos { get; set; }
        public decimal TotalHorasRS { get; set; }
        public decimal TotalEmpreiteiros { get; set; }
        public decimal GastosTotais { get; set; }
        public decimal LucroCaixa { get; set; }
        public decimal MargemCaixaPct { get; set; }
        public decimal LucroCompetencia { get; set; }
        public decimal MargemCompetenciaPct { get; set; }
    }

    public sealed class FechamentoFaturaRow
    {
        public string FatNum { get; set; } = string.Empty;
        public string CodFatN { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string RazaoFat { get; set; } = string.Empty;
        public decimal TotalBruto { get; set; }
        public decimal TotalAcres { get; set; }
        public decimal TotalDesc { get; set; }
        public decimal TotalLiquido { get; set; }
    }

    public sealed class FechamentoDuplicataRow
    {
        public string DupNumero { get; set; } = string.Empty;
        public string Emissao { get; set; } = string.Empty;
        public string Vencimento { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public decimal TotalPago { get; set; }
        public decimal FaltaPagar { get; set; }
        public string DataPgto { get; set; } = string.Empty;
        public string Posicao { get; set; } = string.Empty;
    }

    public sealed class FechamentoMultiObraRow
    {
        public string Obra { get; set; } = string.Empty;
        public string Posicao { get; set; } = string.Empty;
        public string DataInicio { get; set; } = string.Empty;
        public string DataTermino { get; set; } = string.Empty;
        public decimal Previsao { get; set; }
        public decimal MetragemFinal { get; set; }
        public decimal PrevisaoKg { get; set; }
        public decimal ConsumoMat { get; set; }
        public decimal Kgrm2 { get; set; }
        public decimal TotalHorasHomem { get; set; }
        public decimal Prodm2Hora { get; set; }
        public decimal Prodm2Dia { get; set; }
        public decimal ValorTotalPrevisto { get; set; }
        public decimal TotalFaturado { get; set; }
        public decimal TotalPago { get; set; }
        public decimal GastosTotais { get; set; }
        public decimal LucroObra { get; set; }
        public decimal MargemPct { get; set; }
        public string Situacao { get; set; } = string.Empty;
    }

    public sealed class FechamentoConsumoRow
    {
        public string DataTexto { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public decimal Entregue { get; set; }
        public decimal Devolvido { get; set; }
        public decimal Liquido { get; set; }
        public string Responsavel { get; set; } = string.Empty;
    }

    public sealed class PlanoFaturamentoReportRow
    {
        public string DupNumero { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Parcelamento { get; set; } = string.Empty;
        public string Vencimento { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string DataPgto { get; set; } = string.Empty;
        public string Posicao { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class PosicaoFinanceiraHeaderRow
    {
        public byte[] Logo { get; set; }
        public string PropN { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public decimal ValorPrevisto { get; set; }
        public decimal TotalFaturado { get; set; }
        public decimal TotalRecebido { get; set; }
        public decimal SaldoAReceber { get; set; }
        public decimal TotalMedidoM2 { get; set; }
        public decimal TotalEmpreiteiros { get; set; }
        public decimal SaldoLiquido { get; set; }
    }

    public sealed class PosicaoFinanceiraEmpreiteiroRow
    {
        public string Codigo { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public decimal ValorTotal { get; set; }
    }
}
