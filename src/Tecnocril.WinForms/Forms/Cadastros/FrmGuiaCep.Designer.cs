using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmGuiaCep
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private Label lblContador;
        private DataGridView dgvDados;
        private GroupBox grpDados;
        private TextBox txtId, txtCep, txtTipoLog, txtLogradouro, txtBairro, txtCidade, txtUf;
        private Button btnConsultarApi, btnNovo, btnSalvar, btnExcluir, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(370, 22) };
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(388, 10), Size = new Size(92, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.lblContador = new Label { Text = "", AutoSize = true, Location = new Point(12, 40), ForeColor = Color.DimGray };

            this.dgvDados = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 60), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(470, 396)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Cep", HeaderText = "CEP", FillWeight = 18F },
                new DataGridViewTextBoxColumn { DataPropertyName = "EnderecoCompleto", HeaderText = "Logradouro", FillWeight = 38F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Bairro", HeaderText = "Bairro", FillWeight = 20F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cidade", HeaderText = "Cidade", FillWeight = 17F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Uf", HeaderText = "UF", FillWeight = 7F }
            });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.grpDados = new GroupBox { Text = "Dados do CEP (Base Local + API Correios)", Location = new Point(494, 12), Size = new Size(444, 398) };
            this.txtId = new TextBox { Location = new Point(14, 38), Size = new Size(80, 22), ReadOnly = true };
            this.txtCep = new TextBox { Location = new Point(102, 38), Size = new Size(124, 22), MaxLength = 9 };
            this.btnConsultarApi = new Button { Text = "Buscar Correios (API)", Location = new Point(234, 36), Size = new Size(194, 26) };
            this.btnConsultarApi.Click += new System.EventHandler(this.BtnConsultarApi_Click);

            this.txtTipoLog = new TextBox { Location = new Point(14, 86), Size = new Size(110, 22), MaxLength = 25 };
            this.txtLogradouro = new TextBox { Location = new Point(132, 86), Size = new Size(296, 22), MaxLength = 120 };
            this.txtBairro = new TextBox { Location = new Point(14, 134), Size = new Size(414, 22), MaxLength = 80 };
            this.txtCidade = new TextBox { Location = new Point(14, 182), Size = new Size(340, 22), MaxLength = 80 };
            this.txtUf = new TextBox { Location = new Point(362, 182), Size = new Size(66, 22), MaxLength = 2, CharacterCasing = CharacterCasing.Upper };

            this.grpDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "ID:", AutoSize = true, Location = new Point(14, 22) }, this.txtId,
                new Label { Text = "CEP *:", AutoSize = true, Location = new Point(102, 22) }, this.txtCep, this.btnConsultarApi,
                new Label { Text = "Tipo Log.:", AutoSize = true, Location = new Point(14, 70) }, this.txtTipoLog,
                new Label { Text = "Logradouro:", AutoSize = true, Location = new Point(132, 70) }, this.txtLogradouro,
                new Label { Text = "Bairro:", AutoSize = true, Location = new Point(14, 118) }, this.txtBairro,
                new Label { Text = "Cidade *:", AutoSize = true, Location = new Point(14, 166) }, this.txtCidade,
                new Label { Text = "UF:", AutoSize = true, Location = new Point(362, 166) }, this.txtUf
            });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(494, 422), Size = new Size(92, 34) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(594, 422), Size = new Size(92, 34) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(694, 422), Size = new Size(92, 34) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(846, 422), Size = new Size(92, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(952, 470);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.lblContador, this.dgvDados, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGuiaCep";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Guia de CEP (Correios / Base Local) — Tecnocril";
            this.Load += new System.EventHandler(this.FrmGuiaCep_Load);
        }
    }
}
