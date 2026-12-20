using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmPerdaFerramenta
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
        private TextBox txtPesqFunc;
        private TextBox txtPesqObra;
        private DataGridView dgvPesquisa;

        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private ComboBox cboFunc;
        private TextBox txtNomeFunc;
        private DateTimePicker dtpDataPerda;
        private TextBox txtEndObra;
        private TextBox txtObs;

        private GroupBox grpItens;
        private Panel pnlAdd;
        private ComboBox cboFerramenta;
        private TextBox txtQde;
        private TextBox txtObsItem;
        private Button btnAddItem;
        private Button btnRemItem;
        private CheckBox chkBaixarEstoque;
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
            this.lblTitulo = new Label { Text = "REGISTRO DE PERDA / EXTRAVIO DE FERRAMENTAS", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 84, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 98, 7, 72, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar [F5]", 174, 7, 88, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 266, 7, 96, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 366, 7, 88, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 458, 7, 78, 32, this.BtnLocalizar_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 542, 7, 78, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(632, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[] { this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir, this.btnLocalizar, this.btnSair, this.lblStatus });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Pesquisa
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Funcionário:", 12, 8);
            this.txtPesqFunc = new TextBox { Location = new Point(12, 26), Size = new Size(300, 23) };
            this.txtPesqFunc.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Obra / Motivo:", 326, 8);
            this.txtPesqObra = new TextBox { Location = new Point(326, 26), Size = new Size(320, 23) };
            this.txtPesqObra.TextChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqFunc, this.txtPesqObra });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Dados da Perda
            this.tabDados = new TabPage("Dados da Perda");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 152, BackColor = Color.White };
            AddLbl(this.pnlCab, "Código:", 14, 8);
            this.txtCodigo = new TextBox { Location = new Point(14, 26), Size = new Size(76, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlCab, "Funcionário:", 100, 8);
            this.cboFunc = new ComboBox { Location = new Point(100, 26), Size = new Size(290, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboFunc.SelectedIndexChanged += this.CboFunc_SelectedIndexChanged;
            AddLbl(this.pnlCab, "Nome (Livre):", 400, 8);
            this.txtNomeFunc = new TextBox { Location = new Point(400, 26), Size = new Size(250, 23), MaxLength = 50 };
            AddLbl(this.pnlCab, "Data da Perda:", 660, 8);
            this.dtpDataPerda = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(660, 26), Size = new Size(110, 23) };

            AddLbl(this.pnlCab, "Endereço da Perda / Obra / Motivo:", 14, 58);
            this.txtEndObra = new TextBox { Location = new Point(14, 76), Size = new Size(460, 23), MaxLength = 100 };
            AddLbl(this.pnlCab, "Observações:", 486, 58);
            this.txtObs = new TextBox { Location = new Point(486, 76), Size = new Size(460, 66), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.pnlCab.Controls.AddRange(new Control[] { this.txtCodigo, this.cboFunc, this.txtNomeFunc, this.dtpDataPerda, this.txtEndObra, this.txtObs });

            this.grpItens = new GroupBox { Text = "FERRAMENTAS PERDIDAS / DANIFICADAS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlAdd = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(248, 250, 252) };
            this.chkBaixarEstoque = new CheckBox { Text = "Baixar do Estoque do Almoxarifado ao Salvar (desmarque se a ferramenta já foi baixada via Cautela de Funcionário)", Checked = true, AutoSize = true, Location = new Point(10, 5), ForeColor = Color.DarkRed, Font = new Font("Segoe UI", 8.2F, FontStyle.Bold) };
            AddLbl(this.pnlAdd, "Ferramenta:", 10, 28);
            this.cboFerramenta = new ComboBox { Location = new Point(10, 46), Size = new Size(320, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAdd, "QDE:", 340, 28);
            this.txtQde = new TextBox { Location = new Point(340, 46), Size = new Size(76, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAdd, "Motivo / Obs. Item:", 426, 28);
            this.txtObsItem = new TextBox { Location = new Point(426, 46), Size = new Size(270, 23), MaxLength = 50, Font = new Font("Segoe UI", 8.5F) };
            this.btnAddItem = CriarBotao("+ Incluir", 706, 43, 94, 28, this.BtnAddItem_Click);
            this.btnRemItem = CriarBotao("- Excluir", 806, 43, 94, 28, this.BtnRemItem_Click);
            this.pnlAdd.Controls.AddRange(new Control[] { this.chkBaixarEstoque, this.cboFerramenta, this.txtQde, this.txtObsItem, this.btnAddItem, this.btnRemItem });

            this.dgvItens = CriarGrid();
            this.grpItens.Controls.AddRange(new Control[] { this.dgvItens, this.pnlAdd });
            this.tabDados.Controls.AddRange(new Control[] { this.grpItens, this.pnlCab });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(990, 640);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmPerdaFerramenta_KeyDown;
            this.Load += this.FrmPerdaFerramenta_Load;
            this.Name = "FrmPerdaFerramenta";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Perda de Ferramentas — Tecnocril";
        }

        private static void AddLbl(Control p, string txt, int x, int y) => p.Controls.Add(new Label { Text = txt, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 8.5F) });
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
