using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Cadastros
{
    public class FrmClientes : BaseCrudForm
    {
        private readonly ClienteRepository _repo = new ClienteRepository();
        private readonly VendedorRepository _vendRepo = new VendedorRepository();
        private List<Cliente> _dados = new List<Cliente>();

        public FrmClientes() : base("Cadastro de Clientes", "Pesquisa por razão social, nome fantasia, CPF/CNPJ, cidade ou código") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 9 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 28 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NomeFantasia", HeaderText = "Nome Fantasia", FillWeight = 20 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cgc", HeaderText = "CPF / CNPJ", FillWeight = 14 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cidade", HeaderText = "Cidade", FillWeight = 13 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Estado", HeaderText = "UF", FillWeight = 5 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefone", HeaderText = "Telefone", FillWeight = 13 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar clientes.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmClienteEdit(null, _vendRepo.Listar()))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Cliente criado", $"{dlg.Result.Codigo} - {dlg.Result.RazaoSocial}");
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Cliente;
            if (sel == null) return;
            using (var dlg = new FrmClienteEdit(sel, _vendRepo.Listar()))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Cliente atualizado", $"{dlg.Result.Codigo} - {dlg.Result.RazaoSocial}");
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Cliente;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir o cliente '{sel.RazaoSocial}' (Cód. {sel.Codigo})?")) return;
            try
            {
                _repo.Excluir(sel.Codigo);
                AuditService.Registrar("Cadastros", "Cliente excluído", $"{sel.Codigo} - {sel.RazaoSocial}");
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir cliente.", ex); }
        }

        private class FrmClienteEdit : Form
        {
            private readonly ClienteRepository _repo = new ClienteRepository();
            private readonly ErrorProvider _ep = new ErrorProvider();
            private readonly Cliente _orig;
            private readonly List<Vendedor> _vendedores;

            private readonly TextBox _txtRazao = new TextBox { MaxLength = 60 };
            private readonly TextBox _txtFantasia = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtCgc = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtInsc = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtCep = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtEnd = new TextBox { MaxLength = 70 };
            private readonly TextBox _txtNum = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtComp = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtBairro = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtCidade = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtUf = new TextBox { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            private readonly TextBox _txtTel = new TextBox { MaxLength = 41 };
            private readonly TextBox _txtFax = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtContato = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtEmail = new TextBox { MaxLength = 50 };
            private readonly ComboBox _cboVendedor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly DateTimePicker _dtpCad = UiHelpers.CreateOptionalDatePicker(DateTime.Today);
            private readonly TextBox _txtObs = new TextBox { Multiline = true, Height = 75, ScrollBars = ScrollBars.Vertical };

            public Cliente Result { get; private set; }

            public FrmClienteEdit(Cliente orig, List<Vendedor> vendedores)
            {
                _orig = orig;
                _vendedores = vendedores;
                Text = orig == null ? "Novo Cliente" : $"Editar Cliente #{orig.Codigo}";
                Size = new Size(820, 610);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };

                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 8 };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
                for (int i = 0; i < 7; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                // Vendedor ComboBox
                var vendItems = new List<Vendedor> { new Vendedor { CodVendedor = 0, NomeVendedor = "(Nenhum)" } };
                vendItems.AddRange(vendedores);
                _cboVendedor.DataSource = vendItems;
                _cboVendedor.DisplayMember = "NomeCompleto";
                _cboVendedor.ValueMember = "CodVendedor";

                // Mascaras e validadores
                _ep.ContainerControl = this;
                UiHelpers.AplicarMascaraCpfCnpj(_txtCgc, _ep);
                UiHelpers.AplicarMascaraCep(_txtCep);
                _txtCep.Leave += async (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(_txtEnd.Text))
                        await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtEnd, _txtBairro, _txtCidade, _txtUf, _txtNum, silenciosoSeVazio: true);
                };

                // Painel CEP + botão Buscar (API Correios)
                var pnlCep = new Panel { Dock = DockStyle.Top, Height = 26 };
                var btnCep = AppTheme.CreateButton("Buscar", AppTheme.Primary, 64, 24);
                btnCep.Dock = DockStyle.Right;
                btnCep.Click += async (s, e) => await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtEnd, _txtBairro, _txtCidade, _txtUf, _txtNum);
                _txtCep.Dock = DockStyle.Fill;
                pnlCep.Controls.Add(_txtCep);
                pnlCep.Controls.Add(btnCep);

                UiHelpers.AddField(tlp, 0, 0, "Razão Social *", _txtRazao, 2);
                UiHelpers.AddField(tlp, 2, 0, "Nome Fantasia", _txtFantasia, 2);

                UiHelpers.AddField(tlp, 0, 1, "CPF / CNPJ", _txtCgc);
                UiHelpers.AddField(tlp, 1, 1, "Inscrição Estadual / RG", _txtInsc);
                UiHelpers.AddField(tlp, 2, 1, "Vendedor Responsável", _cboVendedor);
                UiHelpers.AddField(tlp, 3, 1, "Data Cadastro", _dtpCad);

                UiHelpers.AddField(tlp, 0, 2, "CEP (API Correios)", pnlCep);
                UiHelpers.AddField(tlp, 1, 2, "Endereço", _txtEnd, 2);
                UiHelpers.AddField(tlp, 3, 2, "Número", _txtNum);

                UiHelpers.AddField(tlp, 0, 3, "Complemento", _txtComp);
                UiHelpers.AddField(tlp, 1, 3, "Bairro", _txtBairro);
                UiHelpers.AddField(tlp, 2, 3, "Cidade", _txtCidade);
                UiHelpers.AddField(tlp, 3, 3, "UF", _txtUf);

                UiHelpers.AddField(tlp, 0, 4, "Telefone", _txtTel);
                UiHelpers.AddField(tlp, 1, 4, "Fax / Celular", _txtFax);
                UiHelpers.AddField(tlp, 2, 4, "Contato", _txtContato, 2);

                UiHelpers.AddField(tlp, 0, 5, "E-mail", _txtEmail, 4);
                UiHelpers.AddField(tlp, 0, 6, "Observações", _txtObs, 4);
                tlp.SetRowSpan(tlp.GetControlFromPosition(0, 6), 2);

                if (orig != null)
                {
                    _txtRazao.Text = orig.RazaoSocial;
                    _txtFantasia.Text = orig.NomeFantasia;
                    _txtCgc.Text = orig.Cgc;
                    _txtInsc.Text = orig.Insc;
                    _txtCep.Text = orig.Cep;
                    _txtEnd.Text = orig.Endereco;
                    _txtNum.Text = orig.Numero;
                    _txtComp.Text = orig.Complemento;
                    _txtBairro.Text = orig.Bairro;
                    _txtCidade.Text = orig.Cidade;
                    _txtUf.Text = orig.Estado;
                    _txtTel.Text = orig.Telefone;
                    _txtFax.Text = orig.Fax;
                    _txtContato.Text = orig.Contato;
                    _txtEmail.Text = orig.Email;
                    _txtObs.Text = orig.Obs;
                    UiHelpers.SetOptionalDate(_dtpCad, orig.DataCadastro);
                    if (orig.CodVendedor.HasValue)
                    {
                        var fv = vendItems.FirstOrDefault(v => v.CodVendedor == orig.CodVendedor.Value);
                        if (fv != null) _cboVendedor.SelectedItem = fv;
                    }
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
                if (string.IsNullOrWhiteSpace(_txtRazao.Text))
                {
                    UiHelpers.ShowWarning("Informe a Razão Social do cliente.");
                    _txtRazao.Focus();
                    return;
                }
                if (!DocumentoValidator.ValidarCpfOuCnpj(_txtCgc.Text))
                {
                    if (!UiHelpers.Confirm("O CPF/CNPJ informado parece inválido. Deseja salvar mesmo assim?"))
                        return;
                }

                try
                {
                    var vend = _cboVendedor.SelectedItem as Vendedor;
                    var c = new Cliente
                    {
                        Codigo = _orig?.Codigo ?? 0,
                        RazaoSocial = _txtRazao.Text.Trim(),
                        NomeFantasia = _txtFantasia.Text.Trim(),
                        Cgc = _txtCgc.Text.Trim(),
                        Insc = _txtInsc.Text.Trim(),
                        Cep = _txtCep.Text.Trim(),
                        Endereco = _txtEnd.Text.Trim(),
                        Numero = _txtNum.Text.Trim(),
                        Complemento = _txtComp.Text.Trim(),
                        Bairro = _txtBairro.Text.Trim(),
                        Cidade = _txtCidade.Text.Trim(),
                        Estado = _txtUf.Text.Trim().ToUpperInvariant(),
                        Telefone = _txtTel.Text.Trim(),
                        Fax = _txtFax.Text.Trim(),
                        Contato = _txtContato.Text.Trim(),
                        Email = _txtEmail.Text.Trim(),
                        Obs = _txtObs.Text.Trim(),
                        DataCadastro = UiHelpers.GetOptionalDate(_dtpCad) ?? DateTime.Today,
                        CodVendedor = (vend != null && vend.CodVendedor > 0) ? vend.CodVendedor : (int?)null,
                        Vendedor = (vend != null && vend.CodVendedor > 0) ? vend.NomeCompleto : ""
                    };
                    c.Codigo = _repo.Salvar(c);
                    Result = c;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar cliente.", ex); }
            }
        }
    }
}
