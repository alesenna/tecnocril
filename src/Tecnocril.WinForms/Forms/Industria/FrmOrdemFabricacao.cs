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
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Industria
{
    public partial class FrmOrdemFabricacao : Form
    {
        private readonly OrdemFabricacaoRepository _repo;
        private readonly FormulacaoRepository _formRepo;
        private readonly PedidoRepository _pedRepo;
        private readonly UsuarioRepository _userRepo;

        private readonly Pedido _pedidoInicial;
        private List<OrdemFabricacao> _lista = new List<OrdemFabricacao>();
        private List<Formulacao> _formProds = new List<Formulacao>();
        private List<Formulacao> _formCors = new List<Formulacao>();
        private OrdemFabricacao _atual;
        private List<PedidoItemOfLookup> _itensPedido = new List<PedidoItemOfLookup>();
        private List<OfProduto> _prodOf = new List<OfProduto>();
        private List<OfMateriaPrima> _mpOf = new List<OfMateriaPrima>();
        private bool _emEdicao;

        public FrmOrdemFabricacao() : this(null) { }

        public FrmOrdemFabricacao(Pedido pedidoOrigem)
        {
            _pedidoInicial = pedidoOrigem;
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new OrdemFabricacaoRepository(factory);
            _formRepo = new FormulacaoRepository(factory);
            _pedRepo = new PedidoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmOrdemFabricacao_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarFormulacoesAsync();
            await PesquisarAsync();

            if (_pedidoInicial != null)
            {
                await IniciarNovaOfComPedidoAsync(_pedidoInicial);
            }
        }

        private async Task CarregarFormulacoesAsync()
        {
            var todas = await _formRepo.ListarAsync(limit: 3000);
            _formProds = todas.Where(f => !string.Equals(f.ProdOuCor, "C", StringComparison.OrdinalIgnoreCase)).ToList();
            if (_formProds.Count == 0) _formProds = todas;

            _formCors = new List<Formulacao> { new Formulacao { CodFormulacao = 0, DescricaoProduto = "(Sem Cor / Padrão)" } };
            _formCors.AddRange(todas.Where(f => string.Equals(f.ProdOuCor, "C", StringComparison.OrdinalIgnoreCase)));

            cboFormProd.DisplayMember = nameof(Formulacao.DescricaoProduto);
            cboFormProd.ValueMember = nameof(Formulacao.CodFormulacao);
            cboFormProd.DataSource = _formProds;

            cboFormCor.DisplayMember = nameof(Formulacao.DescricaoProduto);
            cboFormCor.ValueMember = nameof(Formulacao.CodFormulacao);
            cboFormCor.DataSource = _formCors;
        }

        private async Task PesquisarAsync()
        {
            try
            {
                _lista = await _repo.ListarAsync(txtPesqPed.Text, txtPesqRazao.Text, txtPesqProp.Text, txtPesqObra.Text, chkIncluirArq.Checked);
                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                if (dgvPesquisa.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.CodigoOf), "OF Nº", 65);
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.Data), "Data", 88, "dd/MM/yyyy");
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.RazaoCliente), "Cliente", 240);
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.PedidoN), "Pedido Nº", 85);
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.PropN), "Proposta", 95);
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.Obra), "Obra", 220);
                    ShowCol(dgvPesquisa, nameof(OrdemFabricacao.Lancado), "Responsável", 130);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao listar OFs: {ex.Message}", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AbrirOfAsync(OrdemFabricacao of)
        {
            if (of == null) return;
            _atual = of;
            ExibirCabecalho();
            await RecarregarSubGridsAsync();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirCabecalho()
        {
            if (_atual == null)
            {
                txtCodigoOf.Clear(); dtpData.Value = DateTime.Today; txtResponsavel.Clear();
                txtPedidoN.Clear(); txtPropN.Clear(); txtCliente.Clear(); txtObra.Clear(); txtObs.Clear();
                return;
            }
            txtCodigoOf.Text = _atual.CodigoOf > 0 ? _atual.CodigoOf.ToString() : "(Nova)";
            dtpData.Value = _atual.Data ?? DateTime.Today;
            txtResponsavel.Text = _atual.Lancado ?? string.Empty;
            txtPedidoN.Text = _atual.PedidoN ?? string.Empty;
            txtPropN.Text = _atual.PropN ?? string.Empty;
            txtCliente.Text = _atual.RazaoCliente ?? string.Empty;
            txtObra.Text = _atual.Obra ?? string.Empty;
            txtObs.Text = _atual.Obs ?? string.Empty;
        }

        private async Task RecarregarSubGridsAsync()
        {
            if (_atual == null)
            {
                _itensPedido = new List<PedidoItemOfLookup>();
                _prodOf = new List<OfProduto>();
                _mpOf = new List<OfMateriaPrima>();
            }
            else
            {
                _itensPedido = _atual.CodPedido.HasValue && _atual.CodPedido.Value > 0
                    ? await _repo.ListarProdutosDoPedidoAsync(_atual.CodPedido.Value)
                    : new List<PedidoItemOfLookup>();
                _prodOf = _atual.CodigoOf > 0 ? await _repo.ListarProdutosOfAsync(_atual.CodigoOf) : new List<OfProduto>();
                _mpOf = _atual.CodigoOf > 0 ? await _repo.ListarMateriasPrimasOfAsync(_atual.CodigoOf) : new List<OfMateriaPrima>();
            }

            UiHelpers.BindSortableGrid(dgvProdPedido, _itensPedido);
            if (dgvProdPedido.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvProdPedido.Columns) c.Visible = false;
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.Metros), "Metros", 80, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.TotalKilos), "Total Kg", 90, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.Material), "Material", 260);
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.Cor), "Cor", 150);
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.CodProd), "Cód. Prod", 70);
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.CodFormProd), "Form. Prod", 75);
                ShowCol(dgvProdPedido, nameof(PedidoItemOfLookup.CodFormCor), "Form. Cor", 75);
            }

            UiHelpers.BindSortableGrid(dgvProdOf, _prodOf);
            if (dgvProdOf.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvProdOf.Columns) c.Visible = false;
                ShowCol(dgvProdOf, nameof(OfProduto.Atualizado), "BX", 45);
                ShowCol(dgvProdOf, nameof(OfProduto.Qude), "Qde", 90, "N4", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvProdOf, nameof(OfProduto.Unidade), "Unid.", 55);
                ShowCol(dgvProdOf, nameof(OfProduto.Descricao), "Produto (Formulação)", 280);
                ShowCol(dgvProdOf, nameof(OfProduto.Cor), "Cor (Formulação)", 180);
                ShowCol(dgvProdOf, nameof(OfProduto.CodMaterial), "Cód. Form.", 75);
                ShowCol(dgvProdOf, nameof(OfProduto.CodCor), "Cód. F.Cor", 75);
            }

            UiHelpers.BindSortableGrid(dgvMpOf, _mpOf);
            if (dgvMpOf.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvMpOf.Columns) c.Visible = false;
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.Atualizado), "BX", 45);
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.QuantidadeTotalFab), "QDE TOTAL", 105, "N4", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.Unidade), "Unid.", 55);
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.NomeMateriaP), "Matéria-Prima", 280);
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.QuantidadePedido), "Qde Pedido", 95, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.Traco), "Traço", 85, "N4", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvMpOf, nameof(OfMateriaPrima.Quantidade), "Qde p/ Traço", 95, "N4", DataGridViewContentAlignment.MiddleRight);
            }
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            dtpData.Enabled = edicao;
            txtResponsavel.ReadOnly = !edicao;
            btnBuscarPedido.Enabled = edicao;
            txtPedidoN.ReadOnly = !edicao;
            txtPropN.ReadOnly = !edicao;
            txtCliente.ReadOnly = !edicao;
            txtObra.ReadOnly = !edicao;
            txtObs.ReadOnly = !edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            lblStatus.Text = edicao ? "Editando cabeçalho da OF..." : "Modo Consulta / Operação de Itens";
        }

        private async Task<bool> GarantirCabecalhoSalvoAsync()
        {
            if (_atual == null)
            {
                MessageBox.Show("Crie ou selecione uma Ordem de Fabricação primeiro.", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (_atual.CodigoOf <= 0 || _emEdicao)
            {
                await SalvarCabecalhoInternoAsync(exibirMensagem: false);
            }
            return _atual.CodigoOf > 0;
        }

        private async Task SalvarCabecalhoInternoAsync(bool exibirMensagem)
        {
            bool novo = _atual == null || _atual.CodigoOf <= 0;
            var of = _atual ?? new OrdemFabricacao();
            of.Data = dtpData.Value.Date;
            of.Lancado = txtResponsavel.Text.Trim();
            of.PedidoN = txtPedidoN.Text.Trim();
            of.PropN = txtPropN.Text.Trim();
            of.RazaoCliente = txtCliente.Text.Trim();
            of.Obra = txtObra.Text.Trim();
            of.Obs = txtObs.Text;

            int id = await _repo.SalvarCabecalhoAsync(of);
            of.CodigoOf = id;
            _atual = of;
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INSERT" : "UPDATE", "prod_ordens_fabricacao", id.ToString(),
                $"{(novo ? "Criou" : "Alterou")} OF #{id} (Ped. {of.PedidoN}, Prop. {of.PropN})");

            DefinirModoEdicao(false);
            ExibirCabecalho();
            await PesquisarAsync();
            if (exibirMensagem) MessageBox.Show($"Ordem de Fabricação Nº {id} salva com sucesso!", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task IniciarNovaOfComPedidoAsync(Pedido p)
        {
            _atual = new OrdemFabricacao
            {
                Data = DateTime.Today,
                Lancado = SessaoAtual.Login,
                CodPedido = p.Codigo,
                PedidoN = p.PedidoN?.ToString() ?? string.Empty,
                PropN = p.PropN ?? string.Empty,
                RazaoCliente = p.RazaoSocial ?? string.Empty,
                Obra = p.Obra ?? string.Empty
            };
            ExibirCabecalho();
            await RecarregarSubGridsAsync();
            tabMain.SelectedTab = tabDados;
            tabSub.SelectedTab = tabProdPedido;
            DefinirModoEdicao(true);
            txtResponsavel.Focus();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new OrdemFabricacao { Data = DateTime.Today, Lancado = SessaoAtual.Login };
            _itensPedido = new List<PedidoItemOfLookup>();
            _prodOf = new List<OfProduto>();
            _mpOf = new List<OfMateriaPrima>();
            ExibirCabecalho();
            dgvProdPedido.DataSource = null; dgvProdOf.DataSource = null; dgvMpOf.DataSource = null;
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtResponsavel.Focus();
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa)
            {
                var sel = dgvPesquisa.CurrentRow?.DataBoundItem as OrdemFabricacao;
                if (sel != null) await AbrirOfAsync(sel);
            }
            if (_atual == null || _atual.CodigoOf <= 0) { MessageBox.Show("Selecione uma OF para alterar.", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            try { await SalvarCabecalhoInternoAsync(exibirMensagem: true); }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar OF: {ex.Message}", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_atual != null && _atual.CodigoOf > 0) await AbrirOfAsync(_atual);
            else { _atual = null; ExibirCabecalho(); }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa)
            {
                var sel = dgvPesquisa.CurrentRow?.DataBoundItem as OrdemFabricacao;
                if (sel != null) await AbrirOfAsync(sel);
            }
            if (_atual == null || _atual.CodigoOf <= 0) return;

            if (MessageBox.Show($"Deseja excluir a OF Nº {_atual.CodigoOf}?\n\nTodas as matérias-primas baixadas e produtos prontos lançados por esta OF serão estornados automaticamente no estoque.",
                "Excluir Ordem de Fabricação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int id = _atual.CodigoOf;
                await _repo.ExcluirAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "prod_ordens_fabricacao", id.ToString(), $"Excluiu OF #{id} com estorno completo");
                _atual = null;
                ExibirCabecalho();
                await RecarregarSubGridsAsync();
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
                MessageBox.Show("Ordem de Fabricação excluída e estoques estornados com sucesso.", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir OF: {ex.Message}", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnBuscarPedido_Click(object sender, EventArgs e)
        {
            var pedidos = await _pedRepo.ListarPedidosAsync(limit: 400);
            using (var dlg = new Form { Text = "Selecionar Pedido / Proposta Aprovada", Size = new System.Drawing.Size(880, 500), StartPosition = FormStartPosition.CenterParent })
            {
                var txtBusca = new TextBox { Dock = DockStyle.Top, Font = new System.Drawing.Font("Segoe UI", 9.5F) };
                var dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
                var btnOk = new Button { Text = "Selecionar Pedido", Dock = DockStyle.Bottom, Height = 36, Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold) };

                Action filtrar = () =>
                {
                    string t = txtBusca.Text.Trim();
                    var f = string.IsNullOrEmpty(t) ? pedidos : pedidos.Where(x =>
                        (x.RazaoSocial ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.Obra ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.PropN ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.PedidoN?.ToString() ?? "").Contains(t)).ToList();
                    UiHelpers.BindSortableGrid(dgv, f);
                    foreach (DataGridViewColumn c in dgv.Columns) c.Visible = false;
                    ShowCol(dgv, nameof(Pedido.PedidoN), "Pedido Nº", 85);
                    ShowCol(dgv, nameof(Pedido.PropN), "Proposta", 95);
                    ShowCol(dgv, nameof(Pedido.RazaoSocial), "Cliente", 260);
                    ShowCol(dgv, nameof(Pedido.Obra), "Obra", 240);
                    ShowCol(dgv, nameof(Pedido.Data), "Data", 85, "dd/MM/yyyy");
                };
                Pedido escolhido = null;
                txtBusca.TextChanged += (_, __) => filtrar();
                btnOk.Click += (_, __) => { escolhido = dgv.CurrentRow?.DataBoundItem as Pedido; if (escolhido != null) { dlg.DialogResult = DialogResult.OK; dlg.Close(); } };
                dgv.CellDoubleClick += (_, __) => btnOk.PerformClick();
                dlg.Controls.AddRange(new Control[] { dgv, txtBusca, btnOk });
                filtrar();

                if (dlg.ShowDialog(this) == DialogResult.OK && escolhido != null)
                {
                    if (_atual == null) _atual = new OrdemFabricacao();
                    _atual.CodPedido = escolhido.Codigo;
                    _atual.PedidoN = escolhido.PedidoN?.ToString() ?? string.Empty;
                    _atual.PropN = escolhido.PropN ?? string.Empty;
                    _atual.RazaoCliente = escolhido.RazaoSocial ?? string.Empty;
                    _atual.Obra = escolhido.Obra ?? string.Empty;
                    txtPedidoN.Text = _atual.PedidoN;
                    txtPropN.Text = _atual.PropN;
                    txtCliente.Text = _atual.RazaoCliente;
                    txtObra.Text = _atual.Obra;
                    _itensPedido = await _repo.ListarProdutosDoPedidoAsync(escolhido.Codigo);
                    await RecarregarSubGridsAsync();
                    tabSub.SelectedTab = tabProdPedido;
                }
            }
        }

        private async void BtnFabricarSelecionado_Click(object sender, EventArgs e)
        {
            var it = dgvProdPedido.CurrentRow?.DataBoundItem as PedidoItemOfLookup;
            if (it == null) { MessageBox.Show("Selecione um produto do pedido.", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!it.CodFormProd.HasValue || it.CodFormProd.Value <= 0)
            {
                MessageBox.Show($"O produto '{it.Material}' (Cód. {it.CodProd}) não possui Formulação vinculada no Cadastro de Produtos.\nVincule uma formulação ao produto antes de fabricá-lo.", "Sem Formulação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!await GarantirCabecalhoSalvoAsync()) return;

            int? codCor = it.CodFormCor;
            if (!codCor.HasValue || codCor.Value <= 0)
            {
                if (MessageBox.Show($"A cor '{it.Cor}' não possui Formulação vinculada.\nDeseja incluir o produto na OF mesmo sem formulação de cor?", "Cor sem Formulação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            try
            {
                var prod = new OfProduto
                {
                    CodOf = _atual.CodigoOf,
                    CodMaterial = it.CodFormProd.Value,
                    Qude = it.TotalKilos > 0 ? it.TotalKilos : it.Metros,
                    Unidade = string.IsNullOrWhiteSpace(it.Unid) ? "Kgr" : it.Unid.Substring(0, Math.Min(3, it.Unid.Length)),
                    CodCor = codCor,
                    CodProposta = _atual.CodPedido
                };
                await _repo.SalvarProdutoOfAsync(prod);
                await RecarregarSubGridsAsync();
                tabSub.SelectedTab = tabFabricacao;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao incluir produto na OF: {ex.Message}", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnIncluirProdFab_Click(object sender, EventArgs e)
        {
            if (!await GarantirCabecalhoSalvoAsync()) return;
            var fp = cboFormProd.SelectedItem as Formulacao;
            var fc = cboFormCor.SelectedItem as Formulacao;
            if (fp == null) { MessageBox.Show("Selecione a formulação do produto.", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                var prod = new OfProduto
                {
                    CodOf = _atual.CodigoOf,
                    CodMaterial = fp.CodFormulacao,
                    Descricao = fp.DescricaoProduto,
                    CodCor = (fc != null && fc.CodFormulacao > 0) ? (int?)fc.CodFormulacao : null,
                    Cor = (fc != null && fc.CodFormulacao > 0) ? fc.DescricaoProduto : string.Empty,
                    Qude = ParseDec(txtQdeFab.Text),
                    Unidade = string.IsNullOrWhiteSpace(txtUnidFab.Text) ? "Kgr" : txtUnidFab.Text.Trim(),
                    CodProposta = _atual.CodPedido
                };
                await _repo.SalvarProdutoOfAsync(prod);
                txtQdeFab.Clear();
                await RecarregarSubGridsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnExcluirProdFab_Click(object sender, EventArgs e)
        {
            var sel = dgvProdOf.CurrentRow?.DataBoundItem as OfProduto;
            if (sel == null || _atual == null) return;
            if (MessageBox.Show($"Excluir o produto '{sel.Descricao}' desta OF?", "Excluir Item OF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirProdutoOfAsync(sel.CodProdOf, _atual.CodigoOf);
                await RecarregarSubGridsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnAlterarFormulacao_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmFormulacao()) frm.ShowDialog(this);
            await CarregarFormulacoesAsync();
        }

        private async void BtnEntradaProdPronto_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.CodigoOf <= 0) return;
            try
            {
                int n = await _repo.AcrescentarProdutosProntosEstoqueAsync(_atual.CodigoOf);
                await RecarregarSubGridsAsync();
                MessageBox.Show(n > 0 ? $"{n} produto(s) acabado(s) acrescentado(s) ao Estoque de Produtos Prontos!" : "Todos os produtos desta OF já foram lançados no estoque.",
                    "Estoque Produto Pronto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnEstornarProdPronto_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.CodigoOf <= 0) return;
            if (MessageBox.Show("Deseja estornar os produtos acabados desta OF do Estoque de Produtos Prontos?", "Estornar Produto Pronto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int n = await _repo.EstornarProdutosProntosEstoqueAsync(_atual.CodigoOf);
                await RecarregarSubGridsAsync();
                MessageBox.Show(n > 0 ? $"{n} produto(s) estornado(s) do Estoque de Produtos Prontos." : "Nenhum produto desta OF estava lançado no estoque.",
                    "Estoque Produto Pronto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnExplodirMp_Click(object sender, EventArgs e)
        {
            if (!await GarantirCabecalhoSalvoAsync()) return;
            try
            {
                int total = await _repo.ExplodirMateriasPrimasAsync(_atual.CodigoOf, _atual.CodPedido);
                await RecarregarSubGridsAsync();
                MessageBox.Show($"Relatório de Matéria-Prima gerado com sucesso ({total} item(ns) explodidos com 4 casas decimais).", "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async void BtnExcluirMpOf_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.CodigoOf <= 0) return;
            if (MessageBox.Show("Deseja excluir a lista de matérias-primas geradas para esta OF?", "Excluir Relatório MP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirMateriasPrimasOfAsync(_atual.CodigoOf);
                await RecarregarSubGridsAsync();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ordem de Fabricação", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async void BtnBaixarMpEstoque_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.CodigoOf <= 0) return;
            try
            {
                int n = await _repo.BaixarMateriasPrimasEstoqueAsync(_atual.CodigoOf);
                await RecarregarSubGridsAsync();
                MessageBox.Show(n > 0 ? $"{n} matéria(s)-prima(s) baixada(s) no estoque com sucesso!" : "Todas as matérias-primas desta OF já estão baixadas.",
                    "Baixa de Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnEstornarMpEstoque_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.CodigoOf <= 0) return;
            if (MessageBox.Show("Deseja retornar todas as matérias-primas baixadas desta OF para o estoque?", "Retornar OF p/ Estoque", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int n = await _repo.EstornarMateriasPrimasEstoqueAsync(_atual.CodigoOf);
                await RecarregarSubGridsAsync();
                MessageBox.Show(n > 0 ? $"{n} matéria(s)-prima(s) estornada(s) para o estoque com sucesso." : "Nenhuma matéria-prima desta OF estava baixada.",
                    "Estorno de Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa)
            {
                var sel = dgvPesquisa.CurrentRow?.DataBoundItem as OrdemFabricacao;
                if (sel != null) await AbrirOfAsync(sel);
            }
            if (_atual == null || _atual.CodigoOf <= 0) { MessageBox.Show("Selecione uma Ordem de Fabricação para imprimir.", "Imprimir OF", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var resp = MessageBox.Show("Deseja imprimir o relatório RESUMIDO (SIM) ou DETALHADO com Matérias-Primas (NÃO)?",
                "Imprimir Ordem de Fabricação", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (resp == DialogResult.Cancel) return;
            bool detalhado = (resp == DialogResult.No);
            RelatorioIndustriaHelper.AbrirOrdemFabricacao(this, _atual, _prodOf, _mpOf, detalhado);
        }

        private void BtnLocalizar_Click(object sender, EventArgs e) { tabMain.SelectedTab = tabPesquisa; txtPesqPed.Focus(); }
        private void BtnSair_Click(object sender, EventArgs e) => Close();
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirOfAsync(dgvPesquisa.CurrentRow?.DataBoundItem as OrdemFabricacao); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirOfAsync(dgvPesquisa.CurrentRow?.DataBoundItem as OrdemFabricacao); } }

        private void FrmOrdemFabricacao_KeyDown(object sender, KeyEventArgs e)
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
