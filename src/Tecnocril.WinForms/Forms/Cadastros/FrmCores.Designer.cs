using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmCores
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvDados;
        private GroupBox grpDados;
        private TextBox txtCodigo, txtNome, txtCodTec, txtConstru, txtEndRef, txtFormula, txtDesc;
        private NumericUpDown numTraco, numCodForm;
        private Button btnNovo, btnSalvar, btnExcluir, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(340, 22) };
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(358, 10), Size = new Size(88, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);

            this.dgvDados = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 44), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(440, 446)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodCor", HeaderText = "Cód.", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome da Cor", FillWeight = 46F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Constru", HeaderText = "Construtora", FillWeight = 25F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Traco", HeaderText = "Traço", FillWeight = 15F, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.grpDados = new GroupBox { Text = "Dados da Cor", Location = new Point(464, 12), Size = new Size(494, 434) };
            this.txtCodigo = new TextBox { Location = new Point(14, 38), Size = new Size(70, 22), ReadOnly = true };
            this.txtNome = new TextBox { Location = new Point(92, 38), Size = new Size(276, 22), MaxLength = 100 };
            this.txtCodTec = new TextBox { Location = new Point(376, 38), Size = new Size(104, 22), MaxLength = 20 };
            this.txtConstru = new TextBox { Location = new Point(14, 82), Size = new Size(220, 22), MaxLength = 50 };
            this.txtEndRef = new TextBox { Location = new Point(242, 82), Size = new Size(238, 22), MaxLength = 100 };
            this.numTraco = new NumericUpDown { Location = new Point(14, 126), Size = new Size(150, 22), DecimalPlaces = 4, Maximum = 999999 };
            this.numCodForm = new NumericUpDown { Location = new Point(176, 126), Size = new Size(150, 22), DecimalPlaces = 0, Maximum = 999999 };
            this.txtFormula = new TextBox { Location = new Point(14, 174), Size = new Size(466, 112), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtDesc = new TextBox { Location = new Point(14, 310), Size = new Size(466, 110), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.grpDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(14, 22) }, this.txtCodigo,
                new Label { Text = "Nome da Cor *:", AutoSize = true, Location = new Point(92, 22) }, this.txtNome,
                new Label { Text = "Cód. Técnico:", AutoSize = true, Location = new Point(376, 22) }, this.txtCodTec,
                new Label { Text = "Construtora:", AutoSize = true, Location = new Point(14, 66) }, this.txtConstru,
                new Label { Text = "Obra / Referência:", AutoSize = true, Location = new Point(242, 66) }, this.txtEndRef,
                new Label { Text = "Traço:", AutoSize = true, Location = new Point(14, 110) }, this.numTraco,
                new Label { Text = "Cód. Formulação:", AutoSize = true, Location = new Point(176, 110) }, this.numCodForm,
                new Label { Text = "Fórmula:", AutoSize = true, Location = new Point(14, 158) }, this.txtFormula,
                new Label { Text = "Descrição / Observações:", AutoSize = true, Location = new Point(14, 294) }, this.txtDesc
            });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(464, 456), Size = new Size(92, 34) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(566, 456), Size = new Size(92, 34) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(668, 456), Size = new Size(92, 34) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(866, 456), Size = new Size(92, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(972, 504);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.dgvDados, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCores";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Cores — Tecnocril";
            this.Load += new System.EventHandler(this.FrmCores_Load);
        }
    }
}
