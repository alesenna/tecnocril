using System;
using System.Windows.Forms;
using TecnocrilERP.Forms.Admin;
using TecnocrilERP.Services;

namespace TecnocrilERP
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool continuar = true;
            while (continuar)
            {
                SessaoAtual.Encerrar();
                using (var login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK || !SessaoAtual.EstaLogado)
                        break;
                }

                using (var principal = new FrmPrincipal())
                {
                    Application.Run(principal);
                    continuar = principal.SolicitarTrocaUsuario;
                }
            }
        }
    }
}
