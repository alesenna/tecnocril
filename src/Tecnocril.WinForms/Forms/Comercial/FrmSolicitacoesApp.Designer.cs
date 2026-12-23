using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmSolicitacoesApp
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlFiltros;
        private Label lblSt;
        private ComboBox cboStatus;
        private Label lblBusca;
        private TextBox txtBusca;
        private Button btnPesquisar;
        private Button btnFechar;

        private SplitContainer splitMain;
        private DataGridView dgvSolicitacoes;

        private Panel pnlDireita;
        private Panel pnlKpis;
        private Label lblKpiM2;
        private Label lblKpiCustoMp;
        private Label lblKpiCustoTotal;
        private Label lblKpiVendaTabela;
        private Label lblKpiVendaMargem;
        private Label lblKpiLucro;

        private GroupBox grpParams;
        private NumericUpDown numDiaria;
        private NumericUpDown numEncargos;
        private NumericUpDown numExtras;
        private NumericUpDown numMargem;
        private ComboBox cboVendedor;
        private CheckBox chkUsarMargem;
        private Button btnRecalcular;
        private Button btnMarcarOrcada;
        private Button btnGerarProposta;

        private TabControl tabDet;
        private TabPage tabProdutos;
        private TabPage tabMp;
        private TabPage tabMemorial;
        private DataGridView dgvProdutosCusto;
        private DataGridView dgvMateriasPrimas;
        private DataGridView dgvMemorial;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.FromArgb(19, 35, 58) };
            this.lblTitulo = new Label { Text = "MEDIÇÕES DE CLIENTES (APP PLAY STORE) — CÁLCULO DE CUSTO & FORMULAÇÃO", Font = new Font("Segoe UI", 12.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 10) };
            this.lblSubtitulo = new Label { Text = "Analise medições enviadas por clientes, exploda custos de matérias-primas pela formulação cadastrada e gere a Proposta oficial em 1 clique", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(186, 205, 228), AutoSize = true, Location = new Point(18, 36) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.lblSt = new Label { Text = "Status:", Location = new Point(14, 14), AutoSize = true };
            this.cboStatus = new ComboBox { Location = new Point(62, 10), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboStatus.Items.AddRange(new object[] { "TODAS", "ENVIADA", "ORCADA", "PROPOSTA_GERADA", "RASCUNHO" });
            this.cboStatus.SelectedIndex = 0;

            this.lblBusca = new Label { Text = "Buscar (Cliente / Obra / Cidade):", Location = new Point(236, 14), AutoSize = true };
            this.txtBusca = new TextBox { Location = new Point(422, 10), Width = 280 };
            this.btnPesquisar = new Button { Text = "Atualizar / Pesquisar", Location = new Point(712, 8), Size = new Size(156, 28), BackColor = Color.FromArgb(29, 78, 216), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnPesquisar.Click += this.BtnPesquisar_Click;
            this.btnFechar = new Button { Text = "Fechar [Esc]", Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(1120, 8), Size = new Size(110, 28), FlatStyle = FlatStyle.Flat };
            this.btnFechar.Click += (s, e) => this.Close();
            this.pnlFiltros.Controls.AddRange(new Control[] { this.lblSt, this.cboStatus, this.lblBusca, this.txtBusca, this.btnPesquisar, this.btnFechar });

            this.splitMain = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 420 };

            this.dgvSolicitacoes = CriarGrid();
            this.dgvSolicitacoes.SelectionChanged += this.DgvSolicitacoes_SelectionChanged;
            this.splitMain.Panel1.Controls.Add(this.dgvSolicitacoes);

            this.pnlDireita = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };

            // KPIs
            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };
            this.lblKpiM2 = CriarKpi("ÁREA / PESO", 6, Color.FromArgb(30, 58, 138));
            this.lblKpiCustoMp = CriarKpi("CUSTO MP (FORM.)", 134, Color.FromArgb(180, 83, 9));
            this.lblKpiCustoTotal = CriarKpi("CUSTO TOTAL OBRA", 262, Color.FromArgb(153, 27, 27));
            this.lblKpiVendaTabela = CriarKpi("VENDA (TABELA)", 390, Color.FromArgb(15, 118, 110));
            this.lblKpiVendaMargem = CriarKpi("VENDA (MARGEM)", 518, Color.FromArgb(22, 101, 52));
            this.lblKpiLucro = CriarKpi("LUCRO / MARGEM", 646, Color.FromArgb(15, 23, 42));
            this.pnlKpis.Controls.AddRange(new Control[] { this.lblKpiM2, this.lblKpiCustoMp, this.lblKpiCustoTotal, this.lblKpiVendaTabela, this.lblKpiVendaMargem, this.lblKpiLucro });

            // Parâmetros de Custo + Ações
            this.grpParams = new GroupBox { Text = "Parâmetros de Custo (Mão de Obra / Encargos / Margem) & Geração de Proposta", Dock = DockStyle.Top, Height = 104, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            var l1 = new Label { Text = "Diária MO (R$):", Location = new Point(10, 22), AutoSize = true, Font = new Font("Segoe UI", 8F) };
            this.numDiaria = new NumericUpDown { Location = new Point(10, 40), Width = 92, DecimalPlaces = 2, Maximum = 5000, Value = 180 };
            var l2 = new Label { Text = "Encargos (%):", Location = new Point(112, 22), AutoSize = true, Font = new Font("Segoe UI", 8F) };
            this.numEncargos = new NumericUpDown { Location = new Point(112, 40), Width = 78, DecimalPlaces = 1, Maximum = 300, Value = 70 };
            var l3 = new Label { Text = "Desp. Extras (%):", Location = new Point(200, 22), AutoSize = true, Font = new Font("Segoe UI", 8F) };
            this.numExtras = new NumericUpDown { Location = new Point(200, 40), Width = 84, DecimalPlaces = 1, Maximum = 200, Value = 10 };
            var l4 = new Label { Text = "Margem Alvo (%):", Location = new Point(294, 22), AutoSize = true, Font = new Font("Segoe UI", 8F) };
            this.numMargem = new NumericUpDown { Location = new Point(294, 40), Width = 82, DecimalPlaces = 1, Maximum = 85, Value = 35 };

            var l5 = new Label { Text = "Vendedor p/ Proposta:", Location = new Point(388, 22), AutoSize = true, Font = new Font("Segoe UI", 8F) };
            this.cboVendedor = new ComboBox { Location = new Point(388, 40), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            this.chkUsarMargem = new CheckBox { Text = "Usar preço pela Margem Alvo (senão usa Tabela)", Location = new Point(388, 70), AutoSize = true, Font = new Font("Segoe UI", 8F) };

            this.btnRecalcular = new Button { Text = "Recalcular Custo", Location = new Point(10, 68), Size = new Size(134, 28), BackColor = Color.FromArgb(30, 64, 175), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            this.btnRecalcular.Click += this.BtnRecalcular_Click;

            this.btnMarcarOrcada = new Button { Text = "Salvar Análise (Orçada)", Location = new Point(152, 68), Size = new Size(166, 28), BackColor = Color.FromArgb(180, 83, 9), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            this.btnMarcarOrcada.Click += this.BtnMarcarOrcada_Click;

            this.btnGerarProposta = new Button { Text = "Gerar Proposta Oficial", Location = new Point(590, 34), Size = new Size(184, 56), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnGerarProposta.Click += this.BtnGerarProposta_Click;

            this.grpParams.Controls.AddRange(new Control[]
            {
                l1, this.numDiaria, l2, this.numEncargos, l3, this.numExtras, l4, this.numMargem,
                l5, this.cboVendedor, this.chkUsarMargem, this.btnRecalcular, this.btnMarcarOrcada, this.btnGerarProposta
            });

            // Abas de detalhamento
            this.tabDet = new TabControl { Dock = DockStyle.Fill };
            this.tabProdutos = new TabPage("1. Custo por Produto & Formulação");
            this.tabMp = new TabPage("2. Explosão de Matérias-Primas & Estoque");
            this.tabMemorial = new TabPage("3. Memorial Medido pelo Cliente (Paredes/Vãos)");

            this.dgvProdutosCusto = CriarGrid();
            this.dgvMateriasPrimas = CriarGrid();
            this.dgvMemorial = CriarGrid();

            this.tabProdutos.Controls.Add(this.dgvProdutosCusto);
            this.tabMp.Controls.Add(this.dgvMateriasPrimas);
            this.tabMemorial.Controls.Add(this.dgvMemorial);
            this.tabDet.TabPages.AddRange(new TabPage[] { this.tabProdutos, this.tabMp, this.tabMemorial });

            this.pnlDireita.Controls.AddRange(new Control[] { this.tabDet, this.grpParams, this.pnlKpis });
            this.splitMain.Panel2.Controls.Add(this.pnlDireita);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1248, 700);
            this.Controls.AddRange(new Control[] { this.splitMain, this.pnlFiltros, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
            this.Load += this.FrmSolicitacoesApp_Load;
            this.Name = "FrmSolicitacoesApp";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Medições de Clientes (App Play Store) — Custo & Proposta — Tecnocril";
        }

        private static Label CriarKpi(string titulo, int x, Color cor)
        {
            return new Label
            {
                Location = new Point(x, 6),
                Size = new Size(122, 52),
                BackColor = cor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = $"{titulo}\n—"
            };
        }

        private static DataGridView CriarGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            };
        }
    }
}
