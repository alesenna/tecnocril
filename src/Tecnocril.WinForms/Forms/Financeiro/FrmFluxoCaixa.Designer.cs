using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    partial class FrmFluxoCaixa
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Panel pnlKpis;
        private Label lblKpiAntVal;
        private Label lblKpiAntSub;
        private Label lblKpiEntVal;
        private Label lblKpiEntSub;
        private Label lblKpiSaiVal;
        private Label lblKpiSaiSub;
        private Label lblKpiFimVal;
        private Label lblKpiFimSub;

        private Panel pnlAcoes;
        private Button btnNovaEntrada;
        private Button btnNovaSaida;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnFecharCaixaDia;
        private Button btnImprimirExtrato;
        private Button btnExportarCsv;
        private Button btnSair;

        private TabControl tabMain;

        // Aba 1: Movimentação Diária
        private TabPage tabMovimento;
        private Panel pnlFiltros;
        private DateTimePicker dtpDe;
        private DateTimePicker dtpAte;
        private ComboBox cboTipo;
        private TextBox txtDesc;
        private Button btnPesquisar;
        private DataGridView dgvMovimentos;

        // Aba 2: Projeção Financeira (30 / 60 / 90 dias)
        private TabPage tabProjecao;
        private Panel pnlProjFiltros;
        private ComboBox cboHorizonte;
        private Button btnAtualizarProj;
        private Label lblResumoProj;
        private SplitContainer splProj;
        private Chart chartProjecao;
        private DataGridView dgvProjecao;

        // Aba 3: Fechamentos Diários
        private TabPage tabFechamentos;
        private DataGridView dgvFechamentos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "FLUXO DE CAIXA — MOVIMENTAÇÃO, PROJEÇÃO E FECHAMENTO", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Integrado às baixas de Contas a Receber, Contas a Pagar e Despesas Fixas, com saldo acumulado exato (sem perda de centavos) e projeção futura", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            // KPIs
            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.FromArgb(241, 245, 249) };
            var c1 = CriarKpi(10, 295, "SALDO ANTERIOR AO PERÍODO", out this.lblKpiAntVal, out this.lblKpiAntSub, Color.FromArgb(71, 85, 105));
            var c2 = CriarKpi(315, 295, "ENTRADAS NO PERÍODO", out this.lblKpiEntVal, out this.lblKpiEntSub, Color.FromArgb(22, 101, 52));
            var c3 = CriarKpi(620, 295, "SAÍDAS NO PERÍODO", out this.lblKpiSaiVal, out this.lblKpiSaiSub, Color.FromArgb(153, 27, 27));
            var c4 = CriarKpi(925, 295, "SALDO FINAL DO PERÍODO", out this.lblKpiFimVal, out this.lblKpiFimSub, Color.FromArgb(30, 64, 175));
            this.pnlKpis.Controls.AddRange(new Control[] { c1, c2, c3, c4 });

            // Barra de Ações
            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            this.btnNovaEntrada = CriarBtn("+ Nova Entrada", 10, 122, this.BtnNovaEntrada_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnNovaSaida = CriarBtn("- Nova Saída", 138, 114, this.BtnNovaSaida_Click, Color.FromArgb(153, 27, 27), Color.White);
            this.btnEditar = CriarBtn("Editar", 258, 76, this.BtnEditar_Click);
            this.btnExcluir = CriarBtn("Excluir", 340, 76, this.BtnExcluir_Click);
            this.btnFecharCaixaDia = CriarBtn("Registrar Fechamento do Dia", 424, 186, this.BtnFecharCaixaDia_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnImprimirExtrato = CriarBtn("Imprimir Extrato", 616, 122, this.BtnImprimirExtrato_Click);
            this.btnExportarCsv = CriarBtn("Exportar CSV", 744, 100, this.BtnExportarCsv_Click);
            this.btnSair = CriarBtn("Sair [Esc]", 850, 82, (s, e) => Close());
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovaEntrada, this.btnNovaSaida, this.btnEditar, this.btnExcluir,
                this.btnFecharCaixaDia, this.btnImprimirExtrato, this.btnExportarCsv, this.btnSair
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Movimentação
            this.tabMovimento = new TabPage("1. Movimentação de Caixa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            var l1 = new Label { Text = "Data De:", Location = new Point(10, 6), AutoSize = true };
            this.dtpDe = new DateTimePicker { Location = new Point(10, 24), Width = 110, Format = DateTimePickerFormat.Short };
            var l2 = new Label { Text = "Data Até:", Location = new Point(128, 6), AutoSize = true };
            this.dtpAte = new DateTimePicker { Location = new Point(128, 24), Width = 110, Format = DateTimePickerFormat.Short };
            var l3 = new Label { Text = "Origem / Tipo:", Location = new Point(246, 6), AutoSize = true };
            this.cboTipo = new ComboBox { Location = new Point(246, 24), Width = 148, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboTipo.Items.AddRange(new object[] { "TODOS", "ENTRADAS", "SAIDAS", "DUPREC (Receber)", "DUPPAG (Pagar)", "DESPFIX (Desp. Fixa)", "MANUAL" });
            this.cboTipo.SelectedIndex = 0;
            var l4 = new Label { Text = "Descrição / Histórico:", Location = new Point(402, 6), AutoSize = true };
            this.txtDesc = new TextBox { Location = new Point(402, 24), Width = 280 };
            this.btnPesquisar = CriarBtn("Pesquisar", 690, 96, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.pnlFiltros.Controls.AddRange(new Control[] { l1, this.dtpDe, l2, this.dtpAte, l3, this.cboTipo, l4, this.txtDesc, this.btnPesquisar });

            this.dgvMovimentos = CriarGrid();
            this.dgvMovimentos.CellFormatting += this.DgvMovimentos_CellFormatting;
            this.tabMovimento.Controls.AddRange(new Control[] { this.dgvMovimentos, this.pnlFiltros });

            // Aba 2: Projeção Financeira
            this.tabProjecao = new TabPage("2. Projeção Financeira (Previsto × Realizado)");
            this.pnlProjFiltros = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.White };
            var lp = new Label { Text = "Horizonte de projeção:", Location = new Point(12, 14), AutoSize = true };
            this.cboHorizonte = new ComboBox { Location = new Point(150, 10), Width = 128, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboHorizonte.Items.AddRange(new object[] { "30 dias", "60 dias", "90 dias", "180 dias" });
            this.cboHorizonte.SelectedIndex = 1;
            this.btnAtualizarProj = CriarBtn("Atualizar Projeção", 286, 134, this.BtnAtualizarProj_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnAtualizarProj.Top = 8;
            this.lblResumoProj = new Label { Text = "-", Location = new Point(434, 14), AutoSize = true, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            this.pnlProjFiltros.Controls.AddRange(new Control[] { lp, this.cboHorizonte, this.btnAtualizarProj, this.lblResumoProj });

            this.splProj = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };
            this.chartProjecao = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            var area = new ChartArea("Main") { BackColor = Color.FromArgb(248, 250, 252) };
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            this.chartProjecao.ChartAreas.Add(area);
            this.chartProjecao.Legends.Add(new Legend("Leg") { Docking = Docking.Bottom });
            this.chartProjecao.Titles.Add(new Title("PROJEÇÃO DE ENTRADAS, SAÍDAS E SALDO ACUMULADO", Docking.Top, new Font("Segoe UI", 9.5F, FontStyle.Bold), Color.FromArgb(30, 41, 59)));
            this.dgvProjecao = CriarGrid();
            this.splProj.Panel1.Controls.Add(this.chartProjecao);
            this.splProj.Panel2.Controls.Add(this.dgvProjecao);
            this.tabProjecao.Controls.AddRange(new Control[] { this.splProj, this.pnlProjFiltros });

            // Aba 3: Fechamentos Diários
            this.tabFechamentos = new TabPage("3. Histórico de Fechamentos de Caixa");
            this.dgvFechamentos = CriarGrid();
            this.tabFechamentos.Controls.Add(this.dgvFechamentos);

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabMovimento, this.tabProjecao, this.tabFechamentos });
            this.tabMain.SelectedIndexChanged += this.TabMain_SelectedIndexChanged;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1260, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlKpis, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmFluxoCaixa_Load;
            this.MinimumSize = new Size(1120, 640);
            this.Name = "FrmFluxoCaixa";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Fluxo de Caixa e Projeção — Tecnocril";
            this.WindowState = FormWindowState.Maximized;
        }

        private static Panel CriarKpi(int x, int w, string tit, out Label lblVal, out Label lblSub, Color cor)
        {
            var p = new Panel { Location = new Point(x, 6), Size = new Size(w, 66), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = cor };
            var lt = new Label { Text = tit, Location = new Point(10, 4), Size = new Size(w - 14, 15), Font = new Font("Segoe UI", 7.6F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            lblVal = new Label { Text = "R$ 0,00", Location = new Point(10, 20), Size = new Size(w - 14, 24), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = cor };
            lblSub = new Label { Text = "-", Location = new Point(10, 45), Size = new Size(w - 14, 16), Font = new Font("Segoe UI", 7.8F), ForeColor = Color.FromArgb(100, 116, 139) };
            p.Controls.AddRange(new Control[] { lt, lblVal, lblSub, bar });
            return p;
        }

        private static Button CriarBtn(string txt, int x, int w, System.EventHandler onClick, Color? bg = null, Color? fg = null)
        {
            var b = new Button
            {
                Text = txt,
                Location = new Point(x, 7),
                Size = new Size(w, 29),
                Font = new Font("Segoe UI", 8.3F, FontStyle.Bold),
                BackColor = bg ?? Color.White,
                ForeColor = fg ?? Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            b.Click += onClick;
            return b;
        }

        private static DataGridView CriarGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            };
        }
    }
}
