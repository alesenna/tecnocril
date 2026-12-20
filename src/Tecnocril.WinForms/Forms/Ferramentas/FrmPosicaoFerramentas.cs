using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    public partial class FrmPosicaoFerramentas : Form
    {
        private readonly FerramentaRepository _repo;
        private List<Ferramenta> _lista = new List<Ferramenta>();
        private string _marcaFiltrada = string.Empty;
        private int _indiceFicha = -1;

        public FrmPosicaoFerramentas()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            _repo = new FerramentaRepository(new DbConnectionFactory());
        }

        private async void FrmPosicaoFerramentas_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            try
            {
                _lista = await _repo.ListarFerramentasAsync(marcaExata: _marcaFiltrada, ordenarPorMarca: rbOrdMarca.Checked);
                UiHelpers.BindSortableGrid(dgvEstoque, _lista);
                if (dgvEstoque.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvEstoque.Columns) c.Visible = false;
                    ShowCol(dgvEstoque, nameof(Ferramenta.CodFerramenta), "Cód.", 60);
                    ShowCol(dgvEstoque, nameof(Ferramenta.Estoque), "Estoque", 90, "N2", DataGridViewContentAlignment.MiddleRight);
                    ShowCol(dgvEstoque, nameof(Ferramenta.Descricao), "Descrição", 300);
                    ShowCol(dgvEstoque, nameof(Ferramenta.Marca), "Marca", 160);
                    ShowCol(dgvEstoque, nameof(Ferramenta.Modelo), "Modelo", 160);
                    ShowCol(dgvEstoque, nameof(Ferramenta.Obra), "Obra", 55);
                    if (dgvEstoque.Columns.Contains(nameof(Ferramenta.Estoque)))
                        dgvEstoque.Columns[nameof(Ferramenta.Estoque)].DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar posição de ferramentas: {ex.Message}", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Filtro_Changed(object sender, EventArgs e) => await CarregarAsync();

        private async void BtnFiltrarMarca_Click(object sender, EventArgs e)
        {
            var f = dgvEstoque.CurrentRow?.DataBoundItem as Ferramenta;
            if (f == null || string.IsNullOrWhiteSpace(f.Marca))
            {
                MessageBox.Show("Selecione uma ferramenta com marca preenchida.", "Filtrar Marca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _marcaFiltrada = f.Marca;
            await CarregarAsync();
        }

        private async void BtnTirarFiltro_Click(object sender, EventArgs e)
        {
            _marcaFiltrada = string.Empty;
            await CarregarAsync();
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_lista.Count == 0) { MessageBox.Show("Nenhum item para imprimir.", "Posição Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string titulo = string.IsNullOrWhiteSpace(_marcaFiltrada)
                ? "RELATÓRIO DE POSIÇÃO DE ESTOQUE DE FERRAMENTAS"
                : $"POSIÇÃO DE ESTOQUE DE FERRAMENTAS — MARCA: {_marcaFiltrada}";
            RelatorioIndustriaHelper.AbrirPosicaoEstoqueFerramentas(this, titulo, _lista);
        }

        private void DgvEstoque_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dgvEstoque.CurrentRow?.DataBoundItem as Ferramenta;
            if (f == null) return;
            _indiceFicha = _lista.FindIndex(x => x.CodFerramenta == f.CodFerramenta);
            tabMain.SelectedTab = tabFicha;
        }

        private async void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabFicha)
            {
                if (_indiceFicha < 0 && _lista.Count > 0) _indiceFicha = 0;
                await CarregarFichaAsync();
            }
        }

        private async Task CarregarFichaAsync()
        {
            if (_lista.Count == 0 || _indiceFicha < 0 || _indiceFicha >= _lista.Count) return;
            var f = _lista[_indiceFicha];
            txtFichaDesc.Text = f.Descricao ?? string.Empty;
            txtFichaMarca.Text = f.Marca ?? string.Empty;
            txtFichaModelo.Text = f.Modelo ?? string.Empty;
            txtFichaEst.Text = f.Estoque.ToString("N2");

            UiHelpers.BindSortableGrid(dgvEntradas, await _repo.ListarFichaEntradasAsync(f.CodFerramenta));
            UiHelpers.BindSortableGrid(dgvSaidas, await _repo.ListarFichaSaidasAsync(f.CodFerramenta));
            UiHelpers.BindSortableGrid(dgvPerdas, await _repo.ListarFichaPerdasAsync(f.CodFerramenta));
        }

        private async void TxtBuscaFicha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            string termo = txtBuscaFicha.Text.Trim();
            int idx = _lista.FindIndex(x => (x.Descricao ?? "").IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0);
            if (idx >= 0) { _indiceFicha = idx; await CarregarFichaAsync(); }
        }

        private async void BtnAntFicha_Click(object sender, EventArgs e) { if (_indiceFicha > 0) { _indiceFicha--; await CarregarFichaAsync(); } }
        private async void BtnProxFicha_Click(object sender, EventArgs e) { if (_indiceFicha < _lista.Count - 1) { _indiceFicha++; await CarregarFichaAsync(); } }

        private static void ShowCol(DataGridView dgv, string name, string header, int weight, string fmt = null, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            if (!dgv.Columns.Contains(name)) return;
            var c = dgv.Columns[name];
            c.Visible = true;
            c.HeaderText = header;
            c.FillWeight = weight;
            c.DefaultCellStyle.Alignment = align;
            if (!string.IsNullOrEmpty(fmt)) c.DefaultCellStyle.Format = fmt;
        }
    }
}
