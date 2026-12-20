using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Industria
{
    partial class FrmEntradaMateriaPrima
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

        // Aba Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqForn;
        private TextBox txtPesqPed;
        private CheckBox chkFiltrarData;
        private DateTimePicker dtpPesqData;
        private Button btnFiltrar;
        private DataGridView dgvPesquisa;

        // Aba Dados da Entrada
        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private DateTimePicker dtpData;
        private TextBox txtResponsavel;
        private ComboBox cboFornecedor;
        private TextBox txtPedidoN;
        private TextBox txtObs;

        private GroupBox grpItens;
        private Panel pnlAddItem;
        private Label lblAvisoNegativo;
        private ComboBox cboMateriaPrima;
        private TextBox txtQde;
        private TextBox txtPrecoCusto;
        private TextBox txtPrecoAtual;
        private Button btnAddItem;
        private Button btnRemItem;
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
            this.lblTitulo = new Label { Text = "ENTRADA / SAÍDA DE MATÉRIA-PRIMA NO ESTOQUE", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 86, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 102, 7, 74, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar / Atu. [F5]", 182, 7, 120, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 308, 7, 100, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 414, 7, 90, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 510, 7, 82, 32, this.BtnLocalizar_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 598, 7, 80, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(692, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[] { this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir, this.btnLocalizar, this.btnSair, this.lblStatus });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba Pesquisa
            this.tabPesquisa = new TabPage("Pesquisar");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Fornecedor:", 12, 8);
            this.txtPesqForn = new TextBox { Location = new Point(12, 26), Size = new Size(260, 23) };
            this.txtPesqForn.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Pedido Nº / Cód.:", 284, 8);
            this.txtPesqPed = new TextBox { Location = new Point(284, 26), Size = new Size(130, 23) };
            this.txtPesqPed.TextChanged += this.Filtro_Changed;
            this.chkFiltrarData = new CheckBox { Text = "Filtrar Data:", AutoSize = true, Location = new Point(430, 28) };
            this.chkFiltrarData.CheckedChanged += this.Filtro_Changed;
            this.dtpPesqData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(522, 25), Size = new Size(105, 23) };
            this.btnFiltrar = CriarBotao("Filtrar", 636, 22, 76, 28, this.Filtro_Changed);
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqForn, this.txtPesqPed, this.chkFiltrarData, this.dtpPesqData, this.btnFiltrar });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Aba Dados da Entrada
            this.tabDados = new TabPage("Dados da Entrada");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 138, BackColor = Color.White };
            AddLbl(this.pnlCab, "Código:", 14, 10);
            this.txtCodigo = new TextBox { Location = new Point(14, 28), Size = new Size(80, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlCab, "Data:", 106, 10);
            this.dtpData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(106, 28), Size = new Size(105, 23) };
            AddLbl(this.pnlCab, "Responsável:", 222, 10);
            this.txtResponsavel = new TextBox { Location = new Point(222, 28), Size = new Size(250, 23), MaxLength = 100 };
            AddLbl(this.pnlCab, "Fornecedor:", 484, 10);
            this.cboFornecedor = new ComboBox { Location = new Point(484, 28), Size = new Size(340, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLbl(this.pnlCab, "Pedido Nº:", 836, 10);
            this.txtPedidoN = new TextBox { Location = new Point(836, 28), Size = new Size(130, 23), MaxLength = 20 };
            AddLbl(this.pnlCab, "Observações:", 14, 62);
            this.txtObs = new TextBox { Location = new Point(14, 80), Size = new Size(952, 46), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.pnlCab.Controls.AddRange(new Control[] { this.txtCodigo, this.dtpData, this.txtResponsavel, this.cboFornecedor, this.txtPedidoN, this.txtObs });

            this.grpItens = new GroupBox { Text = "PRODUTOS (MATÉRIAS-PRIMAS MOVIMENTADAS)", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlAddItem = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.FromArgb(248, 250, 252) };
            this.lblAvisoNegativo = new Label { Text = "Atenção: Colocar QDE negativa caso for Perda ou Baixa de estoque.", ForeColor = Color.DarkRed, AutoSize = true, Location = new Point(10, 6), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.chkAtualizarEstoque = new CheckBox { Text = "Atualizar Estoque automaticamente ao Salvar", Checked = true, AutoSize = true, Location = new Point(620, 5), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.DarkGreen };

            AddLbl(this.pnlAddItem, "Matéria-Prima:", 10, 28);
            this.cboMateriaPrima = new ComboBox { Location = new Point(10, 46), Size = new Size(350, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            this.cboMateriaPrima.SelectedIndexChanged += this.CboMateriaPrima_SelectedIndexChanged;
            AddLbl(this.pnlAddItem, "QDE (+/-):", 370, 28);
            this.txtQde = new TextBox { Location = new Point(370, 46), Size = new Size(95, 23), TextAlign = HorizontalAlignment.Right, BackColor = Color.FromArgb(254, 252, 232), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            AddLbl(this.pnlAddItem, "Novo Preço (R$):", 474, 28);
            this.txtPrecoCusto = new TextBox { Location = new Point(474, 46), Size = new Size(95, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAddItem, "Preço Atual:", 578, 28);
            this.txtPrecoAtual = new TextBox { Location = new Point(578, 46), Size = new Size(88, 23), TextAlign = HorizontalAlignment.Right, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Font = new Font("Segoe UI", 8.5F) };
            this.btnAddItem = CriarBotao("+ Incluir Item", 676, 43, 110, 28, this.BtnAddItem_Click);
            this.btnRemItem = CriarBotao("- Excluir Item", 792, 43, 108, 28, this.BtnRemItem_Click);
            this.pnlAddItem.Controls.AddRange(new Control[]
            {
                this.lblAvisoNegativo, this.chkAtualizarEstoque, this.cboMateriaPrima,
                this.txtQde, this.txtPrecoCusto, this.txtPrecoAtual, this.btnAddItem, this.btnRemItem
            });

            this.dgvItens = CriarGrid();
            this.grpItens.Controls.AddRange(new Control[] { this.dgvItens, this.pnlAddItem });
            this.tabDados.Controls.AddRange(new Control[] { this.grpItens, this.pnlCab });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1020, 650);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmEntradaMateriaPrima_KeyDown;
            this.Load += this.FrmEntradaMateriaPrima_Load;
            this.Name = "FrmEntradaMateriaPrima";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Entrada / Saída de Matéria-Prima — Tecnocril";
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
