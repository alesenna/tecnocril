using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmCompraFerramenta
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private Panel pnlAcoes;
        private Button btnNovo;
        private Button btnAlterar;
        private Button btnSalvar;
        private Button btnCancelar;
        private Button btnExcluir;
        private Button btnLocalizar;
        private Button btnSair;
        private Label lblStatus;
        private TabControl tabMain;

        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqPedido;
        private CheckBox chkFiltrarData;
        private DateTimePicker dtpPesqData;
        private Button btnFiltrar;
        private DataGridView dgvPesquisa;

        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private DateTimePicker dtpData;
        private TextBox txtPedidoN;
        private TextBox txtResponsavel;
        private ComboBox cboFornecedor;
        private TextBox txtObs;

        private GroupBox grpItens;
        private Panel pnlAdd;
        private ComboBox cboFerramenta;
        private TextBox txtQde;
        private Button btnAddItem;
        private Button btnRemItem;
        private Button btnCadFerra;
        private CheckBox chkAtualizarEstoque;
        private DataGridView dgvItens;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "RECEBIMENTO / COMPRA DE FERRAMENTAS E EQUIP. SEGURANÇA", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 84, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 98, 7, 72, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar / Atu. [F5]", 174, 7, 122, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 302, 7, 98, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 406, 7, 88, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 500, 7, 78, 32, this.BtnLocalizar_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 584, 7, 78, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(674, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[] { this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir, this.btnLocalizar, this.btnSair, this.lblStatus });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Pesquisa
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Pedido Nº / Fornecedor:", 12, 8);
            this.txtPesqPedido = new TextBox { Location = new Point(12, 26), Size = new Size(260, 23) };
            this.txtPesqPedido.TextChanged += this.Filtro_Changed;
            this.chkFiltrarData = new CheckBox { Text = "Filtrar Data:", AutoSize = true, Location = new Point(288, 28) };
            this.chkFiltrarData.CheckedChanged += this.Filtro_Changed;
            this.dtpPesqData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(380, 25), Size = new Size(105, 23) };
            this.btnFiltrar = CriarBotao("Filtrar", 494, 22, 74, 28, this.Filtro_Changed);
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqPedido, this.chkFiltrarData, this.dtpPesqData, this.btnFiltrar });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Dados
            this.tabDados = new TabPage("Dados da Entrada");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 136, BackColor = Color.White };
            AddLbl(this.pnlCab, "Código:", 14, 10);
            this.txtCodigo = new TextBox { Location = new Point(14, 28), Size = new Size(76, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlCab, "Data:", 100, 10);
            this.dtpData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(100, 28), Size = new Size(105, 23) };
            AddLbl(this.pnlCab, "Pedido Nº:", 215, 10);
            this.txtPedidoN = new TextBox { Location = new Point(215, 28), Size = new Size(115, 23), MaxLength = 20 };
            AddLbl(this.pnlCab, "Responsável:", 340, 10);
            this.txtResponsavel = new TextBox { Location = new Point(340, 28), Size = new Size(230, 23), MaxLength = 100 };
            AddLbl(this.pnlCab, "Fornecedor:", 580, 10);
            this.cboFornecedor = new ComboBox { Location = new Point(580, 28), Size = new Size(370, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLbl(this.pnlCab, "Observações:", 14, 62);
            this.txtObs = new TextBox { Location = new Point(14, 80), Size = new Size(936, 44), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.pnlCab.Controls.AddRange(new Control[] { this.txtCodigo, this.dtpData, this.txtPedidoN, this.txtResponsavel, this.cboFornecedor, this.txtObs });

            this.grpItens = new GroupBox { Text = "FERRAMENTAS RECEBIDAS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlAdd = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlAdd, "Ferramenta:", 10, 6);
            this.cboFerramenta = new ComboBox { Location = new Point(10, 24), Size = new Size(340, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAdd, "QDE:", 360, 6);
            this.txtQde = new TextBox { Location = new Point(360, 24), Size = new Size(80, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 8.5F) };
            this.btnAddItem = CriarBotao("+ Incluir", 448, 21, 86, 28, this.BtnAddItem_Click);
            this.btnRemItem = CriarBotao("- Excluir", 540, 21, 86, 28, this.BtnRemItem_Click);
            this.btnCadFerra = CriarBotao("Cad. Ferramenta", 632, 21, 124, 28, this.BtnCadFerra_Click);
            this.chkAtualizarEstoque = new CheckBox { Text = "Somar ao Estoque ao Salvar", Checked = true, AutoSize = true, Location = new Point(764, 26), ForeColor = Color.DarkGreen, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.pnlAdd.Controls.AddRange(new Control[] { this.cboFerramenta, this.txtQde, this.btnAddItem, this.btnRemItem, this.btnCadFerra, this.chkAtualizarEstoque });

            this.dgvItens = CriarGrid();
            this.grpItens.Controls.AddRange(new Control[] { this.dgvItens, this.pnlAdd });
            this.tabDados.Controls.AddRange(new Control[] { this.grpItens, this.pnlCab });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 630);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmCompraFerramenta_KeyDown;
            this.Load += this.FrmCompraFerramenta_Load;
            this.Name = "FrmCompraFerramenta";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Compra / Entrada de Ferramentas — Tecnocril";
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
