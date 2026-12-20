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
    public class FrmCores : BaseCrudForm
    {
        private readonly CorRepository _repo = new CorRepository();
        private List<CorProduto> _dados = new List<CorProduto>();

        public FrmCores() : base("Cadastro de Cores", "Catálogo de cores, obra/construtora de referência, traço e fórmula (cad_cores)") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodCor", HeaderText = "Cód.", FillWeight = 9 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodTec", HeaderText = "Cód. Tec.", FillWeight = 12 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome da Cor", FillWeight = 28 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Constru", HeaderText = "Construtora", FillWeight = 20 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EndRefere", HeaderText = "Obra / Referência", FillWeight = 21 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Traco", HeaderText = "Traço", FillWeight = 10, DefaultCellStyle = { Format = "N2" } });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar cores.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmCorEdit(null))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Cor criada", $"{dlg.Result.CodCor} - {dlg.Result.Nome}");
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as CorProduto;
            if (sel == null) return;
            using (var dlg = new FrmCorEdit(sel))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Cor atualizada", $"{dlg.Result.CodCor} - {dlg.Result.Nome}");
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as CorProduto;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir a cor '{sel.Nome}' (Cód. {sel.CodCor})?")) return;
            try
            {
                _repo.Excluir(sel.CodCor);
                AuditService.Registrar("Cadastros", "Cor excluída", $"{sel.CodCor} - {sel.Nome}");
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir cor.", ex); }
        }

        private class FrmCorEdit : Form
        {
            private readonly CorRepository _repo = new CorRepository();
            private readonly CorProduto _orig;
            private readonly TextBox _txtNome = new TextBox { MaxLength = 100 };
            private readonly TextBox _txtCodTec = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtConstru = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtEndRef = new TextBox { MaxLength = 100 };
            private readonly NumericUpDown _numTraco = new NumericUpDown { DecimalPlaces = 4, Maximum = 999999, Minimum = 0 };
            private readonly NumericUpDown _numCodForm = new NumericUpDown { DecimalPlaces = 0, Maximum = 999999, Minimum = 0 };
            private readonly TextBox _txtFormula = new TextBox { Multiline = true, Height = 90, ScrollBars = ScrollBars.Vertical };
            private readonly TextBox _txtDesc = new TextBox { Multiline = true, Height = 90, ScrollBars = ScrollBars.Vertical };
            public CorProduto Result { get; private set; }

            public FrmCorEdit(CorProduto orig)
            {
                _orig = orig;
                Text = orig == null ? "Nova Cor" : $"Editar Cor #{orig.CodCor}";
                Size = new Size(720, 500);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 6 };
                for (int c = 0; c < 4; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));

                UiHelpers.AddField(tlp, 0, 0, "Nome da Cor *", _txtNome, 3);
                UiHelpers.AddField(tlp, 3, 0, "Código Técnico", _txtCodTec);
                UiHelpers.AddField(tlp, 0, 1, "Construtora / Cliente", _txtConstru, 2);
                UiHelpers.AddField(tlp, 2, 1, "Obra / Endereço de Referência", _txtEndRef, 2);
                UiHelpers.AddField(tlp, 0, 2, "Traço", _numTraco, 2);
                UiHelpers.AddField(tlp, 2, 2, "Cód. Formulação", _numCodForm, 2);
                UiHelpers.AddField(tlp, 0, 3, "Fórmula / Receita", _txtFormula, 4);
                UiHelpers.AddField(tlp, 0, 4, "Descrição / Observações", _txtDesc, 4);

                if (orig != null)
                {
                    _txtNome.Text = orig.Nome;
                    _txtCodTec.Text = orig.CodTec;
                    _txtConstru.Text = orig.Constru;
                    _txtEndRef.Text = orig.EndRefere;
                    _numTraco.Value = Math.Min(_numTraco.Maximum, Math.Max(0, orig.Traco));
                    _numCodForm.Value = orig.CodFormulacao.HasValue ? Math.Max(0, orig.CodFormulacao.Value) : 0;
                    _txtFormula.Text = orig.Formula;
                    _txtDesc.Text = orig.Desc;
                }

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
                var btnCancelar = AppTheme.CreateSecondaryButton("Cancelar", 95, 34);
                btnCancelar.Click += (s, e) => Close();
                var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 110, 34);
                btnSalvar.Click += (s, e) => Salvar();
                flp.Controls.AddRange(new Control[] { btnCancelar, btnSalvar });

                pnl.Controls.Add(tlp);
                pnl.Controls.Add(flp);
                Controls.Add(pnl);
            }

            private void Salvar()
            {
                if (string.IsNullOrWhiteSpace(_txtNome.Text))
                {
                    UiHelpers.ShowWarning("Informe o nome da cor.");
                    return;
                }
                try
                {
                    var c = new CorProduto
                    {
                        CodCor = _orig?.CodCor ?? 0,
                        Nome = _txtNome.Text.Trim(),
                        CodTec = _txtCodTec.Text.Trim(),
                        Constru = _txtConstru.Text.Trim(),
                        EndRefere = _txtEndRef.Text.Trim(),
                        Traco = _numTraco.Value,
                        CodFormulacao = _numCodForm.Value > 0 ? (int)_numCodForm.Value : (int?)null,
                        Formula = _txtFormula.Text.Trim(),
                        Desc = _txtDesc.Text.Trim()
                    };
                    c.CodCor = _repo.Salvar(c);
                    Result = c;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar cor.", ex); }
            }
        }
    }
}
