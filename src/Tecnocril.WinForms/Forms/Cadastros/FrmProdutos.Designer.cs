using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmProdutos
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvDados, dgvAssociados;
        private TabControl tabEditor;
        private TabPage tabDados, tabAssociados;
        private TextBox txtCodigo, txtMaterial, txtCor, txtCartela, txtBolTec, txtFaixa;
        private ComboBox cboCor, cboFormulacao;
        private NumericUpDown numPreco, numKgrM2, numMetros, numDiaHomem, numAssocKg;
        private CheckBox chkAtivo;
        private ComboBox cboMatAssoc;
        private Button btnVincularAssoc, btnRemoverAssoc, btnNovo, btnSalvar, btnExcluir, btnFechar;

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
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(454, 434)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodigoMat", HeaderText = "Cód.", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 48F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço", FillWeight = 20F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kg/m²", FillWeight = 18F, DefaultCellStyle = { Format = "N3" } }
            });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.tabEditor = new TabControl { Location = new Point(478, 12), Size = new Size(512, 420) };
            this.tabDados = new TabPage("Dados do Produto");
            this.tabAssociados = new TabPage("Produtos Associados (MATERIALJUNTO)");

            this.txtCodigo = new TextBox { Location = new Point(14, 34), Size = new Size(68, 22), ReadOnly = true };
            this.txtMaterial = new TextBox { Location = new Point(90, 34), Size = new Size(330, 22), MaxLength = 100 };
            this.chkAtivo = new CheckBox { Text = "Ativo", AutoSize = true, Location = new Point(428, 36) };

            this.cboCor = new ComboBox
            {
                Location = new Point(14, 82),
                Size = new Size(216, 22),
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 280
            };
            this.cboCor.SelectedIndexChanged += new System.EventHandler(this.CboCor_SelectedIndexChanged);
            this.txtCor = new TextBox { Location = new Point(238, 82), Size = new Size(156, 22), MaxLength = 50 };
            this.txtCartela = new TextBox { Location = new Point(402, 82), Size = new Size(86, 22), MaxLength = 15 };

            this.numPreco = new NumericUpDown { Location = new Point(14, 132), Size = new Size(112, 22), DecimalPlaces = 2, Maximum = 9999999 };
            this.numKgrM2 = new NumericUpDown { Location = new Point(134, 132), Size = new Size(112, 22), DecimalPlaces = 4, Maximum = 999999 };
            this.numMetros = new NumericUpDown { Location = new Point(254, 132), Size = new Size(112, 22), DecimalPlaces = 4, Maximum = 999999 };
            this.numDiaHomem = new NumericUpDown { Location = new Point(374, 132), Size = new Size(114, 22), DecimalPlaces = 4, Maximum = 999999 };

            this.txtBolTec = new TextBox { Location = new Point(14, 182), Size = new Size(378, 22), MaxLength = 30 };
            this.txtFaixa = new TextBox { Location = new Point(400, 182), Size = new Size(88, 22), MaxLength = 1 };

            this.cboFormulacao = new ComboBox
            {
                Location = new Point(14, 232),
                Size = new Size(474, 22),
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownHeight = 260
            };

            this.tabDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(14, 18) }, this.txtCodigo,
                new Label { Text = "Material / Descrição *:", AutoSize = true, Location = new Point(90, 18) }, this.txtMaterial, this.chkAtivo,
                new Label { Text = "Cor (Pesquisar Cód. / Nome):", AutoSize = true, Location = new Point(14, 66) }, this.cboCor,
                new Label { Text = "Descrição Cor:", AutoSize = true, Location = new Point(238, 66) }, this.txtCor,
                new Label { Text = "Cartela:", AutoSize = true, Location = new Point(402, 66) }, this.txtCartela,
                new Label { Text = "Preço (R$):", AutoSize = true, Location = new Point(14, 116) }, this.numPreco,
                new Label { Text = "Kg/m²:", AutoSize = true, Location = new Point(134, 116) }, this.numKgrM2,
                new Label { Text = "Metros:", AutoSize = true, Location = new Point(254, 116) }, this.numMetros,
                new Label { Text = "Dia/Homem:", AutoSize = true, Location = new Point(374, 116) }, this.numDiaHomem,
                new Label { Text = "Boletim Técnico:", AutoSize = true, Location = new Point(14, 166) }, this.txtBolTec,
                new Label { Text = "Faixa (S/N):", AutoSize = true, Location = new Point(400, 166) }, this.txtFaixa,
                new Label { Text = "Formulação Vinculada (Pesquisar Cód. / Descrição):", AutoSize = true, Location = new Point(14, 216) }, this.cboFormulacao
            });

            // Aba Associados
            this.cboMatAssoc = new ComboBox { Location = new Point(12, 26), Size = new Size(266, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            this.numAssocKg = new NumericUpDown { Location = new Point(284, 26), Size = new Size(80, 22), DecimalPlaces = 4, Maximum = 99999 };
            this.btnVincularAssoc = new Button { Text = "+ Vincular", Location = new Point(370, 24), Size = new Size(120, 26) };
            this.btnVincularAssoc.Click += new System.EventHandler(this.BtnVincularAssoc_Click);
            this.btnRemoverAssoc = new Button { Text = "Remover Selecionado", Location = new Point(340, 354), Size = new Size(150, 28) };
            this.btnRemoverAssoc.Click += new System.EventHandler(this.BtnRemoverAssoc_Click);

            this.dgvAssociados = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 60), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(478, 286)
            };
            this.dgvAssociados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodMaterial", HeaderText = "Cód.", FillWeight = 16F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeMaterialAssociado", HeaderText = "Produto Associado", FillWeight = 62F },
                new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kg/m²", FillWeight = 22F, DefaultCellStyle = { Format = "N4" } }
            });
            this.tabAssociados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Material Complementar:", AutoSize = true, Location = new Point(12, 10) }, this.cboMatAssoc,
                new Label { Text = "Kg/m²:", AutoSize = true, Location = new Point(284, 10) }, this.numAssocKg,
                this.btnVincularAssoc, this.dgvAssociados, this.btnRemoverAssoc
            });

            this.tabEditor.TabPages.AddRange(new TabPage[] { this.tabDados, this.tabAssociados });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(478, 444), Size = new Size(92, 34) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(580, 444), Size = new Size(92, 34) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(682, 444), Size = new Size(92, 34) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(898, 444), Size = new Size(92, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1004, 492);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.dgvDados, this.tabEditor, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmProdutos";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Produtos e Associados — Tecnocril";
            this.Load += new System.EventHandler(this.FrmProdutos_Load);
        }
    }
}
