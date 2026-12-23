using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Sistema
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioRepository _repo;
        private readonly PerfilAcessoRepository _perfilRepo;
        private List<PerfilAcesso> _perfis = new List<PerfilAcesso>();
        private Usuario _selecionado;

        public FrmUsuarios()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new UsuarioRepository(factory);
            _perfilRepo = new PerfilAcessoRepository(factory);
        }

        private async void FrmUsuarios_Load(object sender, EventArgs e)
        {
            _perfis = await _perfilRepo.ListarAsync();
            cboPerfil.DataSource = _perfis;
            cboPerfil.DisplayMember = "Descricao";
            cboPerfil.ValueMember = "CodNivel";
            await CarregarAsync();
        }

        private async Task CarregarAsync(int? selecionarId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvDados, lista);

                if (selecionarId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                    {
                        if (r.DataBoundItem is Usuario u && u.CodAcesso == selecionarId.Value)
                        {
                            r.Selected = true;
                            dgvDados.CurrentCell = r.Cells[0];
                            Preencher(u);
                            return;
                        }
                    }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar usuários: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is Usuario u) Preencher(u);
        }

        private void Preencher(Usuario u)
        {
            _selecionado = u;
            txtId.Text = u.CodAcesso > 0 ? u.CodAcesso.ToString() : "(novo)";
            txtLogin.Text = u.Login;
            txtSenha.Clear();
            if (u.CodNivel.HasValue)
            {
                var pf = _perfis.FirstOrDefault(p => p.CodNivel == u.CodNivel.Value);
                if (pf != null) cboPerfil.SelectedItem = pf;
            }
            btnExcluir.Enabled = u.CodAcesso > 0;
        }

        private void Limpar()
        {
            _selecionado = new Usuario();
            Preencher(_selecionado);
            txtLogin.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            if (string.IsNullOrEmpty(login)) { MessageBox.Show("Informe o login do usuário.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var perfil = cboPerfil.SelectedItem as PerfilAcesso;
            if (perfil == null) { MessageBox.Show("Selecione o nível de acesso.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var u = _selecionado ?? new Usuario();
            if (u.CodAcesso == 0 && string.IsNullOrEmpty(txtSenha.Text))
            {
                MessageBox.Show("Informe uma senha para o novo usuário.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            u.Login = login;
            u.CodNivel = perfil.CodNivel;
            u.NivelDescricao = perfil.Descricao;

            btnSalvar.Enabled = false;
            try
            {
                if (u.CodAcesso == 0)
                {
                    u.Senha = PasswordHasher.Hash(txtSenha.Text);
                    u.CodAcesso = await _repo.InserirAsync(u);
                    await _repo.GravarLogAsync(SessaoAtual.Login, "Sistema", "USUARIO_CRIADO", u.Login);
                }
                else
                {
                    bool altSenha = !string.IsNullOrEmpty(txtSenha.Text);
                    if (altSenha) u.Senha = PasswordHasher.Hash(txtSenha.Text);
                    await _repo.AtualizarAsync(u, altSenha);
                    await _repo.GravarLogAsync(SessaoAtual.Login, "Sistema", "USUARIO_ALTERADO", u.Login);
                }
                MessageBox.Show("Usuário salvo com sucesso.", "Usuários", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(u.CodAcesso);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar usuário: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodAcesso == 0) return;
            if (_selecionado.CodAcesso == SessaoAtual.Usuario?.CodAcesso)
            {
                MessageBox.Show("Não é possível excluir o usuário logado.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Excluir o usuário '{_selecionado.Login}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodAcesso);
                await _repo.GravarLogAsync(SessaoAtual.Login, "Sistema", "USUARIO_EXCLUIDO", _selecionado.Login);
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
