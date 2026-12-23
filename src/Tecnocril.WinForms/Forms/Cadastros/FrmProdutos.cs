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

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmProdutos : Form
    {
        private sealed class CorLookupItem
        {
            public int CodCor { get; set; }
            public string Nome { get; set; } = string.Empty;
            public string Exibicao => CodCor <= 0 ? "(Nenhuma)" : $"{CodCor} - {Nome}";
            public override string ToString() => Exibicao;
        }

        private sealed class FormulacaoLookupItem
        {
            public int CodFormulacao { get; set; }
            public string Descricao { get; set; } = string.Empty;
            public string Exibicao => CodFormulacao <= 0 ? "(Nenhuma)" : $"{CodFormulacao} - {Descricao}";
            public override string ToString() => Exibicao;
        }

        private readonly ProdutoRepository _repo;
        private readonly CorRepository _corRepo;
        private readonly FormulacaoRepository _formRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Produto> _produtos = new List<Produto>();
        private List<CorLookupItem> _coresLookup = new List<CorLookupItem>();
        private List<FormulacaoLookupItem> _formsLookup = new List<FormulacaoLookupItem>();
        private Produto _selecionado;
        private bool _preenchendo;

        public FrmProdutos()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new ProdutoRepository(factory);
            _corRepo = new CorRepository(factory);
            _formRepo = new FormulacaoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmProdutos_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarLookupsAsync();
            await CarregarAsync();
        }

        private async Task CarregarLookupsAsync()
        {
            try
            {
                var cores = await _corRepo.ListarAsync();
                _coresLookup = new List<CorLookupItem> { new CorLookupItem { CodCor = 0, Nome = "" } };
                _coresLookup.AddRange(cores.Select(c => new CorLookupItem { CodCor = c.CodCor, Nome = c.Nome ?? string.Empty }));
                cboCor.DisplayMember = nameof(CorLookupItem.Exibicao);
                cboCor.ValueMember = nameof(CorLookupItem.CodCor);
                cboCor.DataSource = _coresLookup;

                var forms = await _formRepo.ListarAsync(limit: 5000);
                _formsLookup = new List<FormulacaoLookupItem> { new FormulacaoLookupItem { CodFormulacao = 0, Descricao = "" } };
                _formsLookup.AddRange(forms
                    .OrderBy(f => f.DescricaoProduto)
                    .ThenBy(f => f.CodFormulacao)
                    .Select(f => new FormulacaoLookupItem
                    {
                        CodFormulacao = f.CodFormulacao,
                        Descricao = string.IsNullOrWhiteSpace(f.DescricaoProduto) ? "(Sem descrição)" : f.DescricaoProduto.Trim()
                    }));
                cboFormulacao.DisplayMember = nameof(FormulacaoLookupItem.Exibicao);
                cboFormulacao.ValueMember = nameof(FormulacaoLookupItem.CodFormulacao);
                cboFormulacao.DataSource = _formsLookup;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Aviso ao carregar listas de Cores/Formulações: {ex.Message}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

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

        private void CboCor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_preenchendo) return;
            if (cboCor.SelectedItem is CorLookupItem cor && cor.CodCor > 0)
                txtCor.Text = cor.Nome;
        }

        private async Task PreencherAsync(Produto p)
        {
            _preenchendo = true;
            try
            {
                _selecionado = p;
                txtCodigo.Text = p.CodigoMat > 0 ? p.CodigoMat.ToString() : "(novo)";
                txtMaterial.Text = p.Material;

                // Seleciona Cor no combobox pesquisável (por código ou nome)
                SelecionarCorNoCombo(p.CodCor, p.Cor);
                txtCor.Text = p.Cor;
                txtCartela.Text = p.Cartela;

                numPreco.Value = Math.Min(numPreco.Maximum, Math.Max(0, p.Preco));
                numKgrM2.Value = Math.Min(numKgrM2.Maximum, Math.Max(0, p.KgrM2));
                numMetros.Value = Math.Min(numMetros.Maximum, Math.Max(0, p.Metros));
                numDiaHomem.Value = Math.Min(numDiaHomem.Maximum, Math.Max(0, p.DiaHomem));
                txtBolTec.Text = p.BolTecnico;
                txtFaixa.Text = p.Faixa;

                // Seleciona Formulação no combobox pesquisável
                SelecionarFormulacaoNoCombo(p.CodFormulacao);

                chkAtivo.Checked = !string.Equals(p.Ativo, "NAO", StringComparison.OrdinalIgnoreCase);
                btnExcluir.Enabled = p.CodigoMat > 0;
            }
            finally
            {
                _preenchendo = false;
            }

            if (p.CodigoMat > 0)
                UiHelpers.BindSortableGrid(dgvAssociados, await _repo.ListarAssociadosAsync(p.CodigoMat));
            else
                UiHelpers.BindSortableGrid(dgvAssociados, Array.Empty<ProdutoAssociado>());
        }

        private void SelecionarCorNoCombo(string codCorTexto, string nomeCor)
        {
            string codTrim = (codCorTexto ?? string.Empty).Trim();
            if (int.TryParse(codTrim, out int codInt) && codInt > 0)
            {
                var found = _coresLookup.FirstOrDefault(x => x.CodCor == codInt);
                if (found != null) { cboCor.SelectedItem = found; return; }
            }
            if (!string.IsNullOrWhiteSpace(nomeCor))
            {
                var foundNome = _coresLookup.FirstOrDefault(x => x.CodCor > 0 && string.Equals(x.Nome.Trim(), nomeCor.Trim(), StringComparison.OrdinalIgnoreCase));
                if (foundNome != null) { cboCor.SelectedItem = foundNome; return; }
            }
            if (!string.IsNullOrWhiteSpace(codTrim))
            {
                cboCor.SelectedIndex = -1;
                cboCor.Text = codTrim;
            }
            else if (_coresLookup.Count > 0)
            {
                cboCor.SelectedIndex = 0;
            }
        }

        private void SelecionarFormulacaoNoCombo(int? codFormulacao)
        {
            if (codFormulacao.HasValue && codFormulacao.Value > 0)
            {
                var found = _formsLookup.FirstOrDefault(x => x.CodFormulacao == codFormulacao.Value);
                if (found != null)
                {
                    cboFormulacao.SelectedItem = found;
                    return;
                }
                cboFormulacao.SelectedIndex = -1;
                cboFormulacao.Text = $"{codFormulacao.Value} - (Formulação não encontrada)";
            }
            else if (_formsLookup.Count > 0)
            {
                cboFormulacao.SelectedIndex = 0;
            }
        }

        private (string CodCor, string NomeCor) ResolverCorSelecionada()
        {
            if (cboCor.SelectedItem is CorLookupItem item)
            {
                if (item.CodCor <= 0) return (string.Empty, txtCor.Text.Trim());
                string nome = string.IsNullOrWhiteSpace(txtCor.Text) ? item.Nome : txtCor.Text.Trim();
                return (item.CodCor.ToString(), nome);
            }

            string txt = (cboCor.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(txt) || txt == "(Nenhuma)")
                return (string.Empty, txtCor.Text.Trim());

            // Aceita texto digitado no formato "123 - BRANCO" ou "123" ou nome da cor
            var byText = _coresLookup.FirstOrDefault(x => x.CodCor > 0 &&
                (string.Equals(x.Exibicao, txt, StringComparison.OrdinalIgnoreCase)
                 || string.Equals(x.Nome, txt, StringComparison.OrdinalIgnoreCase)
                 || string.Equals(x.CodCor.ToString(), txt, StringComparison.OrdinalIgnoreCase)));
            if (byText != null)
                return (byText.CodCor.ToString(), string.IsNullOrWhiteSpace(txtCor.Text) ? byText.Nome : txtCor.Text.Trim());

            int dash = txt.IndexOf('-');
            if (dash > 0 && int.TryParse(txt.Substring(0, dash).Trim(), out int parsedCod) && parsedCod > 0)
                return (parsedCod.ToString(), txtCor.Text.Trim());

            return (txt, txtCor.Text.Trim());
        }

        private int? ResolverFormulacaoSelecionada()
        {
            if (cboFormulacao.SelectedItem is FormulacaoLookupItem item)
                return item.CodFormulacao > 0 ? item.CodFormulacao : (int?)null;

            string txt = (cboFormulacao.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(txt) || txt == "(Nenhuma)")
                return null;

            var byText = _formsLookup.FirstOrDefault(x => x.CodFormulacao > 0 &&
                (string.Equals(x.Exibicao, txt, StringComparison.OrdinalIgnoreCase)
                 || string.Equals(x.Descricao, txt, StringComparison.OrdinalIgnoreCase)
                 || string.Equals(x.CodFormulacao.ToString(), txt, StringComparison.OrdinalIgnoreCase)));
            if (byText != null) return byText.CodFormulacao;

            int dash = txt.IndexOf('-');
            string prefix = dash > 0 ? txt.Substring(0, dash).Trim() : txt;
            if (int.TryParse(prefix, out int cod) && cod > 0)
                return cod;

            return null;
        }

        private void Limpar()
        {
            _selecionado = new Produto { Ativo = "SIM", Faixa = "N" };
            _ = PreencherAsync(_selecionado);
            txtMaterial.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaterial.Text)) { MessageBox.Show("Informe a descrição do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var p = _selecionado ?? new Produto();
            var (codCor, nomeCor) = ResolverCorSelecionada();

            p.Material = txtMaterial.Text.Trim();
            p.CodCor = codCor;
            p.Cor = nomeCor;
            p.Cartela = txtCartela.Text.Trim();
            p.Preco = numPreco.Value;
            p.KgrM2 = numKgrM2.Value;
            p.Metros = numMetros.Value;
            p.DiaHomem = numDiaHomem.Value;
            p.BolTecnico = txtBolTec.Text.Trim();
            p.Faixa = string.IsNullOrWhiteSpace(txtFaixa.Text) ? "N" : txtFaixa.Text.Trim().ToUpperInvariant();
            p.CodFormulacao = ResolverFormulacaoSelecionada();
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
