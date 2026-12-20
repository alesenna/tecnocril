using System;
using System.Collections.Generic;
using System.Drawing;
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

namespace Tecnocril.WinForms.Forms.Financeiro
{
    public partial class FrmComprasFornecedor : Form
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");
        private readonly ComprasComissoesRepository _repo;
        private readonly FornecedorRepository _fornRepo;
        private readonly CondicaoPagamentoRepository _condRepo;
        private readonly MateriaPrimaRepository _mpRepo;
        private readonly UsuarioRepository _userRepo;

        private List<CondicaoPagamento> _condicoes = new List<CondicaoPagamento>();
        private CompraFornecedor _atual;
        private List<CompraFornecedorItem> _itens = new List<CompraFornecedorItem>();
        private List<ContaPagar> _duplicatas = new List<ContaPagar>();
        private bool _emEdicao;

        public FrmComprasFornecedor()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new ComprasComissoesRepository(factory);
            _fornRepo = new FornecedorRepository(factory);
            _condRepo = new CondicaoPagamentoRepository(factory);
            _mpRepo = new MateriaPrimaRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            txtFrete.Leave += (s, e) => RecalcularTotaisTela();
            txtIpi.Leave += (s, e) => RecalcularTotaisTela();
            txtDesc1.Leave += (s, e) => RecalcularTotaisTela();
            txtPesqForn.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarAsync(); } };
            txtPesqDoc.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarAsync(); } };

            DefinirModoEdicao(false);
        }

        private async void FrmComprasFornecedor_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            _condicoes = new List<CondicaoPagamento> { new CondicaoPagamento { CodCondPag = 0, Descricao = "(Sem condição definida)" } };
            _condicoes.AddRange(await _condRepo.ListarAsync());
            cboCondPagto.DisplayMember = nameof(CondicaoPagamento.Descricao);
            cboCondPagto.ValueMember = nameof(CondicaoPagamento.CodCondPag);
            cboCondPagto.DataSource = _condicoes;

            await PesquisarAsync();
        }

        private void DefinirModoEdicao(bool edit)
        {
            _emEdicao = edit;
            txtPedidoN.ReadOnly = !edit;
            txtNf.ReadOnly = !edit;
            cboStatus.Enabled = edit;
            dtpPedido.Enabled = edit;
            dtpSaida.Enabled = edit;
            dtpFechamento.Enabled = edit;
            txtFornecedor.ReadOnly = !edit;
            btnBuscarForn.Enabled = edit;
            cboCondPagto.Enabled = edit;
            txtTransp.ReadOnly = !edit;
            txtPrazo.ReadOnly = !edit;
            txtFrete.ReadOnly = !edit;
            txtIpi.ReadOnly = !edit;
            txtDesc1.ReadOnly = !edit;
            txtObs.ReadOnly = !edit;

            btnAddMp.Enabled = edit;
            btnAddLivre.Enabled = edit;
            btnRemItem.Enabled = edit;

            bool temReg = _atual != null && _atual.Codigo > 0;
            btnNovo.Enabled = !edit;
            btnAlterar.Enabled = !edit && temReg;
            btnSalvar.Enabled = edit;
            btnCancelar.Enabled = edit;
            btnExcluir.Enabled = !edit && temReg;
            btnGerarDuplicatas.Enabled = !edit && temReg;
            btnImprimir.Enabled = !edit && temReg;
            lblStatus.Text = edit ? "Modo Edição (F5 Salvar | F3 Cancelar)" : (temReg ? $"Compra #{_atual.Codigo} — {_atual.StatusCompra}" : "Modo Consulta");
        }

        private async Task PesquisarAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string st = cboPesqStatus.SelectedItem?.ToString() ?? "TODOS";
                if (st == "TODOS") st = string.Empty;
                var lista = await _repo.ListarComprasAsync(txtPesqForn.Text, txtPesqDoc.Text, st, limit: 600);
                UiHelpers.BindSortableGrid(dgvCompras, lista);
                OcultarTodas(dgvCompras);
                int i = 0;
                ShowCol(dgvCompras, nameof(CompraFornecedor.Codigo), "Cód.", 62, displayIndex: i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.StatusCompra), "Status", 88, displayIndex: i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.PedidoN), "Pedido Nº", 82, displayIndex: i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.NfFornecedor), "NF Forn.", 92, displayIndex: i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.DataPedido), "Dt. Pedido", 86, "dd/MM/yyyy", false, i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.DataSaida), "Dt. Entrega", 86, "dd/MM/yyyy", false, i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.NomeFornecedor), "Fornecedor", 280, displayIndex: i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.ValorBruto), "Bruto (R$)", 104, "N2", true, i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.ValorLiquido), "Líquido (R$)", 110, "N2", true, i++);
                ShowCol(dgvCompras, nameof(CompraFornecedor.NomeCondPagto), "Cond. Pgto", 140, displayIndex: i++);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao listar compras: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void DgvCompras_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvCompras.Rows[e.RowIndex].DataBoundItem as CompraFornecedor;
            if (item == null) return;
            if (dgvCompras.Columns[e.ColumnIndex].DataPropertyName == nameof(CompraFornecedor.StatusCompra))
            {
                if (item.StatusCompra == "LIBERADO")
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                }
                else if (item.StatusCompra == "ENTREGUE")
                {
                    e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                    e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175);
                }
                else
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                }
                e.CellStyle.Font = new Font(dgvCompras.Font, FontStyle.Bold);
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();

        private async void DgvCompras_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var sel = dgvCompras.Rows[e.RowIndex].DataBoundItem as CompraFornecedor;
            if (sel == null) return;
            await CarregarCompraAsync(sel);
            tabMain.SelectedTab = tabDados;
        }

        private async Task CarregarCompraAsync(CompraFornecedor c)
        {
            _atual = c;
            _itens = c.Codigo > 0 ? await _repo.ListarItensCompraAsync(c.Codigo) : new List<CompraFornecedorItem>();
            _duplicatas = c.Codigo > 0 ? await _repo.ListarDuplicatasCompraAsync(c.Codigo) : new List<ContaPagar>();

            txtCodigo.Text = c.Codigo > 0 ? c.Codigo.ToString() : string.Empty;
            txtPedidoN.Text = c.PedidoN ?? string.Empty;
            txtNf.Text = c.NfFornecedor ?? string.Empty;
            int idxSt = cboStatus.FindStringExact(string.IsNullOrWhiteSpace(c.StatusCompra) ? "PENDENTE" : c.StatusCompra);
            cboStatus.SelectedIndex = idxSt >= 0 ? idxSt : 0;
            UiHelpers.SetOptionalDate(dtpPedido, c.DataPedido);
            UiHelpers.SetOptionalDate(dtpSaida, c.DataSaida);
            UiHelpers.SetOptionalDate(dtpFechamento, c.DataFechamento);
            txtFornecedor.Text = c.NomeFornecedor ?? string.Empty;
            cboCondPagto.SelectedValue = c.CodCondPag ?? 0;
            txtTransp.Text = c.NomeTrans ?? string.Empty;
            txtPrazo.Text = c.PrazoEntForn ?? string.Empty;
            txtFrete.Text = c.Frete.ToString("N2", PtBr);
            txtIpi.Text = c.Ipi.ToString("N2", PtBr);
            txtDesc1.Text = c.TotalDesconto.ToString("N2", PtBr);
            txtObs.Text = c.ObsFornecedor ?? string.Empty;

            BindItens();
            BindDuplicatas();
            RecalcularTotaisTela();
            DefinirModoEdicao(false);
        }

        private void BindItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            OcultarTodas(dgvItens);
            int i = 0;
            ShowCol(dgvItens, nameof(CompraFornecedorItem.Produto), "Cód. MP", 72, displayIndex: i++);
            ShowCol(dgvItens, nameof(CompraFornecedorItem.DescProd), "Descrição do Item", 320, displayIndex: i++);
            ShowCol(dgvItens, nameof(CompraFornecedorItem.Quant), "Quantidade", 96, "N3", true, i++);
            ShowCol(dgvItens, nameof(CompraFornecedorItem.ValorFor), "Unitário (R$)", 104, "N2", true, i++);
            ShowCol(dgvItens, nameof(CompraFornecedorItem.TotalFor), "Total (R$)", 114, "N2", true, i++);
            ShowCol(dgvItens, nameof(CompraFornecedorItem.Comp), "Conferido", 78, displayIndex: i++);
            ShowCol(dgvItens, nameof(CompraFornecedorItem.ObsProduto), "Observação", 220, displayIndex: i++);
        }

        private void BindDuplicatas()
        {
            UiHelpers.BindSortableGrid(dgvDuplicatas, _duplicatas);
            OcultarTodas(dgvDuplicatas);
            int i = 0;
            ShowCol(dgvDuplicatas, nameof(ContaPagar.SituacaoTexto), "Situação", 92, displayIndex: i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.DupNumero), "Duplicata", 92, displayIndex: i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.Parcelamento), "Parc.", 54, displayIndex: i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.Vencimento), "Vencimento", 88, "dd/MM/yyyy", false, i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.Valor), "Valor (R$)", 106, "N2", true, i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.TotalPago), "Pago (R$)", 106, "N2", true, i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.DataPgto), "Dt. Pgto", 88, "dd/MM/yyyy", false, i++);
            ShowCol(dgvDuplicatas, nameof(ContaPagar.FormaPgto), "Forma Pgto", 96, displayIndex: i++);
        }

        private void RecalcularTotaisTela()
        {
            decimal bruto = _itens.Count > 0 ? _itens.Sum(x => x.TotalFor) : (_atual?.ValorBruto ?? 0m);
            decimal frete = FinanceiroDialogs.ParseDec(txtFrete.Text);
            decimal ipi = FinanceiroDialogs.ParseDec(txtIpi.Text);
            decimal desc = FinanceiroDialogs.ParseDec(txtDesc1.Text);
            decimal liq = Math.Max(0m, Math.Round(bruto + frete + ipi - desc, 2));
            txtValorBruto.Text = bruto.ToString("N2", PtBr);
            txtValorLiquido.Text = liq.ToString("N2", PtBr);
        }

        private async void BtnNovo_Click(object sender, EventArgs e)
        {
            var nova = new CompraFornecedor { DataPedido = DateTime.Today, StatusCompra = "PENDENTE" };
            await CarregarCompraAsync(nova);
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtFornecedor.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFornecedor.Text))
            {
                MessageBox.Show("Informe o fornecedor.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFornecedor.Focus();
                return;
            }
            var c = _atual ?? new CompraFornecedor();
            c.PedidoN = txtPedidoN.Text.Trim();
            c.NfFornecedor = txtNf.Text.Trim();
            c.StatusCompra = cboStatus.SelectedItem?.ToString() ?? "PENDENTE";
            c.DataPedido = UiHelpers.GetOptionalDate(dtpPedido);
            c.DataSaida = UiHelpers.GetOptionalDate(dtpSaida);
            c.DataFechamento = UiHelpers.GetOptionalDate(dtpFechamento);
            c.NomeFornecedor = txtFornecedor.Text.Trim();
            var cond = cboCondPagto.SelectedItem as CondicaoPagamento;
            c.CodCondPag = (cond != null && cond.CodCondPag > 0) ? cond.CodCondPag : (int?)null;
            c.NomeCondPagto = (cond != null && cond.CodCondPag > 0) ? cond.Descricao : string.Empty;
            c.NomeTrans = txtTransp.Text.Trim();
            c.PrazoEntForn = txtPrazo.Text.Trim();
            c.Frete = FinanceiroDialogs.ParseDec(txtFrete.Text);
            c.Ipi = FinanceiroDialogs.ParseDec(txtIpi.Text);
            c.ValorDesc1 = FinanceiroDialogs.ParseDec(txtDesc1.Text);
            c.ObsFornecedor = txtObs.Text.Trim();

            try
            {
                bool novo = c.Codigo <= 0;
                int id = await _repo.SalvarCompraAsync(c, _itens);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INCLUSAO_COMPRA" : "ALTERACAO_COMPRA", "FIN_COMPRAS_FORNECEDOR", id.ToString(), $"Fornecedor: {c.NomeFornecedor} | Líquido: {c.ValorLiquido:N2}");
                await CarregarCompraAsync(c);
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar compra: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (_atual != null && _atual.Codigo > 0) await CarregarCompraAsync(_atual);
            else DefinirModoEdicao(false);
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            if (MessageBox.Show($"Excluir a compra #{_atual.Codigo} ({_atual.NomeFornecedor}) e suas duplicatas em aberto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirCompraAsync(_atual.Codigo);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "EXCLUSAO_COMPRA", "FIN_COMPRAS_FORNECEDOR", _atual.Codigo.ToString(), _atual.NomeFornecedor);
                _atual = null;
                DefinirModoEdicao(false);
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Excluir Compra", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnBuscarForn_Click(object sender, EventArgs e)
        {
            var lista = await _fornRepo.ListarAsync(txtFornecedor.Text, limit: 250);
            using (var dlg = new Form { Text = "Selecionar Fornecedor", Size = new Size(700, 440), StartPosition = FormStartPosition.CenterParent })
            {
                var grid = CriarGrid();
                var rod = new Panel { Dock = DockStyle.Bottom, Height = 40 };
                var ok = new Button { Text = "Selecionar", DialogResult = DialogResult.OK, Location = new Point(510, 6), Size = new Size(88, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(604, 6), Size = new Size(76, 28) };
                rod.Controls.AddRange(new Control[] { ok, can });
                dlg.Controls.AddRange(new Control[] { grid, rod });
                UiHelpers.BindSortableGrid(grid, lista);
                OcultarTodas(grid);
                ShowCol(grid, nameof(Fornecedor.Codigo), "Cód.", 60);
                ShowCol(grid, nameof(Fornecedor.RazaoSocial), "Fornecedor", 300);
                ShowCol(grid, nameof(Fornecedor.Cgc), "CNPJ", 130);
                ShowCol(grid, nameof(Fornecedor.Cidade), "Cidade", 140);

                Fornecedor sel = null;
                grid.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) { sel = grid.Rows[ev.RowIndex].DataBoundItem as Fornecedor; dlg.DialogResult = DialogResult.OK; } };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    sel = sel ?? grid.CurrentRow?.DataBoundItem as Fornecedor;
                    if (sel != null)
                    {
                        if (_atual == null) _atual = new CompraFornecedor();
                        _atual.CodFornecedor = sel.Codigo;
                        txtFornecedor.Text = sel.RazaoSocial;
                    }
                }
            }
        }

        private async void BtnAddMp_Click(object sender, EventArgs e)
        {
            var mps = await _mpRepo.ListarAsync(limit: 500);
            using (var dlg = new Form { Text = "Incluir Matéria-Prima na Compra", Size = new Size(720, 480), StartPosition = FormStartPosition.CenterParent })
            {
                var pnl = new Panel { Dock = DockStyle.Bottom, Height = 74, BackColor = Color.FromArgb(248, 250, 252) };
                var lQ = new Label { Text = "Quantidade:", Location = new Point(12, 10), AutoSize = true };
                var txtQ = new TextBox { Location = new Point(12, 28), Width = 110, Text = "1,00" };
                var lV = new Label { Text = "Preço Unitário (R$):", Location = new Point(134, 10), AutoSize = true };
                var txtV = new TextBox { Location = new Point(134, 28), Width = 120, Text = "0,00" };
                var ok = new Button { Text = "Adicionar Item", Location = new Point(460, 24), Size = new Size(126, 30), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(594, 24), Size = new Size(92, 30), FlatStyle = FlatStyle.Flat };
                pnl.Controls.AddRange(new Control[] { lQ, txtQ, lV, txtV, ok, can });
                var grid = CriarGrid();
                dlg.Controls.AddRange(new Control[] { grid, pnl });

                UiHelpers.BindSortableGrid(grid, mps);
                OcultarTodas(grid);
                ShowCol(grid, nameof(MateriaPrima.CodMateriaPrima), "Cód.", 62);
                ShowCol(grid, nameof(MateriaPrima.Descricao), "Matéria-Prima", 300);
                ShowCol(grid, nameof(MateriaPrima.Unidade), "Un.", 54);
                ShowCol(grid, nameof(MateriaPrima.Estoque), "Estoque", 86, "N2", true);
                ShowCol(grid, nameof(MateriaPrima.Preco), "Preço Ref.", 94, "N2", true);

                grid.SelectionChanged += (s, ev) =>
                {
                    var mp = grid.CurrentRow?.DataBoundItem as MateriaPrima;
                    if (mp != null) txtV.Text = mp.Preco.ToString("N2", PtBr);
                };

                ok.Click += (s, ev) =>
                {
                    var mp = grid.CurrentRow?.DataBoundItem as MateriaPrima;
                    decimal q = FinanceiroDialogs.ParseDec(txtQ.Text);
                    decimal v = FinanceiroDialogs.ParseDec(txtV.Text);
                    if (mp == null || q <= 0 || v <= 0)
                    {
                        MessageBox.Show("Selecione uma matéria-prima e informe quantidade e preço maiores que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var item = new CompraFornecedorItem { Produto = mp.CodMateriaPrima, DescProd = mp.Descricao, Quant = q, ValorFor = v, Comp = "N" };
                    item.Recalcular();
                    _itens.Add(item);
                    dlg.DialogResult = DialogResult.OK;
                };

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    BindItens();
                    RecalcularTotaisTela();
                }
            }
        }

        private void BtnAddLivre_Click(object sender, EventArgs e)
        {
            using (var dlg = new Form { Text = "Incluir Item Livre / Serviço", Size = new Size(460, 230), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var l1 = new Label { Text = "Descrição:", Location = new Point(14, 12), AutoSize = true };
                var txtD = new TextBox { Location = new Point(14, 30), Width = 414 };
                var l2 = new Label { Text = "Quantidade:", Location = new Point(14, 66), AutoSize = true };
                var txtQ = new TextBox { Location = new Point(14, 84), Width = 120, Text = "1,00" };
                var l3 = new Label { Text = "Valor Unitário (R$):", Location = new Point(148, 66), AutoSize = true };
                var txtV = new TextBox { Location = new Point(148, 84), Width = 140, Text = "0,00" };
                var ok = new Button { Text = "Adicionar", Location = new Point(246, 134), Size = new Size(88, 30), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(340, 134), Size = new Size(88, 30), FlatStyle = FlatStyle.Flat };
                ok.Click += (s, ev) =>
                {
                    decimal q = FinanceiroDialogs.ParseDec(txtQ.Text);
                    decimal v = FinanceiroDialogs.ParseDec(txtV.Text);
                    if (string.IsNullOrWhiteSpace(txtD.Text) || q <= 0 || v <= 0) { MessageBox.Show("Preencha descrição, quantidade e valor.", "Validação"); return; }
                    var it = new CompraFornecedorItem { DescProd = txtD.Text.Trim(), Quant = q, ValorFor = v, Comp = "N" };
                    it.Recalcular();
                    _itens.Add(it);
                    dlg.DialogResult = DialogResult.OK;
                };
                dlg.Controls.AddRange(new Control[] { l1, txtD, l2, txtQ, l3, txtV, ok, can });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    BindItens();
                    RecalcularTotaisTela();
                }
            }
        }

        private void BtnRemItem_Click(object sender, EventArgs e)
        {
            var sel = dgvItens.CurrentRow?.DataBoundItem as CompraFornecedorItem;
            if (sel == null) return;
            _itens.Remove(sel);
            BindItens();
            RecalcularTotaisTela();
        }

        private async void BtnGerarDuplicatas_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            if (_atual.ValorLiquido <= 0)
            {
                MessageBox.Show("Valor líquido da compra deve ser maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new Form { Text = $"Gerar Duplicatas a Pagar — Compra #{_atual.Codigo}", Size = new Size(440, 265), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var l1 = new Label { Text = $"Fornecedor: {_atual.NomeFornecedor}\nValor Líquido a Parcelar: {_atual.ValorLiquido:C2}", Location = new Point(14, 10), Size = new Size(400, 38), Font = new Font("Segoe UI", 8.8F, FontStyle.Bold) };
                var lDt = new Label { Text = "Data Base:", Location = new Point(14, 58), AutoSize = true };
                var dtpBase = new DateTimePicker { Location = new Point(14, 76), Width = 120, Format = DateTimePickerFormat.Short, Value = _atual.DataFechamento ?? _atual.DataSaida ?? _atual.DataPedido ?? DateTime.Today };
                var lP = new Label { Text = "Nº Parcelas:", Location = new Point(148, 58), AutoSize = true };
                var numP = new NumericUpDown { Location = new Point(148, 76), Width = 76, Minimum = 1, Maximum = 36, Value = 1 };
                var lF = new Label { Text = "Forma Pgto:", Location = new Point(238, 58), AutoSize = true };
                var cboF = new ComboBox { Location = new Point(238, 76), Width = 172 };
                cboF.Items.AddRange(new object[] { "Boleto", "PIX", "Transferência / TED", "Cheque", "Dinheiro", "Cartão" });
                cboF.SelectedIndex = 0;

                var condSel = _condicoes.FirstOrDefault(x => x.CodCondPag == (_atual.CodCondPag ?? 0));
                if (condSel != null && condSel.CodCondPag > 0 && condSel.NParcelas > 0)
                    numP.Value = Math.Min(36, Math.Max(1, condSel.NParcelas));

                var lblInfo = new Label { Text = "A diferença de centavos será ajustada automaticamente na última parcela.\nO status da compra será atualizado para LIBERADO.", Location = new Point(14, 114), Size = new Size(400, 38), ForeColor = Color.FromArgb(71, 85, 105) };
                var ok = new Button { Text = "Gerar Duplicatas", DialogResult = DialogResult.OK, Location = new Point(206, 168), Size = new Size(120, 32), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(332, 168), Size = new Size(80, 32), FlatStyle = FlatStyle.Flat };
                dlg.Controls.AddRange(new Control[] { l1, lDt, dtpBase, lP, numP, lF, cboF, lblInfo, ok, can });

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    int[] dias = (condSel != null && condSel.CodCondPag > 0)
                        ? new[] { condSel.Dias1, condSel.Dias2, condSel.Dias3, condSel.Dias4, condSel.Dias5, condSel.Dias6 }
                        : null;
                    _atual.DataFechamento = dtpBase.Value.Date;
                    var parcelas = FinanceiroDialogs.GerarParcelasExatas(_atual.ValorLiquido, dtpBase.Value.Date, (int)numP.Value, dias);
                    await _repo.GerarDuplicatasCompraAsync(_atual, parcelas, cboF.Text);
                    _atual.StatusCompra = "LIBERADO";
                    await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "GERAR_DUP_COMPRA", "FIN_CONTAS_PAGAR", _atual.Codigo.ToString(), $"{parcelas.Count} parcela(s) total {_atual.ValorLiquido:N2}");
                    await CarregarCompraAsync(_atual);
                    await PesquisarAsync();
                    tabSub.SelectedTab = tabDuplicatas;
                    MessageBox.Show($"{parcelas.Count} duplicata(s) gerada(s) em Contas a Pagar com sucesso!", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gerar Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            RelatorioEtapa7BHelper.AbrirPedidoCompra(this, _atual, _itens);
        }

        private void FrmComprasFornecedor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            else if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
        }

        private static void OcultarTodas(DataGridView dgv)
        {
            foreach (DataGridViewColumn c in dgv.Columns) c.Visible = false;
        }

        private static void ShowCol(DataGridView dgv, string prop, string header, int width, string fmt = null, bool right = false, int? displayIndex = null)
        {
            var col = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => string.Equals(c.DataPropertyName, prop, StringComparison.OrdinalIgnoreCase));
            if (col == null) return;
            col.Visible = true;
            col.HeaderText = header;
            col.Width = width;
            if (!string.IsNullOrEmpty(fmt)) col.DefaultCellStyle.Format = fmt;
            if (right) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (displayIndex.HasValue && displayIndex.Value < dgv.Columns.Count) col.DisplayIndex = displayIndex.Value;
        }
    }
}
