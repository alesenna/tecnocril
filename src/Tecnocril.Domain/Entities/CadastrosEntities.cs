using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class Cliente
    {
        public int Codigo { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string NomeFantasia { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;
        public string Contato { get; set; } = string.Empty;
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? DataCadastro { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string Vendedor { get; set; } = string.Empty;
        public int? CodVendedor { get; set; }
    }

    public sealed class Fornecedor
    {
        public int Codigo { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string NomeFantasia { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;
        public string Contato { get; set; } = string.Empty;
        public string Cgc { get; set; } = string.Empty;
        public string Insc { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? DataCadastro { get; set; }
        public string Obs { get; set; } = string.Empty;
    }

    public sealed class Vendedor
    {
        public int CodVendedor { get; set; }
        public string NomeVendedor { get; set; } = string.Empty;
        public string Sobrenome { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string CartIdent { get; set; } = string.Empty;
        public string OrgaoEmissor { get; set; } = string.Empty;
        public DateTime? DataEmissao { get; set; }
        public string UfEmissor { get; set; } = string.Empty;
        public decimal Comissao { get; set; }
        public DateTime? DataAdmissao { get; set; }
        public DateTime? DataDemissao { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Tel { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Ativo { get; set; } = "SIM";
        public string Sigla { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;

        public string NomeCompleto => string.IsNullOrWhiteSpace(Sobrenome) ? NomeVendedor : $"{NomeVendedor} {Sobrenome}".Trim();
        public override string ToString() => NomeCompleto;
    }

    public sealed class Produto
    {
        public int CodigoMat { get; set; }
        public string CodCor { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public decimal Metros { get; set; }
        public string Cor { get; set; } = string.Empty;
        public string Cartela { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal KgrM2 { get; set; }
        public decimal DiaHomem { get; set; }
        public string BolTecnico { get; set; } = string.Empty;
        public string Faixa { get; set; } = string.Empty;
        public int? CodFormulacao { get; set; }
        public string Ativo { get; set; } = "SIM";

        public override string ToString() => $"{CodigoMat} - {Material}";
    }

    public sealed class ProdutoAssociado
    {
        public int Codigo { get; set; }
        public decimal KgrM2 { get; set; }
        public int? CodMaterial { get; set; }
        public int? CodProd { get; set; }
        public string NomeMaterialAssociado { get; set; } = string.Empty;
    }

    public sealed class CorProduto
    {
        public int CodCor { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Constru { get; set; } = string.Empty;
        public string EndRefere { get; set; } = string.Empty;
        public string Formula { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Traco { get; set; }
        public string CodTec { get; set; } = string.Empty;
        public int? CodFormulacao { get; set; }
    }

    public sealed class CondicaoPagamento
    {
        public int CodCondPag { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int NParcelas { get; set; }
        public int Dias1 { get; set; }
        public int Dias2 { get; set; }
        public int Dias3 { get; set; }
        public int Dias4 { get; set; }
        public int Dias5 { get; set; }
        public int Dias6 { get; set; }
    }

    public sealed class CepItem
    {
        public int Id { get; set; }
        public int? RegConta { get; set; }
        public string TipoLog { get; set; } = string.Empty;
        public string Logradouro { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;

        public string EnderecoCompleto => string.IsNullOrWhiteSpace(TipoLog) ? Logradouro : $"{TipoLog} {Logradouro}".Trim();
    }

    public sealed class Funcionario
    {
        public int CodFunc { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Rg { get; set; } = string.Empty;
        public string OrgaoEmissor { get; set; } = string.Empty;
        public DateTime? DataEmissao { get; set; }
        public string UfEmissor { get; set; } = string.Empty;
        public string TipoLogradouro { get; set; } = string.Empty;
        public string EndResid { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Comp { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Tel { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public DateTime? DataAdmissao { get; set; }
        public DateTime? DataDemissao { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string TipoFunc { get; set; } = string.Empty;
        public string Comissionado { get; set; } = "NAO";
        public decimal Comissao { get; set; }
        public string NumCtps { get; set; } = string.Empty;
        public string SerieCtps { get; set; } = string.Empty;
        public string NumPis { get; set; } = string.Empty;
        public string ObsFunc { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string Funcao { get; set; } = string.Empty;
        public string Atividade { get; set; } = string.Empty;
        public string HorasTrabalhadas { get; set; } = string.Empty;
        public decimal SalHora { get; set; }
        public string Chapa { get; set; } = string.Empty;
        public string Ativo { get; set; } = "ATIVO";
        public string Posicao { get; set; } = string.Empty;
        public int SalFamilia { get; set; }
        public string Conta01 { get; set; } = string.Empty;
        public string Conta02 { get; set; } = string.Empty;
        public string ValeTransporte { get; set; } = "N";
        public string FiliadoSindicato { get; set; } = "N";
        public decimal ValorSindicato { get; set; }
        public string Status { get; set; } = string.Empty;
        public string FilhoDe { get; set; } = string.Empty;
        public string Nacionalidade { get; set; } = string.Empty;
        public string GrauEscolaridade { get; set; } = string.Empty;
    }

    public sealed class FuncionarioDependente
    {
        public int CodDependente { get; set; }
        public int CodFunc { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime? DataNasc { get; set; }
        public string Sexo { get; set; } = string.Empty;
    }

    public sealed class FuncionarioEspecialidade
    {
        public int Codigo { get; set; }
        public int CodFunc { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }

    public sealed class FuncionarioOcorrencia
    {
        public int Codigo { get; set; }
        public int CodFunc { get; set; }
        public DateTime? Data { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }

    public sealed class FuncaoCargo
    {
        public int CodFuncao { get; set; }
        public string CodigoFuncao { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal ValorHora { get; set; }
        public string Obs { get; set; } = string.Empty;

        public override string ToString() => Descricao;
    }

    public sealed class SetorEmpresa
    {
        public int CodSetor { get; set; }
        public string CodigoSetor { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;

        public override string ToString() => Descricao;
    }
}
