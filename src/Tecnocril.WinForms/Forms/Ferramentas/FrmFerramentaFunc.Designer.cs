using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmFerramentaFunc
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
        private Button btnTermoResp;
        private Button btnRelResp;
        private Button btnSair;
        private Label lblStatus;
        private TabControl tabMain;

        // Aba Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqFunc;
        private TextBox txtPesqObra;
        private CheckBox chkFiltrarData;
        private DateTimePicker dtpPesqData;
        private Button btnFiltrar;
        private DataGridView dgvPesquisa;

        // Aba Dados da Disponibilização
        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private ComboBox cboFuncionario;
        private ComboBox cboProposta;
        private ComboBox cboCliente;
        private TextBox txtEndObra;
        private DateTimePicker dtpData;
        private CheckBox chkDataEntrega;
        private DateTimePicker dtpDataEntrega;
        private TextBox txtObs;

        private GroupBox grpItens;
        private Panel pnlAdd;
        private ComboBox cboFerramenta;
        private TextBox txtQde;
        private DateTimePicker dtpDataLimite;
        private Button btnAddItem;
        private Button btnRemItem;
        private Button btnCadFerra;
        private CheckBox chkBaixarEstoque;
        private DataGridView dgvItens;

        // Aba Obs. dos Termos (NR-6 e Encarregado)
        private TabPage tabTermos;
        private TextBox txtTermoEpi;
        private TextBox txtTermoEncarregado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "DISPONIBILIZAR FERRAMENTA PARA FUNCIONÁRIO (CAUTELA / EPI)", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 82, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 96, 7, 70, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar [F5]", 170, 7, 88, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 262, 7, 94, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 360, 7, 84, 32, this.BtnExcluir_Click);
            this.btnTermoResp = CriarBotao("Termo de Resp. (EPI / Equip.)", 452, 7, 194, 32, this.BtnTermoResp_Click);
            this.btnRelResp = CriarBotao("Rel. p/ Responsável", 652, 7, 144, 32, this.BtnRelResp_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 802, 7, 76, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(888, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir,
                this.btnTermoResp, this.btnRelResp, this.btnSair, this.lblStatus
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba Pesquisa
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Funcionário:", 12, 8);
            this.txtPesqFunc = new TextBox { Location = new Point(12, 26), Size = new Size(250, 23) };
            this.txtPesqFunc.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Endereço Obra / Prop.:", 274, 8);
            this.txtPesqObra = new TextBox { Location = new Point(274, 26), Size = new Size(260, 23) };
            this.txtPesqObra.TextChanged += this.Filtro_Changed;
            this.chkFiltrarData = new CheckBox { Text = "Data:", AutoSize = true, Location = new Point(548, 28) };
            this.chkFiltrarData.CheckedChanged += this.Filtro_Changed;
            this.dtpPesqData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(604, 25), Size = new Size(105, 23) };
            this.btnFiltrar = CriarBotao("Filtrar", 718, 22, 74, 28, this.Filtro_Changed);
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqFunc, this.txtPesqObra, this.chkFiltrarData, this.dtpPesqData, this.btnFiltrar });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Aba Dados da Disponibilização
            this.tabDados = new TabPage("Dados da Disponibilização");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 166, BackColor = Color.White };
            AddLbl(this.pnlCab, "Código:", 14, 8);
            this.txtCodigo = new TextBox { Location = new Point(14, 26), Size = new Size(76, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlCab, "Funcionário Responsável:", 100, 8);
            this.cboFuncionario = new ComboBox { Location = new Point(100, 26), Size = new Size(310, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLbl(this.pnlCab, "Proposta / Obra:", 420, 8);
            this.cboProposta = new ComboBox { Location = new Point(420, 26), Size = new Size(270, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboProposta.SelectedIndexChanged += this.CboProposta_SelectedIndexChanged;
            AddLbl(this.pnlCab, "Data Disp.:", 700, 8);
            this.dtpData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(700, 26), Size = new Size(105, 23) };
            this.chkDataEntrega = new CheckBox { Text = "Prev. Entrega:", AutoSize = true, Location = new Point(814, 8) };
            this.chkDataEntrega.CheckedChanged += (s, e) => this.dtpDataEntrega.Enabled = this.chkDataEntrega.Checked && this.cboFuncionario.Enabled;
            this.dtpDataEntrega = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(814, 26), Size = new Size(110, 23), Enabled = false };

            AddLbl(this.pnlCab, "Cliente:", 14, 58);
            this.cboCliente = new ComboBox { Location = new Point(14, 76), Size = new Size(396, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLbl(this.pnlCab, "Endereço da Obra:", 420, 58);
            this.txtEndObra = new TextBox { Location = new Point(420, 76), Size = new Size(504, 23), MaxLength = 100 };
            AddLbl(this.pnlCab, "Observações:", 14, 106);
            this.txtObs = new TextBox { Location = new Point(14, 124), Size = new Size(910, 34), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.pnlCab.Controls.AddRange(new Control[]
            {
                this.txtCodigo, this.cboFuncionario, this.cboProposta, this.dtpData,
                this.chkDataEntrega, this.dtpDataEntrega, this.cboCliente, this.txtEndObra, this.txtObs
            });

            this.grpItens = new GroupBox { Text = "FERRAMENTAS DISPONIBILIZADAS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlAdd = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlAdd, "Ferramenta:", 10, 6);
            this.cboFerramenta = new ComboBox { Location = new Point(10, 24), Size = new Size(310, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAdd, "QDE:", 328, 6);
            this.txtQde = new TextBox { Location = new Point(328, 24), Size = new Size(68, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAdd, "Data Limite:", 404, 6);
            this.dtpDataLimite = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(404, 24), Size = new Size(104, 23), Font = new Font("Segoe UI", 8.5F) };
            this.btnAddItem = CriarBotao("+ Incluir", 516, 21, 82, 28, this.BtnAddItem_Click);
            this.btnRemItem = CriarBotao("- Excluir", 604, 21, 82, 28, this.BtnRemItem_Click);
            this.btnCadFerra = CriarBotao("Cad. Ferram.", 692, 21, 102, 28, this.BtnCadFerra_Click);
            this.chkBaixarEstoque = new CheckBox { Text = "Baixar Estoque ao Salvar", Checked = true, AutoSize = true, Location = new Point(802, 26), ForeColor = Color.DarkRed, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.pnlAdd.Controls.AddRange(new Control[]
            {
                this.cboFerramenta, this.txtQde, this.dtpDataLimite,
                this.btnAddItem, this.btnRemItem, this.btnCadFerra, this.chkBaixarEstoque
            });

            this.dgvItens = CriarGrid();
            this.grpItens.Controls.AddRange(new Control[] { this.dgvItens, this.pnlAdd });
            this.tabDados.Controls.AddRange(new Control[] { this.grpItens, this.pnlCab });

            // Aba Obs. dos Termos
            this.tabTermos = new TabPage("Obs. dos Termos") { BackColor = Color.White, Padding = new Padding(14) };
            AddLbl(this.tabTermos, "OBS. da E.P.I (NR-6 / P.P.R.A.):", 14, 14);
            this.txtTermoEpi = new TextBox { Location = new Point(14, 34), Size = new Size(960, 210), Multiline = true, ScrollBars = ScrollBars.Vertical };
            AddLbl(this.tabTermos, "OBS. para Encarregado de Obra (Equipamentos):", 14, 260);
            this.txtTermoEncarregado = new TextBox { Location = new Point(14, 280), Size = new Size(960, 210), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabTermos.Controls.AddRange(new Control[] { this.txtTermoEpi, this.txtTermoEncarregado });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados, this.tabTermos });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1040, 670);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmFerramentaFunc_KeyDown;
            this.Load += this.FrmFerramentaFunc_Load;
            this.Name = "FrmFerramentaFunc";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Ferramenta para Funcionário — Tecnocril";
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
