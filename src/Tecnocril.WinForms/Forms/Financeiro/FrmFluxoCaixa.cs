using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    public partial class FrmFluxoCaixa : Form
    {
        private readonly FinanceiroRepository _repo;
        private readonly UsuarioRepository _userRepo;

        private decimal _saldoAnterior;
        private List<FluxoCaixaMovimento> _movimentos = new List<FluxoCaixaMovimento>();

        public FrmFluxoCaixa()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new FinanceiroRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            dtpDe.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpAte.Value = DateTime.Today;
            txtDesc.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarAsync(); } };
        }

        private async void FrmFluxoCaixa_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarAsync();
        }

        private string ObterTipoCodigo()
        {
            string s = cboTipo.SelectedItem?.ToString() ?? "TODOS";
            if (s == "TODOS") return string.Empty;
            int sp = s.IndexOf(' ');
            return sp > 0 ? s.Substring(0, sp) : s;
        }

        private async Task PesquisarAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var res = await _repo.ListarFluxoCaixaAsync(dtpDe.Value, dtpAte.Value, ObterTipoCodigo(), txtDesc.Text);
                _saldoAnterior = res.SaldoAnterior;
                _movimentos = res.Movimentos;

                UiHelpers.BindSortableGrid(dgvMovimentos, _movimentos);
                OcultarTodas(dgvMovimentos);
                int i = 0;
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.CodFluxo), "Cód.", 62, displayIndex: i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.Data), "Data", 86, "dd/MM/yyyy", false, i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.TipoControle), "Origem", 82, displayIndex: i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.Descricao), "Descrição / Histórico", 310, displayIndex: i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.Entrada), "Entrada (R$)", 108, "N2", true, i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.Saida), "Saída (R$)", 108, "N2", true, i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.SaldoPosterior), "Saldo Acum. (R$)", 118, "N2", true, i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.CodFunc), "Usuário", 96, displayIndex: i++);
                ShowCol(dgvMovimentos, nameof(FluxoCaixaMovimento.Obs), "Observação", 220, displayIndex: i++);

                decimal totEnt = _movimentos.Sum(m => m.Entrada);
                decimal totSai = _movimentos.Sum(m => m.Saida);
                decimal saldoFim = _saldoAnterior + totEnt - totSai;

                lblKpiAntVal.Text = _saldoAnterior.ToString("C2");
                lblKpiAntSub.Text = $"Até {dtpDe.Value.AddDays(-1):dd/MM/yyyy}";

                lblKpiEntVal.Text = totEnt.ToString("C2");
                lblKpiEntSub.Text = $"{_movimentos.Count(m => m.Entrada > 0)} entrada(s)";

                lblKpiSaiVal.Text = totSai.ToString("C2");
                lblKpiSaiSub.Text = $"{_movimentos.Count(m => m.Saida > 0)} saída(s)";

                lblKpiFimVal.Text = saldoFim.ToString("C2");
                lblKpiFimVal.ForeColor = saldoFim >= 0 ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27);
                lblKpiFimSub.Text = $"Resultado período: {(totEnt - totSai):C2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar Fluxo de Caixa: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void DgvMovimentos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var mov = dgvMovimentos.Rows[e.RowIndex].DataBoundItem as FluxoCaixaMovimento;
            if (mov == null) return;
            string col = dgvMovimentos.Columns[e.ColumnIndex].DataPropertyName;
            if (col == nameof(FluxoCaixaMovimento.Entrada) && mov.Entrada > 0)
            {
                e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                e.CellStyle.Font = new Font(dgvMovimentos.Font, FontStyle.Bold);
            }
            else if (col == nameof(FluxoCaixaMovimento.Saida) && mov.Saida > 0)
            {
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                e.CellStyle.Font = new Font(dgvMovimentos.Font, FontStyle.Bold);
            }
            else if (col == nameof(FluxoCaixaMovimento.SaldoPosterior))
            {
                e.CellStyle.Font = new Font(dgvMovimentos.Font, FontStyle.Bold);
                e.CellStyle.ForeColor = mov.SaldoPosterior >= 0 ? Color.FromArgb(30, 64, 175) : Color.FromArgb(153, 27, 27);
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();
        private async void BtnNovaEntrada_Click(object sender, EventArgs e) => await AbrirEditorMovimentoAsync(null, isEntrada: true);
        private async void BtnNovaSaida_Click(object sender, EventArgs e) => await AbrirEditorMovimentoAsync(null, isEntrada: false);

        private async void BtnEditar_Click(object sender, EventArgs e)
        {
            var sel = dgvMovimentos.CurrentRow?.DataBoundItem as FluxoCaixaMovimento;
            if (sel == null) return;
            await AbrirEditorMovimentoAsync(sel, sel.Entrada >= sel.Saida);
        }

        private async Task AbrirEditorMovimentoAsync(FluxoCaixaMovimento existente, bool isEntrada)
        {
            bool novo = existente == null;
            using (var dlg = new Form
            {
                Text = novo ? (isEntrada ? "Nova Entrada no Fluxo de Caixa" : "Nova Saída no Fluxo de Caixa") : $"Editar Movimento #{existente.CodFluxo}",
                Size = new Size(460, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                var lDt = new Label { Text = "Data:", Location = new Point(14, 12), AutoSize = true };
                var dtp = new DateTimePicker { Location = new Point(14, 30), Width = 120, Format = DateTimePickerFormat.Short, Value = existente?.Data ?? DateTime.Today };

                var lVal = new Label { Text = isEntrada ? "Valor Entrada (R$):" : "Valor Saída (R$):", Location = new Point(148, 12), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
                decimal vIni = existente == null ? 0m : (isEntrada ? existente.Entrada : existente.Saida);
                var txtVal = new TextBox { Location = new Point(148, 30), Width = 140, Text = vIni.ToString("N2", new CultureInfo("pt-BR")) };

                var lDesc = new Label { Text = "Descrição / Histórico:", Location = new Point(14, 66), AutoSize = true };
                var txtD = new TextBox { Location = new Point(14, 84), Width = 414, Text = existente?.Descricao ?? string.Empty };

                var lObs = new Label { Text = "Observação:", Location = new Point(14, 118), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 136), Size = new Size(414, 56), Multiline = true, Text = existente?.Obs ?? string.Empty };

                var ok = new Button { Text = "Salvar", Location = new Point(246, 206), Size = new Size(88, 30), BackColor = isEntrada ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(340, 206), Size = new Size(88, 30), FlatStyle = FlatStyle.Flat };

                ok.Click += async (s, e) =>
                {
                    decimal v = FinanceiroDialogs.ParseDec(txtVal.Text);
                    if (string.IsNullOrWhiteSpace(txtD.Text) || v <= 0)
                    {
                        MessageBox.Show("Informe a descrição e um valor maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var m = existente ?? new FluxoCaixaMovimento { TipoControle = "MANUAL" };
                    m.Data = dtp.Value.Date;
                    m.Periodo = dtp.Value.ToString("MM/yyyy");
                    m.Descricao = txtD.Text.Trim();
                    m.Obs = txtObs.Text.Trim();
                    m.CodFunc = SessaoAtual.Login;
                    m.Entrada = isEntrada ? v : 0m;
                    m.Saida = isEntrada ? 0m : v;
                    await _repo.SalvarMovimentoFluxoAsync(m);
                    await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INCLUSAO_FLUXO" : "ALTERACAO_FLUXO", "FIN_FLUXO_CAIXA", m.CodFluxo.ToString(), $"{m.Descricao} | E:{m.Entrada:N2} S:{m.Saida:N2}");
                    dlg.DialogResult = DialogResult.OK;
                };

                dlg.Controls.AddRange(new Control[] { lDt, dtp, lVal, txtVal, lDesc, txtD, lObs, txtObs, ok, can });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    await PesquisarAsync();
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            var sel = dgvMovimentos.CurrentRow?.DataBoundItem as FluxoCaixaMovimento;
            if (sel == null) return;
            string aviso = sel.CodControle.HasValue && sel.TipoControle != "MANUAL"
                ? $"\n\nATENÇÃO: Este movimento foi gerado automaticamente pela baixa ({sel.TipoControle} #{sel.CodControle}). Prefira usar 'Estornar' na tela de origem!"
                : string.Empty;
            if (MessageBox.Show($"Excluir o movimento '{sel.Descricao}'?{aviso}", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            await _repo.ExcluirMovimentoFluxoAsync(sel.CodFluxo);
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "EXCLUSAO_FLUXO", "FIN_FLUXO_CAIXA", sel.CodFluxo.ToString(), sel.Descricao);
            await PesquisarAsync();
        }

        private async void BtnFecharCaixaDia_Click(object sender, EventArgs e)
        {
            string obs = FinanceiroDialogs.PedirTextoDialog(this, "Registrar Fechamento Diário de Caixa", $"Confirmar fechamento do caixa na data {dtpAte.Value:dd/MM/yyyy}?\nObservação opcional:");
            if (obs == null) return;
            int id = await _repo.RegistrarFechamentoCaixaDiarioAsync(dtpAte.Value, SessaoAtual.Login, obs);
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "FECHAMENTO_CAIXA", "FIN_FLUXO_FECHAMENTOS", id.ToString(), $"Data {dtpAte.Value:dd/MM/yyyy}");
            await CarregarFechamentosAsync();
            MessageBox.Show($"Fechamento diário #{id} registrado com sucesso!", "Fluxo de Caixa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task CarregarProjecaoAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                int dias = 60;
                string txt = cboHorizonte.SelectedItem?.ToString() ?? "60 dias";
                int.TryParse(txt.Split(' ')[0], out dias);

                var res = await _repo.CalcularProjecaoCaixaAsync(dias);
                UiHelpers.BindSortableGrid(dgvProjecao, res.Projecao);
                OcultarTodas(dgvProjecao);
                int i = 0;
                ShowCol(dgvProjecao, nameof(ProjecaoFluxoRow.Data), "Data Prev.", 92, "dd/MM/yyyy", false, i++);
                ShowCol(dgvProjecao, nameof(ProjecaoFluxoRow.EntradasPrevistas), "A Receber (R$)", 118, "N2", true, i++);
                ShowCol(dgvProjecao, nameof(ProjecaoFluxoRow.SaidasPrevistas), "A Pagar + Fixas (R$)", 134, "N2", true, i++);
                ShowCol(dgvProjecao, nameof(ProjecaoFluxoRow.SaldoDia), "Saldo do Dia (R$)", 118, "N2", true, i++);
                ShowCol(dgvProjecao, nameof(ProjecaoFluxoRow.SaldoAcumulado), "Saldo Projetado (R$)", 132, "N2", true, i++);
                ShowCol(dgvProjecao, nameof(ProjecaoFluxoRow.Detalhes), "Composição", 280, displayIndex: i++);

                decimal totEnt = res.Projecao.Sum(p => p.EntradasPrevistas);
                decimal totSai = res.Projecao.Sum(p => p.SaidasPrevistas);
                decimal saldoFinal = res.SaldoAtual + totEnt - totSai;
                lblResumoProj.Text = $"Caixa Atual: {res.SaldoAtual:C2}  |  + A Receber: {totEnt:C2}  |  - A Pagar/Fixas: {totSai:C2}  |  Projetado ({dias}d): {saldoFinal:C2}";
                lblResumoProj.ForeColor = saldoFinal >= 0 ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27);

                chartProjecao.Series.Clear();
                var sEnt = new Series("Entradas Prev.") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(16, 185, 129) };
                var sSai = new Series("Saídas Prev.") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(239, 68, 68) };
                var sSal = new Series("Saldo Projetado") { ChartType = SeriesChartType.Line, BorderWidth = 3, Color = Color.FromArgb(30, 64, 175) };

                foreach (var p in res.Projecao.Take(45))
                {
                    string lbl = p.Data.ToString("dd/MM");
                    sEnt.Points.AddXY(lbl, (double)p.EntradasPrevistas);
                    sSai.Points.AddXY(lbl, (double)p.SaidasPrevistas);
                    sSal.Points.AddXY(lbl, (double)p.SaldoAcumulado);
                }
                chartProjecao.Series.Add(sEnt);
                chartProjecao.Series.Add(sSai);
                chartProjecao.Series.Add(sSal);
            }
            finally { Cursor = Cursors.Default; }
        }

        private async Task CarregarFechamentosAsync()
        {
            var lista = await _repo.ListarFechamentosCaixaAsync();
            UiHelpers.BindSortableGrid(dgvFechamentos, lista);
            OcultarTodas(dgvFechamentos);
            int i = 0;
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.CodFechaCaixa), "Cód.", 64, displayIndex: i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.Data), "Data", 90, "dd/MM/yyyy", false, i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.SaldoAnterior), "Saldo Ant. (R$)", 118, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.Entradas), "Entradas (R$)", 112, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.Saidas), "Saídas (R$)", 112, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.SaldoPosterior), "Saldo Final (R$)", 122, "N2", true, i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.CodUsuario), "Usuário", 110, displayIndex: i++);
            ShowCol(dgvFechamentos, nameof(FluxoCaixaFechamento.Obs), "Observação", 300, displayIndex: i++);
        }

        private async void BtnAtualizarProj_Click(object sender, EventArgs e) => await CarregarProjecaoAsync();

        private async void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabProjecao) await CarregarProjecaoAsync();
            else if (tabMain.SelectedTab == tabFechamentos) await CarregarFechamentosAsync();
        }

        private void BtnImprimirExtrato_Click(object sender, EventArgs e)
        {
            string periodo = $"{dtpDe.Value:dd/MM/yyyy} a {dtpAte.Value:dd/MM/yyyy} | Filtro: {cboTipo.SelectedItem}";
            RelatorioFinanceiroHelper.AbrirFluxoCaixa(this, periodo, _saldoAnterior, _movimentos);
        }

        private void BtnExportarCsv_Click(object sender, EventArgs e)
        {
            var dgv = tabMain.SelectedTab == tabProjecao ? dgvProjecao : (tabMain.SelectedTab == tabFechamentos ? dgvFechamentos : dgvMovimentos);
            if (dgv.Rows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV (Excel)|*.csv", FileName = "fluxo_caixa.csv" })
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
