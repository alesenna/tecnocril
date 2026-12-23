using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Industria
{
    public partial class FrmConferirPedido : Form
    {
        private readonly ConferenciaPedidoRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private List<CompraFornecedor> _lista = new List<CompraFornecedor>();
        private CompraFornecedor _atual;
        private List<CompraFornecedorItem> _itens = new List<CompraFornecedorItem>();

        public FrmConferirPedido()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new ConferenciaPedidoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmConferirPedido_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarAsync();
        }

        private async Task PesquisarAsync()
        {
            try
            {
                string pos = rbPendentes.Checked ? "PENDENTE" : (rbEntregues.Checked ? "ENTREGUE" : "");
                _lista = await _repo.ListarPedidosCompraAsync(txtPesqPedido.Text, txtPesqFornecedor.Text, pos);
                UiHelpers.BindSortableGrid(dgvPedidos, _lista);
                if (dgvPedidos.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvPedidos.Columns) c.Visible = false;
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.NomeForNf), "Posição", 85);
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.PedidoN), "Pedido Nº", 85);
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.Cod2Pedido), "Nº NF", 85);
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.NomeFornecedor), "Fornecedor", 230);
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.RazaoCliNota), "Conhecimento Embarque", 160);
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.NomeVendPed), "Vendedor", 110);
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.DataSaida), "Data Chegada", 90, "dd/MM/yyyy");
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.PrevDescarga), "Prev. Descarga", 90, "dd/MM/yyyy");
                    ShowCol(dgvPedidos, nameof(CompraFornecedor.ValorLiquido), "Valor Líquido", 100, "N2", DataGridViewContentAlignment.MiddleRight);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar pedidos de compra: {ex.Message}", "Conferir Pedido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AbrirSelecionadoAsync()
        {
            var sel = dgvPedidos.CurrentRow?.DataBoundItem as CompraFornecedor;
            if (sel == null) return;
            _atual = sel;
            _itens = await _repo.ListarItensPedidoCompraAsync(sel.Codigo);
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirAtual()
        {
            if (_atual == null) return;
            txtPedidoN.Text = _atual.PedidoN ?? _atual.Codigo.ToString();
            txtDataPedido.Text = _atual.DataPedido.HasValue ? _atual.DataPedido.Value.ToString("dd/MM/yyyy") : string.Empty;
            txtFornecedor.Text = _atual.NomeFornecedor ?? string.Empty;
            txtTransporte.Text = _atual.NomeTrans ?? string.Empty;
            txtPrazoEntrega.Text = _atual.NomePrazo ?? string.Empty;

            chkTemDataChegada.Checked = _atual.DataSaida.HasValue;
            dtpDataChegada.Value = _atual.DataSaida ?? DateTime.Today;
            txtNumeroNf.Text = _atual.Cod2Pedido ?? string.Empty;
            chkTemDataNf.Checked = _atual.DataFechamento.HasValue;
            dtpDataEmissaoNf.Value = _atual.DataFechamento ?? DateTime.Today;

            bool entregue = string.Equals(_atual.NomeForNf, "ENTREGUE", StringComparison.OrdinalIgnoreCase);
            cboPosicao.SelectedIndex = entregue ? 1 : 0;
            txtConhecimento.Text = _atual.RazaoCliNota ?? string.Empty;
            txtObsCompra.Text = _atual.ObsCliente1 ?? string.Empty;
            btnEstornarRecebimento.Enabled = entregue;
            lblStatusPedido.Text = entregue
                ? "Status: ENTREGUE (consulta segura — use 'Estornar Recebimento' se precisar reabrir)"
                : "Status: PENDENTE (preencha a Data de Chegada e clique em Salvar / Atualizar Estoque)";

            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
                ShowCol(dgvItens, nameof(CompraFornecedorItem.Comp), "Atu.", 45);
                ShowCol(dgvItens, nameof(CompraFornecedorItem.Quant), "Quantidade", 95, "N4", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvItens, nameof(CompraFornecedorItem.DescProd), "Descrição do Produto", 280);
                ShowCol(dgvItens, nameof(CompraFornecedorItem.ValorFor), "Valor Fornec.", 95, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvItens, nameof(CompraFornecedorItem.TotalFor), "Total Fornec.", 100, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvItens, nameof(CompraFornecedorItem.ObsProduto), "Obs. Produto", 180);
            }
        }

        private void ChkTemDataChegada_CheckedChanged(object sender, EventArgs e)
        {
            dtpDataChegada.Enabled = chkTemDataChegada.Checked;
            if (chkTemDataChegada.Checked && cboPosicao.SelectedIndex == 0)
                cboPosicao.SelectedIndex = 1; // Espelha comportamento do legado: preencher data chegada -> ENTREGUE
        }

        private async void BtnSalvarAtualizar_Click(object sender, EventArgs e)
        {
            if (_atual == null) return;
            try
            {
                _atual.DataSaida = chkTemDataChegada.Checked ? (DateTime?)dtpDataChegada.Value.Date : null;
                _atual.Cod2Pedido = txtNumeroNf.Text.Trim();
                _atual.DataFechamento = chkTemDataNf.Checked ? (DateTime?)dtpDataEmissaoNf.Value.Date : null;
                _atual.NomeForNf = cboPosicao.SelectedIndex == 1 ? "ENTREGUE" : "PENDENTE";
                _atual.RazaoCliNota = txtConhecimento.Text.Trim();
                _atual.ObsCliente1 = txtObsCompra.Text;

                await _repo.SalvarConferenciaAsync(_atual);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "UPDATE", "fin_compras_fornecedor", _atual.Codigo.ToString(),
                    $"Conferiu pedido #{_atual.PedidoN} -> {_atual.NomeForNf} (NF {_atual.Cod2Pedido})");

                _itens = await _repo.ListarItensPedidoCompraAsync(_atual.Codigo);
                ExibirAtual();
                await PesquisarAsync();
                MessageBox.Show("Conferência salva e estoque atualizado com sucesso!", "Conferir Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Conferir Pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnEstornarRecebimento_Click(object sender, EventArgs e)
        {
            if (_atual == null) return;
            if (MessageBox.Show($"Deseja estornar o recebimento do Pedido Nº {_atual.PedidoN}?\n\nOs saldos das matérias-primas serão subtraídos do estoque e o pedido voltará para PENDENTE.",
                "Estornar Recebimento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _repo.EstornarRecebimentoAsync(_atual.Codigo);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "UPDATE", "fin_compras_fornecedor", _atual.Codigo.ToString(),
                    $"Estornou recebimento do pedido #{_atual.PedidoN} (reaberto como PENDENTE)");
                _atual.NomeForNf = "PENDENTE";
                _itens = await _repo.ListarItensPedidoCompraAsync(_atual.Codigo);
                ExibirAtual();
                await PesquisarAsync();
                MessageBox.Show("Recebimento estornado e pedido reaberto como PENDENTE.", "Conferir Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao estornar recebimento: {ex.Message}", "Conferir Pedido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnVoltar_Click(object sender, EventArgs e) => tabMain.SelectedTab = tabPesquisa;
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPedidos_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirSelecionadoAsync(); }
        private async void DgvPedidos_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirSelecionadoAsync(); } }

        private void FrmConferirPedido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1 && tabMain.SelectedTab == tabDados) { e.Handled = true; BtnSalvarAtualizar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape) Close();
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
