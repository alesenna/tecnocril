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
using Tecnocril.WinForms.Forms.Financeiro;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Rh
{
    public partial class FrmFolhaPagamento : Form
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");
        private readonly RhFolhaRepository _repo;
        private readonly FinanceiroRepository _finRepo;
        private readonly UsuarioRepository _userRepo;

        private ParametroFolha _parametros = new ParametroFolha();
        private List<FolhaPagamentoItem> _itens = new List<FolhaPagamentoItem>();

        public FrmFolhaPagamento()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new RhFolhaRepository(factory);
            _finRepo = new FinanceiroRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            numMes.ValueChanged += (s, e) => AtualizarDatasCalendario();
            numAno.ValueChanged += (s, e) => AtualizarDatasCalendario();
            AtualizarDatasCalendario();
        }

        private async void FrmFolhaPagamento_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarParametrosAsync();
            await ConsultarCompetenciaAsync();
        }

        private void AtualizarDatasCalendario()
        {
            int mes = (int)numMes.Value;
            int ano = (int)numAno.Value;
            // Período padrão da Tecnocril (dia 22 do mês anterior até dia 21 do mês atual) — corrigindo a virada de ano!
            DateTime fim = new DateTime(ano, mes, Math.Min(21, DateTime.DaysInMonth(ano, mes)));
            DateTime ini = fim.AddMonths(-1).AddDays(1); // dia 22 do mês anterior
            dtpPontoDe.Value = ini;
            dtpPontoAte.Value = fim;

            int domingos = 0;
            decimal horas = 0m;
            int diasMes = DateTime.DaysInMonth(ano, mes);
            for (int d = 1; d <= diasMes; d++)
            {
                var dow = new DateTime(ano, mes, d).DayOfWeek;
                if (dow == DayOfWeek.Sunday) domingos++;
                else if (dow == DayOfWeek.Friday) horas += 8m;
                else if (dow != DayOfWeek.Saturday) horas += 9m;
            }
            numDsr.Value = Math.Min(12, domingos);
            numHorasMes.Value = Math.Min(300, horas);
        }

        private async Task CarregarParametrosAsync()
        {
            _parametros = await _repo.ObterParametrosFolhaAsync();
            txtSalMinimo.Text = _parametros.SalarioMinimo.ToString("N2", PtBr);
            txtSalServente.Text = _parametros.SalarioServente.ToString("N2", PtBr);
            txtCestaBasica.Text = _parametros.CestaBasica.ToString("N2", PtBr);
            txtInsalubridade.Text = _parametros.Insalubridade.ToString("N4", PtBr);
            txtValeTransp.Text = _parametros.ValeTransporte.ToString("N4", PtBr);
            txtCafeManha.Text = _parametros.CafeDaManha.ToString("N4", PtBr);
            txtContConfed.Text = _parametros.ContribConfederativa.ToString("N4", PtBr);
            txtInssMenor.Text = _parametros.RegraInssMenor.ToString("N2", PtBr);
            txtInssAcima.Text = _parametros.RegraInssAcima.ToString("N2", PtBr);
            txtInssV1.Text = _parametros.RegraInssV1.ToString("N4", PtBr);
            txtInssV2.Text = _parametros.RegraInssV2.ToString("N4", PtBr);
            txtInssV3.Text = _parametros.RegraInssV3.ToString("N4", PtBr);
            txtSalFamV1.Text = _parametros.SalarioFamiliaV1.ToString("N2", PtBr);
            txtSalFamV2.Text = _parametros.SalarioFamiliaV2.ToString("N2", PtBr);
            txtSalFamPg1.Text = _parametros.SalarioFamiliaVpg1.ToString("N2", PtBr);
            txtSalFamPg2.Text = _parametros.SalarioFamiliaVpg2.ToString("N2", PtBr);
        }

        private async Task ConsultarCompetenciaAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string tp = cboTipoEnt.SelectedItem?.ToString() ?? "TODOS";
                if (tp == "TODOS") tp = string.Empty;
                _itens = await _repo.ListarFolhaCompetenciaAsync((int)numMes.Value, (int)numAno.Value, tp);

                UiHelpers.BindSortableGrid(dgvFolha, _itens);
                OcultarTodas(dgvFolha);
                int i = 0;
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.Chapa), "Chapa", 56, displayIndex: i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.NomeFunc), "Funcionário", 220, displayIndex: i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.TipoEnt), "Ent.", 48, displayIndex: i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.HN), "HN (h)", 68, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.SalarioHora), "Sal/h", 68, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.Rsr), "RSR", 76, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.Insalubridade), "Insalub.", 76, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.Faltas), "Faltas", 72, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.TotalBruto), "Bruto (R$)", 96, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.Inss), "INSS", 76, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.AdiantSal), "Adiant.", 82, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.TotDesconto), "Descontos", 92, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.SalFamilia), "Sal.Fam.", 72, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.SalarioLiquido), "Líquido (R$)", 98, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.ValorHe), "Valor HE", 82, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.TotalReceberF), "Total Final", 102, "N2", true, i++);
                ShowCol(dgvFolha, nameof(FolhaPagamentoItem.DepositoFgts), "FGTS 8%", 80, "N2", true, i++);

                // Aba Adiantamentos
                UiHelpers.BindSortableGrid(dgvAdiantamento, _itens);
                OcultarTodas(dgvAdiantamento);
                int j = 0;
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.Chapa), "Chapa", 60, displayIndex: j++);
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.NomeFunc), "Funcionário", 260, displayIndex: j++);
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.Funcao), "Função", 160, displayIndex: j++);
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.TipoEnt), "Entrega", 68, displayIndex: j++);
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.SalarioHora), "Salário/h", 86, "N2", true, j++);
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.AdiantSal), "Adiantamento (R$)", 128, "N2", true, j++);
                ShowCol(dgvAdiantamento, nameof(FolhaPagamentoItem.Vale), "Vale Extra (R$)", 114, "N2", true, j++);

                decimal totBruto = _itens.Sum(x => x.TotalBruto);
                decimal totDesc = _itens.Sum(x => x.TotDesconto);
                decimal totLiq = _itens.Sum(x => x.SalarioLiquido);
                decimal totFinal = _itens.Sum(x => x.TotalReceberF);
                decimal totFgts = _itens.Sum(x => x.DepositoFgts);
                decimal totAdiant = _itens.Sum(x => x.AdiantSal);

                lblKpiBrutoVal.Text = totBruto.ToString("C2");
                lblKpiBrutoSub.Text = $"{_itens.Count} funcionário(s) na competência {(int)numMes.Value:00}/{(int)numAno.Value}";
                lblKpiDescVal.Text = totDesc.ToString("C2");
                lblKpiDescSub.Text = $"INSS: {_itens.Sum(x => x.Inss):C2} | Adiant.: {totAdiant:C2}";
                lblKpiLiqVal.Text = totLiq.ToString("C2");
                lblKpiLiqSub.Text = $"Sal. Família incluído: {_itens.Sum(x => x.SalFamilia):C2}";
                lblKpiFinalVal.Text = totFinal.ToString("C2");
                lblKpiFinalSub.Text = $"HE: {_itens.Sum(x => x.ValorHe):C2} | FGTS 8%: {totFgts:C2}";
                lblResumoAdiant.Text = $"Total Adiantamentos ({(int)numMes.Value:00}/{(int)numAno.Value}): {totAdiant:C2} ({_itens.Count(x => x.AdiantSal > 0)} funcionários)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar folha: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private decimal ObterFatorHe() => cboFatorHe.SelectedIndex == 1 ? 2.0m : 1.5m;

        private async void BtnConsultar_Click(object sender, EventArgs e) => await ConsultarCompetenciaAsync();

        private async void BtnGerarFolha_Click(object sender, EventArgs e)
        {
            int mes = (int)numMes.Value;
            int ano = (int)numAno.Value;
            if (MessageBox.Show($"Gerar / recalcular a Folha de Pagamento de {mes:00}/{ano} apurando o ponto de {dtpPontoDe.Value:dd/MM/yyyy} a {dtpPontoAte.Value:dd/MM/yyyy}?\n\nMeses anteriores NÃO serão afetados.",
                "Apuração da Folha", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Cursor = Cursors.WaitCursor;
            try
            {
                int qtd = await _repo.GerarOuRecalcularFolhaMesAsync(
                    mes, ano, dtpPontoDe.Value, dtpPontoAte.Value,
                    numDsr.Value, numHorasMes.Value, numPctAdiant.Value,
                    ObterFatorHe(), chkSoConfirmado.Checked, chkSindical.Checked);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "GERAR_FOLHA", "RH_FOLHA_PAGAMENTO", $"{mes:00}/{ano}", $"Processados {qtd} funcionários.");
                await ConsultarCompetenciaAsync();
                MessageBox.Show($"Folha {mes:00}/{ano} apurada com sucesso para {qtd} funcionário(s)!", "Folha de Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar folha: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private async void BtnEditarItem_Click(object sender, EventArgs e)
        {
            var sel = dgvFolha.CurrentRow?.DataBoundItem as FolhaPagamentoItem;
            if (sel == null) return;

            using (var dlg = new Form { Text = $"Ajustar Folha — {sel.NomeFunc} ({sel.Mes:00}/{sel.Ano})", Size = new Size(500, 350), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White })
            {
                var l1 = new Label { Text = "Horas Normais (HN):", Location = new Point(14, 12), AutoSize = true };
                var txtHn = new TextBox { Location = new Point(14, 30), Width = 100, Text = sel.HN.ToString("N2", PtBr) };
                var l2 = new Label { Text = "Horas Extras (HE):", Location = new Point(128, 12), AutoSize = true };
                var txtHe = new TextBox { Location = new Point(128, 30), Width = 100, Text = sel.TotalHe.ToString("N2", PtBr) };
                var l3 = new Label { Text = "Faltas (h):", Location = new Point(242, 12), AutoSize = true };
                var txtFalt = new TextBox { Location = new Point(242, 30), Width = 100, Text = sel.FaltasHora.ToString("N2", PtBr) };
                var l4 = new Label { Text = "Adiantamento (R$):", Location = new Point(356, 12), AutoSize = true };
                var txtAd = new TextBox { Location = new Point(356, 30), Width = 112, Text = sel.AdiantSal.ToString("N2", PtBr) };

                var l5 = new Label { Text = "Reembolso Faltas:", Location = new Point(14, 68), AutoSize = true };
                var txtReemb = new TextBox { Location = new Point(14, 86), Width = 100, Text = sel.ReembolsoFaltas.ToString("N2", PtBr) };
                var l6 = new Label { Text = "Vale Extra (R$):", Location = new Point(128, 68), AutoSize = true };
                var txtVale = new TextBox { Location = new Point(128, 86), Width = 100, Text = sel.Vale.ToString("N2", PtBr) };
                var l7 = new Label { Text = "Outros (+ R$):", Location = new Point(242, 68), AutoSize = true };
                var txtOut = new TextBox { Location = new Point(242, 86), Width = 100, Text = sel.Outros.ToString("N2", PtBr) };
                var l8 = new Label { Text = "Créd. Mês Ant.:", Location = new Point(356, 68), AutoSize = true };
                var txtCred = new TextBox { Location = new Point(356, 86), Width = 112, Text = sel.CreditoMesAnt.ToString("N2", PtBr) };

                var l9 = new Label { Text = "Observação:", Location = new Point(14, 126), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 144), Size = new Size(454, 72), Multiline = true, Text = sel.Obs ?? string.Empty };

                var ok = new Button { Text = "Recalcular e Salvar", Location = new Point(236, 240), Size = new Size(138, 32), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(380, 240), Size = new Size(88, 32), FlatStyle = FlatStyle.Flat };

                ok.Click += async (s, ev) =>
                {
                    sel.HN = FinanceiroDialogs.ParseDec(txtHn.Text);
                    sel.TotalHe = FinanceiroDialogs.ParseDec(txtHe.Text);
                    sel.FaltasHora = FinanceiroDialogs.ParseDec(txtFalt.Text);
                    sel.AdiantSal = FinanceiroDialogs.ParseDec(txtAd.Text);
                    sel.ReembolsoFaltas = FinanceiroDialogs.ParseDec(txtReemb.Text);
                    sel.Vale = FinanceiroDialogs.ParseDec(txtVale.Text);
                    sel.Outros = FinanceiroDialogs.ParseDec(txtOut.Text);
                    sel.CreditoMesAnt = FinanceiroDialogs.ParseDec(txtCred.Text);
                    sel.Obs = txtObs.Text.Trim();
                    sel.Recalcular(_parametros, ObterFatorHe(), chkSindical.Checked);
                    await _repo.SalvarItemFolhaAsync(sel);
                    dlg.DialogResult = DialogResult.OK;
                };

                dlg.Controls.AddRange(new Control[] { l1, txtHn, l2, txtHe, l3, txtFalt, l4, txtAd, l5, txtReemb, l6, txtVale, l7, txtOut, l8, txtCred, l9, txtObs, ok, can });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    await ConsultarCompetenciaAsync();
            }
        }

        private void BtnImprimirContracheque_Click(object sender, EventArgs e)
        {
            var sel = dgvFolha.CurrentRow?.DataBoundItem as FolhaPagamentoItem;
            if (sel == null)
            {
                MessageBox.Show("Selecione um funcionário na grade da folha.", "Contracheque", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RelatorioEtapa7BHelper.AbrirContracheque(this, sel, $"{dtpPontoDe.Value:dd/MM/yyyy} a {dtpPontoAte.Value:dd/MM/yyyy}");
        }

        private void BtnImprimirFolhaGeral_Click(object sender, EventArgs e)
        {
            if (_itens.Count == 0) return;
            RelatorioEtapa7BHelper.AbrirFolhaGeral(this, $"{(int)numMes.Value:00}/{(int)numAno.Value}", _itens);
        }

        private async void BtnEnviarContasPagar_Click(object sender, EventArgs e)
        {
            decimal total = _itens.Sum(x => x.TotalReceberF);
            if (total <= 0) return;
            string comp = $"{(int)numMes.Value:00}/{(int)numAno.Value}";
            if (MessageBox.Show($"Lançar o valor total da Folha de Pagamento ({comp}) de {total:C2} em Contas a Pagar?", "Integrar Contas a Pagar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            await _finRepo.SalvarContaPagarAsync(new ContaPagar
            {
                RazaoSocial = $"FOLHA DE PAGAMENTO - {comp}",
                CodPedido2 = comp,
                DupNumero = $"FL-{numMes.Value:00}{numAno.Value % 100:00}",
                DataEmissaoPed = DateTime.Today,
                Vencimento = new DateTime((int)numAno.Value, (int)numMes.Value, 5).AddMonths(1),
                Valor = total,
                FormaPgto = "Transferência / TED",
                Local = "Caixa Interno",
                Obs = $"Folha {comp} ({_itens.Count} funcionários)",
                Posicao = "A"
            });
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "FOLHA_PARA_PAGAR", "FIN_CONTAS_PAGAR", comp, $"Total {total:N2}");
            MessageBox.Show("Título consolidado da Folha lançado em Contas a Pagar!", "Folha de Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnLancarAdiantPagar_Click(object sender, EventArgs e)
        {
            decimal total = _itens.Sum(x => x.AdiantSal);
            if (total <= 0) return;
            string comp = $"{(int)numMes.Value:00}/{(int)numAno.Value}";
            if (MessageBox.Show($"Lançar o total de Adiantamento Salarial ({comp}) de {total:C2} em Contas a Pagar?", "Integrar Contas a Pagar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            await _finRepo.SalvarContaPagarAsync(new ContaPagar
            {
                RazaoSocial = $"ADIANTAMENTO SALARIAL - {comp}",
                CodPedido2 = comp,
                DupNumero = $"AD-{numMes.Value:00}{numAno.Value % 100:00}",
                DataEmissaoPed = DateTime.Today,
                Vencimento = new DateTime((int)numAno.Value, (int)numMes.Value, 20),
                Valor = total,
                FormaPgto = "PIX",
                Local = "Caixa Interno",
                Obs = $"Adiantamento salarial {comp} ({_itens.Count(x => x.AdiantSal > 0)} funcionários)",
                Posicao = "A"
            });
            MessageBox.Show("Adiantamento salarial lançado em Contas a Pagar!", "Folha", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnSalvarParam_Click(object sender, EventArgs e)
        {
            try
            {
                _parametros.SalarioMinimo = FinanceiroDialogs.ParseDec(txtSalMinimo.Text);
                _parametros.SalarioServente = FinanceiroDialogs.ParseDec(txtSalServente.Text);
                _parametros.CestaBasica = FinanceiroDialogs.ParseDec(txtCestaBasica.Text);
                _parametros.Insalubridade = FinanceiroDialogs.ParseDec(txtInsalubridade.Text);
                _parametros.ValeTransporte = FinanceiroDialogs.ParseDec(txtValeTransp.Text);
                _parametros.CafeDaManha = FinanceiroDialogs.ParseDec(txtCafeManha.Text);
                _parametros.ContribConfederativa = FinanceiroDialogs.ParseDec(txtContConfed.Text);
                _parametros.RegraInssMenor = FinanceiroDialogs.ParseDec(txtInssMenor.Text);
                _parametros.RegraInssAcima = FinanceiroDialogs.ParseDec(txtInssAcima.Text);
                _parametros.RegraInssV1 = FinanceiroDialogs.ParseDec(txtInssV1.Text);
                _parametros.RegraInssV2 = FinanceiroDialogs.ParseDec(txtInssV2.Text);
                _parametros.RegraInssV3 = FinanceiroDialogs.ParseDec(txtInssV3.Text);
                _parametros.SalarioFamiliaV1 = FinanceiroDialogs.ParseDec(txtSalFamV1.Text);
                _parametros.SalarioFamiliaV2 = FinanceiroDialogs.ParseDec(txtSalFamV2.Text);
                _parametros.SalarioFamiliaVpg1 = FinanceiroDialogs.ParseDec(txtSalFamPg1.Text);
                _parametros.SalarioFamiliaVpg2 = FinanceiroDialogs.ParseDec(txtSalFamPg2.Text);

                await _repo.SalvarParametrosFolhaAsync(_parametros);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "ALTERAR_PARAM_FOLHA", "RH_PARAMETROS_FOLHA", _parametros.Codigo.ToString(), $"Sal.Min: {_parametros.SalarioMinimo:N2}");
                MessageBox.Show("Parâmetros da folha salvos com sucesso!", "Folha de Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar parâmetros: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportarCsv_Click(object sender, EventArgs e)
        {
            var dgv = tabMain.SelectedTab == tabAdiantamento ? dgvAdiantamento : dgvFolha;
            if (dgv.Rows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV (Excel)|*.csv", FileName = $"folha_{(int)numMes.Value:00}_{(int)numAno.Value}.csv" })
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
