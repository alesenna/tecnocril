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

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    public partial class FrmFerramentasObra : Form
    {
        private readonly FerramentaRepository _repo;
        private readonly FuncionarioRepository _funcRepo;
        private readonly PedidoRepository _pedRepo;

        private List<FerramentaEntregaItem> _itensFunc = new List<FerramentaEntregaItem>();
        private List<FerramentaTotalizadorRow> _totaisFunc = new List<FerramentaTotalizadorRow>();
        private List<Pedido> _obras = new List<Pedido>();
        private List<FerramentaEntrega> _entregasObra = new List<FerramentaEntrega>();
        private bool _carregando;

        public FrmFerramentasObra()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FerramentaRepository(factory);
            _funcRepo = new FuncionarioRepository(factory);
            _pedRepo = new PedidoRepository(factory);
        }

        private async void FrmFerramentasObra_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            _carregando = true;
            var funcs = new List<Funcionario> { new Funcionario { CodFunc = 0, Nome = "(Todos os Funcionários)" } };
            funcs.AddRange(await _funcRepo.ListarAsync("", false, 2000));
            cboFunc.DisplayMember = nameof(Funcionario.Nome);
            cboFunc.ValueMember = nameof(Funcionario.CodFunc);
            cboFunc.DataSource = funcs;
            _carregando = false;

            await PesquisarFuncAsync();
        }

        private string ObterStatusSelecionado()
        {
            if (rbEntregues.Checked) return "S";
            if (rbDisponib.Checked) return "N";
            if (rbParcial.Checked) return "P";
            return "";
        }

        private string ObterDescricaoFiltro()
        {
            if (chkTodasPend.Checked) return "Todas Pendentes (Disponibilizadas/Parcial)";
            if (rbEntregues.Checked) return "Entregues";
            if (rbDisponib.Checked) return "Disponibilizadas";
            if (rbParcial.Checked) return "Parciais";
            return "Todas";
        }

        private async Task PesquisarFuncAsync()
        {
            if (_carregando) return;
            try
            {
                var fn = cboFunc.SelectedItem as Funcionario;
                int? codFunc = (fn != null && fn.CodFunc > 0 && !chkTodasPend.Checked) ? (int?)fn.CodFunc : null;
                DateTime? de = chkPeriodo.Checked ? (DateTime?)dtpDe.Value.Date : null;
                DateTime? ate = chkPeriodo.Checked ? (DateTime?)dtpAte.Value.Date : null;

                _itensFunc = await _repo.PesquisarPorFuncionarioAsync(codFunc, ObterStatusSelecionado(), chkTodasPend.Checked, de, ate);
                UiHelpers.BindSortableGrid(dgvFuncItens, _itensFunc);
                if (dgvFuncItens.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvFuncItens.Columns) c.Visible = false;
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.Qde), "Qde", 70, "N2", DataGridViewContentAlignment.MiddleRight);
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.Descricao), "Ferramenta", 250);
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.Modelo), "Modelo", 140);
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.DataDisp), "Data Disp.", 88, "dd/MM/yyyy");
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.DataLimite), "Data Limite", 88, "dd/MM/yyyy");
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.Entrege), "Entr.", 50);
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.NomeFunc), "Funcionário", 190);
                    ShowCol(dgvFuncItens, nameof(FerramentaEntregaItem.EndObra), "Obra", 190);
                }
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao pesquisar: {ex.Message}", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async Task TotalizarFuncAsync()
        {
            var fn = cboFunc.SelectedItem as Funcionario;
            int? codFunc = (fn != null && fn.CodFunc > 0 && !chkTodasPend.Checked) ? (int?)fn.CodFunc : null;
            DateTime? de = chkPeriodo.Checked ? (DateTime?)dtpDe.Value.Date : null;
            DateTime? ate = chkPeriodo.Checked ? (DateTime?)dtpAte.Value.Date : null;

            _totaisFunc = await _repo.TotalizarPorFuncionarioAsync(codFunc, ObterStatusSelecionado(), chkTodasPend.Checked, de, ate);
            UiHelpers.BindSortableGrid(dgvFuncTot, _totaisFunc);
            if (dgvFuncTot.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvFuncTot.Columns) c.Visible = false;
                ShowCol(dgvFuncTot, nameof(FerramentaTotalizadorRow.TotalQde), "Total Qde", 110, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvFuncTot, nameof(FerramentaTotalizadorRow.Descricao), "Ferramenta", 460);
            }
            tabSubFunc.SelectedTab = tabSubTot;
        }

        private async void BtnPesqFunc_Click(object sender, EventArgs e) => await PesquisarFuncAsync();
        private async void FiltroFunc_Changed(object sender, EventArgs e) { if (!_carregando) await PesquisarFuncAsync(); }
        private async void ChkTodasPend_CheckedChanged(object sender, EventArgs e)
        {
            cboFunc.Enabled = !chkTodasPend.Checked;
            grpStatus.Enabled = !chkTodasPend.Checked;
            await PesquisarFuncAsync();
        }
        private async void BtnTotalizar_Click(object sender, EventArgs e) => await TotalizarFuncAsync();

        private void BtnImprimirFunc_Click(object sender, EventArgs e)
        {
            if (_itensFunc.Count == 0) { MessageBox.Show("Nenhum item para imprimir.", "Imprimir", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var fn = cboFunc.SelectedItem as Funcionario;
            string nome = (fn != null && fn.CodFunc > 0 && !chkTodasPend.Checked) ? fn.Nome : "TODOS OS FUNCIONÁRIOS";
            string per = chkPeriodo.Checked ? $"Período: {dtpDe.Value:dd/MM/yyyy} até {dtpAte.Value:dd/MM/yyyy}" : string.Empty;
            RelatorioIndustriaHelper.AbrirFerramentasPorFuncionario(this, nome, per, ObterDescricaoFiltro(), _itensFunc);
        }

        private async void BtnImprimirTot_Click(object sender, EventArgs e)
        {
            if (_totaisFunc.Count == 0) await TotalizarFuncAsync();
            if (_totaisFunc.Count == 0) { MessageBox.Show("Nenhum dado para totalizar.", "Imprimir", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var fn = cboFunc.SelectedItem as Funcionario;
            string nome = (fn != null && fn.CodFunc > 0 && !chkTodasPend.Checked) ? fn.Nome : "TODOS OS FUNCIONÁRIOS";
            string per = chkPeriodo.Checked ? $"Período: {dtpDe.Value:dd/MM/yyyy} até {dtpAte.Value:dd/MM/yyyy}" : string.Empty;
            RelatorioIndustriaHelper.AbrirFerramentasTotalizador(this, nome, per, ObterDescricaoFiltro(), _totaisFunc);
        }

        // ===== ABA POR OBRA =====
        private async void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPorObra && _obras.Count == 0) await CarregarObrasAsync();
        }

        private async Task CarregarObrasAsync()
        {
            _obras = await _pedRepo.ListarPedidosAsync(
                filtroPropN: txtPesqPropObra.Text,
                filtroObra: txtPesqEndObra.Text,
                filtroRazao: txtPesqCliObra.Text,
                limit: 300);
            UiHelpers.BindSortableGrid(dgvObras, _obras);
            if (dgvObras.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvObras.Columns) c.Visible = false;
                ShowCol(dgvObras, nameof(Pedido.Obra), "Obra", 280);
                ShowCol(dgvObras, nameof(Pedido.PedidoN), "Pedido Nº", 85);
                ShowCol(dgvObras, nameof(Pedido.PropN), "Proposta", 95);
                ShowCol(dgvObras, nameof(Pedido.RazaoSocial), "Cliente", 260);
            }
            await CarregarEntregasObraSelecionadaAsync();
        }

        private async Task CarregarEntregasObraSelecionadaAsync()
        {
            var obra = dgvObras.CurrentRow?.DataBoundItem as Pedido;
            if (obra == null) { dgvDispObra.DataSource = null; dgvItensObra.DataSource = null; return; }
            _entregasObra = await _repo.ListarEntregasAsync(codProp: obra.Codigo);
            UiHelpers.BindSortableGrid(dgvDispObra, _entregasObra);
            if (dgvDispObra.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvDispObra.Columns) c.Visible = false;
                ShowCol(dgvDispObra, nameof(FerramentaEntrega.Data), "Data", 85, "dd/MM/yyyy");
                ShowCol(dgvDispObra, nameof(FerramentaEntrega.NomeFunc), "Funcionário", 200);
                ShowCol(dgvDispObra, nameof(FerramentaEntrega.DataEntrega), "Dt. Entrega", 85, "dd/MM/yyyy");
                ShowCol(dgvDispObra, nameof(FerramentaEntrega.Obs), "Obs.", 140);
            }
            await CarregarItensEntregaObraAsync();
        }

        private async Task CarregarItensEntregaObraAsync()
        {
            var ent = dgvDispObra.CurrentRow?.DataBoundItem as FerramentaEntrega;
            if (ent == null) { dgvItensObra.DataSource = null; return; }
            var itens = await _repo.ListarItensEntregaAsync(ent.CodFerraFunc);
            UiHelpers.BindSortableGrid(dgvItensObra, itens);
            if (dgvItensObra.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvItensObra.Columns) c.Visible = false;
                ShowCol(dgvItensObra, nameof(FerramentaEntregaItem.Qde), "Qde", 65, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvItensObra, nameof(FerramentaEntregaItem.Descricao), "Ferramenta", 220);
                ShowCol(dgvItensObra, nameof(FerramentaEntregaItem.Modelo), "Modelo", 120);
                ShowCol(dgvItensObra, nameof(FerramentaEntregaItem.DataLimite), "Limite", 85, "dd/MM/yyyy");
                ShowCol(dgvItensObra, nameof(FerramentaEntregaItem.Entrege), "Entr.", 48);
            }
        }

        private async void FiltroObra_Changed(object sender, EventArgs e) => await CarregarObrasAsync();
        private async void DgvObras_SelectionChanged(object sender, EventArgs e) => await CarregarEntregasObraSelecionadaAsync();
        private async void DgvDispObra_SelectionChanged(object sender, EventArgs e) => await CarregarItensEntregaObraAsync();

        private async void BtnImprimirObra_Click(object sender, EventArgs e)
        {
            var obra = dgvObras.CurrentRow?.DataBoundItem as Pedido;
            if (obra == null || _entregasObra.Count == 0) { MessageBox.Show("Selecione uma obra com disponibilizações para imprimir.", "Imprimir Obra", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var mapa = new Dictionary<int, List<FerramentaEntregaItem>>();
            foreach (var ent in _entregasObra)
                mapa[ent.CodFerraFunc] = await _repo.ListarItensEntregaAsync(ent.CodFerraFunc);
            RelatorioIndustriaHelper.AbrirFerramentasEmObra(this, obra, _entregasObra, mapa);
        }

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
