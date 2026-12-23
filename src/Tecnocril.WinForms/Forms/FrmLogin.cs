using System;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Services.Security;

namespace Tecnocril.WinForms.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioRepository _usuarioRepo;
        private int _tentativas;

        public FrmLogin()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode)
                return;

            _usuarioRepo = new UsuarioRepository(new DbConnectionFactory());
        }

        private async void BtnEntrar_Click(object sender, EventArgs e)
        {
            string login = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(senha))
            {
                lblErro.Text = "Informe usuário e senha para entrar no sistema.";
                txtUsuario.Focus();
                return;
            }

            btnEntrar.Enabled = false;
            lblErro.Text = string.Empty;
            try
            {
                var u = await _usuarioRepo.BuscarPorLoginAsync(login);
                if (u == null)
                {
                    RegistrarFalha("Usuário não encontrado.");
                    return;
                }

                if (!PasswordHasher.Verify(senha, u.Senha, out bool needsRehash))
                {
                    await _usuarioRepo.GravarLogAsync(u.Login, "Segurança", "LOGIN_SENHA_INCORRETA");
                    RegistrarFalha("Senha incorreta.");
                    return;
                }

                if (needsRehash)
                {
                    try
                    {
                        string hash = PasswordHasher.Hash(senha);
                        await _usuarioRepo.AtualizarSenhaAsync(u.CodAcesso, hash);
                        u.Senha = hash;
                    }
                    catch { }
                }

                SessaoAtual.Iniciar(u);
                await _usuarioRepo.GravarLogAsync(u.Login, "Segurança", "LOGIN", $"Nível: {SessaoAtual.PerfilDescricao}");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblErro.Text = "Erro ao conectar ao MySQL. Verifique App.config.";
                MessageBox.Show($"Erro de conexão com o banco de dados:\n\n{ex.Message}", "Tecnocril — Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEntrar.Enabled = true;
            }
        }

        private void RegistrarFalha(string msg)
        {
            _tentativas++;
            lblErro.Text = $"{msg} (Tentativa {_tentativas}/3)";
            if (_tentativas >= 3)
            {
                MessageBox.Show("Número máximo de tentativas esgotado. O sistema será encerrado.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
            else
            {
                txtSenha.Clear();
                txtSenha.Focus();
            }
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
