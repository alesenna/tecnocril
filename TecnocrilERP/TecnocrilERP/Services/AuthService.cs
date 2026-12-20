using TecnocrilERP.Models;
using TecnocrilERP.Repositories;

namespace TecnocrilERP.Services
{
    public class AuthService
    {
        private readonly SegurancaRepository _repo = new SegurancaRepository();

        public bool Autenticar(string usuario, string senha, out string mensagem)
        {
            mensagem = null;
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(senha))
            {
                mensagem = "Informe usuário e senha para entrar no sistema.";
                return false;
            }

            var u = _repo.BuscarUsuarioPorLogin(usuario);
            if (u == null)
            {
                mensagem = "Usuário não encontrado.";
                return false;
            }

            if (!PasswordHasher.Verify(senha, u.Senha, out bool needsRehash))
            {
                _repo.RegistrarAudit(u.Usuario, "Segurança", "Tentativa de login com senha incorreta");
                mensagem = "Senha incorreta.";
                return false;
            }

            // Upgrade transparente de senha legada do Paradox para PBKDF2-SHA256
            if (needsRehash)
            {
                try
                {
                    string novoHash = PasswordHasher.Hash(senha);
                    _repo.AtualizarSenha(u.CodAcesso, novoHash);
                    u.Senha = novoHash;
                }
                catch { /* ignora erro de upgrade se readonly */ }
            }

            NivelAcesso nivel = u.CodNivel.HasValue ? _repo.ObterNivel(u.CodNivel.Value) : null;
            SessaoAtual.Iniciar(u, nivel);
            _repo.RegistrarAudit(u.Usuario, "Segurança", "Login realizado", $"Nível: {SessaoAtual.NomeNivel}");
            return true;
        }
    }
}
