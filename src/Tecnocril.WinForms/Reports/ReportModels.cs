using System;

namespace Tecnocril.WinForms.Reports
{
    public sealed class EmpresaLogoRow
    {
        public byte[] Logo { get; set; }
    }

    public sealed class PropostaHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Tratamento { get; set; } = "À";
        public string RazaoSocial { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Contato { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string ObsProp1 { get; set; } = string.Empty;
        public string ObsProp2 { get; set; } = string.Empty;
        public string ObsProp3 { get; set; } = string.Empty;
        public string ObsProp5 { get; set; } = string.Empty;
        public string ObsProp6 { get; set; } = string.Empty;
        public string ObsProp7 { get; set; } = string.Empty;
        public string OutrosPed { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
    }

    public sealed class PropostaItemRow
    {
        public string Unid { get; set; } = string.Empty;
        public decimal Metros { get; set; }
        public string MetrosTexto { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string Cartela { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal TotalProd { get; set; }
    }

    public sealed class PropostaFotoRow
    {
        public int Codigo { get; set; }
        public byte[] FotoBytes { get; set; }
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class PropostaListaRow
    {
        public string Fechado { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }

    public sealed class OrdemServicoHeaderRow
    {
        public byte[] Logo { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string CodigoApelido { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Engenheiro { get; set; } = string.Empty;
        public string TelEnge { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string InicioObra { get; set; } = string.Empty;
        public string ObsServico { get; set; } = string.Empty;
        public string Emissor { get; set; } = string.Empty;
        public string DataEmissao { get; set; } = string.Empty;
    }

    public sealed class OrdemServicoItemRow
    {
        public string MetragemTexto { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
    }

    public sealed class PedidoHeaderRow
    {
        public byte[] Logo { get; set; }
        public string TituloDocumento { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string DataEmissao { get; set; } = string.Empty;
        public string DataSaida { get; set; } = string.Empty;
        public string DescCond { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string TipoDestino { get; set; } = string.Empty;
        public string OrdemCompra { get; set; } = string.Empty;
        public string Transpor { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Emissor { get; set; } = string.Empty;
        public string ObsPedido { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
        public decimal ValorIpi { get; set; }
        public decimal ValorLiquido { get; set; }
        public string IcmsPct { get; set; } = "18%";
        public string ValorIcms { get; set; } = "R$ 0,00";
        public bool ExibirCamposFiscais { get; set; } = true;
    }

    public sealed class PedidoItemRow
    {
        public string Unid { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public decimal PrecoUnit { get; set; }
        public decimal Total { get; set; }
    }

    public sealed class DuplicataRow
    {
        public byte[] Logo { get; set; }
        public string DataEmissao { get; set; } = string.Empty;
        public string FaturaNumero { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string DupNumero { get; set; } = string.Empty;
        public string VencimentoTexto { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string PracaPagamento { get; set; } = "O MESMO";
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string ValorExtenso { get; set; } = string.Empty;
        public string LocalBanco { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class ReciboHeaderRow
    {
        public byte[] Logo { get; set; }
        public decimal ValorTotal { get; set; }
        public string ValorExtenso { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string DataExtenso { get; set; } = string.Empty;
    }

    public sealed class ReciboItemRow
    {
        public string QdeTexto { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal PrecoUnit { get; set; }
        public decimal Total { get; set; }
    }
}
