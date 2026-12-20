using System;

namespace Tecnocril.WinForms.Reports
{
    public sealed class MedicaoHeaderRow
    {
        public byte[] Logo { get; set; }
        public string MedNumero { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string TipoFat { get; set; } = string.Empty;
        public string Faturada { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public decimal TotalMedido { get; set; }
        public decimal TotalAcumulado { get; set; }
        public decimal TotalPrevisto { get; set; }
        public decimal TotalSaldo { get; set; }
    }

    public sealed class MedicaoResumoRow
    {
        public decimal QuantM2 { get; set; }
        public string Uni { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Acumulado { get; set; }
        public decimal Previsao { get; set; }
        public decimal Saldo { get; set; }
    }

    public sealed class MedicaoDetalheRow
    {
        public string Local { get; set; } = string.Empty;
        public string NomeProduto { get; set; } = string.Empty;
        public string Faixa { get; set; } = string.Empty;
        public decimal Comp { get; set; }
        public decimal Altura { get; set; }
        public decimal X { get; set; }
        public decimal TotalM2 { get; set; }
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class EmpreiteiroHeaderRow
    {
        public byte[] Logo { get; set; }
        public string DataTexto { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string PropostaN { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public decimal ValorTotalGeral { get; set; }
        public string DataExtenso { get; set; } = string.Empty;
    }

    public sealed class EmpreiteiroItemRow
    {
        public decimal Qude { get; set; }
        public string Unid { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal PrecoUnit { get; set; }
        public decimal ValorTot { get; set; }
    }

    public sealed class FichaObraHeaderRow
    {
        public byte[] Logo { get; set; }
        public string PropN { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string DataEmissao { get; set; } = string.Empty;
    }

    public sealed class FichaObraMedRow
    {
        public string MedNumero { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Posicao { get; set; } = string.Empty;
        public decimal QuantM2 { get; set; }
    }

    public sealed class FichaObraFatRow
    {
        public string MedicaoN { get; set; } = string.Empty;
        public string CodFatN { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public decimal TotalBruto { get; set; }
        public decimal TotalAcres { get; set; }
        public decimal TotalDesc { get; set; }
        public decimal TotalLiquido { get; set; }
    }

    public sealed class FaturaHeaderRow
    {
        public byte[] Logo { get; set; }
        public string CodFatN { get; set; } = string.Empty;
        public string FatNum { get; set; } = string.Empty;
        public string DataFaturamento { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string MedicaoN { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string CondPgto { get; set; } = string.Empty;
        public string RazaoFat { get; set; } = string.Empty;
        public string EndFat { get; set; } = string.Empty;
        public string CidEstCep { get; set; } = string.Empty;
        public string CnpjFat { get; set; } = string.Empty;
        public string InscFat { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string PracaPgto { get; set; } = string.Empty;
        public string DescServ { get; set; } = string.Empty;
        public string ObsFat { get; set; } = string.Empty;
        public string LinhasDescontos { get; set; } = string.Empty;
        public decimal TotalBruto { get; set; }
        public decimal TotalAcres { get; set; }
        public decimal TotalDesc { get; set; }
        public decimal TotalLiquido { get; set; }
        public string ValorExtenso { get; set; } = string.Empty;
        public bool OcultarQdeUnit { get; set; }
    }

    public sealed class FaturaItemRow
    {
        public decimal Qtde { get; set; }
        public string Unid { get; set; } = string.Empty;
        public string DescProd { get; set; } = string.Empty;
        public decimal Unitario { get; set; }
        public decimal Total { get; set; }
    }

    public sealed class TransferenciaDocHeaderRow
    {
        public byte[] Logo { get; set; }
        public string PedidoN { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Apilido { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;
        public string Veiculo { get; set; } = string.Empty;
    }

    public sealed class TransferenciaDocItemRow
    {
        public string DataTexto { get; set; } = string.Empty;
        public decimal Entregue { get; set; }
        public decimal Devolvido { get; set; }
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string Veiculo { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;
    }

    public sealed class TransferenciaResumoRow
    {
        public string Material { get; set; } = string.Empty;
        public decimal Entregue { get; set; }
        public decimal Devolvido { get; set; }
        public decimal Saldo { get; set; }
    }

    public sealed class PedidoPrevistoRow
    {
        public string Posicao { get; set; } = string.Empty;
        public string TipoVenda { get; set; } = string.Empty;
        public string DataPedido { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public decimal Metros { get; set; }
        public decimal TotalKilos { get; set; }
    }
}
