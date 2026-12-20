using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Sistema
{
    public partial class FrmPerfis : Form
    {
        private readonly PerfilAcessoRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private PerfilAcesso _selecionado;

        public FrmPerfis()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new PerfilAcessoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmPerfis_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync();
                UiHelpers.BindSortableGrid(dgvDados, lista);
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                        if (r.DataBoundItem is PerfilAcesso p && p.CodNivel == selId.Value)
                        {
                            r.Selected = true;
                            dgvDados.CurrentCell = r.Cells[0];
                            Preencher(p);
                            return;
                        }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar perfis: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is PerfilAcesso p) Preencher(p);
        }

        private void Preencher(PerfilAcesso p)
        {
            _selecionado = p;
            txtId.Text = p.CodNivel > 0 ? p.CodNivel.ToString() : "(novo)";
            txtDescricao.Text = p.Descricao;
            chkCadastro.Checked = p.Cadastro;
            chkProposta.Checked = p.Proposta;
            chkFormulacao.Checked = p.Formulacao;
            chkEstoque.Checked = p.Estoque;
            chkConsumo.Checked = p.Consumo;
            chkProdutividade.Checked = p.Produtividade;
            chkCReceber.Checked = p.CReceber;
            chkCPagar.Checked = p.CPagar;
            chkFinanceiro.Checked = p.Financeiro;
            chkFolha.Checked = p.Folha;
            chkUtilitario.Checked = p.Utilitario;
            btnExcluir.Enabled = p.CodNivel > 0;
        }

        private void Limpar()
        {
            _selecionado = new PerfilAcesso();
            Preencher(_selecionado);
            txtDescricao.Focus();
        }

        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show("Informe a descrição do nível.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var p = _selecionado ?? new PerfilAcesso();
            p.Descricao = txtDescricao.Text.Trim();
            p.Cadastro = chkCadastro.Checked;
            p.Proposta = chkProposta.Checked;
            p.Formulacao = chkFormulacao.Checked;
            p.Estoque = chkEstoque.Checked;
            p.Consumo = chkConsumo.Checked;
            p.Produtividade = chkProdutividade.Checked;
            p.CReceber = chkCReceber.Checked;
            p.CPagar = chkCPagar.Checked;
            p.Financeiro = chkFinanceiro.Checked;
            p.Folha = chkFolha.Checked;
            p.Utilitario = chkUtilitario.Checked;

            btnSalvar.Enabled = false;
            try
            {
                if (p.CodNivel == 0) p.CodNivel = await _repo.InserirAsync(p);
                else await _repo.AtualizarAsync(p);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Sistema", "PERFIL_SALVO", p.Descricao);
                MessageBox.Show("Perfil salvo com sucesso.", "Perfis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(p.CodNivel);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar perfil: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodNivel == 0) return;
            if (MessageBox.Show($"Excluir o perfil '{_selecionado.Descricao}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodNivel);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Sistema", "PERFIL_EXCLUIDO", _selecionado.Descricao);
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir perfil: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
