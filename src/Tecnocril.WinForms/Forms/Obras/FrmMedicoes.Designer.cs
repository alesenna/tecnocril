using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmMedicoes
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblStatus;
        private TabControl tabMain;
        private TabPage tabLancamento, tabResumo, tabPesquisa;

        // Toolbar Tab 1
        private Button btnAlterar, btnNovo, btnCancelar, btnExcluir, btnSalvar, btnLocalizar, btnAnterior, btnProximo, btnImprimir, btnSair;

        // Cabeçalho Medição
        private DateTimePicker dtpData;
        private TextBox txtMedNumero, txtCliente, txtObra, txtVendedor;
        private ComboBox cmbTipoFat, cmbProposta;

        // Materiais da Proposta e Detalhes
        private DataGridView dgvMateriaisObra, dgvDetalhes;
        private TextBox txtMatSel, txtCorSel, txtLocalMedido, txtObsDet, txtTotalM2Det;
        private NumericUpDown numComp, numAltura, numX;
        private Button btnLancarMedicao, btnApagarMedicao;
        private Label lblTotalDetM2;

        // Aba 2: Resumo
        private TextBox txtResData, txtResMedNum;
        private DataGridView dgvResumo;
        private Button btnGerarResumo, btnApagarResumo, btnCadManualResumo, btnPesqProdResumo, btnApagarLinhaResumo;
        private Label lblPosicaoFaturada;

        // Aba 3: Pesquisa
        private TextBox txtPesqMedNum, txtPesqCliObra;
        private ComboBox cmbPesqProp;
        private DateTimePicker dtpPesqDe, dtpPesqAte;
        private CheckBox chkIncluirArquivo;
        private Button btnPesquisar, btnTirarFiltro;
        private Label lblTotalPesquisa;
        private DataGridView dgvPesquisa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(24, 38, 63) };
            pnlTop.Controls.Add(new Label { Text = "ENTRADA DE MEDIÇÕES (CONSUMO DE OBRA)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 8) });
            this.lblStatus = new Label { Text = "Visualização", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.Gold, AutoSize = true, Location = new Point(880, 11) };
            pnlTop.Controls.Add(this.lblStatus);

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabLancamento = new TabPage("Lançamento de Medições");
            this.tabResumo = new TabPage("Resumo da Medição");
            this.tabPesquisa = new TabPage("Pesquisar Medição");

            // === ABA 1: LANÇAMENTO DE MEDIÇÕES ===
            var pnlBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnAlterar = new Button { Text = "Alterar", Location = new Point(8, 10), Size = new Size(72, 32) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnNovo = new Button { Text = "Novo [F2]", Location = new Point(84, 10), Size = new Size(80, 32) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnCancelar = new Button { Text = "Cancelar [F3]", Location = new Point(168, 10), Size = new Size(92, 32) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            this.btnExcluir = new Button { Text = "Excluir [F4]", Location = new Point(264, 10), Size = new Size(84, 32) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnSalvar = new Button { Text = "Salvar [F5]", Location = new Point(352, 10), Size = new Size(86, 32), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnLocalizar = new Button { Text = "Localizar", Location = new Point(446, 10), Size = new Size(76, 32) };
            this.btnLocalizar.Click += new System.EventHandler(this.BtnLocalizar_Click);
            this.btnAnterior = new Button { Text = "<", Location = new Point(528, 10), Size = new Size(34, 32) };
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            this.btnProximo = new Button { Text = ">", Location = new Point(566, 10), Size = new Size(34, 32) };
            this.btnProximo.Click += new System.EventHandler(this.BtnProximo_Click);
            this.btnImprimir = new Button { Text = "Imprimir", Location = new Point(610, 10), Size = new Size(82, 32), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
            this.btnSair = new Button { Text = "Sair [ESC]", Location = new Point(982, 10), Size = new Size(84, 32) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);
            pnlBar.Controls.AddRange(new Control[]
            {
                this.btnAlterar, this.btnNovo, this.btnCancelar, this.btnExcluir, this.btnSalvar,
                this.btnLocalizar, this.btnAnterior, this.btnProximo, this.btnImprimir,
                new Label { Text = "Tipos: P=Parcial | F=Final | A=Acomp. | O=Orç.", AutoSize = true, Location = new Point(700, 19), ForeColor = Color.DimGray, Font = new Font("Segoe UI", 8F, FontStyle.Bold) },
                this.btnSair
            });

            // Cabeçalho
            this.dtpData = new DateTimePicker { Location = new Point(12, 74), Size = new Size(108, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtMedNumero = new TextBox { Location = new Point(128, 74), Size = new Size(86, 22), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon };
            this.cmbTipoFat = new ComboBox { Location = new Point(222, 74), Size = new Size(58, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbTipoFat.Items.AddRange(new object[] { "P", "F", "A", "O" });
            this.cmbProposta = new ComboBox { Location = new Point(288, 74), Size = new Size(364, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.cmbProposta.SelectedIndexChanged += new System.EventHandler(this.CmbProposta_SelectedIndexChanged);
            this.txtVendedor = new TextBox { Location = new Point(660, 74), Size = new Size(404, 22), ReadOnly = true };

            this.txtCliente = new TextBox { Location = new Point(12, 118), Size = new Size(520, 22), ReadOnly = true };
            this.txtObra = new TextBox { Location = new Point(540, 118), Size = new Size(524, 22), ReadOnly = true };

            // Esquerda: Materiais da Proposta
            this.dgvMateriaisObra = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 166), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(384, 250)
            };
            this.dgvMateriaisObra.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Metros", FillWeight = 18F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 52F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 30F }
            });
            this.dgvMateriaisObra.SelectionChanged += new System.EventHandler(this.DgvMateriaisObra_SelectionChanged);

            this.txtMatSel = new TextBox { Location = new Point(12, 438), Size = new Size(384, 22), ReadOnly = true, BackColor = Color.FromArgb(242, 242, 242) };
            this.txtCorSel = new TextBox { Location = new Point(12, 480), Size = new Size(384, 22), ReadOnly = true, BackColor = Color.FromArgb(242, 242, 242) };
            this.txtLocalMedido = new TextBox { Location = new Point(12, 524), Size = new Size(384, 22), MaxLength = 50 };

            // Direita: Digitação e Grade de Detalhes
            this.numComp = new NumericUpDown { Location = new Point(408, 166), Size = new Size(88, 22), DecimalPlaces = 3, Maximum = 999999 };
            this.numComp.ValueChanged += new System.EventHandler(this.Dimensao_ValueChanged);
            this.numAltura = new NumericUpDown { Location = new Point(504, 166), Size = new Size(88, 22), DecimalPlaces = 3, Maximum = 999999 };
            this.numAltura.ValueChanged += new System.EventHandler(this.Dimensao_ValueChanged);
            this.numX = new NumericUpDown { Location = new Point(600, 166), Size = new Size(68, 22), DecimalPlaces = 2, Maximum = 9999, Value = 1 };
            this.numX.ValueChanged += new System.EventHandler(this.Dimensao_ValueChanged);
            this.txtTotalM2Det = new TextBox { Location = new Point(676, 166), Size = new Size(92, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.txtObsDet = new TextBox { Location = new Point(776, 166), Size = new Size(288, 22), MaxLength = 50 };

            this.btnLancarMedicao = new Button { Text = "Lançar Medição", Location = new Point(408, 196), Size = new Size(134, 28), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnLancarMedicao.Click += new System.EventHandler(this.BtnLancarMedicao_Click);
            this.btnApagarMedicao = new Button { Text = "Apagar Lançamento", Location = new Point(548, 196), Size = new Size(140, 28) };
            this.btnApagarMedicao.Click += new System.EventHandler(this.BtnApagarMedicao_Click);
            this.lblTotalDetM2 = new Label { Text = "Total Medido: 0,0000 m²", AutoSize = true, Location = new Point(840, 203), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvDetalhes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(408, 232), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(656, 332)
            };
            this.dgvDetalhes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Faixa", HeaderText = "Fx", FillWeight = 5F, ReadOnly = true },
                new DataGridViewTextBoxColumn { DataPropertyName = "Comp", HeaderText = "Comp", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Altura", HeaderText = "Altura", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "X", HeaderText = "X", FillWeight = 7F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalM2", HeaderText = "Total m²", FillWeight = 12F, ReadOnly = true, DefaultCellStyle = { Format = "N3" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeProduto", HeaderText = "Material", FillWeight = 22F, ReadOnly = true },
                new DataGridViewTextBoxColumn { DataPropertyName = "Local", HeaderText = "Local", FillWeight = 18F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Obs", FillWeight = 16F }
            });
            this.dgvDetalhes.CellEndEdit += new DataGridViewCellEventHandler(this.DgvDetalhes_CellEndEdit);

            this.tabLancamento.Controls.AddRange(new Control[]
            {
                pnlBar,
                new Label { Text = "Data:", AutoSize = true, Location = new Point(12, 58) }, this.dtpData,
                new Label { Text = "Medição Nº:", AutoSize = true, Location = new Point(128, 58) }, this.txtMedNumero,
                new Label { Text = "Fatur.:", AutoSize = true, Location = new Point(222, 58) }, this.cmbTipoFat,
                new Label { Text = "Nº Proposta / Obra *:", AutoSize = true, Location = new Point(288, 58) }, this.cmbProposta,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(660, 58) }, this.txtVendedor,
                new Label { Text = "Cliente:", AutoSize = true, Location = new Point(12, 102) }, this.txtCliente,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(540, 102) }, this.txtObra,
                new Label { Text = "Materiais da Proposta (selecione para lançar):", AutoSize = true, Location = new Point(12, 148), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvMateriaisObra,
                new Label { Text = "Material Selecionado:", AutoSize = true, Location = new Point(12, 422) }, this.txtMatSel,
                new Label { Text = "Cor:", AutoSize = true, Location = new Point(12, 464) }, this.txtCorSel,
                new Label { Text = "Local Medido *:", AutoSize = true, Location = new Point(12, 508), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) }, this.txtLocalMedido,
                new Label { Text = "Comp:", AutoSize = true, Location = new Point(408, 150) }, this.numComp,
                new Label { Text = "Altura:", AutoSize = true, Location = new Point(504, 150) }, this.numAltura,
                new Label { Text = "X:", AutoSize = true, Location = new Point(600, 150) }, this.numX,
                new Label { Text = "Total m²:", AutoSize = true, Location = new Point(676, 150) }, this.txtTotalM2Det,
                new Label { Text = "Obs:", AutoSize = true, Location = new Point(776, 150) }, this.txtObsDet,
                this.btnLancarMedicao, this.btnApagarMedicao, this.lblTotalDetM2, this.dgvDetalhes
            });

            // === ABA 2: RESUMO DA MEDIÇÃO ===
            this.txtResData = new TextBox { Location = new Point(14, 30), Size = new Size(110, 22), ReadOnly = true };
            this.txtResMedNum = new TextBox { Location = new Point(132, 30), Size = new Size(100, 22), ReadOnly = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon };
            this.dgvResumo = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 72), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(804, 434)
            };
            this.dgvResumo.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "QuantM2", HeaderText = "Quant m²", FillWeight = 13F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Uni", HeaderText = "Uni", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 41F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Acumulado", HeaderText = "Acumulado", FillWeight = 13F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Previsao", HeaderText = "Previsão", FillWeight = 13F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Saldo", HeaderText = "Saldo", FillWeight = 13F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvResumo.CellEndEdit += new DataGridViewCellEventHandler(this.DgvResumo_CellEndEdit);

            var grpAuto = new GroupBox { Text = "Geração Automática Resumo", Location = new Point(832, 72), Size = new Size(232, 114) };
            this.btnGerarResumo = new Button { Text = "Gerar Resumo", Location = new Point(16, 26), Size = new Size(200, 34), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarResumo.Click += new System.EventHandler(this.BtnGerarResumo_Click);
            this.btnApagarResumo = new Button { Text = "Apagar Resumo", Location = new Point(16, 68), Size = new Size(200, 32) };
            this.btnApagarResumo.Click += new System.EventHandler(this.BtnApagarResumo_Click);
            grpAuto.Controls.AddRange(new Control[] { this.btnGerarResumo, this.btnApagarResumo });

            var grpMan = new GroupBox { Text = "Cadastro Manual", Location = new Point(832, 200), Size = new Size(232, 152) };
            this.btnCadManualResumo = new Button { Text = "Cadastrar Descrição", Location = new Point(16, 26), Size = new Size(200, 32) };
            this.btnCadManualResumo.Click += new System.EventHandler(this.BtnCadManualResumo_Click);
            this.btnPesqProdResumo = new Button { Text = "Pesquisar Produto", Location = new Point(16, 66), Size = new Size(200, 32) };
            this.btnPesqProdResumo.Click += new System.EventHandler(this.BtnPesqProdResumo_Click);
            this.btnApagarLinhaResumo = new Button { Text = "Apagar Descrição", Location = new Point(16, 106), Size = new Size(200, 32) };
            this.btnApagarLinhaResumo.Click += new System.EventHandler(this.BtnApagarLinhaResumo_Click);
            grpMan.Controls.AddRange(new Control[] { this.btnCadManualResumo, this.btnPesqProdResumo, this.btnApagarLinhaResumo });

            this.lblPosicaoFaturada = new Label { Text = "NÃO FATURADA", AutoSize = true, Location = new Point(220, 522), Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.DarkRed };

            this.tabResumo.Controls.AddRange(new Control[]
            {
                new Label { Text = "Data:", AutoSize = true, Location = new Point(14, 14) }, this.txtResData,
                new Label { Text = "Medição Nº:", AutoSize = true, Location = new Point(132, 14) }, this.txtResMedNum,
                new Label { Text = "Resumo das Medições por Produto:", AutoSize = true, Location = new Point(14, 56), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvResumo, grpAuto, grpMan,
                new Label { Text = "POSIÇÃO DA MEDIÇÃO:", AutoSize = true, Location = new Point(14, 528), Font = new Font("Segoe UI", 11F, FontStyle.Bold) },
                this.lblPosicaoFaturada
            });

            // === ABA 3: PESQUISAR MEDIÇÃO ===
            this.txtPesqMedNum = new TextBox { Location = new Point(12, 28), Size = new Size(100, 22) };
            this.txtPesqMedNum.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.cmbPesqProp = new ComboBox { Location = new Point(120, 28), Size = new Size(150, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.cmbPesqProp.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtPesqCliObra = new TextBox { Location = new Point(278, 28), Size = new Size(256, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqCliObra.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.dtpPesqDe = new DateTimePicker { Location = new Point(542, 28), Size = new Size(106, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.dtpPesqAte = new DateTimePicker { Location = new Point(656, 28), Size = new Size(106, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(772, 26), Size = new Size(92, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.btnTirarFiltro = new Button { Text = "Tirar Filtro", Location = new Point(870, 26), Size = new Size(92, 26) };
            this.btnTirarFiltro.Click += new System.EventHandler(this.BtnTirarFiltro_Click);
            this.chkIncluirArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(12, 58) };
            this.lblTotalPesquisa = new Label { Text = "", AutoSize = true, Location = new Point(210, 60), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvPesquisa = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 84), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 480)
            };
            this.dgvPesquisa.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "FatParFinal", HeaderText = "Tipo", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "MedNumero", HeaderText = "Medição Nº", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cliente", HeaderText = "Cliente", FillWeight = 25F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NProp", HeaderText = "Proposta Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 19F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Faturada", HeaderText = "Posição", FillWeight = 9F }
            });
            this.dgvPesquisa.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesquisa_CellDoubleClick);
            this.dgvPesquisa.KeyDown += new KeyEventHandler(this.DgvPesquisa_KeyDown);

            this.tabPesquisa.Controls.AddRange(new Control[]
            {
                new Label { Text = "Medição Nº:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqMedNum,
                new Label { Text = "Nº Proposta:", AutoSize = true, Location = new Point(120, 12) }, this.cmbPesqProp,
                new Label { Text = "Cliente / Obra:", AutoSize = true, Location = new Point(278, 12) }, this.txtPesqCliObra,
                new Label { Text = "Data Inicial:", AutoSize = true, Location = new Point(542, 12) }, this.dtpPesqDe,
                new Label { Text = "Data Final:", AutoSize = true, Location = new Point(656, 12) }, this.dtpPesqAte,
                this.btnPesquisar, this.btnTirarFiltro, this.chkIncluirArquivo, this.lblTotalPesquisa, this.dgvPesquisa
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabLancamento, this.tabResumo, this.tabPesquisa });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1086, 640);
            this.Controls.AddRange(new Control[] { this.tabMain, pnlTop });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmMedicoes";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastrar Medição — Tecnocril";
            this.Load += new System.EventHandler(this.FrmMedicoes_Load);
            this.KeyDown += new KeyEventHandler(this.FrmMedicoes_KeyDown);
            this.FormClosing += new FormClosingEventHandler(this.FrmMedicoes_FormClosing);
        }
    }
}
