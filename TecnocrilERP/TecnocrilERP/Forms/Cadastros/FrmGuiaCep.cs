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
    public class FrmGuiaCep : BaseCrudForm
    {
        private readonly CepRepository _repo = new CepRepository();
        private List<CepItem> _dados = new List<CepItem>();

        public FrmGuiaCep() : base("Guia de CEP", "Consulta e manutenção da base local de 41.727 CEPs (cad_ceps) — limite de 300 por pesquisa") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cep", HeaderText = "CEP", FillWeight = 12 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TipoLog", HeaderText = "Tipo", FillWeight = 10 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Logradouro", HeaderText = "Logradouro", FillWeight = 34 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Bairro", HeaderText = "Bairro", FillWeight = 20 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cidade", HeaderText = "Cidade", FillWeight = 18 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Uf", HeaderText = "UF", FillWeight = 6 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text, 300);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao consultar CEPs.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmCepEdit(null))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "CEP adicionado", dlg.Result.Cep);
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as CepItem;
            if (sel == null) return;
            using (var dlg = new FrmCepEdit(sel))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "CEP atualizado", dlg.Result.Cep);
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as CepItem;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir o CEP '{sel.Cep}' ({sel.Logradouro})?")) return;
            try
            {
                _repo.Excluir(sel.Id);
                AuditService.Registrar("Cadastros", "CEP excluído", sel.Cep);
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir CEP.", ex); }
        }

        private class FrmCepEdit : Form
        {
            private readonly CepRepository _repo = new CepRepository();
            private readonly CepItem _orig;
            private readonly TextBox _txtCep = new TextBox { MaxLength = 9 };
            private readonly TextBox _txtTipo = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtLog = new TextBox { MaxLength = 60 };
            private readonly TextBox _txtBairro = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtCidade = new TextBox { MaxLength = 60 };
            private readonly TextBox _txtUf = new TextBox { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            public CepItem Result { get; private set; }

            public FrmCepEdit(CepItem orig)
            {
                _orig = orig;
                Text = orig == null ? "Novo CEP" : $"Editar CEP {orig.Cep}";
                Size = new Size(540, 290);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Top, Height = 175, ColumnCount = 4, RowCount = 3 };
                for (int c = 0; c < 4; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                for (int r = 0; r < 3; r++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

                UiHelpers.AplicarMascaraCep(_txtCep);
                var pnlCep = new Panel { Dock = DockStyle.Top, Height = 26 };
                var btnBuscarApi = AppTheme.CreateButton("API", AppTheme.Primary, 52, 24);
                btnBuscarApi.Dock = DockStyle.Right;
                btnBuscarApi.Click += async (s, e) => await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtLog, _txtBairro, _txtCidade, _txtUf, _txtLog);
                _txtCep.Dock = DockStyle.Fill;
                pnlCep.Controls.Add(_txtCep);
                pnlCep.Controls.Add(btnBuscarApi);

                UiHelpers.AddField(tlp, 0, 0, "CEP (API Correios) *", pnlCep, 2);
                UiHelpers.AddField(tlp, 2, 0, "Tipo (Rua/Av)", _txtTipo);
                UiHelpers.AddField(tlp, 3, 0, "UF", _txtUf);
                UiHelpers.AddField(tlp, 0, 1, "Logradouro *", _txtLog, 4);
                UiHelpers.AddField(tlp, 0, 2, "Bairro", _txtBairro, 2);
                UiHelpers.AddField(tlp, 2, 2, "Cidade *", _txtCidade, 2);

                if (orig != null)
                {
                    _txtCep.Text = orig.Cep;
                    _txtTipo.Text = orig.TipoLog;
                    _txtLog.Text = orig.Logradouro;
                    _txtBairro.Text = orig.Bairro;
                    _txtCidade.Text = orig.Cidade;
                    _txtUf.Text = orig.Uf;
                }

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
                var btnCancelar = AppTheme.CreateSecondaryButton("Cancelar", 95, 34);
                btnCancelar.Click += (s, e) => Close();
                var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 100, 34);
                btnSalvar.Click += (s, e) => Salvar();
                flp.Controls.AddRange(new Control[] { btnCancelar, btnSalvar });

                pnl.Controls.Add(flp);
                pnl.Controls.Add(tlp);
                Controls.Add(pnl);
            }

            private void Salvar()
            {
                string dig = DocumentoValidator.ApenasDigitos(_txtCep.Text);
                if (dig.Length != 8 || string.IsNullOrWhiteSpace(_txtLog.Text))
                {
                    UiHelpers.ShowWarning("Informe um CEP válido (8 dígitos) e o logradouro.");
                    return;
                }
                try
                {
                    var c = new CepItem
                    {
                        Id = _orig?.Id ?? 0,
                        Cep = dig,
                        TipoLog = _txtTipo.Text.Trim(),
                        Logradouro = _txtLog.Text.Trim(),
                        Bairro = _txtBairro.Text.Trim(),
                        Cidade = _txtCidade.Text.Trim(),
                        Uf = _txtUf.Text.Trim().ToUpperInvariant()
                    };
                    c.Id = _repo.Salvar(c);
                    Result = c;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar CEP.", ex); }
            }
        }
    }
}
