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
    public partial class FrmPosicaoFinanceiraObra : Form
    {
        private readonly PedidoRepository _pedRepo;
        private readonly FechamentoObraRepository _fechaRepo;

        private Pedido _pedidoAtual;
        private List<Faturamento> _faturas = new List<Faturamento>();
        private List<DuplicataReceber> _duplicatas = new List<DuplicataReceber>();
        private List<Medicao> _medicoes = new List<Medicao>();
        private List<MedicaoResumo> _medResumos = new List<MedicaoResumo>();
        private List<EmpreiteiroLevantamento> _empreiteiros = new List<EmpreiteiroLevantamento>();
        private List<EmpreiteiroItem> _empItens = new List<EmpreiteiroItem>();

        public FrmPosicaoFinanceiraObra()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _pedRepo = new PedidoRepository(factory);
            _fechaRepo = new FechamentoObraRepository(factory);

            txtPropN.KeyDown += Filtro_KeyDown;
            txtPedidoN.KeyDown += Filtro_KeyDown;
            txtObra.KeyDown += Filtro_KeyDown;
            txtRazao.KeyDown += Filtro_KeyDown;
        }

        private async void FrmPosicaoFinanceiraObra_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarPedidosAsync();
        }

        private async void Filtro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await PesquisarPedidosAsync();
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarPedidosAsync();

        private async Task PesquisarPedidosAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var lista = await _pedRepo.ListarPedidosAsync(
                    txtPropN.Text, txtObra.Text, txtRazao.Text, txtPedidoN.Text, chkArquivo.Checked, limit: 500);
                UiHelpers.BindSortableGrid(dgvPedidos, lista);
                OcultarTodas(dgvPedidos);
                ShowCol(dgvPedidos, nameof(Pedido.Codigo), "Cód.", 62);
                ShowCol(dgvPedidos, nameof(Pedido.PropN), "Proposta", 86);
                ShowCol(dgvPedidos, nameof(Pedido.PedidoN), "Pedido Nº", 74);
                ShowCol(dgvPedidos, nameof(Pedido.Data), "Data", 86, "dd/MM/yyyy");
                ShowCol(dgvPedidos, nameof(Pedido.RazaoSocial), "Cliente", 240);
                ShowCol(dgvPedidos, nameof(Pedido.Obra), "Obra", 260);
                ShowCol(dgvPedidos, nameof(Pedido.Vendedor), "Vendedor", 120);
                ShowCol(dgvPedidos, nameof(Pedido.ValorBruto), "Valor Previsto", 108, "N2", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar obras: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private async void DgvPedidos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var ped = dgvPedidos.Rows[e.RowIndex].DataBoundItem as Pedido;
            if (ped == null) return;
            await CarregarPosicaoAsync(ped);
            tabMain.SelectedTab = tabFaturas;
        }

        private async Task CarregarPosicaoAsync(Pedido ped)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _pedidoAtual = ped;
                var pos = await _fechaRepo.CarregarPosicaoFinanceiraPedidoAsync(ped.Codigo);
                _faturas = pos.Faturas;
                _duplicatas = pos.Duplicatas;
                _medicoes = pos.Medicoes;
                _medResumos = pos.MedResumos;
                _empreiteiros = pos.Empreiteiros;
                _empItens = pos.EmpItens;

                UiHelpers.BindSortableGrid(dgvFaturas, _faturas);
                OcultarTodas(dgvFaturas);
                ShowCol(dgvFaturas, nameof(Faturamento.FatNum), "Fat. Nº", 72);
                ShowCol(dgvFaturas, nameof(Faturamento.CodFatN), "Cód. Fat.", 88);
                ShowCol(dgvFaturas, nameof(Faturamento.DataFaturamento), "Data", 88, "dd/MM/yyyy");
                ShowCol(dgvFaturas, nameof(Faturamento.RazaoFat), "Razão Social", 240);
                ShowCol(dgvFaturas, nameof(Faturamento.TotalBruto), "Bruto R$", 104, "N2", true);
                ShowCol(dgvFaturas, nameof(Faturamento.TotalAcres), "Acrésc. R$", 96, "N2", true);
                ShowCol(dgvFaturas, nameof(Faturamento.TotalDesc), "Desc. R$", 96, "N2", true);
                ShowCol(dgvFaturas, nameof(Faturamento.TotalLiquido), "Líquido R$", 110, "N2", true);

                UiHelpers.BindSortableGrid(dgvDuplicatas, _duplicatas);
                OcultarTodas(dgvDuplicatas);
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.DupNumero), "Duplicata", 104);
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.DataEmissaoPed), "Emissão", 88, "dd/MM/yyyy");
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.Vencimento), "Vencimento", 88, "dd/MM/yyyy");
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.Valor), "Valor R$", 104, "N2", true);
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.TotalPago), "Pago R$", 104, "N2", true);
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.FaltaPagar), "A Receber R$", 104, "N2", true);
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.DataPgto), "Dt. Pgto", 88, "dd/MM/yyyy");
                ShowCol(dgvDuplicatas, nameof(DuplicataReceber.Posicao), "Pos.", 50);

                UiHelpers.BindSortableGrid(dgvMedicoes, _medicoes);
                OcultarTodas(dgvMedicoes);
                ShowCol(dgvMedicoes, nameof(Medicao.MedNumero), "Med. Nº", 74);
                ShowCol(dgvMedicoes, nameof(Medicao.Data), "Data", 88, "dd/MM/yyyy");
                ShowCol(dgvMedicoes, nameof(Medicao.FatParFinal), "Tipo", 64);
                ShowCol(dgvMedicoes, nameof(Medicao.Faturada), "Situação", 140);
                ShowCol(dgvMedicoes, nameof(Medicao.QuantM2Total), "Total m²", 104, "N2", true);

                UiHelpers.BindSortableGrid(dgvMedResumos, _medResumos);
                OcultarTodas(dgvMedResumos);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.CodMed), "Cód. Med.", 76);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.Descricao), "Serviço / Produto", 280);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.Uni), "Un.", 52);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.QuantM2), "Medido", 94, "N2", true);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.Acumulado), "Acumulado", 96, "N2", true);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.Previsao), "Previsto", 96, "N2", true);
                ShowCol(dgvMedResumos, nameof(MedicaoResumo.Saldo), "Saldo", 96, "N2", true);

                UiHelpers.BindSortableGrid(dgvEmpreiteiros, _empreiteiros);
                OcultarTodas(dgvEmpreiteiros);
                ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.Codigo), "Cód.", 64);
                ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.Data), "Data", 88, "dd/MM/yyyy");
                ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.Empresa), "Empreiteiro / Equipe", 260);
                ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.ValorTotalGeral), "Valor Total R$", 118, "N2", true);

                UiHelpers.BindSortableGrid(dgvEmpItens, _empItens);
                OcultarTodas(dgvEmpItens);
                ShowCol(dgvEmpItens, nameof(EmpreiteiroItem.CodLevant), "Levant.", 68);
                ShowCol(dgvEmpItens, nameof(EmpreiteiroItem.Descricao), "Serviço Executado", 280);
                ShowCol(dgvEmpItens, nameof(EmpreiteiroItem.Unid), "Un.", 52);
                ShowCol(dgvEmpItens, nameof(EmpreiteiroItem.Qude), "Qtd.", 88, "N2", true);
                ShowCol(dgvEmpItens, nameof(EmpreiteiroItem.PrecoUnit), "Preço Unit.", 94, "N2", true);
                ShowCol(dgvEmpItens, nameof(EmpreiteiroItem.ValorTot), "Valor Total R$", 112, "N2", true);

                decimal totFat = _duplicatas.Count > 0 ? _duplicatas.Sum(d => d.Valor) : _faturas.Sum(f => f.TotalLiquido);
                decimal totRec = _duplicatas.Sum(d => d.TotalPago);
                decimal aRec = Math.Max(0m, totFat - totRec);
                decimal totEmp = _empreiteiros.Sum(x => x.ValorTotalGeral);
                decimal totM2 = _medResumos.Sum(x => x.QuantM2);

                lblObraSelecionada.Text = $"Prop. {ped.PropN} | Ped. {ped.PedidoN} — {ped.RazaoSocial} — Obra: {ped.Obra}";
                lblTotaisResumo.Text = $"Faturado: {totFat:C2}   |   Recebido: {totRec:C2}   |   A Receber: {aRec:C2}   |   Medido: {totM2:N2} m²   |   Empreiteiros: {totEmp:C2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar posição financeira: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void BtnImprimirFechamento_Click(object sender, EventArgs e)
        {
            if (_pedidoAtual == null)
            {
                MessageBox.Show("Selecione primeiro uma obra na aba Pesquisa.", "Posição Financeira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RelatorioFechamentoHelper.AbrirPosicaoFinanceiraObra(this, _pedidoAtual, _faturas, _duplicatas, _medResumos, _empreiteiros);
        }

        private void BtnImprimirFicha_Click(object sender, EventArgs e)
        {
            if (_pedidoAtual == null)
            {
                MessageBox.Show("Selecione primeiro uma obra na aba Pesquisa.", "Posição Financeira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RelatorioObrasHelper.AbrirFichaObra(this, _pedidoAtual, _medicoes, _faturas);
        }

        private void BtnImprimirEmpreiteiro_Click(object sender, EventArgs e)
        {
            var sel = dgvEmpreiteiros.CurrentRow?.DataBoundItem as EmpreiteiroLevantamento;
            if (sel == null)
            {
                MessageBox.Show("Selecione um lançamento de empreiteiro na aba Mão de Obra Terceirizada.", "Posição Financeira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var itens = _empItens.Where(i => i.CodLevant == sel.Codigo).ToList();
            RelatorioObrasHelper.AbrirAcertoMaoObraTerceirizada(this, sel, itens);
        }

        private static void OcultarTodas(DataGridView dgv)
        {
            foreach (DataGridViewColumn c in dgv.Columns) c.Visible = false;
        }

        private static void ShowCol(DataGridView dgv, string prop, string header, int width, string fmt = null, bool right = false)
        {
            var col = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => string.Equals(c.DataPropertyName, prop, StringComparison.OrdinalIgnoreCase));
            if (col == null) return;
            col.Visible = true;
            col.HeaderText = header;
            col.Width = width;
            if (!string.IsNullOrEmpty(fmt)) col.DefaultCellStyle.Format = fmt;
            if (right) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
