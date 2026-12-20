using System;

namespace TecnocrilERP.Models
{
    public class Cliente
    {
        public int Codigo { get; set; }
        public string RazaoSocial { get; set; } = "";
        public string NomeFantasia { get; set; } = "";
        public string Endereco { get; set; } = "";
        public string Numero { get; set; } = "";
        public string Complemento { get; set; } = "";
        public string Bairro { get; set; } = "";
        public string Cidade { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string Fax { get; set; } = "";
        public string Contato { get; set; } = "";
        public string Cgc { get; set; } = "";
        public string Insc { get; set; } = "";
        public string Cep { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime? DataCadastro { get; set; }
        public string Obs { get; set; } = "";
        public string Vendedor { get; set; } = "";
        public int? CodVendedor { get; set; }
    }

    public class Fornecedor
    {
        public int Codigo { get; set; }
        public string RazaoSocial { get; set; } = "";
        public string NomeFantasia { get; set; } = "";
        public string Endereco { get; set; } = "";
        public string Numero { get; set; } = "";
        public string Complemento { get; set; } = "";
        public string Bairro { get; set; } = "";
        public string Cidade { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Cep { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string Fax { get; set; } = "";
        public string Contato { get; set; } = "";
        public string Cgc { get; set; } = "";
        public string Insc { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime? DataCadastro { get; set; }
        public string Obs { get; set; } = "";
    }

    public class Vendedor
    {
        public int CodVendedor { get; set; }
        public string NomeVendedor { get; set; } = "";
        public string Sobrenome { get; set; } = "";
        public string Endereco { get; set; } = "";
        public string Numero { get; set; } = "";
        public string Bairro { get; set; } = "";
        public string Cidade { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Cep { get; set; } = "";
        public string Cpf { get; set; } = "";
        public string CartIdent { get; set; } = "";
        public string OrgaoEmissor { get; set; } = "";
        public DateTime? DataEmissao { get; set; }
        public string UfEmissor { get; set; } = "";
        public decimal Comissao { get; set; }
        public DateTime? DataAdmissao { get; set; }
        public DateTime? DataDemissao { get; set; }
        public string Email { get; set; } = "";
        public string Tel { get; set; } = "";
        public string Celular { get; set; } = "";
        public string Ativo { get; set; } = "SIM";
        public string Sigla { get; set; } = "";
        public string Obs { get; set; } = "";

        public string NomeCompleto => string.IsNullOrWhiteSpace(Sobrenome) ? NomeVendedor : $"{NomeVendedor} {Sobrenome}".Trim();
        public override string ToString() => NomeCompleto;
    }

    public class Produto
    {
        public int CodigoMat { get; set; }
        public string CodCor { get; set; } = "";
        public string Material { get; set; } = "";
        public decimal Metros { get; set; }
        public string Cor { get; set; } = "";
        public string Cartela { get; set; } = "";
        public decimal Preco { get; set; }
        public decimal KgrM2 { get; set; }
        public decimal DiaHomem { get; set; }
        public string BolTecnico { get; set; } = "";
        public string Faixa { get; set; } = "";
        public int? CodFormulacao { get; set; }
        public string Ativo { get; set; } = "SIM";

        public override string ToString() => $"{CodigoMat} - {Material}";
    }

    public class ProdutoAssociado
    {
        public int Codigo { get; set; }
        public decimal KgrM2 { get; set; }
        public int? CodMaterial { get; set; }
        public int? CodProd { get; set; }
        public string NomeMaterialAssociado { get; set; } = "";
    }

    public class CorProduto
    {
        public int CodCor { get; set; }
        public string Nome { get; set; } = "";
        public string Constru { get; set; } = "";
        public string EndRefere { get; set; } = "";
        public string Formula { get; set; } = "";
        public string Desc { get; set; } = "";
        public decimal Traco { get; set; }
        public string CodTec { get; set; } = "";
        public int? CodFormulacao { get; set; }
    }

    public class CondicaoPagamento
    {
        public int CodCondPag { get; set; }
        public string Descricao { get; set; } = "";
        public int NParcelas { get; set; }
        public int Dias1 { get; set; }
        public int Dias2 { get; set; }
        public int Dias3 { get; set; }
        public int Dias4 { get; set; }
        public int Dias5 { get; set; }
        public int Dias6 { get; set; }
    }

    public class CepItem
    {
        public int Id { get; set; }
        public int? RegConta { get; set; }
        public string TipoLog { get; set; } = "";
        public string Logradouro { get; set; } = "";
        public string Bairro { get; set; } = "";
        public string Cidade { get; set; } = "";
        public string Uf { get; set; } = "";
        public string Cep { get; set; } = "";

        public string EnderecoCompleto => string.IsNullOrWhiteSpace(TipoLog) ? Logradouro : $"{TipoLog} {Logradouro}".Trim();
    }

    public class Funcionario
    {
        public int CodFunc { get; set; }
        public string Nome { get; set; } = "";
        public string Cpf { get; set; } = "";
        public string Rg { get; set; } = "";
        public string OrgaoEmissor { get; set; } = "";
        public DateTime? DataEmissao { get; set; }
        public string UfEmissor { get; set; } = "";
        public string TipoLogradouro { get; set; } = "";
        public string EndResid { get; set; } = "";
        public string Numero { get; set; } = "";
        public string Comp { get; set; } = "";
        public string Bairro { get; set; } = "";
        public string Cep { get; set; } = "";
        public string Cidade { get; set; } = "";
        public string Uf { get; set; } = "";
        public string Email { get; set; } = "";
        public string Tel { get; set; } = "";
        public string Celular { get; set; } = "";
        public DateTime? DataAdmissao { get; set; }
        public DateTime? DataDemissao { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string TipoFunc { get; set; } = "";
        public string Comissionado { get; set; } = "NAO";
        public decimal Comissao { get; set; }
        public string NumCtps { get; set; } = "";
        public string SerieCtps { get; set; } = "";
        public string NumPis { get; set; } = "";
        public string ObsFunc { get; set; } = "";
        public string Setor { get; set; } = "";
        public string Funcao { get; set; } = "";
        public string Atividade { get; set; } = "";
        public string HorasTrabalhadas { get; set; } = "";
        public decimal SalHora { get; set; }
        public string Chapa { get; set; } = "";
        public string Ativo { get; set; } = "ATIVO";
        public string Posicao { get; set; } = "";
        public int SalFamilia { get; set; }
        public string Conta01 { get; set; } = "";
        public string Conta02 { get; set; } = "";
        public string ValeTransporte { get; set; } = "N";
        public string FiliadoSindicato { get; set; } = "N";
        public decimal ValorSindicato { get; set; }
        public string Status { get; set; } = "";
        public string FilhoDe { get; set; } = "";
        public string Nacionalidade { get; set; } = "";
        public string GrauEscolaridade { get; set; } = "";
    }

    public class FuncionarioDependente
    {
        public int CodDependente { get; set; }
        public int CodFunc { get; set; }
        public string Nome { get; set; } = "";
        public DateTime? DataNasc { get; set; }
        public string Sexo { get; set; } = "";
    }

    public class FuncionarioEspecialidade
    {
        public int Codigo { get; set; }
        public int CodFunc { get; set; }
        public string Descricao { get; set; } = "";
    }

    public class FuncionarioOcorrencia
    {
        public int Codigo { get; set; }
        public int CodFunc { get; set; }
        public DateTime? Data { get; set; }
        public string Tipo { get; set; } = "";
        public string Descricao { get; set; } = "";
    }

    public class FuncaoCargo
    {
        public int CodFuncao { get; set; }
        public string CodigoFuncao { get; set; } = "";
        public string Descricao { get; set; } = "";
        public decimal ValorHora { get; set; }
        public string Obs { get; set; } = "";

        public override string ToString() => Descricao;
    }

    public class SetorEmpresa
    {
        public int CodSetor { get; set; }
        public string CodigoSetor { get; set; } = "";
        public string Descricao { get; set; } = "";
        public string Obs { get; set; } = "";

        public override string ToString() => Descricao;
    }
}
