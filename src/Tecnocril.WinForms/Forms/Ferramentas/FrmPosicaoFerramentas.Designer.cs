using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmPosicaoFerramentas
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private TabControl tabMain;

        // Aba 1: Produtos do Estoque
        private TabPage tabEstoque;
        private Panel pnlFiltros;
        private RadioButton rbOrdDesc;
        private RadioButton rbOrdMarca;
        private Button btnFiltrarMarca;
        private Button btnTirarFiltro;
        private Button btnImprimir;
        private DataGridView dgvEstoque;

        // Aba 2: Ficha da Ferramenta
        private TabPage tabFicha;
        private Panel pnlCabFicha;
        private TextBox txtBuscaFicha;
        private Button btnAntFicha;
        private Button btnProxFicha;
        private TextBox txtFichaDesc;
        private TextBox txtFichaMarca;
        private TextBox txtFichaModelo;
        private TextBox txtFichaEst;
        private TableLayoutPanel tblFicha;
        private GroupBox grpEntradas;
        private DataGridView dgvEntradas;
        private GroupBox grpSaidas;
        private DataGridView dgvSaidas;
        private GroupBox grpPerdas;
        private DataGridView dgvPerdas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "POSIÇÃO DO ESTOQUE DE FERRAMENTAS", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
            this.tabMain.SelectedIndexChanged += this.TabMain_SelectedIndexChanged;

            // Aba 1
            this.tabEstoque = new TabPage("Produtos do Estoque");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(248, 250, 252) };
            this.rbOrdDesc = new RadioButton { Text = "Ordem de Descrição", Checked = true, AutoSize = true, Location = new Point(14, 17) };
            this.rbOrdDesc.CheckedChanged += this.Filtro_Changed;
            this.rbOrdMarca = new RadioButton { Text = "Organizar pela Marca", AutoSize = true, Location = new Point(168, 17) };
            this.rbOrdMarca.CheckedChanged += this.Filtro_Changed;
            this.btnFiltrarMarca = CriarBotao("Filtrar Marca", 334, 10, 118, 32, this.BtnFiltrarMarca_Click);
            this.btnTirarFiltro = CriarBotao("Tirar Filtro", 458, 10, 100, 32, this.BtnTirarFiltro_Click);
            this.btnImprimir = CriarBotao("Imprimir Relatório", 568, 10, 146, 32, this.BtnImprimir_Click);
            this.pnlFiltros.Controls.AddRange(new Control[] { this.rbOrdDesc, this.rbOrdMarca, this.btnFiltrarMarca, this.btnTirarFiltro, this.btnImprimir });

            this.dgvEstoque = CriarGrid();
            this.dgvEstoque.CellDoubleClick += this.DgvEstoque_CellDoubleClick;
            this.tabEstoque.Controls.AddRange(new Control[] { this.dgvEstoque, this.pnlFiltros });

            // Aba 2
            this.tabFicha = new TabPage("Ficha da Ferramenta");
            this.pnlCabFicha = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlCabFicha, "Escolha a Ferramenta (Enter):", 12, 8);
            this.txtBuscaFicha = new TextBox { Location = new Point(12, 26), Size = new Size(250, 23) };
            this.txtBuscaFicha.KeyDown += this.TxtBuscaFicha_KeyDown;
            this.btnAntFicha = CriarBotao("< Anterior", 272, 24, 88, 26, this.BtnAntFicha_Click);
            this.btnProxFicha = CriarBotao("Próxima >", 366, 24, 88, 26, this.BtnProxFicha_Click);

            AddLbl(this.pnlCabFicha, "Descrição:", 12, 58);
            this.txtFichaDesc = new TextBox { Location = new Point(78, 55), Size = new Size(310, 23), ReadOnly = true, BackColor = Color.White };
            AddLbl(this.pnlCabFicha, "Marca:", 398, 58);
            this.txtFichaMarca = new TextBox { Location = new Point(444, 55), Size = new Size(160, 23), ReadOnly = true, BackColor = Color.White };
            AddLbl(this.pnlCabFicha, "Modelo:", 614, 58);
            this.txtFichaModelo = new TextBox { Location = new Point(668, 55), Size = new Size(170, 23), ReadOnly = true, BackColor = Color.White };
            AddLbl(this.pnlCabFicha, "Estoque:", 848, 58);
            this.txtFichaEst = new TextBox { Location = new Point(906, 55), Size = new Size(92, 23), ReadOnly = true, TextAlign = HorizontalAlignment.Right, BackColor = Color.FromArgb(220, 252, 231), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlCabFicha.Controls.AddRange(new Control[]
            {
                this.txtBuscaFicha, this.btnAntFicha, this.btnProxFicha,
                this.txtFichaDesc, this.txtFichaMarca, this.txtFichaModelo, this.txtFichaEst
            });

            this.tblFicha = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            this.tblFicha.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            this.tblFicha.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            this.tblFicha.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));

            this.grpEntradas = new GroupBox { Text = "ENTRADA / COMPRA DA FERRAMENTA", Dock = DockStyle.Fill, ForeColor = Color.DarkGreen, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvEntradas = CriarGrid();
            this.grpEntradas.Controls.Add(this.dgvEntradas);

            this.grpSaidas = new GroupBox { Text = "SAÍDA / DISPONIBILIZAÇÃO PARA FUNCIONÁRIOS", Dock = DockStyle.Fill, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvSaidas = CriarGrid();
            this.grpSaidas.Controls.Add(this.dgvSaidas);

            this.grpPerdas = new GroupBox { Text = "PERDA / EXTRAVIO DE FERRAMENTA", Dock = DockStyle.Fill, ForeColor = Color.DarkRed, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvPerdas = CriarGrid();
            this.grpPerdas.Controls.Add(this.dgvPerdas);

            this.tblFicha.Controls.Add(this.grpEntradas, 0, 0);
            this.tblFicha.Controls.Add(this.grpSaidas, 0, 1);
            this.tblFicha.Controls.Add(this.grpPerdas, 0, 2);
            this.tabFicha.Controls.AddRange(new Control[] { this.tblFicha, this.pnlCabFicha });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabEstoque, this.tabFicha });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1040, 670);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmPosicaoFerramentas_Load;
            this.Name = "FrmPosicaoFerramentas";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Posição do Estoque de Ferramentas — Tecnocril";
        }

        private static void AddLbl(Control p, string txt, int x, int y) =>
            p.Controls.Add(new Label { Text = txt, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 8.5F) });

        private static DataGridView CriarGrid() => new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false,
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
