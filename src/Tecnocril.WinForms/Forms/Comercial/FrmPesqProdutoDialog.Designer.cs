using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmPesqProdutoDialog
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private CheckBox chkSomenteAtivos;
        private Button btnPesquisar, btnSelecionar, btnCancelar;
        private DataGridView dgvDados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(454, 22) };
            this.txtPesquisa.KeyDown += new KeyEventHandler(this.TxtPesquisa_KeyDown);
            this.chkSomenteAtivos = new CheckBox { Text = "Somente Ativos", AutoSize = true, Checked = true, Location = new Point(474, 14) };
            this.chkSomenteAtivos.CheckedChanged += new System.EventHandler(this.ChkSomenteAtivos_CheckedChanged);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(590, 10), Size = new Size(98, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);

            this.dgvDados = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 44), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(676, 332)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodigoMat", HeaderText = "Cód.", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 42F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 20F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço", FillWeight = 14F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kg/m²", FillWeight = 14F, DefaultCellStyle = { Format = "N3" } }
            });
            this.dgvDados.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvDados_CellDoubleClick);
            this.dgvDados.KeyDown += new KeyEventHandler(this.DgvDados_KeyDown);

            this.btnSelecionar = new Button { Text = "Selecionar", Location = new Point(496, 386), Size = new Size(92, 32) };
            this.btnSelecionar.Click += new System.EventHandler(this.BtnSelecionar_Click);
            this.btnCancelar = new Button { Text = "Cancelar", Location = new Point(596, 386), Size = new Size(92, 32) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(700, 430);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.chkSomenteAtivos, this.btnPesquisar, this.dgvDados, this.btnSelecionar, this.btnCancelar });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPesqProdutoDialog";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Pesquisa Rápida de Produtos";
            this.Load += new System.EventHandler(this.FrmPesqProdutoDialog_Load);
        }
    }
}
