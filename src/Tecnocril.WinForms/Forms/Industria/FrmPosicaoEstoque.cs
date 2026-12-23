using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Industria
{
    public partial class FrmPosicaoEstoque : Form
    {
        private readonly MateriaPrimaRepository _repo;
        private List<MateriaPrima> _listaMp = new List<MateriaPrima>();
        private List<ProdutoProntoEstoque> _listaProntos = new List<ProdutoProntoEstoque>();
        private int _indiceFicha = -1;
        private int? _filtroCodForn;
        private bool _somenteEstoqueBaixo;
        private string _tituloRelatorioMp = "RELATÓRIO DE POSIÇÃO DE ESTOQUE";

        public bool ModoSelecao { get; set; }
        public MateriaPrima MateriaPrimaSelecionada { get; private set; }

        public FrmPosicaoEstoque()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            _repo = new MateriaPrimaRepository(new DbConnectionFactory());
        }

        private async void FrmPosicaoEstoque_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarMpAsync();
        }

        private async Task CarregarMpAsync()
        {
            try
            {
                _listaMp = await _repo.ListarAsync(
                    filtroDescricao: txtNomeMp.Text,
                    codFornecedor: _filtroCodForn,
                    somenteEstoqueBaixo: _somenteEstoqueBaixo,
                    ordenarPorFornecedor: chkOrdenarForn.Checked);

                UiHelpers.BindSortableGrid(dgvMp, _listaMp);
                ConfigurarColunasMp();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar posição de estoque: {ex.Message}", "Posição do Estoque", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColunasMp()
        {
            if (dgvMp.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgvMp.Columns) c.Visible = false;

            ShowCol(dgvMp, nameof(MateriaPrima.CodMateriaPrima), "Cód.", 55);
            ShowCol(dgvMp, nameof(MateriaPrima.Descricao), "Descrição", 240);
            ShowCol(dgvMp, nameof(MateriaPrima.Comprar), "Comprar", 64);
            ShowCol(dgvMp, nameof(MateriaPrima.Estoque), "Estoque", 90, "N4", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvMp, nameof(MateriaPrima.Unidade), "Unid.", 55);
            ShowCol(dgvMp, nameof(MateriaPrima.EstoqueMinimo), "Est. Mínimo", 90, "N4", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvMp, nameof(MateriaPrima.NomeFornecedor), "Fornecedor", 200);
            ShowCol(dgvMp, nameof(MateriaPrima.Preco), "Preço", 85, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvMp, nameof(MateriaPrima.CondPgto), "Cond. Pgto", 95);

            if (dgvMp.Columns.Contains(nameof(MateriaPrima.Estoque)))
                dgvMp.Columns[nameof(MateriaPrima.Estoque)].DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
        }

        private MateriaPrima ObterMpSelecionada() => dgvMp.CurrentRow?.DataBoundItem as MateriaPrima;

        private async void TxtNomeMp_TextChanged(object sender, EventArgs e)
        {
            if (chkOrdenarForn.Checked) chkOrdenarForn.Checked = false;
            await CarregarMpAsync();
        }

        private void TxtNomeMp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.Handled = true; dgvMp.Focus(); }
        }

        private async void ChkOrdenarForn_CheckedChanged(object sender, EventArgs e) => await CarregarMpAsync();

        private async void BtnFiltrarForn_Click(object sender, EventArgs e)
        {
            var mp = ObterMpSelecionada();
            if (mp == null || !mp.CodFornecedor.HasValue)
            {
                MessageBox.Show("Selecione uma matéria-prima com fornecedor vinculado.", "Posição do Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _filtroCodForn = mp.CodFornecedor.Value;
            _somenteEstoqueBaixo = false;
            _tituloRelatorioMp = $"RELATÓRIO DE POSIÇÃO DE ESTOQUE POR FORNECEDOR: {mp.NomeFornecedor}";
            await CarregarMpAsync();
        }

        private async void BtnTirarFiltro_Click(object sender, EventArgs e)
        {
            _filtroCodForn = null;
            _somenteEstoqueBaixo = false;
            txtNomeMp.Clear();
            _tituloRelatorioMp = "RELATÓRIO DE POSIÇÃO DE ESTOQUE";
            await CarregarMpAsync();
        }

        private async void BtnEstoqueBaixo_Click(object sender, EventArgs e)
        {
            _filtroCodForn = null;
            _somenteEstoqueBaixo = true;
            _tituloRelatorioMp = "RELATÓRIO DE POSIÇÃO DE ESTOQUE — ABAIXO DO MÍNIMO";
            await CarregarMpAsync();
        }

        private async void BtnEstoqueBaixoForn_Click(object sender, EventArgs e)
        {
            var mp = ObterMpSelecionada();
            if (mp == null || !mp.CodFornecedor.HasValue)
            {
                MessageBox.Show("Selecione uma matéria-prima com fornecedor para filtrar estoque baixo por fornecedor.", "Posição do Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _filtroCodForn = mp.CodFornecedor.Value;
            _somenteEstoqueBaixo = true;
            _tituloRelatorioMp = $"ESTOQUE ABAIXO DO MÍNIMO — FORNECEDOR: {mp.NomeFornecedor}";
            await CarregarMpAsync();
        }

        private void BtnImprimirMp_Click(object sender, EventArgs e)
        {
            if (_listaMp.Count == 0) { MessageBox.Show("Nenhum item para imprimir.", "Posição do Estoque", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            RelatorioIndustriaHelper.AbrirPosicaoEstoqueMp(this, _tituloRelatorioMp, _listaMp);
        }

        private void DgvMp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ConfirmarSelecaoOuFicha();
        }

        private void DgvMp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.Handled = true; ConfirmarSelecaoOuFicha(); }
        }

        private void ConfirmarSelecaoOuFicha()
        {
            var mp = ObterMpSelecionada();
            if (mp == null) return;
            if (ModoSelecao)
            {
                MateriaPrimaSelecionada = mp;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            _indiceFicha = _listaMp.FindIndex(x => x.CodMateriaPrima == mp.CodMateriaPrima);
            tabMain.SelectedTab = tabFichaMp;
        }

        private async void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabFichaMp)
            {
                if (_indiceFicha < 0 && _listaMp.Count > 0) _indiceFicha = 0;
                await CarregarFichaAtualAsync();
            }
            else if (tabMain.SelectedTab == tabProntos)
            {
                await CarregarProntosAsync();
            }
        }

        private async Task CarregarFichaAtualAsync()
        {
            if (_listaMp.Count == 0 || _indiceFicha < 0 || _indiceFicha >= _listaMp.Count) return;
            var mp = _listaMp[_indiceFicha];
            txtFichaDesc.Text = mp.Descricao ?? string.Empty;
            txtFichaUnid.Text = mp.Unidade ?? string.Empty;
            txtFichaForn.Text = mp.NomeFornecedor ?? string.Empty;
            txtFichaEst.Text = mp.Estoque.ToString("N4");

            try
            {
                bool arq = chkIncluirArqFicha.Checked;
                var saidas = await _repo.ListarSaidasOfMateriaPrimaAsync(mp.CodMateriaPrima, arq);
                var entMan = await _repo.ListarEntradasManuaisMateriaPrimaAsync(mp.CodMateriaPrima);
                var entComp = await _repo.ListarEntradasComprasMateriaPrimaAsync(mp.CodMateriaPrima);

                UiHelpers.BindSortableGrid(dgvSaidaOf, saidas);
                UiHelpers.BindSortableGrid(dgvEntManual, entMan);
                UiHelpers.BindSortableGrid(dgvEntCompra, entComp);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar ficha da matéria-prima: {ex.Message}", "Ficha de Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void TxtBuscaFicha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            string termo = txtBuscaFicha.Text.Trim();
            if (string.IsNullOrEmpty(termo)) return;
            int idx = _listaMp.FindIndex(x => (x.Descricao ?? string.Empty).IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0);
            if (idx >= 0) { _indiceFicha = idx; await CarregarFichaAtualAsync(); }
            else MessageBox.Show("Matéria-prima não encontrada na lista atual.", "Ficha de Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnFichaAnt_Click(object sender, EventArgs e)
        {
            if (_indiceFicha > 0) { _indiceFicha--; await CarregarFichaAtualAsync(); }
        }

        private async void BtnFichaProx_Click(object sender, EventArgs e)
        {
            if (_indiceFicha < _listaMp.Count - 1) { _indiceFicha++; await CarregarFichaAtualAsync(); }
        }

        private async void ChkIncluirArqFicha_CheckedChanged(object sender, EventArgs e) => await CarregarFichaAtualAsync();

        // ===== ABA 3: PRODUTOS PRONTOS =====
        private async Task CarregarProntosAsync()
        {
            try
            {
                _listaProntos = await _repo.ListarProdutosProntosAsync(rbOrdCor.Checked);
                UiHelpers.BindSortableGrid(dgvProntos, _listaProntos);
                if (dgvProntos.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvProntos.Columns) c.Visible = false;
                    ShowCol(dgvProntos, nameof(ProdutoProntoEstoque.Estoque), "Estoque", 100, "N4", DataGridViewContentAlignment.MiddleRight);
                    ShowCol(dgvProntos, nameof(ProdutoProntoEstoque.Unidade), "Unid.", 65);
                    ShowCol(dgvProntos, nameof(ProdutoProntoEstoque.Descricao), "Descrição", 340);
                    ShowCol(dgvProntos, nameof(ProdutoProntoEstoque.Cor), "Cor", 200);
                }
                await CarregarMovProntoSelecionadoAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar produtos prontos: {ex.Message}", "Produtos Prontos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CarregarMovProntoSelecionadoAsync()
        {
            var prod = dgvProntos.CurrentRow?.DataBoundItem as ProdutoProntoEstoque;
            if (prod == null)
            {
                dgvSaidaTransf.DataSource = null;
                dgvEntradaOfPronto.DataSource = null;
                return;
            }
            bool arq = chkIncluirArqProntos.Checked;
            var saidas = await _repo.ListarSaidasProdutoProntoAsync(prod.CodMaterial, prod.CodCor, arq);
            var entradas = await _repo.ListarEntradasOfProdutoProntoAsync(prod.CodMaterial, prod.CodCor, arq);
            UiHelpers.BindSortableGrid(dgvSaidaTransf, saidas);
            UiHelpers.BindSortableGrid(dgvEntradaOfPronto, entradas);
        }

        private async void OrdProntos_CheckedChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabProntos) await CarregarProntosAsync();
        }

        private async void ChkIncluirArqProntos_CheckedChanged(object sender, EventArgs e) => await CarregarMovProntoSelecionadoAsync();
        private async void DgvProntos_SelectionChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabProntos) await CarregarMovProntoSelecionadoAsync();
        }

        private void BtnImprimirProntos_Click(object sender, EventArgs e)
        {
            if (_listaProntos.Count == 0) { MessageBox.Show("Nenhum produto pronto para imprimir.", "Produtos Prontos", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            RelatorioIndustriaHelper.AbrirPosicaoEstoqueProdAcabado(this, _listaProntos);
        }

        private void FrmPosicaoEstoque_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }

        private static void ShowCol(DataGridView dgv, string name, string header, int fillWeight, string fmt = null, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            if (!dgv.Columns.Contains(name)) return;
            var c = dgv.Columns[name];
            c.Visible = true;
            c.HeaderText = header;
            c.FillWeight = fillWeight;
            c.DefaultCellStyle.Alignment = align;
            if (!string.IsNullOrEmpty(fmt)) c.DefaultCellStyle.Format = fmt;
        }
    }
}
