using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmCargosSetores
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabMain;
        private TabPage tabFuncoes, tabSetores;
        private DataGridView dgvFuncoes, dgvSetores;
        private GroupBox grpFuncao, grpSetor;
        private TextBox txtFuncId, txtFuncCod, txtFuncDesc, txtFuncObs;
        private NumericUpDown numFuncValorHora;
        private Button btnNovaFunc, btnSalvarFunc, btnExcluirFunc;
        private TextBox txtSetorId, txtSetorCod, txtSetorDesc, txtSetorObs;
        private Button btnNovoSetor, btnSalvarSetor, btnExcluirSetor;
        private Button btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabMain = new TabControl { Location = new Point(12, 12), Size = new Size(856, 412) };
            this.tabFuncoes = new TabPage("Cargos / Funções (rh_funcoes)");
            this.tabSetores = new TabPage("Setores (rh_setores)");

            // Tab Funcoes
            this.dgvFuncoes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(10, 12), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(430, 360)
            };
            this.dgvFuncoes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodFuncao", HeaderText = "Cód.", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodigoFuncao", HeaderText = "Sigla/CBO", FillWeight = 20F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Função / Cargo", FillWeight = 46F },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorHora", HeaderText = "Vlr/Hora", FillWeight = 20F, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvFuncoes.SelectionChanged += new System.EventHandler(this.DgvFuncoes_SelectionChanged);

            this.grpFuncao = new GroupBox { Text = "Dados do Cargo / Função", Location = new Point(452, 12), Size = new Size(384, 314) };
            this.txtFuncId = new TextBox { Location = new Point(14, 38), Size = new Size(76, 22), ReadOnly = true };
            this.txtFuncCod = new TextBox { Location = new Point(98, 38), Size = new Size(120, 22), MaxLength = 20 };
            this.numFuncValorHora = new NumericUpDown { Location = new Point(226, 38), Size = new Size(142, 22), DecimalPlaces = 2, Maximum = 99999 };
            this.txtFuncDesc = new TextBox { Location = new Point(14, 84), Size = new Size(354, 22), MaxLength = 80 };
            this.txtFuncObs = new TextBox { Location = new Point(14, 130), Size = new Size(354, 166), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.grpFuncao.Controls.AddRange(new Control[]
            {
                new Label { Text = "ID:", AutoSize = true, Location = new Point(14, 22) }, this.txtFuncId,
                new Label { Text = "Código / CBO:", AutoSize = true, Location = new Point(98, 22) }, this.txtFuncCod,
                new Label { Text = "Valor Hora (R$):", AutoSize = true, Location = new Point(226, 22) }, this.numFuncValorHora,
                new Label { Text = "Descrição *:", AutoSize = true, Location = new Point(14, 68) }, this.txtFuncDesc,
                new Label { Text = "Observações:", AutoSize = true, Location = new Point(14, 114) }, this.txtFuncObs
            });

            this.btnNovaFunc = new Button { Text = "Novo", Location = new Point(452, 338), Size = new Size(96, 34) };
            this.btnNovaFunc.Click += new System.EventHandler(this.BtnNovaFunc_Click);
            this.btnSalvarFunc = new Button { Text = "Salvar", Location = new Point(556, 338), Size = new Size(96, 34) };
            this.btnSalvarFunc.Click += new System.EventHandler(this.BtnSalvarFunc_Click);
            this.btnExcluirFunc = new Button { Text = "Excluir", Location = new Point(660, 338), Size = new Size(96, 34) };
            this.btnExcluirFunc.Click += new System.EventHandler(this.BtnExcluirFunc_Click);

            this.tabFuncoes.Controls.AddRange(new Control[] { this.dgvFuncoes, this.grpFuncao, this.btnNovaFunc, this.btnSalvarFunc, this.btnExcluirFunc });

            // Tab Setores
            this.dgvSetores = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(10, 12), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(430, 360)
            };
            this.dgvSetores.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodSetor", HeaderText = "Cód.", FillWeight = 16F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodigoSetor", HeaderText = "Sigla", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Setor", FillWeight = 62F }
            });
            this.dgvSetores.SelectionChanged += new System.EventHandler(this.DgvSetores_SelectionChanged);

            this.grpSetor = new GroupBox { Text = "Dados do Setor", Location = new Point(452, 12), Size = new Size(384, 314) };
            this.txtSetorId = new TextBox { Location = new Point(14, 38), Size = new Size(76, 22), ReadOnly = true };
            this.txtSetorCod = new TextBox { Location = new Point(98, 38), Size = new Size(140, 22), MaxLength = 20 };
            this.txtSetorDesc = new TextBox { Location = new Point(14, 84), Size = new Size(354, 22), MaxLength = 80 };
            this.txtSetorObs = new TextBox { Location = new Point(14, 130), Size = new Size(354, 166), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.grpSetor.Controls.AddRange(new Control[]
            {
                new Label { Text = "ID:", AutoSize = true, Location = new Point(14, 22) }, this.txtSetorId,
                new Label { Text = "Código / Sigla:", AutoSize = true, Location = new Point(98, 22) }, this.txtSetorCod,
                new Label { Text = "Descrição *:", AutoSize = true, Location = new Point(14, 68) }, this.txtSetorDesc,
                new Label { Text = "Observações:", AutoSize = true, Location = new Point(14, 114) }, this.txtSetorObs
            });

            this.btnNovoSetor = new Button { Text = "Novo", Location = new Point(452, 338), Size = new Size(96, 34) };
            this.btnNovoSetor.Click += new System.EventHandler(this.BtnNovoSetor_Click);
            this.btnSalvarSetor = new Button { Text = "Salvar", Location = new Point(556, 338), Size = new Size(96, 34) };
            this.btnSalvarSetor.Click += new System.EventHandler(this.BtnSalvarSetor_Click);
            this.btnExcluirSetor = new Button { Text = "Excluir", Location = new Point(660, 338), Size = new Size(96, 34) };
            this.btnExcluirSetor.Click += new System.EventHandler(this.BtnExcluirSetor_Click);

            this.tabSetores.Controls.AddRange(new Control[] { this.dgvSetores, this.grpSetor, this.btnNovoSetor, this.btnSalvarSetor, this.btnExcluirSetor });
            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabFuncoes, this.tabSetores });

            this.btnFechar = new Button { Text = "Fechar", Location = new Point(776, 432), Size = new Size(92, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(880, 478);
            this.Controls.AddRange(new Control[] { this.tabMain, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCargosSetores";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cargos, Funções e Setores — Tecnocril";
            this.Load += new System.EventHandler(this.FrmCargosSetores_Load);
        }
    }
}
