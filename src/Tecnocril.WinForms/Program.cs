using System;
using System.Windows.Forms;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Forms;

namespace Tecnocril.WinForms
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
                        return;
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
