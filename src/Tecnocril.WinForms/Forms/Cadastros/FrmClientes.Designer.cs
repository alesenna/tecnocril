using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private Label lblTotal;
        private DataGridView dgvClientes;
        private GroupBox grpDados;
        private TextBox txtCodigo, txtRazaoSocial, txtNomeFantasia, txtCgc, txtInsc;
        private TextBox txtCep, txtEndereco, txtNumero, txtComplemento, txtBairro, txtCidade, txtUf;
        private TextBox txtTelefone, txtFax, txtContato, txtEmail, txtObs;
        private ComboBox cboVendedor;
        private DateTimePicker dtpCadastro;
        private Button btnBuscarCep, btnNovo, btnSalvar, btnExcluir, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this };

            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(340, 22) };
            this.txtPesquisa.KeyDown += new KeyEventHandler(this.TxtPesquisa_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(358, 10), Size = new Size(88, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.lblTotal = new Label { Location = new Point(456, 15), AutoSize = true, Text = "0 registro(s)" };

            this.dgvClientes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 44), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(510, 506)
            };
            this.dgvClientes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 13F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 45F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cgc", HeaderText = "CPF / CNPJ", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cidade", HeaderText = "Cidade", FillWeight = 18F }
            });
            this.dgvClientes.SelectionChanged += new System.EventHandler(this.DgvClientes_SelectionChanged);

            this.grpDados = new GroupBox { Text = "Dados do Cliente", Location = new Point(534, 12), Size = new Size(520, 492) };

            this.txtCodigo = new TextBox { Location = new Point(14, 38), Size = new Size(72, 22), ReadOnly = true };
            this.txtRazaoSocial = new TextBox { Location = new Point(94, 38), Size = new Size(410, 22), MaxLength = 60 };
            this.txtNomeFantasia = new TextBox { Location = new Point(14, 82), Size = new Size(256, 22), MaxLength = 50 };
            this.txtCgc = new TextBox { Location = new Point(278, 82), Size = new Size(134, 22), MaxLength = 18 };
            this.txtInsc = new TextBox { Location = new Point(420, 82), Size = new Size(84, 22), MaxLength = 20 };

            this.txtCep = new TextBox { Location = new Point(14, 126), Size = new Size(96, 22), MaxLength = 9 };
            this.btnBuscarCep = new Button { Text = "CEP", Location = new Point(114, 124), Size = new Size(52, 25) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtEndereco = new TextBox { Location = new Point(174, 126), Size = new Size(254, 22), MaxLength = 70 };
            this.txtNumero = new TextBox { Location = new Point(436, 126), Size = new Size(68, 22), MaxLength = 10 };

            this.txtComplemento = new TextBox { Location = new Point(14, 170), Size = new Size(110, 22), MaxLength = 10 };
            this.txtBairro = new TextBox { Location = new Point(132, 170), Size = new Size(150, 22), MaxLength = 50 };
            this.txtCidade = new TextBox { Location = new Point(290, 170), Size = new Size(164, 22), MaxLength = 30 };
            this.txtUf = new TextBox { Location = new Point(462, 170), Size = new Size(42, 22), MaxLength = 2, CharacterCasing = CharacterCasing.Upper };

            this.txtTelefone = new TextBox { Location = new Point(14, 214), Size = new Size(166, 22), MaxLength = 41 };
            this.txtFax = new TextBox { Location = new Point(188, 214), Size = new Size(132, 22), MaxLength = 20 };
            this.txtContato = new TextBox { Location = new Point(328, 214), Size = new Size(176, 22), MaxLength = 30 };

            this.txtEmail = new TextBox { Location = new Point(14, 258), Size = new Size(256, 22), MaxLength = 50 };
            this.cboVendedor = new ComboBox { Location = new Point(278, 258), Size = new Size(124, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            this.dtpCadastro = new DateTimePicker { Location = new Point(408, 258), Size = new Size(96, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };

            this.txtObs = new TextBox { Location = new Point(14, 304), Size = new Size(490, 174), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.grpDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Código:", AutoSize = true, Location = new Point(14, 22) }, this.txtCodigo,
                new Label { Text = "Razão Social *:", AutoSize = true, Location = new Point(94, 22) }, this.txtRazaoSocial,
                new Label { Text = "Nome Fantasia:", AutoSize = true, Location = new Point(14, 66) }, this.txtNomeFantasia,
                new Label { Text = "CPF / CNPJ:", AutoSize = true, Location = new Point(278, 66) }, this.txtCgc,
                new Label { Text = "IE / RG:", AutoSize = true, Location = new Point(420, 66) }, this.txtInsc,
                new Label { Text = "CEP (ViaCEP):", AutoSize = true, Location = new Point(14, 110) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Endereço:", AutoSize = true, Location = new Point(174, 110) }, this.txtEndereco,
                new Label { Text = "Número:", AutoSize = true, Location = new Point(436, 110) }, this.txtNumero,
                new Label { Text = "Complemento:", AutoSize = true, Location = new Point(14, 154) }, this.txtComplemento,
                new Label { Text = "Bairro:", AutoSize = true, Location = new Point(132, 154) }, this.txtBairro,
                new Label { Text = "Cidade:", AutoSize = true, Location = new Point(290, 154) }, this.txtCidade,
                new Label { Text = "UF:", AutoSize = true, Location = new Point(462, 154) }, this.txtUf,
                new Label { Text = "Telefone:", AutoSize = true, Location = new Point(14, 198) }, this.txtTelefone,
                new Label { Text = "Fax / Celular:", AutoSize = true, Location = new Point(188, 198) }, this.txtFax,
                new Label { Text = "Contato:", AutoSize = true, Location = new Point(328, 198) }, this.txtContato,
                new Label { Text = "E-mail:", AutoSize = true, Location = new Point(14, 242) }, this.txtEmail,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(278, 242) }, this.cboVendedor,
                new Label { Text = "Cadastro:", AutoSize = true, Location = new Point(408, 242) }, this.dtpCadastro,
                new Label { Text = "Observações:", AutoSize = true, Location = new Point(14, 288) }, this.txtObs
            });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(534, 514), Size = new Size(100, 36) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(646, 514), Size = new Size(100, 36) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(758, 514), Size = new Size(100, 36) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(954, 514), Size = new Size(100, 36) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1068, 562);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.lblTotal, this.dgvClientes, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmClientes";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Clientes — Tecnocril";
            this.Load += new System.EventHandler(this.FrmClientes_Load);
        }
    }
}
