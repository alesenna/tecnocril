using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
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
    public partial class FrmContasPagar : Form
    {
        private readonly FinanceiroRepository _repo;
        private readonly FornecedorRepository _fornRepo;
        private readonly CondicaoPagamentoRepository _condRepo;
        private readonly UsuarioRepository _userRepo;

        private List<ContaPagar> _contas = new List<ContaPagar>();
        private List<DespesaFixa> _fixas = new List<DespesaFixa>();

        public FrmContasPagar()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new FinanceiroRepository(factory);
            _fornRepo = new FornecedorRepository(factory);
            _condRepo = new CondicaoPagamentoRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            txtFornecedor.KeyDown += Filtro_KeyDown;
            txtDup.KeyDown += Filtro_KeyDown;
            txtForma.KeyDown += Filtro_KeyDown;
        }

        private async void FrmContasPagar_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarContasAsync();
            await PesquisarFixasAsync();
        }

        private async void Filtro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await PesquisarContasAsync();
            }
        }

        private string ObterStatusCodigo()
        {
            string s = cboStatus.SelectedItem?.ToString() ?? "TODOS";
            if (s.StartsWith("A")) return "A";
            if (s.StartsWith("VENC")) return "VENCIDOS";
            if (s.StartsWith("P")) return "P";
            if (s.StartsWith("C")) return "C";
            return string.Empty;
        }

        private async Task PesquisarContasAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var lista = await _repo.ListarContasPagarAsync(
                    UiHelpers.GetOptionalDate(dtpVencDe),
                    UiHelpers.GetOptionalDate(dtpVencAte),
                    UiHelpers.GetOptionalDate(dtpPgtoDe),
                    UiHelpers.GetOptionalDate(dtpPgtoAte),
                    ObterStatusCodigo(),
                    txtFornecedor.Text,
                    txtDup.Text,
                    txtForma.Text,
                    limit: 1500);

                string ori = cboOrigem.SelectedItem?.ToString() ?? "TODAS";
                if (ori.StartsWith("FORN"))
                    lista = lista.Where(x => !string.Equals((x.DupNumero ?? "").Trim(), "FIXA", StringComparison.OrdinalIgnoreCase)).ToList();
                else if (ori.StartsWith("FIXA"))
                    lista = lista.Where(x => string.Equals((x.DupNumero ?? "").Trim(), "FIXA", StringComparison.OrdinalIgnoreCase)).ToList();

                _contas = lista;
                UiHelpers.BindSortableGrid(dgvContas, _contas);
                FormatarGridContas();
                AtualizarKpisEResumo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar Contas a Pagar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void FormatarGridContas()
        {
            OcultarTodas(dgvContas);
            int i = 0;
            ShowCol(dgvContas, nameof(ContaPagar.CodigoDup), "Cód.", 62, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.SituacaoTexto), "Situação", 94, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.DupNumero), "Doc / Dup.", 88, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.CodPedido2), "Ref. / Mês", 86, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.RazaoSocial), "Fornecedor / Favorecido", 260, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.DataEmissaoPed), "Emissão", 84, "dd/MM/yyyy", false, i++);
            ShowCol(dgvContas, nameof(ContaPagar.Vencimento), "Vencimento", 86, "dd/MM/yyyy", false, i++);
            ShowCol(dgvContas, nameof(ContaPagar.DiasAtraso), "Atraso (d)", 68, "N0", true, i++);
            ShowCol(dgvContas, nameof(ContaPagar.Valor), "Nominal (R$)", 102, "N2", true, i++);
            ShowCol(dgvContas, nameof(ContaPagar.Juros), "Juros", 74, "N2", true, i++);
            ShowCol(dgvContas, nameof(ContaPagar.Desconto), "Desc.", 74, "N2", true, i++);
            ShowCol(dgvContas, nameof(ContaPagar.TotalPago), "Pago (R$)", 102, "N2", true, i++);
            ShowCol(dgvContas, nameof(ContaPagar.FaltaPagar), "A Pagar (R$)", 104, "N2", true, i++);
            ShowCol(dgvContas, nameof(ContaPagar.DataPgto), "Dt. Pgto", 84, "dd/MM/yyyy", false, i++);
            ShowCol(dgvContas, nameof(ContaPagar.FormaPgto), "Forma Pgto", 96, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.Local), "Conta / Banco", 96, displayIndex: i++);
            ShowCol(dgvContas, nameof(ContaPagar.Obs), "Observação", 200, displayIndex: i++);
        }

        private void AtualizarKpisEResumo()
        {
            var validos = _contas.Where(t => t.Posicao != "C" && t.Posicao != "X").ToList();
            var abertos = validos.Where(t => t.Posicao == "A").ToList();
            var vencidos = abertos.Where(t => t.DiasAtraso > 0).ToList();

            lblKpiAbertoVal.Text = abertos.Sum(t => t.FaltaPagar).ToString("C2");
            lblKpiAbertoSub.Text = $"{abertos.Count} conta(s) em aberto";

            lblKpiVencVal.Text = vencidos.Sum(t => t.FaltaPagar).ToString("C2");
            lblKpiVencSub.Text = $"{vencidos.Count} atrasada(s)";

            lblKpiPagoVal.Text = validos.Sum(t => t.TotalPago).ToString("C2");
            lblKpiPagoSub.Text = $"{validos.Count(t => t.Posicao == "P")} paga(s)";

            var fixasAb = _fixas.Where(f => !string.Equals(f.Posicao, "P", StringComparison.OrdinalIgnoreCase)).ToList();
            lblKpiFixaVal.Text = fixasAb.Sum(f => f.Valor).ToString("C2");
            lblKpiFixaSub.Text = $"{fixasAb.Count} despesa(s) fixa(s) aberta(s)";

            var resumo = validos
                .GroupBy(t => string.IsNullOrWhiteSpace(t.RazaoSocial) ? "(Sem Fornecedor)" : t.RazaoSocial.Trim().ToUpperInvariant())
                .Select(g => new ResumoParceiroFinanceiroRow
                {
                    NomeParceiro = g.Key,
                    QuantidadeTitulos = g.Count(),
                    TotalNominal = g.Sum(x => x.Valor),
                    TotalPago = g.Sum(x => x.TotalPago),
                    TotalVencido = g.Where(x => x.Posicao == "A" && x.DiasAtraso > 0).Sum(x => x.FaltaPagar),
                    TotalAVencer = g.Where(x => x.Posicao == "A" && x.DiasAtraso == 0).Sum(x => x.FaltaPagar),
                    MaiorAtrasoDias = g.Max(x => x.DiasAtraso)
                })
                .OrderByDescending(r => r.TotalVencido)
                .ThenByDescending(r => r.TotalEmAberto)
                .ToList();

            UiHelpers.BindSortableGrid(dgvResumoForn, resumo);
            OcultarTodas(dgvResumoForn);
            int j = 0;
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.NomeParceiro), "Fornecedor / Favorecido", 340, displayIndex: j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.QuantidadeTitulos), "Qtd.", 64, "N0", true, j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.TotalNominal), "Nominal (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.TotalPago), "Pago (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.TotalVencido), "Vencido (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.TotalAVencer), "A Vencer (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.TotalEmAberto), "Total Aberto (R$)", 126, "N2", true, j++);
            ShowCol(dgvResumoForn, nameof(ResumoParceiroFinanceiroRow.MaiorAtrasoDias), "Maior Atraso (d)", 106, "N0", true, j++);
        }

        private void DgvContas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvContas.Rows[e.RowIndex].DataBoundItem as ContaPagar;
            if (item == null) return;
            string sit = item.SituacaoTexto;
            if (sit == "VENCIDO")
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else if (sit == "A VENCER (5D)")
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
            }
            else if (sit == "PAGO")
            {
                e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else if (sit == "CANCELADO")
            {
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarContasAsync();

        private async void BtnLimpar_Click(object sender, EventArgs e)
        {
            dtpVencDe.Checked = false;
            dtpVencAte.Checked = false;
            dtpPgtoDe.Checked = false;
            dtpPgtoAte.Checked = false;
            cboStatus.SelectedIndex = 0;
            cboOrigem.SelectedIndex = 0;
            txtFornecedor.Clear();
            txtDup.Clear();
            txtForma.Clear();
            await PesquisarContasAsync();
        }

        private ContaPagar ContaSelecionada() => dgvContas.CurrentRow?.DataBoundItem as ContaPagar;

        private async void DgvContas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            await PagarSelecionadaAsync();
        }

        private async void BtnPagar_Click(object sender, EventArgs e) => await PagarSelecionadaAsync();

        private async Task PagarSelecionadaAsync()
        {
            var sel = ContaSelecionada();
            if (sel == null)
            {
                MessageBox.Show("Selecione uma conta na grade.", "Contas a Pagar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (sel.Posicao == "P")
            {
                MessageBox.Show("Esta conta já está paga. Utilize 'Estornar Pgto' caso precise reabrir.", "Contas a Pagar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (sel.Posicao == "C" || sel.Posicao == "X")
            {
                MessageBox.Show("Conta cancelada não pode ser paga.", "Contas a Pagar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var req = FinanceiroDialogs.AbrirDialogoBaixa(
                this, false, sel.CodigoDup, sel.DupNumero, sel.RazaoSocial, sel.Vencimento,
                sel.Valor, sel.TotalPago, sel.Local, sel.FormaPgto, sel.Obs, SessaoAtual.Login);
            if (req == null) return;

            try
            {
                await _repo.BaixarContaPagarAsync(req);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "BAIXA_PAGAR", "FIN_CONTAS_PAGAR", sel.CodigoDup.ToString(),
                    $"Doc {sel.DupNumero} - {sel.RazaoSocial} | Pago: {req.ValorPagoAgora:N2} ({req.FormaPgto}) | Fluxo: {req.LancarNoFluxoCaixa}");
                await PesquisarContasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao baixar pagamento: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEstornar_Click(object sender, EventArgs e)
        {
            var sel = ContaSelecionada();
            if (sel == null) return;
            if (sel.Posicao != "P" && sel.TotalPago <= 0)
            {
                MessageBox.Show("Esta conta não possui pagamento para estornar.", "Estorno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Estornar o pagamento da conta '{sel.DupNumero}' ({sel.RazaoSocial})?\n\nA conta voltará para EM ABERTO e a saída automática vinculada no Fluxo de Caixa será removida.",
                "Confirmar Estorno", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                await _repo.EstornarContaPagarAsync(sel.CodigoDup);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "ESTORNO_PAGAR", "FIN_CONTAS_PAGAR", sel.CodigoDup.ToString(), $"Doc {sel.DupNumero} estornado.");
                await PesquisarContasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao estornar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCancelarTitulo_Click(object sender, EventArgs e)
        {
            var sel = ContaSelecionada();
            if (sel == null) return;
            string motivo = FinanceiroDialogs.PedirTextoDialog(this, "Cancelar Conta a Pagar", $"Motivo do cancelamento do título '{sel.DupNumero}':");
            if (motivo == null) return;
            try
            {
                await _repo.CancelarContaPagarAsync(sel.CodigoDup, motivo);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "CANCELAR_PAGAR", "FIN_CONTAS_PAGAR", sel.CodigoDup.ToString(), $"Doc {sel.DupNumero}: {motivo}");
                await PesquisarContasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cancelar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnNovo_Click(object sender, EventArgs e) => await AbrirEditorContaAsync(null);

        private async void BtnEditar_Click(object sender, EventArgs e)
        {
            var sel = ContaSelecionada();
            if (sel == null) return;
            if (sel.Posicao == "P")
            {
                MessageBox.Show("Estorne o pagamento antes de editar a conta.", "Contas a Pagar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            await AbrirEditorContaAsync(sel);
        }

        private async Task AbrirEditorContaAsync(ContaPagar existente)
        {
            bool novo = existente == null;
            var conds = await _condRepo.ListarAsync();
            using (var dlg = new Form
            {
                Text = novo ? "Nova Conta / Parcelamento a Pagar" : $"Editar Conta #{existente.CodigoDup}",
                Size = new Size(550, 410),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                int? codForn = existente?.CodCliente;
                var lForn = new Label { Text = "Fornecedor / Favorecido:", Location = new Point(14, 12), AutoSize = true };
                var txtForn = new TextBox { Location = new Point(14, 30), Width = 418, Text = existente?.RazaoSocial ?? string.Empty };
                var btnBusForn = new Button { Text = "Buscar...", Location = new Point(438, 28), Size = new Size(84, 25), FlatStyle = FlatStyle.Flat };

                var lDoc = new Label { Text = "Nº Doc / NF / Dup:", Location = new Point(14, 64), AutoSize = true };
                var txtDoc = new TextBox { Location = new Point(14, 82), Width = 140, Text = existente?.DupNumero ?? string.Empty };

                var lEmi = new Label { Text = "Emissão:", Location = new Point(164, 64), AutoSize = true };
                var dtpEmi = new DateTimePicker { Location = new Point(164, 82), Width = 114, Format = DateTimePickerFormat.Short, Value = existente?.DataEmissaoPed ?? DateTime.Today };

                var lVenc = new Label { Text = "1º Vencimento:", Location = new Point(288, 64), AutoSize = true };
                var dtpVenc = new DateTimePicker { Location = new Point(288, 82), Width = 114, Format = DateTimePickerFormat.Short, Value = existente?.Vencimento ?? DateTime.Today.AddDays(30) };

                var lVal = new Label { Text = "Valor Total (R$):", Location = new Point(412, 64), AutoSize = true };
                var txtVal = new TextBox { Location = new Point(412, 82), Width = 110, Text = (existente?.Valor ?? 0m).ToString("N2", new CultureInfo("pt-BR")) };

                var lParc = new Label { Text = "Parcelas:", Location = new Point(14, 118), AutoSize = true };
                var numParc = new NumericUpDown { Location = new Point(14, 136), Width = 66, Minimum = 1, Maximum = 36, Value = 1, Enabled = novo };

                var lCond = new Label { Text = "Condição Pgto:", Location = new Point(90, 118), AutoSize = true };
                var cboCond = new ComboBox { Location = new Point(90, 136), Width = 186, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = novo };
                var listaConds = new List<CondicaoPagamento> { new CondicaoPagamento { CodCondPag = 0, Descricao = "(Mensal a partir 1º Venc.)" } };
                listaConds.AddRange(conds);
                cboCond.DisplayMember = nameof(CondicaoPagamento.Descricao);
                cboCond.DataSource = listaConds;

                var lForma = new Label { Text = "Forma Pgto:", Location = new Point(286, 118), AutoSize = true };
                var cboForma = new ComboBox { Location = new Point(286, 136), Width = 118 };
                cboForma.Items.AddRange(new object[] { "Boleto", "PIX", "Transferência / TED", "Dinheiro", "Cheque", "Cartão" });
                cboForma.Text = existente?.FormaPgto ?? "Boleto";

                var lLoc = new Label { Text = "Banco / Conta:", Location = new Point(412, 118), AutoSize = true };
                var cboLoc = new ComboBox { Location = new Point(412, 136), Width = 110 };
                cboLoc.Items.AddRange(new object[] { "Caixa Interno", "Bradesco", "Itaú", "Banco do Brasil", "Sicoob", "Santander" });
                cboLoc.Text = existente?.Local ?? "Caixa Interno";

                var lObs = new Label { Text = "Observação / Histórico:", Location = new Point(14, 174), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 192), Size = new Size(508, 86), Multiline = true, Text = existente?.Obs ?? string.Empty };

                var btnSalvar = new Button { Text = "Salvar", Location = new Point(334, 304), Size = new Size(94, 32), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold) };
                var btnCan = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(434, 304), Size = new Size(88, 32), FlatStyle = FlatStyle.Flat };

                cboCond.SelectedIndexChanged += (s, e) =>
                {
                    var cp = cboCond.SelectedItem as CondicaoPagamento;
                    if (cp != null && cp.CodCondPag > 0 && cp.NParcelas > 0)
                        numParc.Value = Math.Min(36, Math.Max(1, cp.NParcelas));
                };

                btnBusForn.Click += async (s, e) =>
                {
                    var f = await SelecionarFornecedorDialogAsync(txtForn.Text);
                    if (f != null)
                    {
                        codForn = f.Codigo;
                        txtForn.Text = f.RazaoSocial;
                    }
                };

                btnSalvar.Click += async (s, e) =>
                {
                    decimal val = FinanceiroDialogs.ParseDec(txtVal.Text);
                    if (string.IsNullOrWhiteSpace(txtForn.Text) || val <= 0)
                    {
                        MessageBox.Show("Informe o fornecedor/favorecido e um valor maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    try
                    {
                        if (novo)
                        {
                            int nParc = (int)numParc.Value;
                            var cp = cboCond.SelectedItem as CondicaoPagamento;
                            int[] dias = (cp != null && cp.CodCondPag > 0)
                                ? new[] { cp.Dias1, cp.Dias2, cp.Dias3, cp.Dias4, cp.Dias5, cp.Dias6 }
                                : null;
                            var parcs = nParc == 1
                                ? new List<(int Numero, DateTime Vencimento, decimal Valor)> { (1, dtpVenc.Value.Date, val) }
                                : FinanceiroDialogs.GerarParcelasExatas(val, dtpEmi.Value.Date, nParc, dias);

                            if (nParc > 1 && dias == null)
                            {
                                for (int idx = 0; idx < parcs.Count; idx++)
                                    parcs[idx] = (parcs[idx].Numero, dtpVenc.Value.Date.AddMonths(idx), parcs[idx].Valor);
                            }

                            string baseDoc = string.IsNullOrWhiteSpace(txtDoc.Text) ? DateTime.Now.ToString("yyMMdd") : txtDoc.Text.Trim();
                            var listaIns = parcs.Select(p => new ContaPagar
                            {
                                CodCliente = codForn,
                                RazaoSocial = txtForn.Text.Trim(),
                                DataEmissaoPed = dtpEmi.Value.Date,
                                Parcelamento = p.Numero,
                                Vencimento = p.Vencimento,
                                Valor = p.Valor,
                                DupNumero = nParc == 1 ? baseDoc : $"{baseDoc}/{p.Numero}",
                                Local = cboLoc.Text.Trim(),
                                FormaPgto = cboForma.Text.Trim(),
                                Obs = txtObs.Text.Trim(),
                                Posicao = "A"
                            }).ToList();

                            await _repo.InserirParcelasPagarAsync(listaIns);
                            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "INCLUSAO_PAGAR", "FIN_CONTAS_PAGAR", baseDoc, $"{nParc} parcela(s) total {val:N2} - {txtForn.Text}");
                        }
                        else
                        {
                            existente.CodCliente = codForn;
                            existente.RazaoSocial = txtForn.Text.Trim();
                            existente.DupNumero = txtDoc.Text.Trim();
                            existente.DataEmissaoPed = dtpEmi.Value.Date;
                            existente.Vencimento = dtpVenc.Value.Date;
                            existente.Valor = val;
                            existente.FormaPgto = cboForma.Text.Trim();
                            existente.Local = cboLoc.Text.Trim();
                            existente.Obs = txtObs.Text.Trim();
                            await _repo.SalvarContaPagarAsync(existente);
                            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "ALTERACAO_PAGAR", "FIN_CONTAS_PAGAR", existente.CodigoDup.ToString(), $"Doc {existente.DupNumero} alterado.");
                        }
                        dlg.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao salvar conta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[]
                {
                    lForn, txtForn, btnBusForn, lDoc, txtDoc, lEmi, dtpEmi, lVenc, dtpVenc, lVal, txtVal,
                    lParc, numParc, lCond, cboCond, lForma, cboForma, lLoc, cboLoc, lObs, txtObs, btnSalvar, btnCan
                });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    await PesquisarContasAsync();
            }
        }

        private async Task<Fornecedor> SelecionarFornecedorDialogAsync(string filtroInicial)
        {
            var lista = await _fornRepo.ListarAsync(filtroInicial ?? string.Empty, limit: 250);
            using (var dlg = new Form { Text = "Selecionar Fornecedor", Size = new Size(720, 460), StartPosition = FormStartPosition.CenterParent })
            {
                var pnl = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.White };
                var txt = new TextBox { Location = new Point(10, 9), Width = 380, Text = filtroInicial ?? string.Empty };
                var btn = new Button { Text = "Pesquisar", Location = new Point(398, 7), Size = new Size(88, 26) };
                pnl.Controls.AddRange(new Control[] { txt, btn });
                var grid = CriarGrid();
                var rod = new Panel { Dock = DockStyle.Bottom, Height = 40 };
                var ok = new Button { Text = "Selecionar", DialogResult = DialogResult.OK, Location = new Point(520, 6), Size = new Size(92, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(618, 6), Size = new Size(80, 28) };
                rod.Controls.AddRange(new Control[] { ok, can });
                dlg.Controls.AddRange(new Control[] { grid, rod, pnl });

                void Bind(List<Fornecedor> src)
                {
                    UiHelpers.BindSortableGrid(grid, src);
                    OcultarTodas(grid);
                    ShowCol(grid, nameof(Fornecedor.Codigo), "Cód.", 62);
                    ShowCol(grid, nameof(Fornecedor.RazaoSocial), "Razão Social", 300);
                    ShowCol(grid, nameof(Fornecedor.Cgc), "CPF/CNPJ", 130);
                    ShowCol(grid, nameof(Fornecedor.Cidade), "Cidade", 140);
                }

                Fornecedor sel = null;
                Bind(lista);
                btn.Click += async (s, e) => Bind(await _fornRepo.ListarAsync(txt.Text, limit: 250));
                txt.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Bind(await _fornRepo.ListarAsync(txt.Text, limit: 250)); } };
                grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) { sel = grid.Rows[e.RowIndex].DataBoundItem as Fornecedor; dlg.DialogResult = DialogResult.OK; } };
                return dlg.ShowDialog(this) == DialogResult.OK ? (sel ?? grid.CurrentRow?.DataBoundItem as Fornecedor) : null;
            }
        }

        // ==================== ABA 2: DESPESAS FIXAS MENSAIS ====================
        private async Task PesquisarFixasAsync()
        {
            string st = cboFixaStatus.SelectedItem?.ToString() ?? "TODAS";
            string stCod = st.StartsWith("A") ? "A" : (st.StartsWith("P") ? "P" : string.Empty);
            _fixas = await _repo.ListarDespesasFixasAsync(txtFixaMes.Text, stCod, txtFixaDesc.Text);
            UiHelpers.BindSortableGrid(dgvFixas, _fixas);
            OcultarTodas(dgvFixas);
            int i = 0;
            ShowCol(dgvFixas, nameof(DespesaFixa.CodDespFixa), "Cód.", 60, displayIndex: i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.SituacaoTexto), "Situação", 86, displayIndex: i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.Mes), "Mês/Ref.", 82, displayIndex: i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.Descricao), "Descrição da Despesa", 280, displayIndex: i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.Vencimento), "Vencimento", 88, "dd/MM/yyyy", false, i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.Valor), "Valor (R$)", 104, "N2", true, i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.ValorPago), "Pago (R$)", 104, "N2", true, i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.DataPagamento), "Dt. Pgto", 88, "dd/MM/yyyy", false, i++);
            ShowCol(dgvFixas, nameof(DespesaFixa.Obs), "Observação", 220, displayIndex: i++);
            AtualizarKpisEResumo();
        }

        private void DgvFixas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvFixas.Rows[e.RowIndex].DataBoundItem as DespesaFixa;
            if (item == null) return;
            if (item.SituacaoTexto == "VENCIDA")
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else if (item.SituacaoTexto == "PAGO")
            {
                e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
            }
        }

        private async void BtnFixaPesq_Click(object sender, EventArgs e) => await PesquisarFixasAsync();
        private async void BtnFixaNova_Click(object sender, EventArgs e) => await AbrirEditorDespesaFixaAsync(null);
        private async void BtnFixaEditar_Click(object sender, EventArgs e)
        {
            var sel = dgvFixas.CurrentRow?.DataBoundItem as DespesaFixa;
            if (sel != null) await AbrirEditorDespesaFixaAsync(sel);
        }

        private async Task AbrirEditorDespesaFixaAsync(DespesaFixa existente)
        {
            bool novo = existente == null;
            using (var dlg = new Form
            {
                Text = novo ? "Nova Despesa Fixa Mensal" : $"Editar Despesa Fixa #{existente.CodDespFixa}",
                Size = new Size(460, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                var l1 = new Label { Text = "Descrição (ex.: Aluguel, CEMIG, COPASA, Internet):", Location = new Point(14, 12), AutoSize = true };
                var txtDesc = new TextBox { Location = new Point(14, 30), Width = 414, Text = existente?.Descricao ?? string.Empty };

                var l2 = new Label { Text = "Mês/Ano (MM/AAAA):", Location = new Point(14, 64), AutoSize = true };
                var txtMes = new TextBox { Location = new Point(14, 82), Width = 120, Text = string.IsNullOrWhiteSpace(existente?.Mes) ? DateTime.Today.ToString("MM/yyyy") : existente.Mes };

                var l3 = new Label { Text = "Vencimento:", Location = new Point(148, 64), AutoSize = true };
                var dtpV = new DateTimePicker { Location = new Point(148, 82), Width = 124, Format = DateTimePickerFormat.Short, Value = existente?.Vencimento ?? DateTime.Today };

                var l4 = new Label { Text = "Valor (R$):", Location = new Point(286, 64), AutoSize = true };
                var txtVal = new TextBox { Location = new Point(286, 82), Width = 142, Text = (existente?.Valor ?? 0m).ToString("N2", new CultureInfo("pt-BR")) };

                var l5 = new Label { Text = "Observação:", Location = new Point(14, 118), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 136), Size = new Size(414, 60), Multiline = true, Text = existente?.Obs ?? string.Empty };

                var btnOk = new Button { Text = "Salvar", Location = new Point(246, 212), Size = new Size(88, 30), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var btnCan = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(340, 212), Size = new Size(88, 30), FlatStyle = FlatStyle.Flat };

                btnOk.Click += async (s, e) =>
                {
                    decimal val = FinanceiroDialogs.ParseDec(txtVal.Text);
                    if (string.IsNullOrWhiteSpace(txtDesc.Text) || val <= 0)
                    {
                        MessageBox.Show("Informe a descrição e um valor maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var d = existente ?? new DespesaFixa();
                    d.Descricao = txtDesc.Text.Trim();
                    d.Mes = txtMes.Text.Trim();
                    d.Vencimento = dtpV.Value.Date;
                    d.Valor = val;
                    d.Obs = txtObs.Text.Trim();
                    await _repo.SalvarDespesaFixaAsync(d);
                    dlg.DialogResult = DialogResult.OK;
                };

                dlg.Controls.AddRange(new Control[] { l1, txtDesc, l2, txtMes, l3, dtpV, l4, txtVal, l5, txtObs, btnOk, btnCan });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    await PesquisarFixasAsync();
            }
        }

        private async void BtnFixaQuitar_Click(object sender, EventArgs e)
        {
            var sel = dgvFixas.CurrentRow?.DataBoundItem as DespesaFixa;
            if (sel == null) return;
            if (string.Equals(sel.Posicao, "P", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Esta despesa fixa já está quitada.", "Despesas Fixas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var req = FinanceiroDialogs.AbrirDialogoBaixa(
                this, false, sel.CodDespFixa, $"FIXA-{sel.Mes}", sel.Descricao, sel.Vencimento,
                sel.Valor, 0m, "Caixa Interno", "Boleto", sel.Obs, SessaoAtual.Login);
            if (req == null) return;

            await _repo.QuitarDespesaFixaAsync(sel.CodDespFixa, req.DataPagamento, req.ValorPagoAgora, req.Juros, req.Desconto, req.LancarNoFluxoCaixa, SessaoAtual.Login);
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "QUITAR_DESP_FIXA", "FIN_DESPESAS_FIXAS", sel.CodDespFixa.ToString(), $"{sel.Descricao} ({sel.Mes}): {req.ValorPagoAgora:N2}");
            await PesquisarFixasAsync();
        }

        private async void BtnFixaLancarPagar_Click(object sender, EventArgs e)
        {
            var sel = dgvFixas.CurrentRow?.DataBoundItem as DespesaFixa;
            if (sel == null) return;
            var conta = new ContaPagar
            {
                RazaoSocial = sel.Descricao,
                CodPedido2 = sel.Mes,
                DupNumero = "FIXA",
                DataEmissaoPed = DateTime.Today,
                Vencimento = sel.Vencimento ?? DateTime.Today,
                Valor = sel.Valor,
                Obs = $"Despesa Fixa {sel.Mes}. {sel.Obs}".Trim(),
                FormaPgto = "Boleto",
                Local = "Caixa Interno",
                Posicao = "A"
            };
            await _repo.SalvarContaPagarAsync(conta);
            await PesquisarContasAsync();
            MessageBox.Show($"Despesa '{sel.Descricao}' enviada para Contas a Pagar (Doc: FIXA).", "Despesas Fixas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnFixaGerarProxMes_Click(object sender, EventArgs e)
        {
            string mesAtual = string.IsNullOrWhiteSpace(txtFixaMes.Text) ? DateTime.Today.ToString("MM/yyyy") : txtFixaMes.Text.Trim();
            string origem = FinanceiroDialogs.PedirTextoDialog(this, "Replicar Despesas Fixas", "Informe o Mês/Ano de ORIGEM (MM/AAAA) para copiar:", mesAtual);
            if (string.IsNullOrWhiteSpace(origem)) return;

            DateTime dtDest = DateTime.Today.AddMonths(1);
            if (DateTime.TryParseExact("01/" + origem, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtOri))
                dtDest = dtOri.AddMonths(1);

            string destino = FinanceiroDialogs.PedirTextoDialog(this, "Replicar Despesas Fixas", "Informe o Mês/Ano de DESTINO (MM/AAAA):", dtDest.ToString("MM/yyyy"));
            if (string.IsNullOrWhiteSpace(destino)) return;

            if (DateTime.TryParseExact("01/" + destino, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtBase))
                dtDest = dtBase;

            int geradas = await _repo.GerarDespesasFixasProximoMesAsync(origem, destino, dtDest);
            txtFixaMes.Text = destino;
            await PesquisarFixasAsync();
            MessageBox.Show($"{geradas} despesa(s) fixa(s) gerada(s) para {destino} (sem duplicar as já existentes).", "Recorrência", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnFixaExcluir_Click(object sender, EventArgs e)
        {
            var sel = dgvFixas.CurrentRow?.DataBoundItem as DespesaFixa;
            if (sel == null) return;
            if (MessageBox.Show($"Excluir a despesa fixa '{sel.Descricao}' ({sel.Mes})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await _repo.ExcluirDespesaFixaAsync(sel.CodDespFixa);
            await PesquisarFixasAsync();
        }

        private void BtnImprimirRel_Click(object sender, EventArgs e)
        {
            string filtro = $"Situação: {cboStatus.SelectedItem} | Origem: {cboOrigem.SelectedItem} | Forn.: {(string.IsNullOrWhiteSpace(txtFornecedor.Text) ? "Todos" : txtFornecedor.Text)}";
            RelatorioFinanceiroHelper.AbrirContasPagar(this, filtro, _contas);
        }

        private void BtnExportarCsv_Click(object sender, EventArgs e)
        {
            var dgv = tabMain.SelectedTab == tabDespFixas ? dgvFixas : (tabMain.SelectedTab == tabResumoForn ? dgvResumoForn : dgvContas);
            if (dgv.Rows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV (Excel)|*.csv", FileName = "contas_a_pagar.csv" })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                var cols = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(";", cols.Select(c => $"\"{(c.HeaderText ?? "").Replace("\"", "\"\"")}\"")));
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    sb.AppendLine(string.Join(";", cols.Select(c => $"\"{Convert.ToString(row.Cells[c.Index].FormattedValue ?? "").Replace("\"", "\"\"")}\"")));
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show($"Exportado com sucesso:\n{sfd.FileName}", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void FrmContasPagar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            else if (e.KeyCode == Keys.F2) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F6) { e.Handled = true; BtnPagar_Click(this, EventArgs.Empty); }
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
