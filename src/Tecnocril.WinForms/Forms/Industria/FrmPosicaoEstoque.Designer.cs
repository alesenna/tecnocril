using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Industria
{
    partial class FrmPosicaoEstoque
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private TabControl tabMain;

        // Aba 1: Estoque de Matéria Prima
        private TabPage tabMp;
        private Panel pnlFiltrosMp;
        private Label lblNomeProd;
        private TextBox txtNomeMp;
        private CheckBox chkOrdenarForn;
        private Button btnFiltrarForn;
        private Button btnTirarFiltro;
        private Button btnEstoqueBaixo;
        private Button btnEstoqueBaixoForn;
        private Button btnImprimirMp;
        private DataGridView dgvMp;

        // Aba 2: Ficha de Matéria Prima
        private TabPage tabFichaMp;
        private Panel pnlCabFicha;
        private Label lblBuscaFicha;
        private TextBox txtBuscaFicha;
        private Button btnFichaAnt;
        private Button btnFichaProx;
        private CheckBox chkIncluirArqFicha;
        private Label lblFichaDesc;
        private TextBox txtFichaDesc;
        private Label lblFichaUnid;
        private TextBox txtFichaUnid;
        private Label lblFichaForn;
        private TextBox txtFichaForn;
        private Label lblFichaEst;
        private TextBox txtFichaEst;
        private TableLayoutPanel tblFichaGrids;
        private GroupBox grpSaidaOf;
        private DataGridView dgvSaidaOf;
        private GroupBox grpEntManual;
        private DataGridView dgvEntManual;
        private GroupBox grpEntCompra;
        private DataGridView dgvEntCompra;

        // Aba 3: Estoque de Produtos Prontos
        private TabPage tabProntos;
        private Panel pnlFiltrosProntos;
        private RadioButton rbOrdDesc;
        private RadioButton rbOrdCor;
        private CheckBox chkIncluirArqProntos;
        private Button btnImprimirProntos;
        private SplitContainer splitProntos;
        private DataGridView dgvProntos;
        private TableLayoutPanel tblProntosMov;
        private GroupBox grpSaidaTransf;
        private DataGridView dgvSaidaTransf;
        private GroupBox grpEntradaOfPronto;
        private DataGridView dgvEntradaOfPronto;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "POSIÇÃO DO ESTOQUE — MATÉRIA-PRIMA E PRODUTOS ACABADOS", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 11) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
            this.tabMain.SelectedIndexChanged += this.TabMain_SelectedIndexChanged;

            // ===== ABA 1: ESTOQUE DE MATÉRIA PRIMA =====
            this.tabMp = new TabPage("Estoque de Matéria Prima");
            this.pnlFiltrosMp = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Color.FromArgb(241, 245, 249) };
            this.lblNomeProd = new Label { Text = "Nome do Produto:", AutoSize = true, Location = new Point(12, 10) };
            this.txtNomeMp = new TextBox { Location = new Point(12, 28), Size = new Size(250, 23) };
            this.txtNomeMp.TextChanged += this.TxtNomeMp_TextChanged;
            this.txtNomeMp.KeyDown += this.TxtNomeMp_KeyDown;

            this.chkOrdenarForn = new CheckBox { Text = "Ordenar por Fornecedor", AutoSize = true, Location = new Point(272, 31) };
            this.chkOrdenarForn.CheckedChanged += this.ChkOrdenarForn_CheckedChanged;

            this.btnFiltrarForn = CriarBotao("Filtrar Fornecedor", 436, 22, 128, 34, this.BtnFiltrarForn_Click);
            this.btnTirarFiltro = CriarBotao("Tirar Filtro", 570, 22, 92, 34, this.BtnTirarFiltro_Click);
            this.btnEstoqueBaixo = CriarBotao("Pesq. Estoque Baixo", 668, 22, 140, 34, this.BtnEstoqueBaixo_Click);
            this.btnEstoqueBaixoForn = CriarBotao("Est. Baixo p/ Forn.", 814, 22, 134, 34, this.BtnEstoqueBaixoForn_Click);
            this.btnImprimirMp = CriarBotao("Imprimir", 954, 22, 96, 34, this.BtnImprimirMp_Click);
            this.pnlFiltrosMp.Controls.AddRange(new Control[]
            {
                this.lblNomeProd, this.txtNomeMp, this.chkOrdenarForn,
                this.btnFiltrarForn, this.btnTirarFiltro, this.btnEstoqueBaixo, this.btnEstoqueBaixoForn, this.btnImprimirMp
            });

            this.dgvMp = CriarGrid();
            this.dgvMp.CellDoubleClick += this.DgvMp_CellDoubleClick;
            this.dgvMp.KeyDown += this.DgvMp_KeyDown;
            this.tabMp.Controls.AddRange(new Control[] { this.dgvMp, this.pnlFiltrosMp });

            // ===== ABA 2: FICHA DE MATÉRIA PRIMA =====
            this.tabFichaMp = new TabPage("Ficha de Matéria Prima");
            this.pnlCabFicha = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(241, 245, 249) };
            this.lblBuscaFicha = new Label { Text = "Escolha o Produto:", AutoSize = true, Location = new Point(12, 8) };
            this.txtBuscaFicha = new TextBox { Location = new Point(12, 26), Size = new Size(250, 23) };
            this.txtBuscaFicha.KeyDown += this.TxtBuscaFicha_KeyDown;
            this.btnFichaAnt = CriarBotao("< Anterior", 270, 24, 86, 26, this.BtnFichaAnt_Click);
            this.btnFichaProx = CriarBotao("Próximo >", 362, 24, 86, 26, this.BtnFichaProx_Click);
            this.chkIncluirArqFicha = new CheckBox { Text = "Incluir Histórico (Arquivo)", AutoSize = true, Location = new Point(464, 28) };
            this.chkIncluirArqFicha.CheckedChanged += this.ChkIncluirArqFicha_CheckedChanged;

            this.lblFichaDesc = new Label { Text = "Descrição:", AutoSize = true, Location = new Point(12, 58) };
            this.txtFichaDesc = new TextBox { Location = new Point(78, 55), Size = new Size(340, 23), ReadOnly = true, BackColor = Color.White };
            this.lblFichaUnid = new Label { Text = "Unid.:", AutoSize = true, Location = new Point(426, 58) };
            this.txtFichaUnid = new TextBox { Location = new Point(468, 55), Size = new Size(64, 23), ReadOnly = true, BackColor = Color.White };
            this.lblFichaForn = new Label { Text = "Fornecedor:", AutoSize = true, Location = new Point(540, 58) };
            this.txtFichaForn = new TextBox { Location = new Point(616, 55), Size = new Size(260, 23), ReadOnly = true, BackColor = Color.White };
            this.lblFichaEst = new Label { Text = "Estoque:", AutoSize = true, Location = new Point(884, 58) };
            this.txtFichaEst = new TextBox { Location = new Point(942, 55), Size = new Size(106, 23), ReadOnly = true, BackColor = Color.FromArgb(220, 252, 231), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlCabFicha.Controls.AddRange(new Control[]
            {
                this.lblBuscaFicha, this.txtBuscaFicha, this.btnFichaAnt, this.btnFichaProx, this.chkIncluirArqFicha,
                this.lblFichaDesc, this.txtFichaDesc, this.lblFichaUnid, this.txtFichaUnid,
                this.lblFichaForn, this.txtFichaForn, this.lblFichaEst, this.txtFichaEst
            });

            this.tblFichaGrids = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            this.tblFichaGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            this.tblFichaGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            this.tblFichaGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));

            this.grpSaidaOf = new GroupBox { Text = "SAÍDA DO PRODUTO (ORDENS DE FABRICAÇÃO)", Dock = DockStyle.Fill, ForeColor = Color.DarkRed, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvSaidaOf = CriarGrid();
            this.grpSaidaOf.Controls.Add(this.dgvSaidaOf);

            this.grpEntManual = new GroupBox { Text = "ENTRADA / SAÍDA MANUAL VIA ESTOQUE", Dock = DockStyle.Fill, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvEntManual = CriarGrid();
            this.grpEntManual.Controls.Add(this.dgvEntManual);

            this.grpEntCompra = new GroupBox { Text = "ENTRADA AUTOMÁTICA VIA PEDIDOS DE COMPRA FORNECEDORES", Dock = DockStyle.Fill, ForeColor = Color.DarkGreen, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvEntCompra = CriarGrid();
            this.grpEntCompra.Controls.Add(this.dgvEntCompra);

            this.tblFichaGrids.Controls.Add(this.grpSaidaOf, 0, 0);
            this.tblFichaGrids.Controls.Add(this.grpEntManual, 0, 1);
            this.tblFichaGrids.Controls.Add(this.grpEntCompra, 0, 2);
            this.tabFichaMp.Controls.AddRange(new Control[] { this.tblFichaGrids, this.pnlCabFicha });

            // ===== ABA 3: ESTOQUE DE PRODUTOS PRONTOS =====
            this.tabProntos = new TabPage("Estoque de Produtos Prontos");
            this.pnlFiltrosProntos = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(241, 245, 249) };
            this.rbOrdDesc = new RadioButton { Text = "Ordem de Descrição", Checked = true, AutoSize = true, Location = new Point(14, 14) };
            this.rbOrdDesc.CheckedChanged += this.OrdProntos_CheckedChanged;
            this.rbOrdCor = new RadioButton { Text = "Ordem de Cor", AutoSize = true, Location = new Point(166, 14) };
            this.rbOrdCor.CheckedChanged += this.OrdProntos_CheckedChanged;
            this.chkIncluirArqProntos = new CheckBox { Text = "Incluir Histórico (Arquivo)", AutoSize = true, Location = new Point(290, 14) };
            this.chkIncluirArqProntos.CheckedChanged += this.ChkIncluirArqProntos_CheckedChanged;
            this.btnImprimirProntos = CriarBotao("Imprimir Posição", 480, 8, 134, 32, this.BtnImprimirProntos_Click);
            this.pnlFiltrosProntos.Controls.AddRange(new Control[] { this.rbOrdDesc, this.rbOrdCor, this.chkIncluirArqProntos, this.btnImprimirProntos });

            this.splitProntos = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 240 };
            this.dgvProntos = CriarGrid();
            this.dgvProntos.SelectionChanged += this.DgvProntos_SelectionChanged;
            this.splitProntos.Panel1.Controls.Add(this.dgvProntos);

            this.tblProntosMov = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 1, ColumnCount = 2 };
            this.tblProntosMov.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tblProntosMov.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            this.grpSaidaTransf = new GroupBox { Text = "SAÍDA DE PRODUTOS TRANSFERIDOS PARA OBRAS", Dock = DockStyle.Fill, ForeColor = Color.DarkRed, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvSaidaTransf = CriarGrid();
            this.grpSaidaTransf.Controls.Add(this.dgvSaidaTransf);

            this.grpEntradaOfPronto = new GroupBox { Text = "ENTRADA DE PRODUTOS VIA ORDEM DE FABRICAÇÃO (OF)", Dock = DockStyle.Fill, ForeColor = Color.DarkGreen, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvEntradaOfPronto = CriarGrid();
            this.grpEntradaOfPronto.Controls.Add(this.dgvEntradaOfPronto);

            this.tblProntosMov.Controls.Add(this.grpSaidaTransf, 0, 0);
            this.tblProntosMov.Controls.Add(this.grpEntradaOfPronto, 1, 0);
            this.splitProntos.Panel2.Controls.Add(this.tblProntosMov);
            this.tabProntos.Controls.AddRange(new Control[] { this.splitProntos, this.pnlFiltrosProntos });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabMp, this.tabFichaMp, this.tabProntos });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1080, 680);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmPosicaoEstoque_KeyDown;
            this.Load += this.FrmPosicaoEstoque_Load;
            this.Name = "FrmPosicaoEstoque";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Posição do Estoque — Tecnocril";
        }

        private static DataGridView CriarGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            Font = new Font("Segoe UI", 8.5F)
        };

        private static Button CriarBotao(string txt, int x, int y, int w, int h, System.EventHandler click)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Size = new Size(w, h), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(180, 195, 210);
            b.Click += click;
            return b;
        }
    }
}
