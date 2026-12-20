using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Cadastros
{
    public class FrmCondicoesPagamento : BaseCrudForm
    {
        private readonly CondicaoPagamentoRepository _repo = new CondicaoPagamentoRepository();
        private List<CondicaoPagamento> _dados = new List<CondicaoPagamento>();

        public FrmCondicoesPagamento() : base("Condições de Pagamento", "Prazos e parcelamentos (até 6 vencimentos em dias) para faturamento e duplicatas") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodCondPag", HeaderText = "Cód.", FillWeight = 10 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 34 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NParcelas", HeaderText = "Parcelas", FillWeight = 10 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Dias1", HeaderText = "1ª (d)", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Dias2", HeaderText = "2ª (d)", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Dias3", HeaderText = "3ª (d)", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Dias4", HeaderText = "4ª (d)", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Dias5", HeaderText = "5ª (d)", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Dias6", HeaderText = "6ª (d)", FillWeight = 8 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar condições de pagamento.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmCondEdit(null))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Condição Pagto criada", dlg.Result.Descricao);
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as CondicaoPagamento;
            if (sel == null) return;
            using (var dlg = new FrmCondEdit(sel))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Condição Pagto atualizada", dlg.Result.Descricao);
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as CondicaoPagamento;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir a condição '{sel.Descricao}'?")) return;
            try
            {
                _repo.Excluir(sel.CodCondPag);
                AuditService.Registrar("Cadastros", "Condição Pagto excluída", sel.Descricao);
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir condição de pagamento.", ex); }
        }

        private class FrmCondEdit : Form
        {
            private readonly CondicaoPagamentoRepository _repo = new CondicaoPagamentoRepository();
            private readonly CondicaoPagamento _orig;
            private readonly TextBox _txtDesc = new TextBox { MaxLength = 50 };
            private readonly NumericUpDown _numParc = new NumericUpDown { Minimum = 1, Maximum = 6, Value = 1 };
            private readonly NumericUpDown _d1 = new NumericUpDown { Minimum = 0, Maximum = 999 };
            private readonly NumericUpDown _d2 = new NumericUpDown { Minimum = 0, Maximum = 999 };
            private readonly NumericUpDown _d3 = new NumericUpDown { Minimum = 0, Maximum = 999 };
            private readonly NumericUpDown _d4 = new NumericUpDown { Minimum = 0, Maximum = 999 };
            private readonly NumericUpDown _d5 = new NumericUpDown { Minimum = 0, Maximum = 999 };
            private readonly NumericUpDown _d6 = new NumericUpDown { Minimum = 0, Maximum = 999 };
            public CondicaoPagamento Result { get; private set; }

            public FrmCondEdit(CondicaoPagamento orig)
            {
                _orig = orig;
                Text = orig == null ? "Nova Condição de Pagamento" : $"Editar Condição #{orig.CodCondPag}";
                Size = new Size(520, 310);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Top, Height = 180, ColumnCount = 3, RowCount = 3 };
                for (int c = 0; c < 3; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
                for (int r = 0; r < 3; r++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

                UiHelpers.AddField(tlp, 0, 0, "Descrição *", _txtDesc, 2);
                UiHelpers.AddField(tlp, 2, 0, "Nº Parcelas", _numParc);
                UiHelpers.AddField(tlp, 0, 1, "1ª Parcela (dias)", _d1);
                UiHelpers.AddField(tlp, 1, 1, "2ª Parcela (dias)", _d2);
                UiHelpers.AddField(tlp, 2, 1, "3ª Parcela (dias)", _d3);
                UiHelpers.AddField(tlp, 0, 2, "4ª Parcela (dias)", _d4);
                UiHelpers.AddField(tlp, 1, 2, "5ª Parcela (dias)", _d5);
                UiHelpers.AddField(tlp, 2, 2, "6ª Parcela (dias)", _d6);

                if (orig != null)
                {
                    _txtDesc.Text = orig.Descricao;
                    _numParc.Value = Math.Min(6, Math.Max(1, orig.NParcelas));
                    _d1.Value = Math.Max(0, orig.Dias1);
                    _d2.Value = Math.Max(0, orig.Dias2);
                    _d3.Value = Math.Max(0, orig.Dias3);
                    _d4.Value = Math.Max(0, orig.Dias4);
                    _d5.Value = Math.Max(0, orig.Dias5);
                    _d6.Value = Math.Max(0, orig.Dias6);
                }

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
                var btnCancelar = AppTheme.CreateSecondaryButton("Cancelar", 95, 34);
                btnCancelar.Click += (s, e) => Close();
                var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 110, 34);
                btnSalvar.Click += (s, e) => Salvar();
                flp.Controls.AddRange(new Control[] { btnCancelar, btnSalvar });

                pnl.Controls.Add(flp);
                pnl.Controls.Add(tlp);
                Controls.Add(pnl);
            }

            private void Salvar()
            {
                if (string.IsNullOrWhiteSpace(_txtDesc.Text))
                {
                    UiHelpers.ShowWarning("Informe a descrição.");
                    return;
                }
                try
                {
                    var c = new CondicaoPagamento
                    {
                        CodCondPag = _orig?.CodCondPag ?? 0,
                        Descricao = _txtDesc.Text.Trim(),
                        NParcelas = (int)_numParc.Value,
                        Dias1 = (int)_d1.Value,
                        Dias2 = (int)_d2.Value,
                        Dias3 = (int)_d3.Value,
                        Dias4 = (int)_d4.Value,
                        Dias5 = (int)_d5.Value,
                        Dias6 = (int)_d6.Value
                    };
                    c.CodCondPag = _repo.Salvar(c);
                    Result = c;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar condição de pagamento.", ex); }
            }
        }
    }
}
