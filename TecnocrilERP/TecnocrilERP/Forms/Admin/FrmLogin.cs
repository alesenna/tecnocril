using System;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Config;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmLogin : Form
    {
        private readonly AuthService _auth = new AuthService();
        private TextBox _txtUsuario;
        private TextBox _txtSenha;
        private Label _lblErro;
        private int _tentativas;

        public FrmLogin()
        {
            Text = "Tecnocril ERP — Acesso ao Sistema";
            Size = new Size(440, 410);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = AppTheme.CardBg;
            Font = AppTheme.FontBody;

            // Banner superior
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = AppTheme.SidebarBg,
                Padding = new Padding(24, 22, 24, 16)
            };
            var lblMarca = new Label
            {
                Text = "TECNOCRIL",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 18)
            };
            var lblSub = new Label
            {
                Text = "Sistema Administrativo — Indústria e Comércio de Tintas",
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.SidebarMuted,
                AutoSize = true,
                Location = new Point(26, 62)
            };
            pnlTop.Controls.AddRange(new Control[] { lblMarca, lblSub });

            var pnlBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 20, 30, 20) };

            var lblUser = new Label { Text = "Usuário", Font = AppTheme.FontBodyBold, ForeColor = AppTheme.TextPrimary, Location = new Point(30, 18), AutoSize = true };
            _txtUsuario = new TextBox { Location = new Point(30, 42), Width = 360, Font = new Font("Segoe UI", 10.5f) };

            var lblPass = new Label { Text = "Senha", Font = AppTheme.FontBodyBold, ForeColor = AppTheme.TextPrimary, Location = new Point(30, 82), AutoSize = true };
            _txtSenha = new TextBox { Location = new Point(30, 106), Width = 360, Font = new Font("Segoe UI", 10.5f), UseSystemPasswordChar = true };

            _lblErro = new Label
            {
                Location = new Point(30, 144),
                Size = new Size(360, 34),
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.Danger,
                Text = ""
            };

            var btnEntrar = AppTheme.CreateButton("Entrar", AppTheme.Primary, 170, 38);
            btnEntrar.Location = new Point(220, 184);
            btnEntrar.Click += (s, e) => TentarLogin();

            var btnSair = AppTheme.CreateSecondaryButton("Sair", 100, 38);
            btnSair.Location = new Point(110, 184);
            btnSair.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var lnkConfig = new LinkLabel
            {
                Text = $"Conexão MySQL: {AppSettings.Current.Server}/{AppSettings.Current.Database} (Configurar)",
                Location = new Point(30, 234),
                AutoSize = true,
                Font = AppTheme.FontSmall,
                LinkColor = AppTheme.Primary
            };
            lnkConfig.LinkClicked += (s, e) =>
            {
                using (var f = new FrmConfigConexao())
                {
                    if (f.ShowModalDialog(this) == DialogResult.OK)
                    {
                        lnkConfig.Text = $"Conexão MySQL: {AppSettings.Current.Server}/{AppSettings.Current.Database} (Configurar)";
                        _lblErro.Text = "";
                    }
                }
            };

            AcceptButton = btnEntrar;
            CancelButton = btnSair;

            pnlBody.Controls.AddRange(new Control[] { lblUser, _txtUsuario, lblPass, _txtSenha, _lblErro, btnSair, btnEntrar, lnkConfig });
            Controls.Add(pnlBody);
            Controls.Add(pnlTop);

            Shown += (s, e) => _txtUsuario.Focus();
        }

        private void TentarLogin()
        {
            _lblErro.Text = "";
            try
            {
                if (_auth.Autenticar(_txtUsuario.Text, _txtSenha.Text, out string msg))
                {
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                _tentativas++;
                _lblErro.Text = $"{msg} (Tentativa {_tentativas}/3)";
                if (_tentativas >= 3)
                {
                    UiHelpers.ShowWarning("Número máximo de tentativas esgotado. O sistema será encerrado.");
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
                else
                {
                    _txtSenha.Clear();
                    _txtSenha.Focus();
                }
            }
            catch (Exception ex)
            {
                _lblErro.Text = "Erro ao conectar no MySQL. Verifique a configuração de conexão.";
                UiHelpers.ShowError("Não foi possível conectar ao banco MySQL.", ex);
            }
        }
    }

    internal static class FormDialogExtensions
    {
        public static DialogResult ShowModalDialog(this Form form, IWin32Window owner) => form.ShowDialog(owner);
    }
}
