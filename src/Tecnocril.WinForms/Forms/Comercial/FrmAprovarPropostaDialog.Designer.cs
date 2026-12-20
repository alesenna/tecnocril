using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmAprovarPropostaDialog
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPropN, txtRazao, txtObra;
        private Button btnPesquisar, btnConfirmar, btnCancelar;
        private DataGridView dgvPropostas, dgvItens;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPropN = new TextBox { Location = new Point(12, 28), Size = new Size(130, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPropN.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtRazao = new TextBox { Location = new Point(150, 28), Size = new Size(270, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtRazao.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtObra = new TextBox { Location = new Point(428, 28), Size = new Size(270, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtObra.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(706, 26), Size = new Size(92, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);

            this.dgvPropostas = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 60), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(786, 226)
            };
            this.dgvPropostas.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Prop.", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 12F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 32F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Fechado", HeaderText = "Sit.", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorBruto", HeaderText = "Total", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvPropostas.SelectionChanged += new System.EventHandler(this.DgvPropostas_SelectionChanged);

            this.dgvItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 310), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(786, 152)
            };
            this.dgvItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Unid", HeaderText = "Unid", FillWeight = 8F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Qde", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 38F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 20F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalProd", HeaderText = "SubTotal", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } }
            });

            this.btnConfirmar = new Button { Text = "Confirmar Aprovação", Location = new Point(552, 472), Size = new Size(146, 34) };
            this.btnConfirmar.Click += new System.EventHandler(this.BtnConfirmar_Click);
            this.btnCancelar = new Button { Text = "Cancelar", Location = new Point(706, 472), Size = new Size(92, 34) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(810, 518);
            this.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº Proposta:", AutoSize = true, Location = new Point(12, 12) }, this.txtPropN,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(150, 12) }, this.txtRazao,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(428, 12) }, this.txtObra,
                this.btnPesquisar, this.dgvPropostas,
                new Label { Text = "Itens da Proposta Selecionada:", AutoSize = true, Location = new Point(12, 292), Font = new Font("Segoe UI", 9F, FontStyle.Bold) },
                this.dgvItens, this.btnConfirmar, this.btnCancelar
            });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAprovarPropostaDialog";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Aprovar Proposta — Gerar Ordem de Serviço";
            this.Load += new System.EventHandler(this.FrmAprovarPropostaDialog_Load);
        }
    }
}
