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

        private Panel pnlSolicitacoes;
        private Splitter splitterHorizontal;
        private DataGridView dgvSolicitacoes;

        private Panel pnlDireita;
        private TableLayoutPanel tblKpis;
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
            this.lblTitulo = new Label { Text = "MEDIÇÕES DE CLIENTES (APP PLAY STORE) — CÁLCULO DE CUSTO & FORMULAÇÃO", UseMnemonic = false, Font = new Font("Segoe UI", 12.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 10) };
            this.lblSubtitulo = new Label { Text = "Analise medições enviadas por clientes, exploda custos de matérias-primas pela formulação cadastrada e gere a Proposta oficial em 1 clique", UseMnemonic = false, Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(186, 205, 228), AutoSize = true, Location = new Point(18, 36) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.lblSt = new Label { Text = "Status:", Location = new Point(14, 14), AutoSize = true };
            this.cboStatus = new ComboBox { Location = new Point(64, 10), Width = 156, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboStatus.Items.AddRange(new object[] { "TODAS", "ENVIADA", "ORCADA", "PROPOSTA_GERADA", "RASCUNHO" });
            this.cboStatus.SelectedIndex = 0;

            this.lblBusca = new Label { Text = "Buscar (Cliente / Obra / Cidade):", Location = new Point(234, 14), AutoSize = true };
            this.txtBusca = new TextBox { Location = new Point(428, 10), Width = 280 };
            this.btnPesquisar = new Button { Text = "Atualizar / Pesquisar", Location = new Point(718, 8), Size = new Size(160, 28), BackColor = Color.FromArgb(29, 78, 216), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnPesquisar.Click += this.BtnPesquisar_Click;
            this.btnFechar = new Button { Text = "Fechar [Esc]", Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(1174, 8), Size = new Size(110, 28), FlatStyle = FlatStyle.Flat };
            this.btnFechar.Click += (s, e) => this.Close();
            this.pnlFiltros.Controls.AddRange(new Control[] { this.lblSt, this.cboStatus, this.lblBusca, this.txtBusca, this.btnPesquisar, this.btnFechar });

            // Layout horizontal blindado contra erros de DPI/minimização (Panel Top + Splitter + Panel Fill)
            this.pnlSolicitacoes = new Panel
            {
                Dock = DockStyle.Top,
                Height = 185,
                Padding = new Padding(8, 6, 8, 4),
                BackColor = Color.White
            };
            this.dgvSolicitacoes = CriarGrid();
            this.dgvSolicitacoes.SelectionChanged += this.DgvSolicitacoes_SelectionChanged;
            this.pnlSolicitacoes.Controls.Add(this.dgvSolicitacoes);

            this.splitterHorizontal = new Splitter
            {
                Dock = DockStyle.Top,
                Height = 6,
                MinExtra = 260,
                MinSize = 90,
                BackColor = Color.FromArgb(203, 213, 225)
            };

            this.pnlDireita = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 6, 8, 8), BackColor = Color.FromArgb(248, 250, 252) };

            // KPIs 100% responsivos com TableLayoutPanel (6 colunas iguais)
            this.tblKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 68,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 4)
            };
            for (int c = 0; c < 6; c++)
                this.tblKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));
            this.tblKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            this.lblKpiM2 = CriarKpi("ÁREA / PESO", Color.FromArgb(30, 58, 138));
            this.lblKpiCustoMp = CriarKpi("CUSTO MP (FORM.)", Color.FromArgb(180, 83, 9));
            this.lblKpiCustoTotal = CriarKpi("CUSTO TOTAL OBRA", Color.FromArgb(153, 27, 27));
            this.lblKpiVendaTabela = CriarKpi("VENDA (TABELA)", Color.FromArgb(15, 118, 110));
            this.lblKpiVendaMargem = CriarKpi("VENDA (MARGEM)", Color.FromArgb(22, 101, 52));
            this.lblKpiLucro = CriarKpi("LUCRO / MARGEM", Color.FromArgb(15, 23, 42));

            this.tblKpis.Controls.Add(this.lblKpiM2, 0, 0);
            this.tblKpis.Controls.Add(this.lblKpiCustoMp, 1, 0);
            this.tblKpis.Controls.Add(this.lblKpiCustoTotal, 2, 0);
            this.tblKpis.Controls.Add(this.lblKpiVendaTabela, 3, 0);
            this.tblKpis.Controls.Add(this.lblKpiVendaMargem, 4, 0);
            this.tblKpis.Controls.Add(this.lblKpiLucro, 5, 0);

            // Parâmetros de Custo + Ações em largura total (sem nunca cortar texto ou sobrepor labels)
            this.grpParams = new GroupBox
            {
                Text = "Parâmetros de Custo (Mão de Obra / Encargos / Margem) e Geração de Proposta",
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            var l1 = new Label { Text = "Diária MO (R$):", Location = new Point(12, 24), AutoSize = true, Font = new Font("Segoe UI", 8.2F) };
            this.numDiaria = new NumericUpDown { Location = new Point(12, 43), Width = 96, DecimalPlaces = 2, Maximum = 5000, Value = 180, Font = new Font("Segoe UI", 8.5F) };

            var l2 = new Label { Text = "Encargos (%):", Location = new Point(120, 24), AutoSize = true, Font = new Font("Segoe UI", 8.2F) };
            this.numEncargos = new NumericUpDown { Location = new Point(120, 43), Width = 84, DecimalPlaces = 1, Maximum = 300, Value = 70, Font = new Font("Segoe UI", 8.5F) };

            var l3 = new Label { Text = "Desp. Extras (%):", Location = new Point(216, 24), AutoSize = true, Font = new Font("Segoe UI", 8.2F) };
            this.numExtras = new NumericUpDown { Location = new Point(216, 43), Width = 92, DecimalPlaces = 1, Maximum = 200, Value = 10, Font = new Font("Segoe UI", 8.5F) };

            var l4 = new Label { Text = "Margem Alvo (%):", Location = new Point(320, 24), AutoSize = true, Font = new Font("Segoe UI", 8.2F) };
            this.numMargem = new NumericUpDown { Location = new Point(320, 43), Width = 92, DecimalPlaces = 1, Maximum = 85, Value = 35, Font = new Font("Segoe UI", 8.5F) };

            var l5 = new Label { Text = "Vendedor p/ Proposta:", Location = new Point(426, 24), AutoSize = true, Font = new Font("Segoe UI", 8.2F) };
            this.cboVendedor = new ComboBox { Location = new Point(426, 43), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 8.5F) };
            this.chkUsarMargem = new CheckBox { Text = "Usar preço pela Margem Alvo (senão usa Tabela)", Location = new Point(426, 70), AutoSize = true, Font = new Font("Segoe UI", 8.2F) };
            this.chkUsarMargem.CheckedChanged += this.BtnRecalcular_Click;

            this.btnRecalcular = new Button { Text = "Recalcular Custo", Location = new Point(654, 34), Size = new Size(140, 44), BackColor = Color.FromArgb(30, 64, 175), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnRecalcular.Click += this.BtnRecalcular_Click;

            this.btnMarcarOrcada = new Button { Text = "Salvar Análise\n(Orçada)", Location = new Point(802, 34), Size = new Size(146, 44), BackColor = Color.FromArgb(180, 83, 9), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnMarcarOrcada.Click += this.BtnMarcarOrcada_Click;

            this.btnGerarProposta = new Button { Text = "Gerar Proposta Oficial", Location = new Point(956, 34), Size = new Size(192, 44), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnGerarProposta.Click += this.BtnGerarProposta_Click;

            this.grpParams.Controls.AddRange(new Control[]
            {
                l1, this.numDiaria, l2, this.numEncargos, l3, this.numExtras, l4, this.numMargem,
                l5, this.cboVendedor, this.chkUsarMargem, this.btnRecalcular, this.btnMarcarOrcada, this.btnGerarProposta
            });

            // Abas de detalhamento
            this.tabDet = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 5) };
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

            this.pnlDireita.Controls.AddRange(new Control[] { this.tabDet, this.grpParams, this.tblKpis });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1300, 740);
            this.MinimumSize = new Size(1060, 620);
            this.WindowState = FormWindowState.Maximized;
            this.Controls.AddRange(new Control[] { this.pnlDireita, this.splitterHorizontal, this.pnlSolicitacoes, this.pnlFiltros, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
            this.Load += this.FrmSolicitacoesApp_Load;
            this.Name = "FrmSolicitacoesApp";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Medições de Clientes (App Play Store) — Custo & Proposta — Tecnocril";
        }

        private static Label CriarKpi(string titulo, Color cor)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 2, 4, 2),
                BackColor = cor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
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
