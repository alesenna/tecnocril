using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    public partial class FrmCompraFerramenta : Form
    {
        private readonly FerramentaRepository _repo;
        private readonly FornecedorRepository _fornRepo;
        private readonly UsuarioRepository _userRepo;

        private List<EntradaEstoque> _lista = new List<EntradaEstoque>();
        private List<Ferramenta> _ferramentas = new List<Ferramenta>();
        private EntradaEstoque _atual;
        private List<FerramentaEntradaItem> _itens = new List<FerramentaEntradaItem>();
        private bool _emEdicao;

        public FrmCompraFerramenta()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FerramentaRepository(factory);
            _fornRepo = new FornecedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmCompraFerramenta_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarCombosAsync();
            await PesquisarAsync();
        }

        private async Task CarregarCombosAsync()
        {
            var forns = new List<Fornecedor> { new Fornecedor { Codigo = 0, RazaoSocial = "(Nenhum)" } };
            forns.AddRange(await _fornRepo.ListarAsync("", 2000));
            cboFornecedor.DisplayMember = nameof(Fornecedor.RazaoSocial);
            cboFornecedor.ValueMember = nameof(Fornecedor.Codigo);
            cboFornecedor.DataSource = forns;

            _ferramentas = await _repo.ListarFerramentasAsync();
            cboFerramenta.DisplayMember = nameof(Ferramenta.Descricao);
            cboFerramenta.ValueMember = nameof(Ferramenta.CodFerramenta);
            cboFerramenta.DataSource = _ferramentas;
        }

        private async Task PesquisarAsync()
        {
            DateTime? dt = chkFiltrarData.Checked ? (DateTime?)dtpPesqData.Value.Date : null;
            _lista = await _repo.ListarComprasFerramentaAsync(txtPesqPedido.Text, dt);
            UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
            if (dgvPesquisa.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                ShowCol(dgvPesquisa, nameof(EntradaEstoque.Codigo), "Cód.", 65);
                ShowCol(dgvPesquisa, nameof(EntradaEstoque.PedidoN), "Pedido Nº", 100);
                ShowCol(dgvPesquisa, nameof(EntradaEstoque.Data), "Data", 90, "dd/MM/yyyy");
                ShowCol(dgvPesquisa, nameof(EntradaEstoque.NomeFornecedor), "Fornecedor", 250);
                ShowCol(dgvPesquisa, nameof(EntradaEstoque.Responsavel), "Responsável", 180);
            }
        }

        private async Task AbrirSelecionadoAsync()
        {
            var sel = dgvPesquisa.CurrentRow?.DataBoundItem as EntradaEstoque;
            if (sel == null) return;
            _atual = sel;
            _itens = await _repo.ListarItensCompraFerramentaAsync(sel.Codigo);
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirAtual()
        {
            if (_atual == null)
            {
                txtCodigo.Clear(); dtpData.Value = DateTime.Today; txtPedidoN.Clear();
                txtResponsavel.Clear(); cboFornecedor.SelectedValue = 0; txtObs.Clear();
                _itens = new List<FerramentaEntradaItem>();
            }
            else
            {
                txtCodigo.Text = _atual.Codigo > 0 ? _atual.Codigo.ToString() : "(Novo)";
                dtpData.Value = _atual.Data ?? DateTime.Today;
                txtPedidoN.Text = _atual.PedidoN ?? string.Empty;
                txtResponsavel.Text = _atual.Responsavel ?? string.Empty;
                cboFornecedor.SelectedValue = _atual.CodFornecedor ?? 0;
                txtObs.Text = _atual.Obs ?? string.Empty;
            }
            AtualizarGridItens();
        }

        private void AtualizarGridItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
            ShowCol(dgvItens, nameof(FerramentaEntradaItem.Atualizado), "Atu.", 48);
            ShowCol(dgvItens, nameof(FerramentaEntradaItem.Qde), "QDE", 85, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(FerramentaEntradaItem.Descricao), "Ferramenta", 280);
            ShowCol(dgvItens, nameof(FerramentaEntradaItem.Marca), "Marca", 150);
            ShowCol(dgvItens, nameof(FerramentaEntradaItem.Modelo), "Modelo", 150);
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            dtpData.Enabled = edicao;
            txtPedidoN.ReadOnly = !edicao;
            txtResponsavel.ReadOnly = !edicao;
            cboFornecedor.Enabled = edicao;
            txtObs.ReadOnly = !edicao;
            cboFerramenta.Enabled = edicao;
            txtQde.ReadOnly = !edicao;
            btnAddItem.Enabled = edicao;
            btnRemItem.Enabled = edicao;
            chkAtualizarEstoque.Enabled = edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            lblStatus.Text = edicao ? "Editando entrada (estoque só altera ao Salvar)..." : "Modo Consulta";
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            var f = cboFerramenta.SelectedItem as Ferramenta;
            if (f == null) return;
            decimal qde = ParseDec(txtQde.Text);
            if (qde <= 0) { MessageBox.Show("Informe a quantidade maior que zero.", "Compra Ferramenta", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtQde.Focus(); return; }

            _itens.Add(new FerramentaEntradaItem
            {
                CodFerramenta = f.CodFerramenta,
                Descricao = f.Descricao,
                Marca = f.Marca,
                Modelo = f.Modelo,
                Qde = qde,
                Atualizado = "N"
            });
            AtualizarGridItens();
            txtQde.Clear();
            cboFerramenta.Focus();
        }

        private void BtnRemItem_Click(object sender, EventArgs e)
        {
            var it = dgvItens.CurrentRow?.DataBoundItem as FerramentaEntradaItem;
            if (it == null) return;
            _itens.Remove(it);
            AtualizarGridItens();
        }

        private async void BtnCadFerra_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmFerramentas()) frm.ShowDialog(this);
            await CarregarCombosAsync();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new EntradaEstoque { Data = DateTime.Today, Responsavel = SessaoAtual.Login, MatePouFerra = "F" };
            _itens = new List<FerramentaEntradaItem>();
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtPedidoN.Focus();
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.Codigo <= 0) { MessageBox.Show("Selecione uma compra para alterar.", "Compra Ferramenta", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (_itens.Count == 0) { MessageBox.Show("Inclua pelo menos uma ferramenta.", "Compra Ferramenta", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var forn = cboFornecedor.SelectedItem as Fornecedor;
                bool novo = _atual == null || _atual.Codigo <= 0;
                var cab = _atual ?? new EntradaEstoque();
                cab.Data = dtpData.Value.Date;
                cab.PedidoN = txtPedidoN.Text.Trim();
                cab.Responsavel = txtResponsavel.Text.Trim();
                cab.CodFornecedor = (forn != null && forn.Codigo > 0) ? (int?)forn.Codigo : null;
                cab.NomeFornecedor = (forn != null && forn.Codigo > 0) ? forn.RazaoSocial : string.Empty;
                cab.Obs = txtObs.Text;
                cab.MatePouFerra = "F";

                int id = await _repo.SalvarCompraFerramentaAsync(cab, _itens, chkAtualizarEstoque.Checked);
                cab.Codigo = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INSERT" : "UPDATE", "est_entradas", id.ToString(), $"Compra de ferramentas #{id} ({_itens.Count} itens)");
                _atual = cab;
                _itens = await _repo.ListarItensCompraFerramentaAsync(id);
                DefinirModoEdicao(false);
                ExibirAtual();
                await PesquisarAsync();
                MessageBox.Show("Entrada de ferramentas salva e estoque atualizado!", "Compra Ferramenta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar: {ex.Message}", "Compra Ferramenta", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_atual != null && _atual.Codigo > 0) _itens = await _repo.ListarItensCompraFerramentaAsync(_atual.Codigo);
            ExibirAtual();
            lblStatus.Text = "Alteração cancelada (estoque preservado).";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.Codigo <= 0) return;
            if (MessageBox.Show($"Excluir compra de ferramentas #{_atual.Codigo} e estornar o saldo do estoque?", "Excluir Compra", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = _atual.Codigo;
                await _repo.ExcluirCompraFerramentaAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "est_entradas", id.ToString(), $"Excluiu compra de ferramentas #{id} com estorno");
                _atual = null;
                ExibirAtual();
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Compra Ferramenta", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnLocalizar_Click(object sender, EventArgs e) { tabMain.SelectedTab = tabPesquisa; txtPesqPedido.Focus(); }
        private void BtnSair_Click(object sender, EventArgs e) => Close();
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirSelecionadoAsync(); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirSelecionadoAsync(); } }

        private void FrmCompraFerramenta_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape) { if (_emEdicao) BtnCancelar_Click(this, EventArgs.Empty); else Close(); }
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

        private static decimal ParseDec(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            if (decimal.TryParse(s.Trim(), NumberStyles.Any, new CultureInfo("pt-BR"), out decimal v)) return v;
            if (decimal.TryParse(s.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return 0m;
        }
    }
}
