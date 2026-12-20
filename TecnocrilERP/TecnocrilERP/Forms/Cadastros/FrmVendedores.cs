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
    public class FrmVendedores : BaseCrudForm
    {
        private readonly VendedorRepository _repo = new VendedorRepository();
        private List<Vendedor> _dados = new List<Vendedor>();

        public FrmVendedores() : base("Cadastro de Vendedores", "Gestão da equipe comercial, comissão padrão e sigla") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodVendedor", HeaderText = "Cód.", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Sigla", HeaderText = "Sigla", FillWeight = 10 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NomeCompleto", HeaderText = "Nome Completo", FillWeight = 32 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Comissao", HeaderText = "Comissão (%)", FillWeight = 12, DefaultCellStyle = { Format = "N2" } });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Celular", HeaderText = "Celular", FillWeight = 15 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "E-mail", FillWeight = 18 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ativo", HeaderText = "Ativo", FillWeight = 8 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar vendedores.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmVendedorEdit(null))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Vendedor criado", dlg.Result.NomeCompleto);
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Vendedor;
            if (sel == null) return;
            using (var dlg = new FrmVendedorEdit(sel))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Vendedor atualizado", dlg.Result.NomeCompleto);
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Vendedor;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir o vendedor '{sel.NomeCompleto}'?")) return;
            try
            {
                _repo.Excluir(sel.CodVendedor);
                AuditService.Registrar("Cadastros", "Vendedor excluído", sel.NomeCompleto);
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir vendedor.", ex); }
        }

        private class FrmVendedorEdit : Form
        {
            private readonly VendedorRepository _repo = new VendedorRepository();
            private readonly ErrorProvider _ep = new ErrorProvider();
            private readonly Vendedor _orig;

            private readonly TextBox _txtNome = new TextBox { MaxLength = 15 };
            private readonly TextBox _txtSobrenome = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtSigla = new TextBox { MaxLength = 10, CharacterCasing = CharacterCasing.Upper };
            private readonly NumericUpDown _numComissao = new NumericUpDown { DecimalPlaces = 2, Maximum = 100, Minimum = 0 };
            private readonly ComboBox _cboAtivo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly TextBox _txtCpf = new TextBox { MaxLength = 25 };
            private readonly TextBox _txtRg = new TextBox { MaxLength = 25 };
            private readonly TextBox _txtOrgao = new TextBox { MaxLength = 5 };
            private readonly TextBox _txtUfEm = new TextBox { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            private readonly DateTimePicker _dtpEmissao = UiHelpers.CreateOptionalDatePicker();
            private readonly DateTimePicker _dtpAdm = UiHelpers.CreateOptionalDatePicker(DateTime.Today);
            private readonly DateTimePicker _dtpDem = UiHelpers.CreateOptionalDatePicker();
            private readonly TextBox _txtCep = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtEnd = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtNum = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtBairro = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtCidade = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtUf = new TextBox { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            private readonly TextBox _txtTel = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtCel = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtEmail = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtObs = new TextBox { MaxLength = 250 };

            public Vendedor Result { get; private set; }

            public FrmVendedorEdit(Vendedor orig)
            {
                _orig = orig;
                Text = orig == null ? "Novo Vendedor" : $"Editar Vendedor #{orig.CodVendedor}";
                Size = new Size(800, 560);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                _cboAtivo.Items.AddRange(new object[] { "SIM", "NAO" });
                _cboAtivo.SelectedIndex = 0;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 8 };
                for (int c = 0; c < 4; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                for (int r = 0; r < 8; r++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

                _ep.ContainerControl = this;
                UiHelpers.AplicarMascaraCpf(_txtCpf, _ep);
                UiHelpers.AplicarMascaraCep(_txtCep);
                _txtCep.Leave += async (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(_txtEnd.Text))
                        await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtEnd, _txtBairro, _txtCidade, _txtUf, _txtNum, silenciosoSeVazio: true);
                };

                var pnlCep = new Panel { Dock = DockStyle.Top, Height = 26 };
                var btnCep = AppTheme.CreateButton("Buscar", AppTheme.Primary, 64, 24);
                btnCep.Dock = DockStyle.Right;
                btnCep.Click += async (s, e) => await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtEnd, _txtBairro, _txtCidade, _txtUf, _txtNum);
                _txtCep.Dock = DockStyle.Fill;
                pnlCep.Controls.Add(_txtCep);
                pnlCep.Controls.Add(btnCep);

                UiHelpers.AddField(tlp, 0, 0, "Nome *", _txtNome);
                UiHelpers.AddField(tlp, 1, 0, "Sobrenome", _txtSobrenome, 2);
                UiHelpers.AddField(tlp, 3, 0, "Sigla", _txtSigla);

                UiHelpers.AddField(tlp, 0, 1, "CPF", _txtCpf);
                UiHelpers.AddField(tlp, 1, 1, "RG", _txtRg);
                UiHelpers.AddField(tlp, 2, 1, "Órgão Emissor", _txtOrgao);
                UiHelpers.AddField(tlp, 3, 1, "UF Emissor", _txtUfEm);

                UiHelpers.AddField(tlp, 0, 2, "Data Emissão RG", _dtpEmissao);
                UiHelpers.AddField(tlp, 1, 2, "Data Admissão", _dtpAdm);
                UiHelpers.AddField(tlp, 2, 2, "Data Demissão", _dtpDem);
                UiHelpers.AddField(tlp, 3, 2, "Comissão (%)", _numComissao);

                UiHelpers.AddField(tlp, 0, 3, "CEP (API Correios)", pnlCep);
                UiHelpers.AddField(tlp, 1, 3, "Endereço", _txtEnd, 2);
                UiHelpers.AddField(tlp, 3, 3, "Número", _txtNum);

                UiHelpers.AddField(tlp, 0, 4, "Bairro", _txtBairro);
                UiHelpers.AddField(tlp, 1, 4, "Cidade", _txtCidade, 2);
                UiHelpers.AddField(tlp, 3, 4, "UF", _txtUf);

                UiHelpers.AddField(tlp, 0, 5, "Telefone", _txtTel);
                UiHelpers.AddField(tlp, 1, 5, "Celular", _txtCel);
                UiHelpers.AddField(tlp, 2, 5, "E-mail", _txtEmail);
                UiHelpers.AddField(tlp, 3, 5, "Ativo", _cboAtivo);

                UiHelpers.AddField(tlp, 0, 6, "Observações", _txtObs, 4);

                if (orig != null)
                {
                    _txtNome.Text = orig.NomeVendedor;
                    _txtSobrenome.Text = orig.Sobrenome;
                    _txtSigla.Text = orig.Sigla;
                    _numComissao.Value = Math.Min(100, Math.Max(0, orig.Comissao));
                    _cboAtivo.SelectedItem = string.Equals(orig.Ativo, "NAO", StringComparison.OrdinalIgnoreCase) ? "NAO" : "SIM";
                    _txtCpf.Text = orig.Cpf;
                    _txtRg.Text = orig.CartIdent;
                    _txtOrgao.Text = orig.OrgaoEmissor;
                    _txtUfEm.Text = orig.UfEmissor;
                    UiHelpers.SetOptionalDate(_dtpEmissao, orig.DataEmissao);
                    UiHelpers.SetOptionalDate(_dtpAdm, orig.DataAdmissao);
                    UiHelpers.SetOptionalDate(_dtpDem, orig.DataDemissao);
                    _txtCep.Text = orig.Cep;
                    _txtEnd.Text = orig.Endereco;
                    _txtNum.Text = orig.Numero;
                    _txtBairro.Text = orig.Bairro;
                    _txtCidade.Text = orig.Cidade;
                    _txtUf.Text = orig.Estado;
                    _txtTel.Text = orig.Tel;
                    _txtCel.Text = orig.Celular;
                    _txtEmail.Text = orig.Email;
                    _txtObs.Text = orig.Obs;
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
                    UiHelpers.ShowWarning("Informe o nome do vendedor.");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(_txtCpf.Text) && !DocumentoValidator.ValidarCpf(_txtCpf.Text) &&
                    !UiHelpers.Confirm("O CPF informado parece inválido. Salvar mesmo assim?"))
                    return;

                try
                {
                    var v = new Vendedor
                    {
                        CodVendedor = _orig?.CodVendedor ?? 0,
                        NomeVendedor = _txtNome.Text.Trim(),
                        Sobrenome = _txtSobrenome.Text.Trim(),
                        Sigla = _txtSigla.Text.Trim(),
                        Comissao = _numComissao.Value,
                        Ativo = _cboAtivo.SelectedItem?.ToString() ?? "SIM",
                        Cpf = _txtCpf.Text.Trim(),
                        CartIdent = _txtRg.Text.Trim(),
                        OrgaoEmissor = _txtOrgao.Text.Trim(),
                        UfEmissor = _txtUfEm.Text.Trim(),
                        DataEmissao = UiHelpers.GetOptionalDate(_dtpEmissao),
                        DataAdmissao = UiHelpers.GetOptionalDate(_dtpAdm),
                        DataDemissao = UiHelpers.GetOptionalDate(_dtpDem),
                        Cep = _txtCep.Text.Trim(),
                        Endereco = _txtEnd.Text.Trim(),
                        Numero = _txtNum.Text.Trim(),
                        Bairro = _txtBairro.Text.Trim(),
                        Cidade = _txtCidade.Text.Trim(),
                        Estado = _txtUf.Text.Trim(),
                        Tel = _txtTel.Text.Trim(),
                        Celular = _txtCel.Text.Trim(),
                        Email = _txtEmail.Text.Trim(),
                        Obs = _txtObs.Text.Trim()
                    };
                    v.CodVendedor = _repo.Salvar(v);
                    Result = v;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar vendedor.", ex); }
            }
        }
    }
}
