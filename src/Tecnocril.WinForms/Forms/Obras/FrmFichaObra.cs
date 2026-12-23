using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmFichaObra : Form
    {
        private readonly PedidoRepository _pedRepo;
        private readonly MedicaoRepository _medRepo;
        private readonly FaturamentoRepository _fatRepo;

        private Pedido _obraAtual;
        private List<Medicao> _medicoes = new List<Medicao>();
        private List<Faturamento> _faturas = new List<Faturamento>();

        public FrmFichaObra()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _pedRepo = new PedidoRepository(factory);
            _medRepo = new MedicaoRepository(factory);
            _fatRepo = new FaturamentoRepository(factory);
        }

        private async void FrmFichaObra_Load(object sender, EventArgs e) => await PesquisarAsync();

        private async Task PesquisarAsync()
        {
            try
            {
                var obras = await _pedRepo.ListarOrdensServicoAsync(
                    txtPesqPropN.Text, txtPesqObra.Text, txtPesqRazao.Text, "",
                    chkIncluirArquivo.Checked, 500);
                UiHelpers.BindSortableGrid(dgvObras, obras);
                lblTotalObras.Text = $"{obras.Count} obra(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar obras: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvObras_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvObras.CurrentRow?.DataBoundItem is Pedido p)
            {
                _obraAtual = p;
                lblObraSel.Text = $"Obra Selecionada: Prop. {p.PropN} | {p.RazaoSocial} — {p.Obra}";
                try
                {
                    _medicoes = await _medRepo.ListarPorPropostaAsync(p.Codigo);
                    UiHelpers.BindSortableGrid(dgvMedicoes, _medicoes);
                    if (_medicoes.Count == 0)
                    {
                        txtMedData.Clear(); txtMedNum.Clear();
                        UiHelpers.BindSortableGrid(dgvResumoMed, Array.Empty<MedicaoResumo>());
                    }

                    _faturas = await _fatRepo.ListarPorPropostaAsync(p.Codigo);
                    UiHelpers.BindSortableGrid(dgvFaturasDetalhes, _faturas);
                    UiHelpers.BindSortableGrid(dgvFaturasDup, _faturas);
                    if (_faturas.Count == 0)
                        UiHelpers.BindSortableGrid(dgvDuplicatas, Array.Empty<DuplicataReceber>());
                }
                catch { }
            }
        }

        private async void DgvMedicoes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicoes.CurrentRow?.DataBoundItem is Medicao m)
            {
                txtMedData.Text = m.Data.HasValue ? m.Data.Value.ToString("dd/MM/yyyy") : string.Empty;
                txtMedNum.Text = m.MedNumero?.ToString() ?? string.Empty;
                try
                {
                    var res = await _medRepo.ListarResumosAsync(m.Codigo);
                    UiHelpers.BindSortableGrid(dgvResumoMed, res);
                }
                catch { }
            }
        }

        private async void DgvFaturasDup_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFaturasDup.CurrentRow?.DataBoundItem is Faturamento f)
            {
                try
                {
                    var dups = await _fatRepo.ListarDuplicatasPorFaturaAsync(f.CodFatN);
                    UiHelpers.BindSortableGrid(dgvDuplicatas, dups);
                }
                catch { }
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();
        private async void Filtro_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarAsync(); dgvObras.Focus(); } }
        private void DgvObras_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) tabMain.SelectedTab = tabDetalhes; }
        private void DgvObras_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; tabMain.SelectedTab = tabDetalhes; } }

        private void BtnImprimirFicha_Click(object sender, EventArgs e)
        {
            if (_obraAtual == null)
            {
                MessageBox.Show("Selecione uma obra para imprimir a Ficha de Obra.", "Ficha de Obra", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioObrasHelper.AbrirFichaObra(this, _obraAtual, _medicoes, _faturas);
        }

        private void FrmFichaObra_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); }
        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
