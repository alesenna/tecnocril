using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Industria
{
    public partial class FrmEntradaMateriaPrima : Form
    {
        private readonly MateriaPrimaRepository _repo;
        private readonly FornecedorRepository _fornRepo;
        private readonly UsuarioRepository _userRepo;

        private List<EntradaEstoque> _lista = new List<EntradaEstoque>();
        private List<Fornecedor> _fornecedores = new List<Fornecedor>();
        private List<MateriaPrima> _materias = new List<MateriaPrima>();
        private EntradaEstoque _atual;
        private List<EntradaMateriaPrimaItem> _itens = new List<EntradaMateriaPrimaItem>();
        private bool _emEdicao;

        public FrmEntradaMateriaPrima()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new MateriaPrimaRepository(factory);
            _fornRepo = new FornecedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmEntradaMateriaPrima_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarCombosAsync();
            await PesquisarAsync();
        }

        private async Task CarregarCombosAsync()
        {
            _fornecedores = await _fornRepo.ListarAsync("", 2000);
            var forns = new List<Fornecedor> { new Fornecedor { Codigo = 0, RazaoSocial = "(Nenhum)" } };
            forns.AddRange(_fornecedores);
            cboFornecedor.DisplayMember = nameof(Fornecedor.RazaoSocial);
            cboFornecedor.ValueMember = nameof(Fornecedor.Codigo);
            cboFornecedor.DataSource = forns;

            _materias = await _repo.ListarAsync(limit: 2000);
            cboMateriaPrima.DisplayMember = nameof(MateriaPrima.Descricao);
            cboMateriaPrima.ValueMember = nameof(MateriaPrima.CodMateriaPrima);
            cboMateriaPrima.DataSource = _materias;
        }

        private async Task PesquisarAsync()
        {
            try
            {
                DateTime? dt = chkFiltrarData.Checked ? (DateTime?)dtpPesqData.Value.Date : null;
                _lista = await _repo.ListarEntradasMpAsync(txtPesqForn.Text, txtPesqPed.Text, dt);
                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                if (dgvPesquisa.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                    ShowCol(dgvPesquisa, nameof(EntradaEstoque.Codigo), "Cód.", 65);
                    ShowCol(dgvPesquisa, nameof(EntradaEstoque.Data), "Data", 90, "dd/MM/yyyy");
                    ShowCol(dgvPesquisa, nameof(EntradaEstoque.NomeFornecedor), "Fornecedor", 250);
                    ShowCol(dgvPesquisa, nameof(EntradaEstoque.PedidoN), "Pedido Nº", 100);
                    ShowCol(dgvPesquisa, nameof(EntradaEstoque.Responsavel), "Responsável", 180);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao listar entradas: {ex.Message}", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AbrirSelecionadoAsync()
        {
            var cab = dgvPesquisa.CurrentRow?.DataBoundItem as EntradaEstoque;
            if (cab == null) return;
            _atual = cab;
            _itens = await _repo.ListarItensEntradaMpAsync(cab.Codigo);
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirAtual()
        {
            if (_atual == null)
            {
                txtCodigo.Clear(); dtpData.Value = DateTime.Today; txtResponsavel.Clear();
                cboFornecedor.SelectedValue = 0; txtPedidoN.Clear(); txtObs.Clear();
                _itens = new List<EntradaMateriaPrimaItem>();
            }
            else
            {
                txtCodigo.Text = _atual.Codigo > 0 ? _atual.Codigo.ToString() : "(Novo)";
                dtpData.Value = _atual.Data ?? DateTime.Today;
                txtResponsavel.Text = _atual.Responsavel ?? string.Empty;
                cboFornecedor.SelectedValue = _atual.CodFornecedor ?? 0;
                txtPedidoN.Text = _atual.PedidoN ?? string.Empty;
                txtObs.Text = _atual.Obs ?? string.Empty;
            }
            AtualizarGridItens();
        }

        private void AtualizarGridItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.CodMateriaPrima), "Cód. MP", 65);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.Descricao), "Produto / Matéria-Prima", 250);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.Unidade), "Unid.", 55);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.Qde), "QDE", 90, "N4", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.Preco), "Preço Custo", 95, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.PrecoAtual), "Preço Atual", 95, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.Atualizado), "Atu.", 45);
            ShowCol(dgvItens, nameof(EntradaMateriaPrimaItem.StatusEstoque), "Situação", 170);
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            dtpData.Enabled = edicao;
            txtResponsavel.ReadOnly = !edicao;
            cboFornecedor.Enabled = edicao;
            txtPedidoN.ReadOnly = !edicao;
            txtObs.ReadOnly = !edicao;

            cboMateriaPrima.Enabled = edicao;
            txtQde.ReadOnly = !edicao;
            txtPrecoCusto.ReadOnly = !edicao;
            btnAddItem.Enabled = edicao;
            btnRemItem.Enabled = edicao;
            chkAtualizarEstoque.Enabled = edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            lblStatus.Text = edicao ? "Editando movimentação (estoque só altera ao Salvar)..." : "Modo Consulta";
        }

        private void CboMateriaPrima_SelectedIndexChanged(object sender, EventArgs e)
        {
            var mp = cboMateriaPrima.SelectedItem as MateriaPrima;
            txtPrecoAtual.Text = mp != null ? mp.Preco.ToString("N2") : "0,00";
            if (_emEdicao && mp != null && string.IsNullOrWhiteSpace(txtPrecoCusto.Text))
                txtPrecoCusto.Text = mp.Preco.ToString("N2");
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            var mp = cboMateriaPrima.SelectedItem as MateriaPrima;
            if (mp == null) { MessageBox.Show("Selecione uma matéria-prima.", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            decimal qde = ParseDec(txtQde.Text);
            if (qde == 0m) { MessageBox.Show("Informe uma quantidade diferente de zero (positiva para entrada ou negativa para baixa/perda).", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtQde.Focus(); return; }
            decimal preco = ParseDec(txtPrecoCusto.Text);

            _itens.Add(new EntradaMateriaPrimaItem
            {
                CodMateriaPrima = mp.CodMateriaPrima,
                Descricao = mp.Descricao,
                Unidade = mp.Unidade,
                Qde = qde,
                Preco = preco,
                PrecoAtual = mp.Preco,
                Atualizado = "N"
            });
            AtualizarGridItens();
            txtQde.Clear();
            txtPrecoCusto.Clear();
            cboMateriaPrima.Focus();
        }

        private void BtnRemItem_Click(object sender, EventArgs e)
        {
            var it = dgvItens.CurrentRow?.DataBoundItem as EntradaMateriaPrimaItem;
            if (it == null) return;
            _itens.Remove(it);
            AtualizarGridItens();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new EntradaEstoque { Data = DateTime.Today, Responsavel = SessaoAtual.Login, MatePouFerra = "M" };
            _itens = new List<EntradaMateriaPrimaItem>();
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtResponsavel.Focus();
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.Codigo <= 0) { MessageBox.Show("Selecione uma entrada para alterar.", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (_itens.Count == 0)
            {
                MessageBox.Show("Inclua pelo menos uma matéria-prima antes de salvar.", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var forn = cboFornecedor.SelectedItem as Fornecedor;
                bool novo = _atual == null || _atual.Codigo <= 0;
                var cab = _atual ?? new EntradaEstoque();
                cab.Data = dtpData.Value.Date;
                cab.Responsavel = txtResponsavel.Text.Trim();
                cab.CodFornecedor = (forn != null && forn.Codigo > 0) ? (int?)forn.Codigo : null;
                cab.NomeFornecedor = (forn != null && forn.Codigo > 0) ? forn.RazaoSocial : string.Empty;
                cab.PedidoN = txtPedidoN.Text.Trim();
                cab.Obs = txtObs.Text;
                cab.MatePouFerra = "M";

                int id = await _repo.SalvarEntradaMpComEstoqueAsync(cab, _itens, chkAtualizarEstoque.Checked);
                cab.Codigo = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INSERT" : "UPDATE", "est_entradas", id.ToString(),
                    $"Movimentação MP #{id} ({_itens.Count} itens, estoque={(chkAtualizarEstoque.Checked ? "atualizado" : "pendente")})");

                _atual = cab;
                _itens = await _repo.ListarItensEntradaMpAsync(id);
                DefinirModoEdicao(false);
                ExibirAtual();
                await CarregarCombosAsync();
                await PesquisarAsync();
                MessageBox.Show("Movimentação salva e estoque atualizado com sucesso!", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar movimentação: {ex.Message}", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_atual != null && _atual.Codigo > 0)
            {
                _itens = await _repo.ListarItensEntradaMpAsync(_atual.Codigo);
                ExibirAtual();
            }
            else ExibirAtual();
            lblStatus.Text = "Alteração cancelada (estoque preservado).";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.Codigo <= 0) return;
            if (MessageBox.Show($"Deseja excluir a movimentação #{_atual.Codigo} e estornar o saldo no estoque?", "Excluir Movimentação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                int id = _atual.Codigo;
                await _repo.ExcluirEntradaMpAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "est_entradas", id.ToString(), $"Excluiu movimentação MP #{id} com estorno de estoque");
                _atual = null;
                ExibirAtual();
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
                MessageBox.Show("Movimentação excluída e estoque estornado com sucesso.", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Entrada / Saída MP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLocalizar_Click(object sender, EventArgs e) { tabMain.SelectedTab = tabPesquisa; txtPesqForn.Focus(); }
        private void BtnSair_Click(object sender, EventArgs e) => Close();
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirSelecionadoAsync(); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirSelecionadoAsync(); } }

        private void FrmEntradaMateriaPrima_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_emEdicao) BtnCancelar_Click(this, EventArgs.Empty);
                else Close();
            }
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
