using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmVendedores
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvVendedores;
        private GroupBox grpDados;
        private TextBox txtId, txtNome, txtSobrenome, txtSigla, txtCpf, txtRg, txtComissao;
        private TextBox txtCep, txtEndereco, txtNumero, txtBairro, txtCidade, txtUf, txtTelefone, txtCelular, txtEmail, txtObs;
        private DateTimePicker dtpAdmissao, dtpDemissao;
        private CheckBox chkAtivo;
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

            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(290, 22) };
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(308, 10), Size = new Size(88, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);

            this.dgvVendedores = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 44), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(384, 434)
            };
            this.dgvVendedores.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodVendedor", HeaderText = "Cód.", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeCompleto", HeaderText = "Nome", FillWeight = 50F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Sigla", HeaderText = "Sigla", FillWeight = 18F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Ativo", HeaderText = "Ativo", FillWeight = 18F }
            });
            this.dgvVendedores.SelectionChanged += new System.EventHandler(this.DgvVendedores_SelectionChanged);

            this.grpDados = new GroupBox { Text = "Dados do Vendedor", Location = new Point(408, 12), Size = new Size(492, 420) };
            this.txtId = new TextBox { Location = new Point(14, 38), Size = new Size(64, 22), ReadOnly = true };
            this.txtNome = new TextBox { Location = new Point(86, 38), Size = new Size(134, 22), MaxLength = 15 };
            this.txtSobrenome = new TextBox { Location = new Point(228, 38), Size = new Size(182, 22), MaxLength = 50 };
            this.txtSigla = new TextBox { Location = new Point(418, 38), Size = new Size(60, 22), MaxLength = 10 };

            this.txtCpf = new TextBox { Location = new Point(14, 82), Size = new Size(138, 22), MaxLength = 14 };
            this.txtRg = new TextBox { Location = new Point(160, 82), Size = new Size(134, 22), MaxLength = 25 };
            this.txtComissao = new TextBox { Location = new Point(302, 82), Size = new Size(96, 22) };
            this.chkAtivo = new CheckBox { Text = "Ativo", AutoSize = true, Location = new Point(414, 84) };

            this.txtCep = new TextBox { Location = new Point(14, 126), Size = new Size(92, 22), MaxLength = 9 };
            this.btnBuscarCep = new Button { Text = "CEP", Location = new Point(110, 124), Size = new Size(50, 25) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtEndereco = new TextBox { Location = new Point(168, 126), Size = new Size(236, 22), MaxLength = 50 };
            this.txtNumero = new TextBox { Location = new Point(412, 126), Size = new Size(66, 22), MaxLength = 10 };

            this.txtBairro = new TextBox { Location = new Point(14, 170), Size = new Size(176, 22), MaxLength = 30 };
            this.txtCidade = new TextBox { Location = new Point(198, 170), Size = new Size(224, 22), MaxLength = 20 };
            this.txtUf = new TextBox { Location = new Point(430, 170), Size = new Size(48, 22), MaxLength = 2, CharacterCasing = CharacterCasing.Upper };

            this.txtTelefone = new TextBox { Location = new Point(14, 214), Size = new Size(146, 22), MaxLength = 20 };
            this.txtCelular = new TextBox { Location = new Point(168, 214), Size = new Size(146, 22), MaxLength = 20 };
            this.txtEmail = new TextBox { Location = new Point(322, 214), Size = new Size(156, 22), MaxLength = 50 };

            this.dtpAdmissao = new DateTimePicker { Location = new Point(14, 258), Size = new Size(150, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.dtpDemissao = new DateTimePicker { Location = new Point(176, 258), Size = new Size(150, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtObs = new TextBox { Location = new Point(14, 304), Size = new Size(464, 102), Multiline = true, MaxLength = 250 };

            this.grpDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(14, 22) }, this.txtId,
                new Label { Text = "Nome *:", AutoSize = true, Location = new Point(86, 22) }, this.txtNome,
                new Label { Text = "Sobrenome:", AutoSize = true, Location = new Point(228, 22) }, this.txtSobrenome,
                new Label { Text = "Sigla:", AutoSize = true, Location = new Point(418, 22) }, this.txtSigla,
                new Label { Text = "CPF:", AutoSize = true, Location = new Point(14, 66) }, this.txtCpf,
                new Label { Text = "RG:", AutoSize = true, Location = new Point(160, 66) }, this.txtRg,
                new Label { Text = "Comissão (%):", AutoSize = true, Location = new Point(302, 66) }, this.txtComissao, this.chkAtivo,
                new Label { Text = "CEP (ViaCEP):", AutoSize = true, Location = new Point(14, 110) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Endereço:", AutoSize = true, Location = new Point(168, 110) }, this.txtEndereco,
                new Label { Text = "Número:", AutoSize = true, Location = new Point(412, 110) }, this.txtNumero,
                new Label { Text = "Bairro:", AutoSize = true, Location = new Point(14, 154) }, this.txtBairro,
                new Label { Text = "Cidade:", AutoSize = true, Location = new Point(198, 154) }, this.txtCidade,
                new Label { Text = "UF:", AutoSize = true, Location = new Point(430, 154) }, this.txtUf,
                new Label { Text = "Telefone:", AutoSize = true, Location = new Point(14, 198) }, this.txtTelefone,
                new Label { Text = "Celular:", AutoSize = true, Location = new Point(168, 198) }, this.txtCelular,
                new Label { Text = "E-mail:", AutoSize = true, Location = new Point(322, 198) }, this.txtEmail,
                new Label { Text = "Admissão:", AutoSize = true, Location = new Point(14, 242) }, this.dtpAdmissao,
                new Label { Text = "Demissão:", AutoSize = true, Location = new Point(176, 242) }, this.dtpDemissao,
                new Label { Text = "Observações:", AutoSize = true, Location = new Point(14, 288) }, this.txtObs
            });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(408, 444), Size = new Size(92, 34) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(510, 444), Size = new Size(92, 34) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(612, 444), Size = new Size(92, 34) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(808, 444), Size = new Size(92, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(912, 492);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.dgvVendedores, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmVendedores";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Vendedores — Tecnocril";
            this.Load += new System.EventHandler(this.FrmVendedores_Load);
        }
    }
}
