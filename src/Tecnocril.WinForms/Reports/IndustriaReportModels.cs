namespace Tecnocril.WinForms.Reports
{
    public sealed class PosicaoMpRow
    {
        public int CodMateriaPrima { get; set; }
        public decimal Estoque { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public decimal EstoqueMinimo { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string NomeFornecedor { get; set; } = string.Empty;
        public string Comprar { get; set; } = "N";
    }

    public sealed class PosicaoProdAcabadoRow
    {
        public decimal Estoque { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
    }

    public sealed class OfHeaderRow
    {
        public byte[] Logo { get; set; }
        public string CodigoOf { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class OfProdutoRow
    {
        public int CodProdOf { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public decimal Qude { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public string Atualizado { get; set; } = "N";
    }

    public sealed class OfMateriaRow
    {
        public int CodProdOfFab { get; set; }
        public string ProdutoPai { get; set; } = string.Empty;
        public decimal QuantidadeTotalFab { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public string NomeMateriaP { get; set; } = string.Empty;
        public string Atualizado { get; set; } = "N";
    }

    public sealed class PosicaoFerramentaRow
    {
        public int CodFerramenta { get; set; }
        public decimal Estoque { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
    }

    public sealed class TermoFerramentaHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Subtitulo { get; set; } = string.Empty;
        public string Funcionario { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string DataAdmissao { get; set; } = string.Empty;
        public string DataTexto { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string EndObra { get; set; } = string.Empty;
        public string TextoTermo { get; set; } = string.Empty;
    }

    public sealed class TermoFerramentaItemRow
    {
        public decimal Qde { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string DataLimite { get; set; } = string.Empty;
    }

    public sealed class OperarioFerramentaRow
    {
        public string Descricao { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string DataLimite { get; set; } = string.Empty;
    }

    public sealed class FerramentaObraHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Obra { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string PedidoN { get; set; } = string.Empty;
        public string PropN { get; set; } = string.Empty;
        public string DataSaida { get; set; } = string.Empty;
    }

    public sealed class FerramentaObraItemRow
    {
        public string DataDisp { get; set; } = string.Empty;
        public string NomeFunc { get; set; } = string.Empty;
        public string DataEntrega { get; set; } = string.Empty;
        public decimal Qde { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Entrege { get; set; } = string.Empty;
    }

    public sealed class FerramentaFuncHeaderRow
    {
        public byte[] Logo { get; set; }
        public string Funcionario { get; set; } = string.Empty;
        public string PeriodoTexto { get; set; } = string.Empty;
        public string FiltroTexto { get; set; } = string.Empty;
    }

    public sealed class FerramentaFuncItemRow
    {
        public decimal Qde { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string DataDisp { get; set; } = string.Empty;
        public string Entrege { get; set; } = string.Empty;
        public string NomeFunc { get; set; } = string.Empty;
    }

    public sealed class FerramentaTotalizadorReportRow
    {
        public decimal TotalQde { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }
}
