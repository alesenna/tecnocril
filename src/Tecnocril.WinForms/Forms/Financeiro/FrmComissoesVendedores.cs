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
    public partial class FrmComissoesVendedores : Form
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");
        private readonly ComprasComissoesRepository _repo;
        private readonly FinanceiroRepository _finRepo;
        private readonly VendedorRepository _vendRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Vendedor> _vendedores = new List<Vendedor>();
        private List<ComissaoMes> _fechamentos = new List<ComissaoMes>();
        private List<ComissaoItem> _itensAtual = new List<ComissaoItem>();
        private List<VendedorDespesa> _despesasAtual = new List<VendedorDespesa>();

        public FrmComissoesVendedores()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new ComprasComissoesRepository(factory);
            _finRepo = new FinanceiroRepository(factory);
            _vendRepo = new VendedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            dtpMesRef.Value = DateTime.Today;
            dtpPgtoDe.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpPgtoAte.Value = DateTime.Today;
        }

        private async void FrmComissoesVendedores_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            _vendedores = await _vendRepo.ListarAsync();

            cboVendedor.DisplayMember = nameof(Vendedor.NomeCompleto);
            cboVendedor.ValueMember = nameof(Vendedor.CodVendedor);
            cboVendedor.DataSource = _vendedores.ToList();

            var listaDesp = new List<Vendedor> { new Vendedor { CodVendedor = 0, NomeVendedor = "(Todos os Vendedores)" } };
            listaDesp.AddRange(_vendedores);
            cboDespVend.DisplayMember = nameof(Vendedor.NomeCompleto);
            cboDespVend.ValueMember = nameof(Vendedor.CodVendedor);
            cboDespVend.DataSource = listaDesp;

            await CarregarFechamentosAsync();
            await CarregarDespesasAsync();
        }

        private void CboVendedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            var v = cboVendedor.SelectedItem as Vendedor;
            if (v != null && v.Comissao > 0)
                numComissaoPct.Value = Math.Min(50m, Math.Max(0m, v.Comissao));
        }

        private async Task CarregarFechamentosAsync()
        {
            _fechamentos = await _repo.ListarFechamentosComissaoAsync();
            UiHelpers.BindSortableGrid(dgvFechamentos, _fechamentos);
            OcultarTodas(dgvFechamentos);
            int i = 0;
            ShowCol(dgvFechamentos, nameof(ComissaoMes.Codigo), "Cód.", 58, displayIndex: i++);
            ShowCol(dgvFechamentos, nameof(ComissaoMes.CodMes), "Chave / Ref.", 116, displayIndex: i++);
            ShowCol(dgvFechamentos, nameof(ComissaoMes.NomeVendedor), "Vendedor", 240, displayIndex: i++);
            ShowCol(dgvFechamentos, nameof(ComissaoMes.TotalComissao), "Total Comissões (R$)", 132, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(ComissaoMes.TotalDespesas), "(-) Despesas (R$)", 122, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(ComissaoMes.ValorLiquido), "(=) Líquido (R$)", 124, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(ComissaoMes.Obs), "Observação", 260, displayIndex: i++);
        }

        private async void DgvFechamentos_SelectionChanged(object sender, EventArgs e)
        {
            var sel = dgvFechamentos.CurrentRow?.DataBoundItem as ComissaoMes;
            if (sel == null) return;
            await CarregarItensDoFechamentoAsync(sel);
        }

        private async Task CarregarItensDoFechamentoAsync(ComissaoMes sel)
        {
            _itensAtual = await _repo.ListarItensComissaoAsync(sel.CodMes);
            _despesasAtual = await _repo.ListarDespesasVendedorAsync(sel.CodVend, sel.CodMes);

            UiHelpers.BindSortableGrid(dgvItensComissao, _itensAtual);
            OcultarTodas(dgvItensComissao);
            int i = 0;
            ShowCol(dgvItensComissao, nameof(ComissaoItem.CodPedido), "Duplicata / Ref.", 106, displayIndex: i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.DataSaidaProd), "Emissão", 86, "dd/MM/yyyy", false, i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.DataLiquidado), "Dt. Pgto", 86, "dd/MM/yyyy", false, i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.TotalPedido), "Valor Pago (R$)", 114, "N2", true, i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.Frete), "(-) Frete (R$)", 102, "N2", true, i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.Liquido), "Base Líquida (R$)", 118, "N2", true, i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.Comissao), "Comissão %", 86, "N2", true, i++);
            ShowCol(dgvItensComissao, nameof(ComissaoItem.TotalComissao), "Comissão (R$)", 114, "N2", true, i++);

            decimal totCom = _itensAtual.Sum(x => x.TotalComissao);
            decimal totDesp = _despesasAtual.Sum(x => x.Valor);
            decimal liq = totCom - totDesp;
            lblResumoComissao.Text = $"{sel.NomeVendedor} ({sel.CodMes})  |  Títulos: {_itensAtual.Count}  |  Comissão: {totCom:C2}  |  Despesas: {totDesp:C2}  |  A Pagar: {liq:C2}";
        }

        private async void BtnGerarComissao_Click(object sender, EventArgs e)
        {
            var vend = cboVendedor.SelectedItem as Vendedor;
            if (vend == null)
            {
                MessageBox.Show("Selecione um vendedor.", "Comissões", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string mesAno = dtpMesRef.Value.ToString("MM/yyyy");
            try
            {
                var res = await _repo.GerarComissaoVendedorAsync(vend, mesAno, dtpPgtoDe.Value, dtpPgtoAte.Value, numComissaoPct.Value,
                    $"Apuração {dtpPgtoDe.Value:dd/MM/yyyy} a {dtpPgtoAte.Value:dd/MM/yyyy} ({numComissaoPct.Value:N2}%)");
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "GERAR_COMISSAO", "FIN_COMISSAO_MESES", res.CodMes,
                    $"{vend.NomeCompleto}: {res.QtdeTitulos} títulos, comissão {res.TotalComissao:N2}");
                await CarregarFechamentosAsync();
                MessageBox.Show($"Comissão gerada com sucesso!\n\nChave: {res.CodMes}\nTítulos pagos encontrados: {res.QtdeTitulos}\nTotal Comissões: {res.TotalComissao:C2}",
                    "Comissões", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar comissão: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEditarFrete_Click(object sender, EventArgs e)
        {
            var selItem = dgvItensComissao.CurrentRow?.DataBoundItem as ComissaoItem;
            var selFech = dgvFechamentos.CurrentRow?.DataBoundItem as ComissaoMes;
            if (selItem == null || selFech == null) return;

            using (var dlg = new Form { Text = $"Ajustar Frete / % — {selItem.CodPedido}", Size = new Size(380, 200), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var l1 = new Label { Text = "Frete a abater (R$):", Location = new Point(14, 14), AutoSize = true };
                var txtF = new TextBox { Location = new Point(14, 34), Width = 140, Text = selItem.Frete.ToString("N2", PtBr) };
                var l2 = new Label { Text = "Comissão (%):", Location = new Point(176, 14), AutoSize = true };
                var txtP = new TextBox { Location = new Point(176, 34), Width = 140, Text = selItem.Comissao.ToString("N2", PtBr) };
                var ok = new Button { Text = "Recalcular e Salvar", DialogResult = DialogResult.OK, Location = new Point(120, 96), Size = new Size(134, 30), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(260, 96), Size = new Size(80, 30), FlatStyle = FlatStyle.Flat };
                dlg.Controls.AddRange(new Control[] { l1, txtF, l2, txtP, ok, can });
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                selItem.Frete = Math.Max(0m, FinanceiroDialogs.ParseDec(txtF.Text));
                selItem.Comissao = Math.Max(0m, FinanceiroDialogs.ParseDec(txtP.Text));
                await _repo.AtualizarFreteItemComissaoAsync(selItem);
                await CarregarFechamentosAsync();
                await CarregarItensDoFechamentoAsync(selFech);
            }
        }

        private async void BtnEnviarContasPagar_Click(object sender, EventArgs e)
        {
            var sel = dgvFechamentos.CurrentRow?.DataBoundItem as ComissaoMes;
            if (sel == null) return;
            if (sel.ValorLiquido <= 0)
            {
                MessageBox.Show("O valor líquido da comissão é menor ou igual a zero.", "Comissões", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Lançar a comissão líquida de {sel.NomeVendedor} ({sel.ValorLiquido:C2}) no Contas a Pagar?",
                "Integrar Contas a Pagar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var conta = new ContaPagar
            {
                RazaoSocial = $"COMISSÃO - {sel.NomeVendedor}",
                CodPedido2 = sel.CodMes,
                DupNumero = sel.CodMes.Length > 10 ? sel.CodMes.Substring(0, 10) : sel.CodMes,
                DataEmissaoPed = DateTime.Today,
                Vencimento = DateTime.Today.AddDays(5),
                Valor = sel.ValorLiquido,
                FormaPgto = "PIX",
                Local = "Caixa Interno",
                Obs = $"Comissão {sel.CodMes} (Bruto {sel.TotalComissao:N2} - Desp {sel.TotalDespesas:N2})",
                Posicao = "A"
            };
            await _finRepo.SalvarContaPagarAsync(conta);
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "COMISSAO_PARA_PAGAR", "FIN_CONTAS_PAGAR", sel.CodMes, $"{sel.NomeVendedor}: {sel.ValorLiquido:N2}");
            MessageBox.Show("Título de comissão lançado em Contas a Pagar com sucesso!", "Comissões", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnExcluirFechamento_Click(object sender, EventArgs e)
        {
            var sel = dgvFechamentos.CurrentRow?.DataBoundItem as ComissaoMes;
            if (sel == null) return;
            if (MessageBox.Show($"Excluir o fechamento de comissão '{sel.CodMes}' ({sel.NomeVendedor})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await _repo.ExcluirFechamentoComissaoAsync(sel.CodMes);
            await CarregarFechamentosAsync();
        }

        private void BtnImprimirComissao_Click(object sender, EventArgs e)
        {
            var sel = dgvFechamentos.CurrentRow?.DataBoundItem as ComissaoMes;
            if (sel == null) return;
            RelatorioEtapa7BHelper.AbrirComissaoVendedor(this, sel, _itensAtual, _despesasAtual);
        }

        // ==================== ABA 2: DESPESAS DE VENDEDORES ====================
        private async Task CarregarDespesasAsync()
        {
            var v = cboDespVend.SelectedItem as Vendedor;
            int? codV = (v != null && v.CodVendedor > 0) ? v.CodVendedor : (int?)null;
            var lista = await _repo.ListarDespesasVendedorAsync(codV);
            UiHelpers.BindSortableGrid(dgvDespesas, lista);
            OcultarTodas(dgvDespesas);
            int i = 0;
            ShowCol(dgvDespesas, nameof(VendedorDespesa.Codigo), "Cód.", 60, displayIndex: i++);
            ShowCol(dgvDespesas, nameof(VendedorDespesa.Data), "Data", 88, "dd/MM/yyyy", false, i++);
            ShowCol(dgvDespesas, nameof(VendedorDespesa.Mes), "Mês/Ano", 82, displayIndex: i++);
            ShowCol(dgvDespesas, nameof(VendedorDespesa.NomeVendedor), "Vendedor", 220, displayIndex: i++);
            ShowCol(dgvDespesas, nameof(VendedorDespesa.Descricao), "Descrição / Vale", 280, displayIndex: i++);
            ShowCol(dgvDespesas, nameof(VendedorDespesa.Valor), "Valor (R$)", 110, "N2", true, i++);
            ShowCol(dgvDespesas, nameof(VendedorDespesa.CodMes), "Fechamento", 110, displayIndex: i++);
            lblTotalDesp.Text = $"Total: {lista.Sum(x => x.Valor):C2}";
        }

        private async void CboDespVend_SelectedIndexChanged(object sender, EventArgs e) => await CarregarDespesasAsync();

        private async void BtnDespNova_Click(object sender, EventArgs e)
        {
            if (_vendedores.Count == 0) return;
            using (var dlg = new Form { Text = "Nova Despesa / Vale de Vendedor", Size = new Size(440, 260), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var l1 = new Label { Text = "Vendedor:", Location = new Point(14, 12), AutoSize = true };
                var cbo = new ComboBox { Location = new Point(14, 30), Width = 396, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(Vendedor.NomeCompleto), DataSource = _vendedores.ToList() };
                var l2 = new Label { Text = "Data:", Location = new Point(14, 64), AutoSize = true };
                var dtp = new DateTimePicker { Location = new Point(14, 82), Width = 114, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
                var l3 = new Label { Text = "Mês Ref. (MM/AAAA):", Location = new Point(140, 64), AutoSize = true };
                var txtM = new TextBox { Location = new Point(140, 82), Width = 100, Text = DateTime.Today.ToString("MM/yyyy") };
                var l4 = new Label { Text = "Valor (R$):", Location = new Point(252, 64), AutoSize = true };
                var txtV = new TextBox { Location = new Point(252, 82), Width = 158, Text = "0,00" };
                var l5 = new Label { Text = "Descrição:", Location = new Point(14, 118), AutoSize = true };
                var txtD = new TextBox { Location = new Point(14, 136), Width = 396 };
                var ok = new Button { Text = "Salvar", Location = new Point(226, 174), Size = new Size(88, 30), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(320, 174), Size = new Size(88, 30), FlatStyle = FlatStyle.Flat };

                ok.Click += async (s, ev) =>
                {
                    var v = cbo.SelectedItem as Vendedor;
                    decimal val = FinanceiroDialogs.ParseDec(txtV.Text);
                    if (v == null || string.IsNullOrWhiteSpace(txtD.Text) || val <= 0) { MessageBox.Show("Preencha todos os campos.", "Validação"); return; }
                    await _repo.SalvarDespesaVendedorAsync(new VendedorDespesa
                    {
                        CodigoVendedor = v.CodVendedor,
                        Data = dtp.Value.Date,
                        Mes = txtM.Text.Trim(),
                        CodMes = $"V{v.CodVendedor}-{txtM.Text.Trim()}",
                        Descricao = txtD.Text.Trim(),
                        Valor = val
                    });
                    dlg.DialogResult = DialogResult.OK;
                };
                dlg.Controls.AddRange(new Control[] { l1, cbo, l2, dtp, l3, txtM, l4, txtV, l5, txtD, ok, can });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    await CarregarDespesasAsync();
                    await CarregarFechamentosAsync();
                }
            }
        }

        private async void BtnDespExcluir_Click(object sender, EventArgs e)
        {
            var sel = dgvDespesas.CurrentRow?.DataBoundItem as VendedorDespesa;
            if (sel == null) return;
            if (MessageBox.Show($"Excluir despesa '{sel.Descricao}' ({sel.Valor:C2})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await _repo.ExcluirDespesaVendedorAsync(sel.Codigo);
            await CarregarDespesasAsync();
            await CarregarFechamentosAsync();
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
