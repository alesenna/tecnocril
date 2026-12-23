using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmMedicoesObra : Form
    {
        private readonly PedidoRepository _pedRepo;
        private readonly MedicaoRepository _medRepo;

        private Pedido _obraAtual;
        private Medicao _medicaoAtual;
        private List<Medicao> _medicoesDaObra = new List<Medicao>();
        private List<MedicaoResumo> _resumos = new List<MedicaoResumo>();
        private List<MedicaoDetalhe> _detalhesMedicao = new List<MedicaoDetalhe>();
        private List<MedicaoDetalhe> _todosDetalhesObra = new List<MedicaoDetalhe>();

        public FrmMedicoesObra()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _pedRepo = new PedidoRepository(factory);
            _medRepo = new MedicaoRepository(factory);
        }

        private async void FrmMedicoesObra_Load(object sender, EventArgs e) => await PesquisarObrasAsync();

        private async Task PesquisarObrasAsync()
        {
            try
            {
                var lista = await _pedRepo.ListarOrdensServicoAsync(
                    txtPesqPropN.Text, txtPesqObra.Text, txtPesqRazao.Text, "",
                    chkIncluirArquivo.Checked, 500);
                UiHelpers.BindSortableGrid(dgvObras, lista);
                if (lista.Count == 0)
                    UiHelpers.BindSortableGrid(dgvMedicoesAba1, Array.Empty<Medicao>());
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
                lblPropPrevisao.Text = $"Previsões da Proposta Nº {p.PropN}";
                try
                {
                    _medicoesDaObra = await _medRepo.ListarPorPropostaAsync(p.Codigo);
                    UiHelpers.BindSortableGrid(dgvMedicoesAba1, _medicoesDaObra);
                    UiHelpers.BindSortableGrid(dgvMedicoesAba2, _medicoesDaObra);
                    UiHelpers.BindSortableGrid(dgvMedicoesAba3, _medicoesDaObra);

                    var prevs = await _pedRepo.ListarItensAsync(p.Codigo);
                    UiHelpers.BindSortableGrid(dgvPrevisoes, prevs);

                    if (_medicoesDaObra.Count == 0)
                    {
                        _medicaoAtual = null;
                        _resumos.Clear();
                        _detalhesMedicao.Clear();
                        UiHelpers.BindSortableGrid(dgvResumo, _resumos);
                        UiHelpers.BindSortableGrid(dgvDetalhes, _detalhesMedicao);
                        lblTotalAba2.Text = "0,0000 m²";
                    }
                }
                catch { }
            }
        }

        private async void DgvMedicoesAba2_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicoesAba2.CurrentRow?.DataBoundItem is Medicao m)
            {
                _medicaoAtual = m;
                try
                {
                    _resumos = await _medRepo.ListarResumosAsync(m.Codigo);
                    UiHelpers.BindSortableGrid(dgvResumo, _resumos);
                    dgvResumo.ReadOnly = true;

                    _detalhesMedicao = await _medRepo.ListarDetalhesAsync(m.Codigo);
                    rbDetTodos.Checked = true;
                    AplicarFiltroAba2();
                }
                catch { }
            }
        }

        // --- Aba 2: Resumo / Acumulado / Previsão ---
        private void BtnAlterarAcum_Click(object sender, EventArgs e)
        {
            if (_medicaoAtual == null) return;
            dgvResumo.ReadOnly = false;
            foreach (DataGridViewColumn c in dgvResumo.Columns)
                c.ReadOnly = c.DataPropertyName != "Acumulado" && c.DataPropertyName != "Previsao";
        }

        private async void BtnAcumAnteriorAuto_Click(object sender, EventArgs e)
        {
            if (_obraAtual == null || _medicaoAtual == null || _resumos.Count == 0) return;
            try
            {
                var mapAnt = await _medRepo.ObterAcumuladoAnteriorPorProdutoAsync(_obraAtual.Codigo, _medicaoAtual.Codigo, _medicaoAtual.MedNumero);
                foreach (var r in _resumos)
                {
                    decimal ant = r.CodProd.HasValue && mapAnt.TryGetValue(r.CodProd.Value, out decimal v) ? v : 0m;
                    r.Acumulado = Math.Round(ant + r.QuantM2, 4, MidpointRounding.AwayFromZero);
                    r.RecalcularSaldo();
                }
                dgvResumo.Refresh();
                MessageBox.Show("Acumulado recalculado automaticamente somando todas as medições anteriores desta obra! Clique em 'Salvar' para gravar.", "Acumulado Anterior", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao calcular acumulado anterior: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAcumular_Click(object sender, EventArgs e)
        {
            if (dgvResumo.CurrentRow?.DataBoundItem is MedicaoResumo r)
                txtAcumAux.Text = r.Acumulado.ToString("N4");
        }

        private void BtnCalcularAcum_Click(object sender, EventArgs e)
        {
            if (!(dgvResumo.CurrentRow?.DataBoundItem is MedicaoResumo r)) return;
            if (!decimal.TryParse(txtAcumAux.Text.Trim(), out decimal ant))
            {
                MessageBox.Show("Informe um valor numérico válido no campo auxiliar.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            r.Acumulado = Math.Round(r.QuantM2 + ant, 4, MidpointRounding.AwayFromZero);
            r.RecalcularSaldo();
            txtAcumAux.Clear();
            dgvResumo.Refresh();
        }

        private async void BtnTransferirPrevisao_Click(object sender, EventArgs e)
        {
            if (_obraAtual == null || _resumos.Count == 0) return;
            try
            {
                var prevs = await _medRepo.ObterPrevisoesPorProdutoAsync(_obraAtual.Codigo);
                foreach (var r in _resumos)
                {
                    if (r.CodProd.HasValue && prevs.TryGetValue(r.CodProd.Value, out decimal m))
                    {
                        r.Previsao = m;
                        r.RecalcularSaldo();
                    }
                }
                dgvResumo.Refresh();
                MessageBox.Show("Previsões transferidas da proposta com precisão decimal! Clique em 'Salvar' para gravar.", "Transferir Previsão", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao transferir previsões: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSalvarResumo_Click(object sender, EventArgs e)
        {
            if (_medicaoAtual == null) return;
            try
            {
                dgvResumo.EndEdit();
                foreach (var r in _resumos) r.RecalcularSaldo();
                await _medRepo.SalvarResumosAsync(_medicaoAtual.Codigo, _resumos);
                dgvResumo.ReadOnly = true;
                dgvResumo.Refresh();
                MessageBox.Show("Alterações no resumo da medição salvas com sucesso.", "Medições de Obras", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar resumo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvResumo_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvResumo.Rows[e.RowIndex].DataBoundItem is MedicaoResumo r)
                r.RecalcularSaldo();
            dgvResumo.Refresh();
        }

        // --- Aba 2: Filtros e Totalização da Medição ---
        private void FiltroAba2_CheckedChanged(object sender, EventArgs e) => AplicarFiltroAba2();
        private void BtnTotalizarAba2_Click(object sender, EventArgs e) => AplicarFiltroAba2();

        private void AplicarFiltroAba2()
        {
            IEnumerable<MedicaoDetalhe> q = _detalhesMedicao;
            var sel = dgvDetalhes.CurrentRow?.DataBoundItem as MedicaoDetalhe;
            if (rbDetProd.Checked && sel != null)
                q = q.Where(x => x.CodProduto == sel.CodProduto);
            else if (rbDetLocal.Checked && sel != null)
                q = q.Where(x => string.Equals(x.Local, sel.Local, StringComparison.OrdinalIgnoreCase));
            else if (rbDetProdLocal.Checked && sel != null)
                q = q.Where(x => x.CodProduto == sel.CodProduto && string.Equals(x.Local, sel.Local, StringComparison.OrdinalIgnoreCase));

            var filtrada = q.ToList();
            UiHelpers.BindSortableGrid(dgvDetalhes, filtrada);
            lblTotalAba2.Text = $"{filtrada.Sum(x => x.TotalM2):N4} m²";
        }

        // --- Aba 3: Totalizador de Medições da Obra ---
        private async void BtnGerarTotalizador_Click(object sender, EventArgs e)
        {
            if (_obraAtual == null) return;
            try
            {
                _todosDetalhesObra = await _medRepo.ListarDetalhesPorPropostaAsync(_obraAtual.Codigo);
                var locais = await _medRepo.ListarLocaisPorPropostaAsync(_obraAtual.Codigo);
                UiHelpers.BindSortableGrid(dgvLocais, locais.Select(l => new { Local = l }).ToList());
                rbTotGeral.Checked = true;
                AplicarFiltroAba3();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar totalizador: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTotalizarAba3_Click(object sender, EventArgs e) => AplicarFiltroAba3();
        private void FiltroAba3_CheckedChanged(object sender, EventArgs e) => AplicarFiltroAba3();

        private void AplicarFiltroAba3()
        {
            IEnumerable<MedicaoDetalhe> q = _todosDetalhesObra;
            string locSel = dgvLocais.CurrentRow?.Cells[0]?.Value?.ToString();
            var detSel = dgvTotalizador.CurrentRow?.DataBoundItem as MedicaoDetalhe;

            if (rbTotLocal.Checked && !string.IsNullOrWhiteSpace(locSel))
                q = q.Where(x => string.Equals(x.Local, locSel, StringComparison.OrdinalIgnoreCase));
            else if (rbTotProd.Checked && detSel != null)
                q = q.Where(x => x.CodProduto == detSel.CodProduto);
            else if (rbTotProdLocal.Checked && detSel != null && !string.IsNullOrWhiteSpace(locSel))
                q = q.Where(x => x.CodProduto == detSel.CodProduto && string.Equals(x.Local, locSel, StringComparison.OrdinalIgnoreCase));

            var filtrada = q.ToList();
            UiHelpers.BindSortableGrid(dgvTotalizador, filtrada);
            lblTotalAba3.Text = $"{filtrada.Sum(x => x.TotalM2):N4} m²";
        }

        // --- Pesquisa e Impressão ---
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarObrasAsync();
        private async void FiltroPesq_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarObrasAsync(); dgvObras.Focus(); }
        }
        private void DgvObras_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) tabMain.SelectedTab = tabDetalhes; }
        private void DgvObras_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; tabMain.SelectedTab = tabDetalhes; } }

        private void BtnImprimirMedicao_Click(object sender, EventArgs e)
        {
            if (_medicaoAtual == null)
            {
                MessageBox.Show("Selecione uma medição na aba Detalhes da Medição para imprimir.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioObrasHelper.AbrirMedicao(this, _medicaoAtual, _resumos, _detalhesMedicao);
        }

        private void FrmMedicoesObra_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); }
    }
}
