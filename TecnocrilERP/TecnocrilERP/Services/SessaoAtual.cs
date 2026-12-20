using TecnocrilERP.Models;

namespace TecnocrilERP.Services
{
    public static class SessaoAtual
    {
        public static UsuarioSistema Usuario { get; private set; }
        public static NivelAcesso Nivel { get; private set; }

        public static bool EstaLogado => Usuario != null;
        public static string NomeUsuario => Usuario?.Usuario ?? "";
        public static string NomeNivel => Nivel?.Descricao ?? Usuario?.Nivel ?? "";

        public static bool IsMaster =>
            NomeNivel.ToUpperInvariant().Contains("NÍVEL 0") ||
            NomeNivel.ToUpperInvariant().Contains("NIVEL 0") ||
            NomeNivel.ToUpperInvariant().Contains("TOTAL") ||
            NomeNivel.ToUpperInvariant().Contains("MASTER");

        public static void Iniciar(UsuarioSistema usuario, NivelAcesso nivel)
        {
            Usuario = usuario;
            Nivel = nivel ?? new NivelAcesso { Descricao = usuario?.Nivel ?? "" };
        }

        public static void Encerrar()
        {
            Usuario = null;
            Nivel = null;
        }

        public static bool PodeAcessar(string modulo)
        {
            if (IsMaster) return true;
            if (Nivel == null) return false;
            switch (modulo.ToUpperInvariant())
            {
                case "CADASTRO": return Nivel.Cadastro;
                case "PROPOSTA": return Nivel.Proposta;
                case "CRECEBER": return Nivel.CReceber;
                case "CPAGAR": return Nivel.CPagar;
                case "UTILITARIO": return Nivel.Utilitario;
                case "PRODUTIVIDADE": return Nivel.Produtividade;
                case "ESTOQUE": return Nivel.Estoque;
                case "CONSUMO": return Nivel.Consumo;
                case "FORMULACAO": return Nivel.Formulacao;
                case "FINANCEIRO": return Nivel.Financeiro;
                case "FOLHA": return Nivel.Folha;
                default: return false;
            }
        }
    }
}
