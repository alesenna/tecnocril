using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmCores : Form
    {
        private readonly CorRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private CorProduto _selecionado;

        public FrmCores()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new CorRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmCores_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvDados, lista);
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                        if (r.DataBoundItem is CorProduto c && c.CodCor == selId.Value)
                        {
                            r.Selected = true; dgvDados.CurrentCell = r.Cells[0]; Preencher(c); return;
                        }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar cores: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is CorProduto c) Preencher(c);
        }

        private void Preencher(CorProduto c)
        {
            _selecionado = c;
            txtCodigo.Text = c.CodCor > 0 ? c.CodCor.ToString() : "(novo)";
            txtNome.Text = c.Nome;
            txtCodTec.Text = c.CodTec;
            txtConstru.Text = c.Constru;
            txtEndRef.Text = c.EndRefere;
            numTraco.Value = Math.Min(numTraco.Maximum, Math.Max(0, c.Traco));
            numCodForm.Value = c.CodFormulacao.HasValue ? Math.Max(0, c.CodFormulacao.Value) : 0;
            txtFormula.Text = UiHelpers.LimparRtf(c.Formula);
            txtDesc.Text = UiHelpers.LimparRtf(c.Descricao);
            btnExcluir.Enabled = c.CodCor > 0;
        }

        private void Limpar() { _selecionado = new CorProduto(); Preencher(_selecionado); txtNome.Focus(); }
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome da cor.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var c = _selecionado ?? new CorProduto();
            c.Nome = txtNome.Text.Trim();
            c.CodTec = txtCodTec.Text.Trim();
            c.Constru = txtConstru.Text.Trim();
            c.EndRefere = txtEndRef.Text.Trim();
            c.Traco = numTraco.Value;
            c.CodFormulacao = numCodForm.Value > 0 ? (int)numCodForm.Value : (int?)null;
            c.Formula = txtFormula.Text.Trim();
            c.Descricao = txtDesc.Text.Trim();

            btnSalvar.Enabled = false;
            try
            {
                if (c.CodCor == 0) c.CodCor = await _repo.InserirAsync(c);
                else await _repo.AtualizarAsync(c);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "COR_SALVA", $"{c.CodCor} - {c.Nome}");
                MessageBox.Show("Cor salva com sucesso.", "Cores", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(c.CodCor);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar cor: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodCor == 0) return;
            if (MessageBox.Show($"Excluir cor '{_selecionado.Nome}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodCor);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "COR_EXCLUIDA", _selecionado.Nome);
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
