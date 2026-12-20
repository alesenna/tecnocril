using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmCondicoesPagamento
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvDados;
        private GroupBox grpDados;
        private TextBox txtCodigo, txtDescricao;
        private NumericUpDown numParcelas, numDias1, numDias2, numDias3, numDias4, numDias5, numDias6;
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
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(434, 340)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodCondPag", HeaderText = "Cód.", FillWeight = 16F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 62F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NParcelas", HeaderText = "Parcelas", FillWeight = 22F }
            });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.grpDados = new GroupBox { Text = "Dados da Condição de Pagamento", Location = new Point(458, 12), Size = new Size(430, 326) };
            this.txtCodigo = new TextBox { Location = new Point(14, 38), Size = new Size(76, 22), ReadOnly = true };
            this.txtDescricao = new TextBox { Location = new Point(98, 38), Size = new Size(316, 22), MaxLength = 80 };
            this.numParcelas = new NumericUpDown { Location = new Point(14, 84), Size = new Size(100, 22), Minimum = 0, Maximum = 6 };
            this.numParcelas.ValueChanged += new System.EventHandler(this.NumParcelas_ValueChanged);

            this.numDias1 = new NumericUpDown { Location = new Point(14, 144), Size = new Size(118, 22), Minimum = 0, Maximum = 999 };
            this.numDias2 = new NumericUpDown { Location = new Point(150, 144), Size = new Size(118, 22), Minimum = 0, Maximum = 999 };
            this.numDias3 = new NumericUpDown { Location = new Point(286, 144), Size = new Size(128, 22), Minimum = 0, Maximum = 999 };
            this.numDias4 = new NumericUpDown { Location = new Point(14, 200), Size = new Size(118, 22), Minimum = 0, Maximum = 999 };
            this.numDias5 = new NumericUpDown { Location = new Point(150, 200), Size = new Size(118, 22), Minimum = 0, Maximum = 999 };
            this.numDias6 = new NumericUpDown { Location = new Point(286, 200), Size = new Size(128, 22), Minimum = 0, Maximum = 999 };

            this.grpDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(14, 22) }, this.txtCodigo,
                new Label { Text = "Descrição *:", AutoSize = true, Location = new Point(98, 22) }, this.txtDescricao,
                new Label { Text = "Nº Parcelas (0 a 6):", AutoSize = true, Location = new Point(14, 68) }, this.numParcelas,
                new Label { Text = "1ª Parcela (dias):", AutoSize = true, Location = new Point(14, 128) }, this.numDias1,
                new Label { Text = "2ª Parcela (dias):", AutoSize = true, Location = new Point(150, 128) }, this.numDias2,
                new Label { Text = "3ª Parcela (dias):", AutoSize = true, Location = new Point(286, 128) }, this.numDias3,
                new Label { Text = "4ª Parcela (dias):", AutoSize = true, Location = new Point(14, 184) }, this.numDias4,
                new Label { Text = "5ª Parcela (dias):", AutoSize = true, Location = new Point(150, 184) }, this.numDias5,
                new Label { Text = "6ª Parcela (dias):", AutoSize = true, Location = new Point(286, 184) }, this.numDias6
            });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(458, 350), Size = new Size(92, 34) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(558, 350), Size = new Size(92, 34) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(658, 350), Size = new Size(92, 34) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(796, 350), Size = new Size(92, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(902, 398);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.dgvDados, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCondicoesPagamento";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Condições de Pagamento — Tecnocril";
            this.Load += new System.EventHandler(this.FrmCondicoesPagamento_Load);
        }
    }
}
