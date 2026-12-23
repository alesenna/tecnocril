using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class PerfilAcesso
    {
        public int CodNivel { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public bool Cadastro { get; set; }
        public bool Proposta { get; set; }
        public bool CReceber { get; set; }
        public bool CPagar { get; set; }
        public bool Utilitario { get; set; }
        public bool Produtividade { get; set; }
        public bool Estoque { get; set; }
        public bool Consumo { get; set; }
        public bool Formulacao { get; set; }
        public bool Financeiro { get; set; }
        public bool Folha { get; set; }

        public override string ToString() => Descricao;
    }

    public sealed class Usuario
    {
        public int CodAcesso { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string NivelDescricao { get; set; } = string.Empty;
        public int? CodNivel { get; set; }
        public PerfilAcesso Perfil { get; set; }
    }

    public sealed class LogSistema
    {
        public long Id { get; set; }
        public DateTime DataHora { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Modulo { get; set; } = string.Empty;
        public string Acao { get; set; } = string.Empty;
        public string Detalhes { get; set; } = string.Empty;
    }
}
