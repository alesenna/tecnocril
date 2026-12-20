using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class MateriaPrima
    {
        public int CodMateriaPrima { get; set; }
        public string Descricao { get; set; }
        public int? CodFornecedor { get; set; }
        public string NomeFornecedor { get; set; }
        public decimal Preco { get; set; }
        public string CondPgto { get; set; }
        public string LaudoTecnico { get; set; }
        public string Unidade { get; set; }
        public decimal Estoque { get; set; }
        public decimal EstoqueMinimo { get; set; }
        public decimal ValorIpi { get; set; }
        public decimal Ipi { get; set; }
        public decimal ValorFrete { get; set; }
        public decimal ValorIcms { get; set; }
        public decimal ValorTotalProduto { get; set; }
        public decimal Icms { get; set; }
        public bool OrigemArquivo { get; set; }

        // Corrigido do legado: comparação decimal exata (não AsInteger)
        public string Comprar => Estoque < EstoqueMinimo ? "S" : "N";

        public void RecalcularCustos()
        {
            ValorIpi = Math.Round((Preco * Ipi) / 100m, 2, MidpointRounding.AwayFromZero);
            ValorIcms = Math.Round((Preco * Icms) / 100m, 2, MidpointRounding.AwayFromZero);
            // Fórmula oficial do legado (DATAMOLULE03): ICMS é crédito fiscal subtraído
            ValorTotalProduto = Math.Round(Preco + ValorIpi + ValorFrete - ValorIcms, 2, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class EntradaEstoque
    {
        public int Codigo { get; set; }
        public DateTime? Data { get; set; }
        public string Responsavel { get; set; }
        public int? CodFornecedor { get; set; }
        public string NomeFornecedor { get; set; }
        public string PedidoN { get; set; }
        public string Obs { get; set; }
        public string MatePouFerra { get; set; } // "M" = Matéria-Prima, "F" = Ferramenta
    }

    public sealed class EntradaMateriaPrimaItem
    {
        public int Codigo { get; set; }
        public int CodEntrada { get; set; }
        public int? CodMateriaPrima { get; set; }
        public string Descricao { get; set; }
        public string Unidade { get; set; }
        public decimal Qde { get; set; }
        public string Atualizado { get; set; } = "N";
        public decimal Preco { get; set; }
        public decimal PrecoAtual { get; set; }
        public string StatusEstoque => string.Equals(Atualizado, "S", StringComparison.OrdinalIgnoreCase)
            ? "Produto Entrou no Estoque"
            : "Produto não Entrou no Estoque";
    }

    public sealed class ProdutoProntoEstoque
    {
        public int CodEstoque { get; set; }
        public int? CodMaterial { get; set; }
        public string Descricao { get; set; }
        public decimal Estoque { get; set; }
        public string Unidade { get; set; }
        public int? CodCor { get; set; }
        public string Cor { get; set; }
    }

    public sealed class FichaMpSaidaOfRow
    {
        public string NomeMateriaP { get; set; }
        public string Unidade { get; set; }
        public decimal QuantidadeTotalFab { get; set; }
        public string Atualizado { get; set; }
        public int? CodOf { get; set; }
        public DateTime? DataOf { get; set; }
        public string PropN { get; set; }
        public string RazaoCliente { get; set; }
    }

    public sealed class FichaMpEntradaManualRow
    {
        public string Descricao { get; set; }
        public string Unidade { get; set; }
        public decimal Qde { get; set; }
        public int CodEntrada { get; set; }
        public string Atualizado { get; set; }
        public DateTime? Data { get; set; }
        public string Responsavel { get; set; }
    }

    public sealed class FichaMpEntradaCompraRow
    {
        public string DescProd { get; set; }
        public decimal Quant { get; set; }
        public string Cod2Pedido { get; set; }
        public string Comp { get; set; }
        public DateTime? DataEntrada { get; set; }
    }

    public sealed class FichaProdProntoSaidaRow
    {
        public decimal QdeSaida { get; set; }
        public DateTime? Data { get; set; }
        public string Material { get; set; }
        public decimal Devolvido { get; set; }
        public string PropN { get; set; }
        public int? PedidoNu { get; set; }
    }

    public sealed class FichaProdProntoEntradaOfRow
    {
        public decimal Qude { get; set; }
        public string Atualizado { get; set; }
        public string Unidade { get; set; }
        public string Descricao { get; set; }
        public string Cor { get; set; }
        public int? CodOf { get; set; }
        public string PropN { get; set; }
    }

    public sealed class CompraFornecedor
    {
        public int Codigo { get; set; }
        public string PedidoN { get; set; }
        public string Cod2Pedido { get; set; } // Nº da Nota Fiscal na conferência
        public int? CodFornecedor { get; set; }
        public string NomeFornecedor { get; set; }
        public string NomeVendPed { get; set; }
        public string NomeTrans { get; set; }
        public string NomePrazo { get; set; }
        public DateTime? DataPedido { get; set; }
        public DateTime? DataSaida { get; set; }      // Data de Chegada na conferência
        public DateTime? DataFechamento { get; set; } // Data Emissão NF na conferência
        public DateTime? PrevDescarga { get; set; }
        public string NomeForNf { get; set; }         // Posição: "PENDENTE" ou "ENTREGUE"
        public string RazaoCliNota { get; set; }      // Nº Conhecimento de Embarque na conferência
        public string ObsCliente1 { get; set; }       // Obs. Compra
        public decimal ValorBruto { get; set; }
        public decimal ValorLiquido { get; set; }
    }

    public sealed class CompraFornecedorItem
    {
        public int CodigoProdPed { get; set; }
        public int CodPedido1 { get; set; }
        public string Cod2Pedido { get; set; }
        public int? Produto { get; set; } // FK prod_materias_primas.codmateriaprima
        public string DescProd { get; set; }
        public decimal Quant { get; set; }
        public decimal ValorFor { get; set; }
        public decimal TotalFor { get; set; }
        public string ObsProduto { get; set; }
        public string Comp { get; set; } = "N"; // "S" = atualizado no estoque
        public DateTime? DataEntrada { get; set; }
    }

    public sealed class Formulacao
    {
        public int CodFormulacao { get; set; }
        public string Elaborada { get; set; }
        public int? CodProduto { get; set; }
        public string DescricaoProduto { get; set; }
        public string Obs { get; set; }
        public decimal Traco { get; set; }
        public string Amostra { get; set; } = "N";
        public decimal ValorCustoProd { get; set; }
        public string ProdOuCor { get; set; } = "P"; // "P" = Produto, "C" = Cor
    }

    public sealed class FormulacaoItem
    {
        public int CodProdForm { get; set; }
        public int CodFormulacao { get; set; }
        public int? CodMateriaPrima { get; set; }
        public string NomeMateriaP { get; set; }
        public string Unidade { get; set; }
        public decimal Quantidade { get; set; }
        public decimal PrecoCustoUnit { get; set; }
        public decimal CustoTotalItem => Math.Round(Quantidade * PrecoCustoUnit, 4, MidpointRounding.AwayFromZero);
    }

    public sealed class OrdemFabricacao
    {
        public int CodigoOf { get; set; }
        public DateTime? Data { get; set; }
        public int? CodPedido { get; set; }
        public string Lancado { get; set; } // Responsável pela OF no legado!
        public string Obs { get; set; }
        public string RazaoCliente { get; set; }
        public string PropN { get; set; }
        public string Obra { get; set; }
        public string PedidoN { get; set; }
        public bool OrigemArquivo { get; set; }
    }

    public sealed class OfProduto
    {
        public int CodProdOf { get; set; }
        public int CodOf { get; set; }
        public int? CodMaterial { get; set; } // CodFormulacao do Produto
        public string Descricao { get; set; }
        public decimal Qude { get; set; }
        public string Unidade { get; set; } = "Kgr";
        public int? CodCor { get; set; }      // CodFormulacao da Cor
        public string Cor { get; set; }
        public string Atualizado { get; set; } = "N";
        public int? CodProposta { get; set; }
        public bool OrigemArquivo { get; set; }
    }

    public sealed class OfMateriaPrima
    {
        public int CodProdForm { get; set; }
        public int CodOf { get; set; }
        public int? CodMateriaPrima { get; set; }
        public string NomeMateriaP { get; set; }
        public string Unidade { get; set; }
        public decimal Quantidade { get; set; }         // Qtd p/ Traço
        public decimal QuantidadePedido { get; set; }   // Qtd a fabricar
        public decimal QuantidadeTotalFab { get; set; } // (Quantidade * QuantidadePedido) / Traco
        public decimal Traco { get; set; }
        public int? CodProdOf { get; set; }             // CodFormulacao do produto
        public int? CodProdOfFab { get; set; }          // FK prod_of_produtos.codprodof
        public string Atualizado { get; set; } = "N";
        public int? CodProp { get; set; }
        public bool OrigemArquivo { get; set; }
    }

    public sealed class PedidoItemOfLookup
    {
        public int CodigoMat { get; set; }
        public int CodProposta { get; set; }
        public decimal Metros { get; set; }
        public decimal TotalKilos { get; set; }
        public string Material { get; set; }
        public string Cor { get; set; }
        public string Unid { get; set; }
        public int? CodProd { get; set; }
        public int? CodFormProd { get; set; }
        public string CodCorTexto { get; set; }
        public int? CodFormCor { get; set; }
    }

    public sealed class Ferramenta
    {
        public int CodFerramenta { get; set; }
        public string Descricao { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Obs { get; set; }
        public DateTime? DataCompra { get; set; }
        public DateTime? DataEstragou { get; set; }
        public string Obra { get; set; } = "N";
        public decimal Estoque { get; set; }
        public decimal Valor { get; set; }
    }

    public sealed class FerramentaEntradaItem
    {
        public int Codigo { get; set; }
        public int CodEntrada { get; set; }
        public int? CodFerramenta { get; set; }
        public string Descricao { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public decimal Qde { get; set; }
        public string Atualizado { get; set; } = "N";
    }

    public sealed class FerramentaEntrega
    {
        public int CodFerraFunc { get; set; }
        public int? CodFunc { get; set; }
        public string NomeFunc { get; set; }
        public string CargoFunc { get; set; }
        public DateTime? AdmissaoFunc { get; set; }
        public int? CodProp { get; set; }
        public string PropN { get; set; }
        public string EndObra { get; set; }
        public int? CodCliente { get; set; }
        public string NomeCliente { get; set; }
        public DateTime? Data { get; set; }
        public DateTime? DataEntrega { get; set; }
        public string Obs { get; set; }
    }

    public sealed class FerramentaEntregaItem
    {
        public int Codigo { get; set; }
        public int CodFerraFunc { get; set; }
        public int? CodFerramenta { get; set; }
        public string Descricao { get; set; }
        public string Modelo { get; set; }
        public DateTime? DataLimite { get; set; }
        public string Atualizado { get; set; } = "N";
        public string Entrege { get; set; } = "N"; // "N"=Disponib., "P"=Parcial, "S"=Devolvida
        public decimal Qde { get; set; }
        public int? CodFunc { get; set; }
        public string NomeFunc { get; set; }
        public DateTime? DataDisp { get; set; }
        public string EndObra { get; set; }
    }

    public sealed class FerramentaPerda
    {
        public int CodFerraFunc { get; set; } // PK na tabela fer_perdas
        public int? CodFunc { get; set; }
        public string NomeFunc { get; set; }
        public int? CodProp { get; set; }
        public string EndObra { get; set; }
        public int? CodCliente { get; set; }
        public DateTime? DataPerda { get; set; }
        public string Obs { get; set; }
    }

    public sealed class FerramentaPerdaItem
    {
        public int Codigo { get; set; }
        public int CodFerraPerda { get; set; }
        public int? CodFerramenta { get; set; }
        public string Descricao { get; set; }
        public string Modelo { get; set; }
        public DateTime? DataPerda { get; set; }
        public string Atualizado { get; set; } = "N";
        public string Obs { get; set; }
        public decimal Qde { get; set; }
    }

    public sealed class FerramentaFichaEntradaRow
    {
        public string Descricao { get; set; }
        public string Modelo { get; set; }
        public decimal Qde { get; set; }
        public int CodEntrada { get; set; }
        public string Atualizado { get; set; }
        public DateTime? Data { get; set; }
        public string Responsavel { get; set; }
    }

    public sealed class FerramentaFichaSaidaRow
    {
        public string Descricao { get; set; }
        public string Modelo { get; set; }
        public decimal Qde { get; set; }
        public string Atualizado { get; set; }
        public string Entrege { get; set; }
        public int CodFerraFunc { get; set; }
        public DateTime? DataLimite { get; set; }
        public string NomeFunc { get; set; }
    }

    public sealed class FerramentaFichaPerdaRow
    {
        public string Descricao { get; set; }
        public string Modelo { get; set; }
        public decimal Qde { get; set; }
        public string Atualizado { get; set; }
        public int CodFerraPerda { get; set; }
        public DateTime? DataPerda { get; set; }
        public string NomeFunc { get; set; }
    }

    public sealed class FerramentaTotalizadorRow
    {
        public int? CodFerramenta { get; set; }
        public string Descricao { get; set; }
        public decimal TotalQde { get; set; }
    }
}
