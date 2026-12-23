using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmProdutos : Form
    {
        private readonly ProdutoRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private List<Produto> _produtos = new List<Produto>();
        private Produto _selecionado;

        public FrmProdutos()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new ProdutoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmProdutos_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                _produtos = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvDados, _produtos);
                cboMatAssoc.DataSource = new List<Produto>(_produtos);

                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                        if (r.DataBoundItem is Produto p && p.CodigoMat == selId.Value)
                        {
                            r.Selected = true; dgvDados.CurrentCell = r.Cells[0]; await PreencherAsync(p); return;
                        }
                }
                if (_produtos.Count > 0) await PreencherAsync(_produtos[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar produtos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is Produto p) await PreencherAsync(p);
        }

        private async Task PreencherAsync(Produto p)
        {
            _selecionado = p;
            txtCodigo.Text = p.CodigoMat > 0 ? p.CodigoMat.ToString() : "(novo)";
            txtMaterial.Text = p.Material;
            txtCodCor.Text = p.CodCor;
            txtCor.Text = p.Cor;
            txtCartela.Text = p.Cartela;
            numPreco.Value = Math.Min(numPreco.Maximum, Math.Max(0, p.Preco));
            numKgrM2.Value = Math.Min(numKgrM2.Maximum, Math.Max(0, p.KgrM2));
            numMetros.Value = Math.Min(numMetros.Maximum, Math.Max(0, p.Metros));
            numDiaHomem.Value = Math.Min(numDiaHomem.Maximum, Math.Max(0, p.DiaHomem));
            txtBolTec.Text = p.BolTecnico;
            txtFaixa.Text = p.Faixa;
            numCodForm.Value = p.CodFormulacao.HasValue ? Math.Max(0, p.CodFormulacao.Value) : 0;
            chkAtivo.Checked = !string.Equals(p.Ativo, "NAO", StringComparison.OrdinalIgnoreCase);
            btnExcluir.Enabled = p.CodigoMat > 0;

            if (p.CodigoMat > 0)
                UiHelpers.BindSortableGrid(dgvAssociados, await _repo.ListarAssociadosAsync(p.CodigoMat));
            else
                UiHelpers.BindSortableGrid(dgvAssociados, Array.Empty<ProdutoAssociado>());
        }

        private void Limpar()
        {
            _selecionado = new Produto { Ativo = "SIM" };
            _ = PreencherAsync(_selecionado);
            txtMaterial.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaterial.Text)) { MessageBox.Show("Informe a descrição do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var p = _selecionado ?? new Produto();
            p.Material = txtMaterial.Text.Trim();
            p.CodCor = txtCodCor.Text.Trim();
            p.Cor = txtCor.Text.Trim();
            p.Cartela = txtCartela.Text.Trim();
            p.Preco = numPreco.Value;
            p.KgrM2 = numKgrM2.Value;
            p.Metros = numMetros.Value;
            p.DiaHomem = numDiaHomem.Value;
            p.BolTecnico = txtBolTec.Text.Trim();
            p.Faixa = txtFaixa.Text.Trim();
            p.CodFormulacao = numCodForm.Value > 0 ? (int)numCodForm.Value : (int?)null;
            p.Ativo = chkAtivo.Checked ? "SIM" : "NAO";

            btnSalvar.Enabled = false;
            try
            {
                if (p.CodigoMat == 0) p.CodigoMat = await _repo.InserirAsync(p);
                else await _repo.AtualizarAsync(p);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "PRODUTO_SALVO", $"{p.CodigoMat} - {p.Material}");
                MessageBox.Show("Produto salvo com sucesso.", "Produtos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(p.CodigoMat);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar produto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodigoMat == 0) return;
            if (MessageBox.Show($"Excluir produto '{_selecionado.Material}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodigoMat);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "PRODUTO_EXCLUIDO", _selecionado.Material);
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnVincularAssoc_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodigoMat == 0)
            {
                MessageBox.Show("Salve o produto principal antes de vincular associados.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!(cboMatAssoc.SelectedItem is Produto mat)) return;
            try
            {
                await _repo.AdicionarAssociadoAsync(_selecionado.CodigoMat, mat.CodigoMat, numAssocKg.Value);
                UiHelpers.BindSortableGrid(dgvAssociados, await _repo.ListarAssociadosAsync(_selecionado.CodigoMat));
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao vincular: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnRemoverAssoc_Click(object sender, EventArgs e)
        {
            if (!(dgvAssociados.CurrentRow?.DataBoundItem is ProdutoAssociado a)) return;
            try
            {
                await _repo.RemoverAssociadoAsync(a.Codigo);
                UiHelpers.BindSortableGrid(dgvAssociados, await _repo.ListarAssociadosAsync(_selecionado.CodigoMat));
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao remover: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
