using System;

namespace TecnocrilERP.Models
{
    public class NivelAcesso
    {
        public int CodNivel { get; set; }
        public string Descricao { get; set; } = "";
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

    public class UsuarioSistema
    {
        public int CodAcesso { get; set; }
        public string Usuario { get; set; } = "";
        public string Senha { get; set; } = "";
        public string Nivel { get; set; } = "";
        public int? CodNivel { get; set; }
    }

    public class AuditLogItem
    {
        public long Id { get; set; }
        public DateTime DataHora { get; set; }
        public string Usuario { get; set; } = "";
        public string Modulo { get; set; } = "";
        public string Acao { get; set; } = "";
        public string Detalhes { get; set; } = "";
    }
}
