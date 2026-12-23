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
    public partial class FrmContasReceber : Form
    {
        private readonly FinanceiroRepository _repo;
        private readonly ClienteRepository _cliRepo;
        private readonly CondicaoPagamentoRepository _condRepo;
        private readonly UsuarioRepository _userRepo;

        private List<ContaReceberItem> _titulos = new List<ContaReceberItem>();

        public FrmContasReceber()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new FinanceiroRepository(factory);
            _cliRepo = new ClienteRepository(factory);
            _condRepo = new CondicaoPagamentoRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            txtCliente.KeyDown += Filtro_KeyDown;
            txtDup.KeyDown += Filtro_KeyDown;
            txtLocal.KeyDown += Filtro_KeyDown;
        }

        private async void FrmContasReceber_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarAsync();
        }

        private async void Filtro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await PesquisarAsync();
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

        private async Task PesquisarAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _titulos = await _repo.ListarContasReceberAsync(
                    UiHelpers.GetOptionalDate(dtpVencDe),
                    UiHelpers.GetOptionalDate(dtpVencAte),
                    UiHelpers.GetOptionalDate(dtpPgtoDe),
                    UiHelpers.GetOptionalDate(dtpPgtoAte),
                    ObterStatusCodigo(),
                    txtCliente.Text,
                    txtDup.Text,
                    txtLocal.Text,
                    chkArquivo.Checked,
                    limit: 1500);

                UiHelpers.BindSortableGrid(dgvTitulos, _titulos);
                FormatarGridTitulos();
                AtualizarKpisEResumo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar Contas a Receber: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void FormatarGridTitulos()
        {
            OcultarTodas(dgvTitulos);
            int i = 0;
            ShowCol(dgvTitulos, nameof(ContaReceberItem.CodigoDup), "Cód.", 62, displayIndex: i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.SituacaoTexto), "Situação", 94, displayIndex: i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.DupNumero), "Duplicata", 92, displayIndex: i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.CodPedido2), "Fatura/Ref.", 86, displayIndex: i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.RazaoSocial), "Cliente", 260, displayIndex: i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.DataEmissaoPed), "Emissão", 84, "dd/MM/yyyy", false, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.Vencimento), "Vencimento", 86, "dd/MM/yyyy", false, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.DiasAtraso), "Atraso (d)", 68, "N0", true, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.Valor), "Nominal (R$)", 102, "N2", true, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.Juros), "Juros", 76, "N2", true, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.Desconto), "Desc.", 76, "N2", true, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.TotalPago), "Pago (R$)", 102, "N2", true, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.FaltaPagar), "Em Aberto (R$)", 106, "N2", true, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.DataPgto), "Dt. Pgto", 84, "dd/MM/yyyy", false, i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.Local), "Portador", 96, displayIndex: i++);
            ShowCol(dgvTitulos, nameof(ContaReceberItem.Obs), "Observação", 200, displayIndex: i++);
        }

        private void AtualizarKpisEResumo()
        {
            var validos = _titulos.Where(t => t.Posicao != "C" && t.Posicao != "X").ToList();
            var abertos = validos.Where(t => t.Posicao == "A").ToList();
            var vencidos = abertos.Where(t => t.DiasAtraso > 0).ToList();

            decimal totAberto = abertos.Sum(t => t.FaltaPagar);
            decimal totVenc = vencidos.Sum(t => t.FaltaPagar);
            decimal totPago = validos.Sum(t => t.TotalPago);
            decimal totNom = validos.Sum(t => t.Valor);

            lblKpiAbertoVal.Text = totAberto.ToString("C2");
            lblKpiAbertoSub.Text = $"{abertos.Count} título(s) em aberto";

            lblKpiVencVal.Text = totVenc.ToString("C2");
            lblKpiVencSub.Text = $"{vencidos.Count} título(s) em atraso";

            lblKpiPagoVal.Text = totPago.ToString("C2");
            lblKpiPagoSub.Text = $"{validos.Count(t => t.Posicao == "P")} quitado(s)";

            lblKpiTotalVal.Text = totNom.ToString("C2");
            lblKpiTotalSub.Text = $"{_titulos.Count} registro(s) no filtro";

            // Resumo por cliente
            var resumo = validos
                .GroupBy(t => string.IsNullOrWhiteSpace(t.RazaoSocial) ? "(Sem Cliente)" : t.RazaoSocial.Trim().ToUpperInvariant())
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

            UiHelpers.BindSortableGrid(dgvResumoCliente, resumo);
            OcultarTodas(dgvResumoCliente);
            int j = 0;
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.NomeParceiro), "Cliente", 340, displayIndex: j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.QuantidadeTitulos), "Qtd.", 64, "N0", true, j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.TotalNominal), "Nominal (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.TotalPago), "Recebido (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.TotalVencido), "Vencido (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.TotalAVencer), "A Vencer (R$)", 118, "N2", true, j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.TotalEmAberto), "Total Aberto (R$)", 126, "N2", true, j++);
            ShowCol(dgvResumoCliente, nameof(ResumoParceiroFinanceiroRow.MaiorAtrasoDias), "Maior Atraso (d)", 106, "N0", true, j++);
        }

        private void DgvTitulos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvTitulos.Rows[e.RowIndex].DataBoundItem as ContaReceberItem;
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

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();

        private async void BtnLimparFiltros_Click(object sender, EventArgs e)
        {
            dtpVencDe.Checked = false;
            dtpVencAte.Checked = false;
            dtpPgtoDe.Checked = false;
            dtpPgtoAte.Checked = false;
            cboStatus.SelectedIndex = 0;
            txtCliente.Clear();
            txtDup.Clear();
            txtLocal.Clear();
            chkArquivo.Checked = false;
            await PesquisarAsync();
        }

        private ContaReceberItem TituloSelecionado() => dgvTitulos.CurrentRow?.DataBoundItem as ContaReceberItem;

        private async void DgvTitulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            await BaixarSelecionadoAsync();
        }

        private async void BtnBaixar_Click(object sender, EventArgs e) => await BaixarSelecionadoAsync();

        private async Task BaixarSelecionadoAsync()
        {
            var sel = TituloSelecionado();
            if (sel == null)
            {
                MessageBox.Show("Selecione um título na grade.", "Contas a Receber", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (sel.Posicao == "P")
            {
                MessageBox.Show("Este título já está quitado. Caso precise ajustar, utilize 'Estornar Baixa'.", "Contas a Receber", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (sel.Posicao == "C" || sel.Posicao == "X")
            {
                MessageBox.Show("Título cancelado não pode ser baixado.", "Contas a Receber", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var req = FinanceiroDialogs.AbrirDialogoBaixa(
                this, true, sel.CodigoDup, sel.DupNumero, sel.RazaoSocial, sel.Vencimento,
                sel.Valor, sel.TotalPago, sel.Local, "Boleto", sel.Obs, SessaoAtual.Login);
            if (req == null) return;

            try
            {
                await _repo.BaixarContaReceberAsync(req);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "BAIXA_RECEBER", "FIN_CONTAS_RECEBER", sel.CodigoDup.ToString(),
                    $"Dup {sel.DupNumero} - {sel.RazaoSocial} | Pago: {req.ValorPagoAgora:N2} | Fluxo: {req.LancarNoFluxoCaixa}");
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao baixar título: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEstornar_Click(object sender, EventArgs e)
        {
            var sel = TituloSelecionado();
            if (sel == null) return;
            if (sel.Posicao != "P" && sel.TotalPago <= 0)
            {
                MessageBox.Show("O título selecionado não possui pagamento registrado para estornar.", "Estorno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Estornar a baixa da duplicata '{sel.DupNumero}' ({sel.RazaoSocial})?\n\nO título voltará para EM ABERTO e qualquer entrada automática vinculada no Fluxo de Caixa será removida.",
                "Confirmar Estorno", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                await _repo.EstornarContaReceberAsync(sel.CodigoDup);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "ESTORNO_RECEBER", "FIN_CONTAS_RECEBER", sel.CodigoDup.ToString(), $"Dup {sel.DupNumero} estornada.");
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao estornar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCancelarTitulo_Click(object sender, EventArgs e)
        {
            var sel = TituloSelecionado();
            if (sel == null) return;
            if (sel.Posicao == "C")
            {
                MessageBox.Show("Este título já está cancelado.", "Cancelar Título", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string motivo = FinanceiroDialogs.PedirTextoDialog(this, "Cancelar Título a Receber", $"Informe o motivo do cancelamento da duplicata '{sel.DupNumero}':");
            if (motivo == null) return;
            try
            {
                await _repo.CancelarContaReceberAsync(sel.CodigoDup, motivo);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "CANCELAR_RECEBER", "FIN_CONTAS_RECEBER", sel.CodigoDup.ToString(), $"Dup {sel.DupNumero}: {motivo}");
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cancelar título: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnNovo_Click(object sender, EventArgs e) => await AbrirEditorTituloAsync(null);

        private async void BtnEditar_Click(object sender, EventArgs e)
        {
            var sel = TituloSelecionado();
            if (sel == null) return;
            if (sel.Posicao == "P")
            {
                MessageBox.Show("Estorne o título antes de editar seus dados originais.", "Contas a Receber", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            await AbrirEditorTituloAsync(sel);
        }

        private async Task AbrirEditorTituloAsync(ContaReceberItem existente)
        {
            bool novo = existente == null;
            var conds = await _condRepo.ListarAsync();
            using (var dlg = new Form
            {
                Text = novo ? "Novo Título / Parcelamento a Receber" : $"Editar Título #{existente.CodigoDup}",
                Size = new Size(540, 390),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                int? codCli = existente?.CodCliente;
                var lCli = new Label { Text = "Cliente / Razão Social:", Location = new Point(14, 12), AutoSize = true };
                var txtCli = new TextBox { Location = new Point(14, 30), Width = 408, Text = existente?.RazaoSocial ?? string.Empty };
                var btnBusCli = new Button { Text = "Buscar...", Location = new Point(428, 28), Size = new Size(84, 25), FlatStyle = FlatStyle.Flat };

                var lDup = new Label { Text = "Nº Duplicata / Doc:", Location = new Point(14, 64), AutoSize = true };
                var txtDoc = new TextBox { Location = new Point(14, 82), Width = 140, Text = existente?.DupNumero ?? string.Empty };

                var lEmi = new Label { Text = "Emissão:", Location = new Point(164, 64), AutoSize = true };
                var dtpEmi = new DateTimePicker { Location = new Point(164, 82), Width = 114, Format = DateTimePickerFormat.Short, Value = existente?.DataEmissaoPed ?? DateTime.Today };

                var lVenc = new Label { Text = "1º Vencimento:", Location = new Point(288, 64), AutoSize = true };
                var dtpVenc = new DateTimePicker { Location = new Point(288, 82), Width = 114, Format = DateTimePickerFormat.Short, Value = existente?.Vencimento ?? DateTime.Today.AddDays(30) };

                var lVal = new Label { Text = "Valor Total (R$):", Location = new Point(412, 64), AutoSize = true };
                var txtVal = new TextBox { Location = new Point(412, 82), Width = 100, Text = (existente?.Valor ?? 0m).ToString("N2", new CultureInfo("pt-BR")) };

                var lParc = new Label { Text = "Parcelas:", Location = new Point(14, 118), AutoSize = true };
                var numParc = new NumericUpDown { Location = new Point(14, 136), Width = 66, Minimum = 1, Maximum = 36, Value = 1, Enabled = novo };

                var lCond = new Label { Text = "Condição Pgto (opcional p/ datas):", Location = new Point(92, 118), AutoSize = true };
                var cboCond = new ComboBox { Location = new Point(92, 136), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = novo };
                var listaConds = new List<CondicaoPagamento> { new CondicaoPagamento { CodCondPag = 0, Descricao = "(Mensal a partir do 1º Vencimento)" } };
                listaConds.AddRange(conds);
                cboCond.DisplayMember = nameof(CondicaoPagamento.Descricao);
                cboCond.DataSource = listaConds;

                var lLoc = new Label { Text = "Portador / Banco:", Location = new Point(344, 118), AutoSize = true };
                var cboLoc = new ComboBox { Location = new Point(344, 136), Width = 168 };
                cboLoc.Items.AddRange(new object[] { "Bradesco", "Itaú", "Banco do Brasil", "Santander", "Caixa Econômica", "Sicoob", "Caixa Interno" });
                cboLoc.Text = existente?.Local ?? "Bradesco";

                var lObs = new Label { Text = "Observação:", Location = new Point(14, 174), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 192), Size = new Size(498, 72), Multiline = true, Text = existente?.Obs ?? string.Empty };

                var btnSalvar = new Button { Text = "Salvar", Location = new Point(324, 286), Size = new Size(94, 32), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold) };
                var btnCan = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(424, 286), Size = new Size(88, 32), FlatStyle = FlatStyle.Flat };

                cboCond.SelectedIndexChanged += (s, e) =>
                {
                    var cp = cboCond.SelectedItem as CondicaoPagamento;
                    if (cp != null && cp.CodCondPag > 0 && cp.NParcelas > 0)
                        numParc.Value = Math.Min(36, Math.Max(1, cp.NParcelas));
                };

                btnBusCli.Click += async (s, e) =>
                {
                    var cli = await SelecionarClienteDialogAsync(txtCli.Text);
                    if (cli != null)
                    {
                        codCli = cli.Codigo;
                        txtCli.Text = cli.RazaoSocial;
                    }
                };

                btnSalvar.Click += async (s, e) =>
                {
                    decimal val = FinanceiroDialogs.ParseDec(txtVal.Text);
                    if (string.IsNullOrWhiteSpace(txtCli.Text) || val <= 0)
                    {
                        MessageBox.Show("Informe o cliente e um valor maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                                // Se não escolheu condição, usa 1º vencimento escolhido + meses subsequentes
                                for (int idx = 0; idx < parcs.Count; idx++)
                                    parcs[idx] = (parcs[idx].Numero, dtpVenc.Value.Date.AddMonths(idx), parcs[idx].Valor);
                            }

                            string baseDoc = string.IsNullOrWhiteSpace(txtDoc.Text) ? DateTime.Now.ToString("yyMMdd") : txtDoc.Text.Trim();
                            var listaIns = parcs.Select(p => new ContaReceberItem
                            {
                                CodCliente = codCli,
                                RazaoSocial = txtCli.Text.Trim(),
                                DataEmissaoPed = dtpEmi.Value.Date,
                                Parcelamento = p.Numero,
                                Vencimento = p.Vencimento,
                                Valor = p.Valor,
                                DupNumero = nParc == 1 ? baseDoc : $"{baseDoc}/{p.Numero}",
                                Local = cboLoc.Text.Trim(),
                                Obs = txtObs.Text.Trim(),
                                Posicao = "A"
                            }).ToList();

                            await _repo.InserirParcelasReceberAsync(listaIns);
                            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "INCLUSAO_RECEBER", "FIN_CONTAS_RECEBER", baseDoc, $"{nParc} parcela(s) total {val:N2} - {txtCli.Text}");
                        }
                        else
                        {
                            existente.CodCliente = codCli;
                            existente.RazaoSocial = txtCli.Text.Trim();
                            existente.DupNumero = txtDoc.Text.Trim();
                            existente.DataEmissaoPed = dtpEmi.Value.Date;
                            existente.Vencimento = dtpVenc.Value.Date;
                            existente.Valor = val;
                            existente.Local = cboLoc.Text.Trim();
                            existente.Obs = txtObs.Text.Trim();
                            await _repo.SalvarContaReceberAsync(existente);
                            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "ALTERACAO_RECEBER", "FIN_CONTAS_RECEBER", existente.CodigoDup.ToString(), $"Dup {existente.DupNumero} alterada.");
                        }
                        dlg.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao salvar título: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[]
                {
                    lCli, txtCli, btnBusCli, lDup, txtDoc, lEmi, dtpEmi, lVenc, dtpVenc, lVal, txtVal,
                    lParc, numParc, lCond, cboCond, lLoc, cboLoc, lObs, txtObs, btnSalvar, btnCan
                });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    await PesquisarAsync();
            }
        }

        private async Task<Cliente> SelecionarClienteDialogAsync(string filtroInicial)
        {
            var lista = await _cliRepo.ListarAsync(filtroInicial ?? string.Empty, limit: 250);
            using (var dlg = new Form { Text = "Selecionar Cliente", Size = new Size(720, 460), StartPosition = FormStartPosition.CenterParent })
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

                void Bind(List<Cliente> src)
                {
                    UiHelpers.BindSortableGrid(grid, src);
                    OcultarTodas(grid);
                    ShowCol(grid, nameof(Cliente.Codigo), "Cód.", 62);
                    ShowCol(grid, nameof(Cliente.RazaoSocial), "Razão Social", 300);
                    ShowCol(grid, nameof(Cliente.Cgc), "CPF/CNPJ", 130);
                    ShowCol(grid, nameof(Cliente.Cidade), "Cidade", 140);
                }

                Cliente sel = null;
                Bind(lista);
                btn.Click += async (s, e) => Bind(await _cliRepo.ListarAsync(txt.Text, limit: 250));
                txt.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Bind(await _cliRepo.ListarAsync(txt.Text, limit: 250)); } };
                grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) { sel = grid.Rows[e.RowIndex].DataBoundItem as Cliente; dlg.DialogResult = DialogResult.OK; } };
                return dlg.ShowDialog(this) == DialogResult.OK ? (sel ?? grid.CurrentRow?.DataBoundItem as Cliente) : null;
            }
        }

        private void BtnImprimirDup_Click(object sender, EventArgs e)
        {
            var sel = TituloSelecionado();
            if (sel == null) return;
            var dup = new DuplicataReceber
            {
                CodigoDup = sel.CodigoDup,
                CodigoPedido = sel.CodigoPedido,
                CodPedido2 = sel.CodPedido2,
                CodCliente = sel.CodCliente,
                RazaoSocial = sel.RazaoSocial,
                DataEmissaoPed = sel.DataEmissaoPed,
                Vencimento = sel.Vencimento,
                Valor = sel.Valor,
                DupNumero = sel.DupNumero,
                Local = sel.Local,
                Obs = sel.Obs
            };
            var pedMock = new Pedido
            {
                PedidoN = sel.CodigoPedido,
                RazaoSocial = sel.RazaoSocial,
                Data = sel.DataEmissaoPed ?? DateTime.Today
            };
            RelatorioComercialHelper.AbrirDuplicatasConsumidorFinal(
                this, pedMock, new[] { dup },
                usarVencimentoLivre: false, textoVencimentoLivre: string.Empty,
                pracaPagamento: "BELO HORIZONTE - MG", imprimirLocal: true, imprimirObs: false);
        }

        private void BtnImprimirRel_Click(object sender, EventArgs e)
        {
            string filtro = $"Situação: {cboStatus.SelectedItem} | Cliente: {(string.IsNullOrWhiteSpace(txtCliente.Text) ? "Todos" : txtCliente.Text)}";
            RelatorioFinanceiroHelper.AbrirContasReceber(this, filtro, _titulos);
        }

        private void BtnExportarCsv_Click(object sender, EventArgs e) => ExportarCsv(dgvTitulos, "contas_a_receber.csv");

        private void FrmContasReceber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            else if (e.KeyCode == Keys.F2) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F6) { e.Handled = true; BtnBaixar_Click(this, EventArgs.Empty); }
        }

        private void ExportarCsv(DataGridView dgv, string nomePadrao)
        {
            if (dgv.Rows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV (Excel)|*.csv", FileName = nomePadrao })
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
