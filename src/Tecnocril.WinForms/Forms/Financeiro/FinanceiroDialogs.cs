using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Tecnocril.Domain.Entities;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    internal static class FinanceiroDialogs
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        public static BaixaTituloRequest AbrirDialogoBaixa(
            IWin32Window owner,
            bool isReceber,
            int codigoDup,
            string dupNumero,
            string parceiro,
            DateTime? vencimento,
            decimal valorOriginal,
            decimal jaPago,
            string localAtual,
            string formaAtual,
            string obsAtual,
            string usuario)
        {
            decimal saldoRestante = Math.Max(0m, Math.Round(valorOriginal - jaPago, 2));
            string titulo = isReceber ? $"Receber / Baixar Título #{dupNumero}" : $"Pagar / Baixar Conta #{dupNumero}";

            using (var dlg = new Form
            {
                Text = titulo,
                Size = new Size(510, 440),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                var lblCab = new Label
                {
                    Text = $"{(isReceber ? "Cliente" : "Fornecedor")}: {parceiro}\n" +
                           $"Duplicata: {dupNumero}  |  Vencimento: {(vencimento.HasValue ? vencimento.Value.ToString("dd/MM/yyyy") : "-")}  |  Nominal: {valorOriginal:C2}  |  Já Pago: {jaPago:C2}",
                    Location = new Point(14, 10),
                    Size = new Size(466, 42),
                    Font = new Font("Segoe UI", 8.6F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(24, 38, 63)
                };

                var lDt = new Label { Text = "Data do Pagamento:", Location = new Point(14, 62), AutoSize = true };
                var dtpPgto = new DateTimePicker { Location = new Point(14, 80), Width = 136, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

                var lTaxa = new Label { Text = "Juros (% ao dia):", Location = new Point(164, 62), AutoSize = true };
                var numTaxa = new NumericUpDown { Location = new Point(164, 80), Width = 80, DecimalPlaces = 3, Minimum = 0, Maximum = 10, Increment = 0.033M, Value = 0.033M };
                var btnCalcJuros = new Button
                {
                    Text = "Calcular Juros Atraso",
                    Location = new Point(254, 78),
                    Size = new Size(156, 25),
                    BackColor = Color.FromArgb(241, 245, 249),
                    FlatStyle = FlatStyle.Flat
                };

                var lSaldo = new Label { Text = "Saldo em Aberto:", Location = new Point(14, 114), AutoSize = true };
                var txtSaldo = new TextBox { Location = new Point(14, 132), Width = 136, ReadOnly = true, Text = saldoRestante.ToString("N2", PtBr), BackColor = Color.FromArgb(241, 245, 249) };

                var lJur = new Label { Text = "Juros / Multa (R$):", Location = new Point(164, 114), AutoSize = true };
                var txtJuros = new TextBox { Location = new Point(164, 132), Width = 120, Text = "0,00" };

                var lDesc = new Label { Text = "Desconto (R$):", Location = new Point(298, 114), AutoSize = true };
                var txtDesc = new TextBox { Location = new Point(298, 132), Width = 120, Text = "0,00" };

                var lValAgora = new Label { Text = isReceber ? "Valor Recebido Agora (R$):" : "Valor Pago Agora (R$):", Location = new Point(14, 166), AutoSize = true, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold) };
                var txtValAgora = new TextBox { Location = new Point(14, 185), Width = 160, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Text = saldoRestante.ToString("N2", PtBr) };

                var chkQuitar = new CheckBox { Text = "Quitar título totalmente (desmarque para baixa parcial)", Location = new Point(186, 188), AutoSize = true, Checked = true };

                var lLoc = new Label { Text = isReceber ? "Portador / Banco:" : "Conta / Banco:", Location = new Point(14, 220), AutoSize = true };
                var cboLocal = new ComboBox { Location = new Point(14, 238), Width = 210, DropDownStyle = ComboBoxStyle.DropDown };
                cboLocal.Items.AddRange(new object[] { "Bradesco", "Itaú", "Banco do Brasil", "Santander", "Caixa Econômica", "Sicoob", "Caixa Interno" });
                cboLocal.Text = string.IsNullOrWhiteSpace(localAtual) ? (isReceber ? "Bradesco" : "Caixa Interno") : localAtual;

                var lForma = new Label { Text = "Forma de Pagamento:", Location = new Point(240, 220), AutoSize = true };
                var cboForma = new ComboBox { Location = new Point(240, 238), Width = 236, DropDownStyle = ComboBoxStyle.DropDown };
                cboForma.Items.AddRange(new object[] { "Boleto", "PIX", "Transferência / TED", "Dinheiro", "Cheque", "Cartão Débito", "Cartão Crédito", "Depósito" });
                cboForma.Text = string.IsNullOrWhiteSpace(formaAtual) ? "Boleto" : formaAtual;

                var lObs = new Label { Text = "Observação:", Location = new Point(14, 272), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 290), Width = 462, Text = obsAtual ?? string.Empty };

                var chkFluxo = new CheckBox
                {
                    Text = isReceber ? "Lançar ENTRADA automaticamente no Fluxo de Caixa" : "Lançar SAÍDA automaticamente no Fluxo de Caixa",
                    Location = new Point(14, 324),
                    AutoSize = true,
                    Checked = true,
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(22, 101, 52)
                };

                var btnOk = new Button
                {
                    Text = isReceber ? "Confirmar Recebimento" : "Confirmar Pagamento",
                    Location = new Point(220, 360),
                    Size = new Size(168, 32),
                    BackColor = Color.FromArgb(22, 101, 52),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
                };
                var btnCan = new Button
                {
                    Text = "Cancelar",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(394, 360),
                    Size = new Size(82, 32),
                    FlatStyle = FlatStyle.Flat
                };

                void RecalcularLiquido()
                {
                    decimal j = ParseDec(txtJuros.Text);
                    decimal d = ParseDec(txtDesc.Text);
                    decimal liq = Math.Max(0m, Math.Round(saldoRestante + j - d, 2));
                    if (chkQuitar.Checked)
                        txtValAgora.Text = liq.ToString("N2", PtBr);
                }

                btnCalcJuros.Click += (s, e) =>
                {
                    if (!vencimento.HasValue)
                    {
                        MessageBox.Show("Título sem data de vencimento.", "Juros", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    // Bug corrigido do legado: nunca gera juros negativos se pago antes do vencimento!
                    int dias = Math.Max(0, (dtpPgto.Value.Date - vencimento.Value.Date).Days);
                    if (dias == 0)
                    {
                        txtJuros.Text = "0,00";
                        MessageBox.Show("Título pago em dia ou adiantado — 0 dias de atraso (R$ 0,00 de juros).", "Juros", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    decimal jurosCalc = Math.Round(saldoRestante * (numTaxa.Value / 100m) * dias, 2, MidpointRounding.AwayFromZero);
                    txtJuros.Text = jurosCalc.ToString("N2", PtBr);
                    RecalcularLiquido();
                };

                txtJuros.Leave += (s, e) => RecalcularLiquido();
                txtDesc.Leave += (s, e) => RecalcularLiquido();
                chkQuitar.CheckedChanged += (s, e) => RecalcularLiquido();

                BaixaTituloRequest resultado = null;
                btnOk.Click += (s, e) =>
                {
                    decimal vAgora = ParseDec(txtValAgora.Text);
                    decimal jur = ParseDec(txtJuros.Text);
                    decimal desc = ParseDec(txtDesc.Text);
                    if (vAgora <= 0)
                    {
                        MessageBox.Show("Informe um valor maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtValAgora.Focus();
                        return;
                    }
                    if (jur < 0 || desc < 0)
                    {
                        MessageBox.Show("Juros e desconto não podem ser negativos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    resultado = new BaixaTituloRequest
                    {
                        CodigoDup = codigoDup,
                        DataPagamento = dtpPgto.Value.Date,
                        ValorPagoAgora = vAgora,
                        Juros = jur,
                        Desconto = desc,
                        Local = cboLocal.Text.Trim(),
                        FormaPgto = cboForma.Text.Trim(),
                        Obs = txtObs.Text.Trim(),
                        QuitarTotalmente = chkQuitar.Checked,
                        LancarNoFluxoCaixa = chkFluxo.Checked,
                        Usuario = usuario
                    };
                    dlg.DialogResult = DialogResult.OK;
                };

                dlg.Controls.AddRange(new Control[]
                {
                    lblCab, lDt, dtpPgto, lTaxa, numTaxa, btnCalcJuros,
                    lSaldo, txtSaldo, lJur, txtJuros, lDesc, txtDesc,
                    lValAgora, txtValAgora, chkQuitar,
                    lLoc, cboLocal, lForma, cboForma, lObs, txtObs, chkFluxo, btnOk, btnCan
                });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCan;

                return dlg.ShowDialog(owner) == DialogResult.OK ? resultado : null;
            }
        }

        public static string PedirTextoDialog(IWin32Window owner, string titulo, string prompt, string valorPadrao = "")
        {
            using (var dlg = new Form
            {
                Text = titulo,
                Size = new Size(440, 165),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                var lbl = new Label { Text = prompt, Location = new Point(14, 14), AutoSize = true };
                var txt = new TextBox { Location = new Point(14, 38), Width = 394, Text = valorPadrao };
                var ok = new Button { Text = "Confirmar", DialogResult = DialogResult.OK, Location = new Point(236, 78), Size = new Size(86, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(328, 78), Size = new Size(80, 28) };
                dlg.Controls.AddRange(new Control[] { lbl, txt, ok, can });
                dlg.AcceptButton = ok;
                dlg.CancelButton = can;
                return dlg.ShowDialog(owner) == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }

        /// <summary>
        /// Divide um valor total em N parcelas com ajuste exato de centavos na última parcela (corrige bug do legado!).
        /// </summary>
        public static List<(int Numero, DateTime Vencimento, decimal Valor)> GerarParcelasExatas(
            decimal valorTotal,
            DateTime dataEmissao,
            int numParcelas,
            int[] diasVencimento = null)
        {
            numParcelas = Math.Max(1, Math.Min(36, numParcelas));
            decimal baseParc = Math.Floor((valorTotal / numParcelas) * 100m) / 100m;
            decimal somaParciais = baseParc * (numParcelas - 1);
            decimal ultima = Math.Round(valorTotal - somaParciais, 2);

            var lista = new List<(int, DateTime, decimal)>();
            for (int i = 1; i <= numParcelas; i++)
            {
                DateTime venc;
                if (diasVencimento != null && i - 1 < diasVencimento.Length && diasVencimento[i - 1] > 0)
                    venc = dataEmissao.Date.AddDays(diasVencimento[i - 1]);
                else
                    venc = dataEmissao.Date.AddMonths(i);

                lista.Add((i, venc, i == numParcelas ? ultima : baseParc));
            }
            return lista;
        }

        public static decimal ParseDec(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            return decimal.TryParse(s.Trim(), NumberStyles.Any, PtBr, out decimal v) ? v : 0m;
        }
    }
}
