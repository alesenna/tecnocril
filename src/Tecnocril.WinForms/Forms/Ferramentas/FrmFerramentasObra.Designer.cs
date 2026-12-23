using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmFerramentasObra
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private TabControl tabMain;

        // Aba Por Funcionário (ativa por padrão)
        private TabPage tabPorFunc;
        private Panel pnlFiltrosFunc;
        private ComboBox cboFunc;
        private Button btnPesqFunc;
        private GroupBox grpStatus;
        private RadioButton rbTodas;
        private RadioButton rbEntregues;
        private RadioButton rbDisponib;
        private RadioButton rbParcial;
        private CheckBox chkTodasPend;
        private CheckBox chkPeriodo;
        private DateTimePicker dtpDe;
        private DateTimePicker dtpAte;
        private Button btnImprimirFunc;
        private Button btnTotalizar;
        private Button btnImprimirTot;
        private TabControl tabSubFunc;
        private TabPage tabSubLista;
        private DataGridView dgvFuncItens;
        private TabPage tabSubTot;
        private DataGridView dgvFuncTot;

        // Aba Por Obra
        private TabPage tabPorObra;
        private Panel pnlFiltrosObra;
        private TextBox txtPesqPropObra;
        private TextBox txtPesqEndObra;
        private TextBox txtPesqCliObra;
        private Button btnImprimirObra;
        private SplitContainer splitObra;
        private DataGridView dgvObras;
        private SplitContainer splitObraDet;
        private GroupBox grpDispObra;
        private DataGridView dgvDispObra;
        private GroupBox grpItensObra;
        private DataGridView dgvItensObra;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "PESQUISA DE FERRAMENTAS EM OBRA / COM FUNCIONÁRIOS", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
            this.tabMain.SelectedIndexChanged += this.TabMain_SelectedIndexChanged;

            // ===== ABA POR FUNCIONÁRIO =====
            this.tabPorFunc = new TabPage("Por Funcionário");
            this.pnlFiltrosFunc = new Panel { Dock = DockStyle.Top, Height = 112, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltrosFunc, "Funcionário:", 12, 8);
            this.cboFunc = new ComboBox { Location = new Point(12, 26), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.btnPesqFunc = CriarBotao("Pesquisar", 320, 23, 96, 28, this.BtnPesqFunc_Click);
            this.chkTodasPend = new CheckBox { Text = "Mostrar Todas Ferramentas Pendentes (todos funcionários)", AutoSize = true, Location = new Point(428, 28), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.DarkRed };
            this.chkTodasPend.CheckedChanged += this.ChkTodasPend_CheckedChanged;

            this.grpStatus = new GroupBox { Text = "Opções de Filtro", Location = new Point(12, 56), Size = new Size(396, 48) };
            this.rbTodas = new RadioButton { Text = "Todas", AutoSize = true, Location = new Point(10, 18) };
            this.rbTodas.CheckedChanged += this.FiltroFunc_Changed;
            this.rbEntregues = new RadioButton { Text = "Entregues", AutoSize = true, Location = new Point(78, 18) };
            this.rbEntregues.CheckedChanged += this.FiltroFunc_Changed;
            this.rbDisponib = new RadioButton { Text = "Disponibilizadas", Checked = true, AutoSize = true, Location = new Point(170, 18) };
            this.rbDisponib.CheckedChanged += this.FiltroFunc_Changed;
            this.rbParcial = new RadioButton { Text = "Parcial", AutoSize = true, Location = new Point(304, 18) };
            this.rbParcial.CheckedChanged += this.FiltroFunc_Changed;
            this.grpStatus.Controls.AddRange(new Control[] { this.rbTodas, this.rbEntregues, this.rbDisponib, this.rbParcial });

            this.chkPeriodo = new CheckBox { Text = "Período De:", AutoSize = true, Location = new Point(420, 74) };
            this.chkPeriodo.CheckedChanged += (s, e) => { this.dtpDe.Enabled = this.chkPeriodo.Checked; this.dtpAte.Enabled = this.chkPeriodo.Checked; };
            this.dtpDe = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(512, 71), Size = new Size(98, 23), Enabled = false };
            AddLbl(this.pnlFiltrosFunc, "Até:", 616, 75);
            this.dtpAte = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(646, 71), Size = new Size(98, 23), Enabled = false };

            this.btnImprimirFunc = CriarBotao("Imprimir Lista", 756, 68, 102, 28, this.BtnImprimirFunc_Click);
            this.btnTotalizar = CriarBotao("Totalizar", 864, 68, 82, 28, this.BtnTotalizar_Click);
            this.btnImprimirTot = CriarBotao("Impr. Tot.", 952, 68, 82, 28, this.BtnImprimirTot_Click);

            this.pnlFiltrosFunc.Controls.AddRange(new Control[]
            {
                this.cboFunc, this.btnPesqFunc, this.chkTodasPend, this.grpStatus,
                this.chkPeriodo, this.dtpDe, this.dtpAte, this.btnImprimirFunc, this.btnTotalizar, this.btnImprimirTot
            });

            this.tabSubFunc = new TabControl { Dock = DockStyle.Fill };
            this.tabSubLista = new TabPage("Ferramentas");
            this.dgvFuncItens = CriarGrid();
            this.tabSubLista.Controls.Add(this.dgvFuncItens);
            this.tabSubTot = new TabPage("Totalizador");
            this.dgvFuncTot = CriarGrid();
            this.tabSubTot.Controls.Add(this.dgvFuncTot);
            this.tabSubFunc.TabPages.AddRange(new TabPage[] { this.tabSubLista, this.tabSubTot });
            this.tabPorFunc.Controls.AddRange(new Control[] { this.tabSubFunc, this.pnlFiltrosFunc });

            // ===== ABA POR OBRA =====
            this.tabPorObra = new TabPage("Por Obra");
            this.pnlFiltrosObra = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltrosObra, "Nº Proposta / Pedido:", 12, 8);
            this.txtPesqPropObra = new TextBox { Location = new Point(12, 26), Size = new Size(140, 23) };
            this.txtPesqPropObra.TextChanged += this.FiltroObra_Changed;
            AddLbl(this.pnlFiltrosObra, "Endereço da Obra:", 164, 8);
            this.txtPesqEndObra = new TextBox { Location = new Point(164, 26), Size = new Size(300, 23) };
            this.txtPesqEndObra.TextChanged += this.FiltroObra_Changed;
            AddLbl(this.pnlFiltrosObra, "Cliente:", 476, 8);
            this.txtPesqCliObra = new TextBox { Location = new Point(476, 26), Size = new Size(300, 23) };
            this.txtPesqCliObra.TextChanged += this.FiltroObra_Changed;
            this.btnImprimirObra = CriarBotao("Imprimir Obra", 792, 22, 130, 28, this.BtnImprimirObra_Click);
            this.pnlFiltrosObra.Controls.AddRange(new Control[] { this.txtPesqPropObra, this.txtPesqEndObra, this.txtPesqCliObra, this.btnImprimirObra });

            this.splitObra = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 210 };
            this.dgvObras = CriarGrid();
            this.dgvObras.SelectionChanged += this.DgvObras_SelectionChanged;
            this.splitObra.Panel1.Controls.Add(this.dgvObras);

            this.splitObraDet = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 480 };
            this.grpDispObra = new GroupBox { Text = "DISPONIBILIZAÇÕES PARA FUNCIONÁRIOS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvDispObra = CriarGrid();
            this.dgvDispObra.SelectionChanged += this.DgvDispObra_SelectionChanged;
            this.grpDispObra.Controls.Add(this.dgvDispObra);
            this.grpItensObra = new GroupBox { Text = "FERRAMENTAS DISPONIBILIZADAS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvItensObra = CriarGrid();
            this.grpItensObra.Controls.Add(this.dgvItensObra);
            this.splitObraDet.Panel1.Controls.Add(this.grpDispObra);
            this.splitObraDet.Panel2.Controls.Add(this.grpItensObra);
            this.splitObra.Panel2.Controls.Add(this.splitObraDet);
            this.tabPorObra.Controls.AddRange(new Control[] { this.splitObra, this.pnlFiltrosObra });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPorFunc, this.tabPorObra });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1060, 680);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmFerramentasObra_Load;
            this.Name = "FrmFerramentasObra";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Ferramentas em Obra / Por Funcionário — Tecnocril";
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
