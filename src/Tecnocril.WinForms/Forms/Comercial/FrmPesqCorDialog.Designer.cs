using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmPesqCorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private Button btnPesquisar, btnSelecionar, btnCancelar;
        private DataGridView dgvDados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(512, 22) };
            this.txtPesquisa.KeyDown += new KeyEventHandler(this.TxtPesquisa_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(530, 10), Size = new Size(98, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);

            this.dgvDados = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 44), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(616, 320)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodCor", HeaderText = "Cód.", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodTec", HeaderText = "Cód. Téc.", FillWeight = 16F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome da Cor", FillWeight = 42F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Constru", HeaderText = "Construtora", FillWeight = 30F }
            });
            this.dgvDados.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvDados_CellDoubleClick);
            this.dgvDados.KeyDown += new KeyEventHandler(this.DgvDados_KeyDown);

            this.btnSelecionar = new Button { Text = "Selecionar", Location = new Point(436, 374), Size = new Size(92, 32) };
            this.btnSelecionar.Click += new System.EventHandler(this.BtnSelecionar_Click);
            this.btnCancelar = new Button { Text = "Cancelar", Location = new Point(536, 374), Size = new Size(92, 32) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(640, 418);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.dgvDados, this.btnSelecionar, this.btnCancelar });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPesqCorDialog";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Pesquisa Rápida de Cores";
            this.Load += new System.EventHandler(this.FrmPesqCorDialog_Load);
        }
    }
}
