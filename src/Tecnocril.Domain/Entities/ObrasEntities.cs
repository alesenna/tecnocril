using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class Medicao
    {
        public int Codigo { get; set; }
        public DateTime? Data { get; set; }
        public string FatParFinal { get; set; } = "P"; // P=Parcial, F=Final, A=Acompanhamento, O=Orçamento
        public int CodProposta { get; set; }
        public int? MedNumero { get; set; }
        public decimal QuantM2Total { get; set; }
        public decimal AcumTotal { get; set; }
        public decimal PrevTotal { get; set; }
        public decimal SaldoTotal { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string Faturada { get; set; } = "NÃO FATURADA";
        public bool OrigemArquivo { get; set; }

        // Lookups da proposta/pedido (com_pedidos)
        public string NProp { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
    }

    public sealed class MedicaoDetalhe
    {
        public int Codigo { get; set; }
        public int CodMed { get; set; }
        public int? CodProduto { get; set; }
        public decimal Comp { get; set; }
        public decimal Altura { get; set; }
        public decimal X { get; set; } = 1m;
        public decimal TotalM2 { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public int CodProp { get; set; }
        public bool OrigemArquivo { get; set; }

        // Lookups de cad_produtos
        public string NomeProduto { get; set; } = string.Empty;
        public string Faixa { get; set; } = "N";

        /// <summary>
        /// Regra corrigida e unificada: somente se Faixa == "S" usa Altura * X; caso contrario Comp * Altura * X.
        /// </summary>
        public void Recalcular()
        {
            bool ehFaixa = string.Equals((Faixa ?? string.Empty).Trim(), "S", StringComparison.OrdinalIgnoreCase);
            TotalM2 = Math.Round(ehFaixa ? (Altura * X) : (Comp * Altura * X), 4, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class MedicaoResumo
    {
        public int Codigo { get; set; }
        public int CodMed { get; set; }
        public int? CodProd { get; set; }
        public decimal QuantM2 { get; set; }
        public string Uni { get; set; } = "m²";
        public string Descricao { get; set; } = string.Empty;
        public decimal Acumulado { get; set; }
        public decimal Previsao { get; set; }
        public decimal Saldo { get; set; }
        public bool OrigemArquivo { get; set; }

        // Lookup de cad_produtos.preco (corrigido: decimal sem truncamento!)
        public decimal ValorProd { get; set; }

        public void RecalcularSaldo()
        {
            Saldo = Math.Round(Acumulado - Previsao, 4, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class EmpreiteiroLevantamento
    {
        public int Codigo { get; set; }
        public string PropostaN { get; set; } = string.Empty;
        public int? CodProp { get; set; }
        public string PedidoN { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public decimal ValorTotalGeral { get; set; }
        public string Empresa { get; set; } = string.Empty;
        public DateTime? Data { get; set; }
    }

    public sealed class EmpreiteiroItem
    {
        public int Codigo { get; set; }
        public int CodLevant { get; set; }
        public int? CodProp { get; set; }
        public decimal Qude { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Unid { get; set; } = "m²";
        public decimal PrecoUnit { get; set; }
        public decimal ValorTot { get; set; }

        public void Recalcular()
        {
            ValorTot = Math.Round(Qude * PrecoUnit, 2, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class Faturamento
    {
        public int Codigo { get; set; }
        public string CodFatN { get; set; } = string.Empty;
        public int CodProposta { get; set; }
        public int? CodCliente { get; set; }
        public int FatNum { get; set; } = 1;
        public decimal Desc1 { get; set; }
        public decimal Desc2 { get; set; }
        public decimal Desc3 { get; set; }
        public decimal Desc4 { get; set; }
        public decimal Desc5 { get; set; }
        public decimal Desc6 { get; set; }
        public string DescDesc1 { get; set; } = string.Empty;
        public string DescDesc2 { get; set; } = string.Empty;
        public string DescDesc3 { get; set; } = string.Empty;
        public string DescDesc4 { get; set; } = string.Empty;
        public string DescDesc5 { get; set; } = string.Empty;
        public string DescDesc6 { get; set; } = string.Empty;
        public decimal Acres1 { get; set; }
        public decimal Acres2 { get; set; }
        public decimal Acres3 { get; set; }
        public decimal Acres4 { get; set; }
        public string DescAcres1 { get; set; } = string.Empty;
        public string DescAcres2 { get; set; } = string.Empty;
        public string DescAcres3 { get; set; } = string.Empty;
        public string DescAcres4 { get; set; } = string.Empty;
        public decimal TotalBruto { get; set; }
        public decimal TotalAcres { get; set; }
        public decimal TotalDesc { get; set; }
        public decimal TotalLiquido { get; set; }
        public string ObsFat { get; set; } = string.Empty;
        public decimal MetragemTotal { get; set; }
        public string RazaoFat { get; set; } = string.Empty;
        public string EndFat { get; set; } = string.Empty;
        public string CidFat { get; set; } = string.Empty;
        public string CepFat { get; set; } = string.Empty;
        public string EstFat { get; set; } = string.Empty;
        public string InscFat { get; set; } = string.Empty;
        public string CnpjFat { get; set; } = string.Empty;
        public DateTime? DataFaturamento { get; set; }
        public int? CodCondFat { get; set; }
        public string Local { get; set; } = "O MESMO";
        public decimal? MedicaoN { get; set; }
        public decimal? MedicaoCod { get; set; }
        public string DescServ { get; set; } = string.Empty;
        public string ObsDesc1 { get; set; } = string.Empty;
        public string ObsDesc2 { get; set; } = string.Empty;
        public string ObsDesc3 { get; set; } = string.Empty;
        public bool OrigemArquivo { get; set; }

        // Lookups
        public string DescCondPgto { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public int? CodVendedor { get; set; }

        public void Recalcular()
        {
            TotalAcres = Math.Round(Acres1 + Acres2 + Acres3 + Acres4, 2, MidpointRounding.AwayFromZero);
            TotalDesc = Math.Round(Desc1 + Desc2 + Desc3 + Desc4 + Desc5 + Desc6, 2, MidpointRounding.AwayFromZero);
            TotalLiquido = Math.Round(TotalBruto + TotalAcres - TotalDesc, 2, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class FaturamentoItem
    {
        public int CodProdFat { get; set; }
        public string CodFat { get; set; } = string.Empty;
        public int CodProposta { get; set; }
        public decimal Qtde { get; set; }
        public string Unid { get; set; } = "m²";
        public decimal Unitario { get; set; }
        public decimal Total { get; set; }
        public int? CodProd { get; set; }
        public string DescProd { get; set; } = string.Empty;
        public bool OrigemArquivo { get; set; }

        public void Recalcular()
        {
            Total = Math.Round(Qtde * Unitario, 2, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class TransferenciaObra
    {
        public int Codigo { get; set; }
        public int? CodMaterial { get; set; }
        public int? CodProposta { get; set; }
        public decimal QudeMatTotal { get; set; }
        public decimal QudeMatEntregue { get; set; }
        public decimal QudeFalta { get; set; }
        public DateTime? Data { get; set; }
        public decimal PrecoKgr { get; set; }
        public decimal QudeMatDevol { get; set; }
        public string Obra { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Tipo { get; set; } = "S"; // S=Saida, D=Devolucao
        public string Veiculo { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;
        public string Apilido { get; set; } = string.Empty;
        public int? PedidoNu { get; set; }
        public int? CodCor { get; set; }
        public bool OrigemArquivo { get; set; }

        // Lookups
        public string NomeMaterial { get; set; } = string.Empty;
        public string NomeCor { get; set; } = string.Empty;
    }

    public sealed class TransferenciaResumoMaterial
    {
        public int? CodMaterial { get; set; }
        public string NomeMaterial { get; set; } = string.Empty;
        public decimal TotalEntregue { get; set; }
        public decimal TotalDevolvido { get; set; }
        public decimal SaldoLiquido => TotalEntregue - TotalDevolvido;
    }

    public sealed class OfProdutoItem
    {
        public int Codigo { get; set; }
        public int? CodOf { get; set; }
        public decimal Qude { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string Atualizado { get; set; } = string.Empty;
    }
}
