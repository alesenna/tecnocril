using System;
using System.Collections.Generic;

namespace Tecnocril.Domain.Entities
{
    public sealed class AppClienteObraRow
    {
        public int Codigo { get; set; }
        public int CodClienteApp { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public string ClienteEmail { get; set; } = string.Empty;
        public string ClienteTelefone { get; set; } = string.Empty;
        public string ClienteCpfCnpj { get; set; } = string.Empty;
        public int? CodClienteErp { get; set; }

        public string TituloObra { get; set; } = string.Empty;
        public string TipoImovel { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
        public string Status { get; set; } = "ENVIADA";
        public decimal TotalM2 { get; set; }
        public int QtdeLancamentos { get; set; }
        public int? CodPropostaGerada { get; set; }
        public string PropNGerada { get; set; } = string.Empty;
        public decimal ValorOrcadoVenda { get; set; }
        public decimal CustoEstimadoMp { get; set; }
        public DateTime? EnviadaEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }

    public sealed class AppClienteObraItemRow
    {
        public int Codigo { get; set; }
        public int CodObraApp { get; set; }
        public int? CodProduto { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string Faixa { get; set; } = "N";
        public string Local { get; set; } = string.Empty;
        public decimal Comp { get; set; }
        public decimal Altura { get; set; }
        public decimal X { get; set; } = 1m;
        public decimal TotalM2 { get; set; }
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class AppCustoProdutoRow
    {
        public int CodProduto { get; set; }
        public string Material { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string Faixa { get; set; } = "N";
        public string Unid => string.Equals(Faixa, "S", StringComparison.OrdinalIgnoreCase) ? "M" : "m²";
        public decimal TotalM2 { get; set; }
        public decimal KgrM2 { get; set; }
        public decimal KgNecessarios { get; set; }
        public int? CodFormulacao { get; set; }
        public string NomeFormulacao { get; set; } = string.Empty;
        public decimal CustoKgFormulacao { get; set; }
        public decimal CustoTotalMp { get; set; }
        public decimal DiaHomemProd { get; set; }
        public decimal DiasHomemEstimados { get; set; }
        public decimal PrecoVendaM2 { get; set; }
        public decimal ValorVendaTabela { get; set; }
        public decimal MargemProdutoPct => ValorVendaTabela > 0 ? Math.Round(((ValorVendaTabela - CustoTotalMp) * 100m) / ValorVendaTabela, 1) : 0m;
    }

    public sealed class AppCustoMateriaPrimaRow
    {
        public int CodMateriaPrima { get; set; }
        public string NomeMateriaPrima { get; set; } = string.Empty;
        public string Unidade { get; set; } = "KG";
        public decimal QtdeNecessaria { get; set; }
        public decimal CustoUnitario { get; set; }
        public decimal CustoTotal { get; set; }
        public decimal EstoqueAtual { get; set; }
        public string SituacaoEstoque => EstoqueAtual >= QtdeNecessaria ? "OK" : $"FALTAM {(QtdeNecessaria - EstoqueAtual):N2}";
    }

    public sealed class AppCalculoObraResult
    {
        public AppClienteObraRow Obra { get; set; }
        public List<AppClienteObraItemRow> ItensMedidos { get; set; } = new List<AppClienteObraItemRow>();
        public List<AppCustoProdutoRow> ProdutosCusto { get; set; } = new List<AppCustoProdutoRow>();
        public List<AppCustoMateriaPrimaRow> MateriasPrimas { get; set; } = new List<AppCustoMateriaPrimaRow>();

        public decimal TotalM2 { get; set; }
        public decimal TotalKg { get; set; }
        public decimal CustoTotalMp { get; set; }
        public decimal TotalDiasHomem { get; set; }
        public decimal CustoMaoObraBase { get; set; }
        public decimal CustoEncargos { get; set; }
        public decimal CustoDespesasExtras { get; set; }
        public decimal CustoTotalObra { get; set; }
        public decimal VendaPorTabela { get; set; }
        public decimal VendaSugeridaMargem { get; set; }
        public decimal LucroTabela => Math.Round(VendaPorTabela - CustoTotalObra, 2);
        public decimal MargemTabelaPct => VendaPorTabela > 0 ? Math.Round((LucroTabela * 100m) / VendaPorTabela, 1) : 0m;
        public decimal LucroSugerido => Math.Round(VendaSugeridaMargem - CustoTotalObra, 2);
    }
}
