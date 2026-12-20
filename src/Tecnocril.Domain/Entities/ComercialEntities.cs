using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class Proposta
    {
        public int Codigo { get; set; }
        public DateTime? Data { get; set; }
        public string PropN { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Contato { get; set; } = string.Empty;
        public string Outros { get; set; } = string.Empty;
        public string TipoPed { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
        public string NfNumero { get; set; } = string.Empty;
        public int? CodCliente { get; set; }
        public string Fechado { get; set; } = "NA";
        public string Engenheiro { get; set; } = string.Empty;
        public string TelEnge { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public DateTime? InicioObra { get; set; }
        public string ObsServico { get; set; } = string.Empty;
        public string Emissor { get; set; } = string.Empty;
        public decimal ValorLiquido { get; set; }
        public int? PedidoN { get; set; }
        public decimal SalOficial { get; set; }
        public string OutrosPed { get; set; } = string.Empty;
        public bool ConsFinal { get; set; }
        public int? CodVendedor { get; set; }
        public string ObsProp1 { get; set; } = string.Empty;
        public string ObsProp2 { get; set; } = string.Empty;
        public string ObsProp3 { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CopiaEmail { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public string Anexos { get; set; } = string.Empty;
        public string ObsProp5 { get; set; } = string.Empty;
        public string ObsProp6 { get; set; } = string.Empty;
        public string ObsProp7 { get; set; } = string.Empty;
        public string Tratamento { get; set; } = "À";
        public string Apilido { get; set; } = string.Empty;
        public string PosiDep { get; set; } = string.Empty;
        public bool OrigemArquivo { get; set; }

        public string SituacaoTexto
        {
            get
            {
                string f = (Fechado ?? "NA").Trim().ToUpperInvariant();
                if (f == "AC") return "AC - Aprovada (Com NF)";
                if (f == "AS") return "AS - Aprovada (Sem NF)";
                return "NA - Não Aprovada";
            }
        }
    }

    public sealed class PropostaItem
    {
        public int CodigoMat { get; set; }
        public int CodProposta { get; set; }
        public string CodCor { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public decimal Metros { get; set; }
        public string Cor { get; set; } = string.Empty;
        public string Cartela { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal KgrM2 { get; set; }
        public decimal TotalProd { get; set; }
        public decimal TotalKilos { get; set; }
        public decimal ValorUniKilo { get; set; }
        public int? CodProd { get; set; }
        public string Unid { get; set; } = "m²";
        public string UnidPedido { get; set; } = string.Empty;
        public bool OrigemArquivo { get; set; }

        public void Recalcular()
        {
            TotalProd = Math.Round(Metros * Preco, 2, MidpointRounding.AwayFromZero);
            TotalKilos = Math.Round(Metros * KgrM2, 4, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class PropostaFoto
    {
        public int Codigo { get; set; }
        public int CodProposta { get; set; }
        public byte[] Imagem { get; set; }
        public byte[] ImagemOle { get; set; }
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class PropostaObsPadrao
    {
        public int Codigo { get; set; }
        public string Item1 { get; set; } = string.Empty;
        public string Item2 { get; set; } = string.Empty;
        public string Item4 { get; set; } = string.Empty;
        public string Item5 { get; set; } = string.Empty;
        public string Item6 { get; set; } = string.Empty;
        public string Item7 { get; set; } = string.Empty;
    }

    public sealed class Pedido
    {
        public int Codigo { get; set; }
        public DateTime? Data { get; set; }
        public string PropN { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Contato { get; set; } = string.Empty;
        public string Outros { get; set; } = string.Empty;
        public string TipoPed { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
        public string NfNumero { get; set; } = string.Empty;
        public int? CodCliente { get; set; }
        public string Fechado { get; set; } = "AC";
        public string Engenheiro { get; set; } = string.Empty;
        public string TelEnge { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public DateTime? InicioObra { get; set; }
        public string ObsServico { get; set; } = string.Empty;
        public string Emissor { get; set; } = string.Empty;
        public decimal ValorLiquido { get; set; }
        public int? PedidoN { get; set; }
        public string Transpor { get; set; } = string.Empty;
        public string PlacaTranspN { get; set; } = string.Empty;
        public DateTime? DataSaidaPed { get; set; }
        public string ObsPedido { get; set; } = string.Empty;
        public DateTime? DataEmiPedido { get; set; }
        public decimal? CondPgto { get; set; }
        public string DescCond { get; set; } = string.Empty;
        public decimal SalOficial { get; set; }
        public string OutrosPed { get; set; } = string.Empty;
        public bool ConsFinal { get; set; }
        public decimal ValorBrutoKgr { get; set; }
        public decimal ValorLiquidoKgr { get; set; }
        public int? CodVendedor { get; set; }
        public string NOrdemComp { get; set; } = string.Empty;
        public decimal ValorDinheiro { get; set; }
        public decimal Troco { get; set; }
        public string Condicao { get; set; } = "C";
        public string Apilido { get; set; } = string.Empty;
        public string PosiDep { get; set; } = "P";
        public bool OrigemArquivo { get; set; }

        public decimal TotalIpiKgr => ValorLiquidoKgr - ValorBrutoKgr;
        public decimal TotalIpi => ValorLiquido - ValorBruto;
    }

    public sealed class PedidoItem
    {
        public int CodigoMat { get; set; }
        public int CodProposta { get; set; }
        public string CodCor { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public decimal Metros { get; set; }
        public string Cor { get; set; } = string.Empty;
        public string Cartela { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal KgrM2 { get; set; }
        public decimal TotalProd { get; set; }
        public string Entregue { get; set; } = string.Empty;
        public string Parcial { get; set; } = string.Empty;
        public decimal ValorIpi { get; set; }
        public decimal ValorLiqPro { get; set; }
        public decimal TotalKilos { get; set; }
        public decimal ValorUniKilo { get; set; }
        public decimal KilosTransf { get; set; }
        public decimal? KilosRest { get; set; }
        public int? CodProd { get; set; }
        public string Unid { get; set; } = "KG";
        public string UnidPedido { get; set; } = "KG";
        public string Ok { get; set; } = string.Empty;
        public string Nf { get; set; } = string.Empty;
        public bool OrigemArquivo { get; set; }

        public void RecalcularPedidoKgr()
        {
            TotalProd = Math.Round(TotalKilos * ValorUniKilo, 2, MidpointRounding.AwayFromZero);
            ValorIpi = Math.Round(TotalProd * 0.05m, 2, MidpointRounding.AwayFromZero);
            ValorLiqPro = TotalProd + ValorIpi;
        }

        public void RecalcularConsumidorFinal()
        {
            TotalProd = Math.Round(TotalKilos * Preco, 2, MidpointRounding.AwayFromZero);
            ValorIpi = 0m;
            ValorLiqPro = TotalProd;
        }
    }

    public sealed class ObraFornecimento
    {
        public int Cod { get; set; }
        public string CodFornecimento { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string CodAtividade { get; set; } = string.Empty;
        public int? CodOs { get; set; }
        public string NPedido { get; set; } = string.Empty;
        public string NProposta { get; set; } = string.Empty;
        public bool OrigemArquivo { get; set; }
    }

    public sealed class DuplicataReceber
    {
        public int CodigoDup { get; set; }
        public int? CodigoPedido { get; set; }
        public string CodPedido2 { get; set; } = string.Empty;
        public int? CodCliente { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string CodVendedor { get; set; } = string.Empty;
        public DateTime? DataEmissaoPed { get; set; }
        public decimal? CondPagto { get; set; }
        public int? Parcelamento { get; set; }
        public DateTime? Vencimento { get; set; }
        public decimal Valor { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string DupNumero { get; set; } = string.Empty;
        public DateTime? DataPgto { get; set; }
        public string Local { get; set; } = "Bradesco";
        public string Posicao { get; set; } = string.Empty;
        public string Ultima { get; set; } = string.Empty;
        public decimal Juros { get; set; }
        public decimal Desconto { get; set; }
        public decimal TotalPago { get; set; }
        public decimal FaltaPagar { get; set; }
        public bool OrigemArquivo { get; set; }
    }
}
