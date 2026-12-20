using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Sistema
{
    partial class FrmLogs
    {
        private System.ComponentModel.IContainer components = null;
        private DateTimePicker dtpDe, dtpAte;
        private TextBox txtFiltro;
        private Button btnPesquisar, btnFechar;
        private Label lblTotal;
        private DataGridView dgvLogs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dtpDe = new DateTimePicker { Location = new Point(42, 12), Size = new Size(115, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.dtpAte = new DateTimePicker { Location = new Point(195, 12), Size = new Size(115, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtFiltro = new TextBox { Location = new Point(366, 12), Size = new Size(240, 22) };
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(614, 10), Size = new Size(92, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.lblTotal = new Label { Location = new Point(718, 16), AutoSize = true, Text = "0 registro(s)" };

            this.dgvLogs = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 46),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(886, 404)
            };
            this.dgvLogs.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataHora", HeaderText = "Data / Hora", FillWeight = 18F, DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm:ss" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Usuario", HeaderText = "Usuário", FillWeight = 15F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Modulo", HeaderText = "Módulo", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Acao", HeaderText = "Ação", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Detalhes", HeaderText = "Detalhes", FillWeight = 22F }
            });

            this.btnFechar = new Button { Text = "Fechar", Anchor = AnchorStyles.Bottom | AnchorStyles.Right, Location = new Point(810, 458), Size = new Size(88, 30) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(910, 498);
            this.Controls.AddRange(new Control[]
            {
                new Label { Text = "De:", AutoSize = true, Location = new Point(14, 16) }, this.dtpDe,
                new Label { Text = "Até:", AutoSize = true, Location = new Point(164, 16) }, this.dtpAte,
                new Label { Text = "Filtro:", AutoSize = true, Location = new Point(322, 16) }, this.txtFiltro,
                this.btnPesquisar, this.lblTotal, this.dgvLogs, this.btnFechar
            });
            this.Name = "FrmLogs";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Logs de Auditoria — Tecnocril";
            this.Load += new System.EventHandler(this.FrmLogs_Load);
        }
    }
}
