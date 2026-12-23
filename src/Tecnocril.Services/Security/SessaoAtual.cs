using Tecnocril.Domain.Entities;
using Tecnocril.Domain.Enums;

namespace Tecnocril.Services.Security
{
    public static class SessaoAtual
    {
        public static Usuario Usuario { get; private set; }

        public static bool EstaLogado => Usuario != null;
        public static string Login => Usuario?.Login ?? string.Empty;
        public static string PerfilDescricao => Usuario?.Perfil?.Descricao ?? Usuario?.NivelDescricao ?? string.Empty;

        public static bool IsMaster
        {
            get
            {
                string p = PerfilDescricao.ToUpperInvariant();
                return p.Contains("NÍVEL 0") || p.Contains("NIVEL 0") || p.Contains("TOTAL") || p.Contains("MASTER");
            }
        }

        public static void Iniciar(Usuario usuario) => Usuario = usuario;
        public static void Encerrar() => Usuario = null;

        public static bool PodeAcessar(ModuloSistema modulo)
        {
            if (IsMaster) return true;
            var p = Usuario?.Perfil;
            if (p == null) return false;
            switch (modulo)
            {
                case ModuloSistema.Cadastro: return p.Cadastro;
                case ModuloSistema.Proposta: return p.Proposta;
                case ModuloSistema.CReceber: return p.CReceber;
                case ModuloSistema.CPagar: return p.CPagar;
                case ModuloSistema.Utilitario: return p.Utilitario;
                case ModuloSistema.Produtividade: return p.Produtividade;
                case ModuloSistema.Estoque: return p.Estoque;
                case ModuloSistema.Consumo: return p.Consumo;
                case ModuloSistema.Formulacao: return p.Formulacao;
                case ModuloSistema.Financeiro: return p.Financeiro;
                case ModuloSistema.Folha: return p.Folha;
                default: return false;
            }
        }
    }
}
