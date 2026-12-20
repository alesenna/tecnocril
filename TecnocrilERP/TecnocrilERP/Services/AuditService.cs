using TecnocrilERP.Repositories;

namespace TecnocrilERP.Services
{
    public static class AuditService
    {
        private static readonly SegurancaRepository Repo = new SegurancaRepository();

        public static void Registrar(string modulo, string acao, string detalhes = null)
        {
            Repo.RegistrarAudit(SessaoAtual.NomeUsuario, modulo, acao, detalhes);
        }
    }
}
