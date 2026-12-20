using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Industria
{
    partial class FrmFormulacao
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
        private Button btnPrimeiro;
        private Button btnAnterior;
        private Button btnProximo;
        private Button btnUltimo;
        private Button btnSair;
        private Label lblStatus;
        private TabControl tabMain;

        // Aba Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqProd;
        private TextBox txtPesqTraco;
        private TextBox txtPesqAmostra;
        private TextBox txtPesqTipo;
        private DataGridView dgvPesquisa;

        // Aba Dados da Formulação
        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private TextBox txtElaborada;
        private ComboBox cboAmostra;
        private TextBox txtTraco;
        private TextBox txtDescricao;
        private ComboBox cboTipo;
        private TextBox txtCustoKg;
        private Button btnCalcCusto;
        private TextBox txtObs;

        private GroupBox grpItens;
        private Panel pnlAddMp;
        private ComboBox cboMateriaPrima;
        private TextBox txtQdeMp;
        private Button btnAddMp;
        private Button btnRemMp;
        private Button btnCadMp;
        private DataGridView dgvItens;

        // Aba Pesquisa Avançada
        private TabPage tabAvancada;
        private Panel pnlFiltrosAv;
        private TextBox txtAvTermo;
        private Button btnAvBuscar;
        private ListBox lstAvResultados;
        private DataGridView dgvAvancada;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "FORMULAÇÃO DE PRODUTOS E CORES (FICHA TÉCNICA)", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 82, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 96, 7, 70, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar [F5]", 170, 7, 86, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 260, 7, 94, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 358, 7, 86, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 448, 7, 74, 32, this.BtnLocalizar_Click);
            this.btnPrimeiro = CriarBotao("|<", 528, 7, 36, 32, this.BtnPrimeiro_Click);
            this.btnAnterior = CriarBotao("<", 568, 7, 36, 32, this.BtnAnterior_Click);
            this.btnProximo = CriarBotao(">", 608, 7, 36, 32, this.BtnProximo_Click);
            this.btnUltimo = CriarBotao(">|", 648, 7, 36, 32, this.BtnUltimo_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 690, 7, 76, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(776, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir,
                this.btnLocalizar, this.btnPrimeiro, this.btnAnterior, this.btnProximo, this.btnUltimo, this.btnSair, this.lblStatus
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba Pesquisa (inicial)
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Produto / Cor:", 12, 8);
            this.txtPesqProd = new TextBox { Location = new Point(12, 26), Size = new Size(320, 23) };
            this.txtPesqProd.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Traço:", 344, 8);
            this.txtPesqTraco = new TextBox { Location = new Point(344, 26), Size = new Size(100, 23) };
            this.txtPesqTraco.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Amostra (S/N):", 456, 8);
            this.txtPesqAmostra = new TextBox { Location = new Point(456, 26), Size = new Size(90, 23), MaxLength = 1 };
            this.txtPesqAmostra.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Produto ou Cor (P/C):", 558, 8);
            this.txtPesqTipo = new TextBox { Location = new Point(558, 26), Size = new Size(110, 23), MaxLength = 1 };
            this.txtPesqTipo.TextChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqProd, this.txtPesqTraco, this.txtPesqAmostra, this.txtPesqTipo });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Aba Dados da Formulação
            this.tabDados = new TabPage("Dados da Formulação");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 166, BackColor = Color.White };
            AddLbl(this.pnlCab, "Código:", 14, 10);
            this.txtCodigo = new TextBox { Location = new Point(14, 28), Size = new Size(80, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlCab, "Elaborada Por:", 104, 10);
            this.txtElaborada = new TextBox { Location = new Point(104, 28), Size = new Size(210, 23), MaxLength = 20 };
            AddLbl(this.pnlCab, "Amostra:", 324, 10);
            this.cboAmostra = new ComboBox { Location = new Point(324, 28), Size = new Size(76, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboAmostra.Items.AddRange(new object[] { "N", "S" });
            AddLbl(this.pnlCab, "Traço (Kg):", 410, 10);
            this.txtTraco = new TextBox { Location = new Point(410, 28), Size = new Size(105, 23), TextAlign = HorizontalAlignment.Right };
            this.txtTraco.Leave += this.TxtTraco_Leave;
            AddLbl(this.pnlCab, "Tipo (P=Produto / C=Cor):", 525, 10);
            this.cboTipo = new ComboBox { Location = new Point(525, 28), Size = new Size(135, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboTipo.Items.AddRange(new object[] { "P - Produto", "C - Cor" });
            AddLbl(this.pnlCab, "Custo por Kg (R$):", 670, 10);
            this.txtCustoKg = new TextBox { Location = new Point(670, 28), Size = new Size(115, 23), ReadOnly = true, TextAlign = HorizontalAlignment.Right, BackColor = Color.FromArgb(239, 246, 255), ForeColor = Color.Navy, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnCalcCusto = CriarBotao("Atualizar Custo", 792, 25, 130, 28, this.BtnCalcCusto_Click);

            AddLbl(this.pnlCab, "Nome do Produto / Cor:", 14, 60);
            this.txtDescricao = new TextBox { Location = new Point(14, 78), Size = new Size(500, 23), MaxLength = 100 };
            AddLbl(this.pnlCab, "Observações:", 525, 60);
            this.txtObs = new TextBox { Location = new Point(525, 78), Size = new Size(440, 74), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.pnlCab.Controls.AddRange(new Control[]
            {
                this.txtCodigo, this.txtElaborada, this.cboAmostra, this.txtTraco,
                this.cboTipo, this.txtCustoKg, this.btnCalcCusto, this.txtDescricao, this.txtObs
            });

            this.grpItens = new GroupBox { Text = "MATÉRIAS-PRIMAS DA FORMULAÇÃO (COMPOSIÇÃO DO TRAÇO)", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlAddMp = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlAddMp, "Matéria-Prima:", 10, 6);
            this.cboMateriaPrima = new ComboBox { Location = new Point(10, 24), Size = new Size(370, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            AddLbl(this.pnlAddMp, "Quantidade:", 390, 6);
            this.txtQdeMp = new TextBox { Location = new Point(390, 24), Size = new Size(105, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 8.5F) };
            this.btnAddMp = CriarBotao("+ Incluir MP", 505, 21, 108, 28, this.BtnAddMp_Click);
            this.btnRemMp = CriarBotao("- Excluir MP", 619, 21, 108, 28, this.BtnRemMp_Click);
            this.btnCadMp = CriarBotao("Cadastrar Matéria-Prima", 733, 21, 175, 28, this.BtnCadMp_Click);
            this.pnlAddMp.Controls.AddRange(new Control[] { this.cboMateriaPrima, this.txtQdeMp, this.btnAddMp, this.btnRemMp, this.btnCadMp });

            this.dgvItens = CriarGrid();
            this.grpItens.Controls.AddRange(new Control[] { this.dgvItens, this.pnlAddMp });
            this.tabDados.Controls.AddRange(new Control[] { this.grpItens, this.pnlCab });

            // Aba Pesquisa Avançada
            this.tabAvancada = new TabPage("Pesquisa Avançada");
            this.pnlFiltrosAv = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltrosAv, "Parte do Nome do Produto / Cor:", 12, 8);
            this.txtAvTermo = new TextBox { Location = new Point(12, 26), Size = new Size(360, 23) };
            this.txtAvTermo.KeyDown += this.TxtAvTermo_KeyDown;
            this.btnAvBuscar = CriarBotao("Pesquisar", 382, 23, 100, 28, this.BtnAvBuscar_Click);
            this.pnlFiltrosAv.Controls.AddRange(new Control[] { this.txtAvTermo, this.btnAvBuscar });

            this.lstAvResultados = new ListBox { Dock = DockStyle.Left, Width = 310, Sorted = true };
            this.lstAvResultados.DoubleClick += this.LstAvResultados_DoubleClick;
            this.dgvAvancada = CriarGrid();
            this.dgvAvancada.CellDoubleClick += this.DgvAvancada_CellDoubleClick;
            this.tabAvancada.Controls.AddRange(new Control[] { this.dgvAvancada, this.lstAvResultados, this.pnlFiltrosAv });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados, this.tabAvancada });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1020, 660);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmFormulacao_KeyDown;
            this.Load += this.FrmFormulacao_Load;
            this.Name = "FrmFormulacao";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Formulação de Produtos e Cores — Tecnocril";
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
