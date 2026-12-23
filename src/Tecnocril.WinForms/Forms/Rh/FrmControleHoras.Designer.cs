using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Rh
{
    partial class FrmControleHoras
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Panel pnlKpis;
        private Label lblKpiNormVal;
        private Label lblKpiNormSub;
        private Label lblKpiHeVal;
        private Label lblKpiHeSub;
        private Label lblKpiFaltaVal;
        private Label lblKpiFaltaSub;
        private Label lblKpiPendVal;
        private Label lblKpiPendSub;

        private Panel pnlAcoes;
        private Button btnNovo;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnConfirmarSel;
        private Button btnConfirmarLote;
        private Button btnImprimirPonto;
        private Button btnExportarCsv;
        private Button btnSair;

        private TabControl tabMain;

        // Aba 1: Apontamentos
        private TabPage tabApontamentos;
        private Panel pnlFiltros;
        private DateTimePicker dtpDe;
        private DateTimePicker dtpAte;
        private ComboBox cboFunc;
        private TextBox txtObra;
        private ComboBox cboStatus;
        private ComboBox cboTipo;
        private CheckBox chkArquivo;
        private Button btnPesquisar;
        private DataGridView dgvPonto;

        // Aba 2: Resumo por Funcionário
        private TabPage tabResumoFunc;
        private DataGridView dgvResumoFunc;

        // Aba 3: Resumo por Obra / Fornecimento
        private TabPage tabResumoObra;
        private DataGridView dgvResumoObra;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "CONTROLE DE HORAS & APONTAMENTO DE PONTO", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Lançamento de Horas Normais, Horas Extras, Férias e Faltas por Obra/Fornecimento, Liberação em Lote e Totalizadores Exatos (sem perda de minutos)", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.FromArgb(241, 245, 249) };
            var c1 = CriarKpi(10, 295, "HORAS NORMAIS", out this.lblKpiNormVal, out this.lblKpiNormSub, Color.FromArgb(30, 64, 175));
            var c2 = CriarKpi(315, 295, "HORAS EXTRAS (HE)", out this.lblKpiHeVal, out this.lblKpiHeSub, Color.FromArgb(22, 101, 52));
            var c3 = CriarKpi(620, 295, "FALTAS APONTADAS", out this.lblKpiFaltaVal, out this.lblKpiFaltaSub, Color.FromArgb(153, 27, 27));
            var c4 = CriarKpi(925, 295, "PENDENTES DE CONFIRMAÇÃO", out this.lblKpiPendVal, out this.lblKpiPendSub, Color.FromArgb(180, 83, 9));
            this.pnlKpis.Controls.AddRange(new Control[] { c1, c2, c3, c4 });

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            this.btnNovo = CriarBtn("+ Novo Apontamento [F2]", 10, 162, this.BtnNovo_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnEditar = CriarBtn("Editar", 178, 72, this.BtnEditar_Click);
            this.btnExcluir = CriarBtn("Excluir", 256, 72, this.BtnExcluir_Click);
            this.btnConfirmarSel = CriarBtn("Confirmar Selecionado", 336, 152, this.BtnConfirmarSel_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnConfirmarLote = CriarBtn("Confirmar Filtrados (Lote)", 494, 172, this.BtnConfirmarLote_Click, Color.FromArgb(15, 118, 110), Color.White);
            this.btnImprimirPonto = CriarBtn("Relatório de Ponto", 672, 132, this.BtnImprimirPonto_Click);
            this.btnExportarCsv = CriarBtn("Exportar CSV", 810, 100, this.BtnExportarCsv_Click);
            this.btnSair = CriarBtn("Sair [Esc]", 916, 82, (s, e) => Close());
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnEditar, this.btnExcluir, this.btnConfirmarSel,
                this.btnConfirmarLote, this.btnImprimirPonto, this.btnExportarCsv, this.btnSair
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            this.tabApontamentos = new TabPage("1. Apontamentos & Liberação de Ponto");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.FromArgb(248, 250, 252) };
            var l1 = new Label { Text = "Data De:", Location = new Point(10, 6), AutoSize = true };
            this.dtpDe = new DateTimePicker { Location = new Point(10, 24), Width = 104, Format = DateTimePickerFormat.Short };
            var l2 = new Label { Text = "Data Até:", Location = new Point(120, 6), AutoSize = true };
            this.dtpAte = new DateTimePicker { Location = new Point(120, 24), Width = 104, Format = DateTimePickerFormat.Short };
            var l3 = new Label { Text = "Funcionário:", Location = new Point(230, 6), AutoSize = true };
            this.cboFunc = new ComboBox { Location = new Point(230, 24), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            var l4 = new Label { Text = "Cód. Obra / Forn.:", Location = new Point(468, 6), AutoSize = true };
            this.txtObra = new TextBox { Location = new Point(468, 24), Width = 114 };
            var l5 = new Label { Text = "Status:", Location = new Point(590, 6), AutoSize = true };
            this.cboStatus = new ComboBox { Location = new Point(590, 24), Width = 116, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboStatus.Items.AddRange(new object[] { "TODOS", "Confirmado", "Não Conf.", "Erro" });
            this.cboStatus.SelectedIndex = 0;
            var l6 = new Label { Text = "Tipo:", Location = new Point(714, 6), AutoSize = true };
            this.cboTipo = new ComboBox { Location = new Point(714, 24), Width = 104, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboTipo.Items.AddRange(new object[] { "TODOS", "NORMAL", "HE", "FERIAS", "FALTA" });
            this.cboTipo.SelectedIndex = 0;
            this.chkArquivo = new CheckBox { Text = "Arquivo", Location = new Point(826, 26), AutoSize = true };
            this.btnPesquisar = CriarBtn("Pesquisar", 898, 92, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.pnlFiltros.Controls.AddRange(new Control[]
            {
                l1, this.dtpDe, l2, this.dtpAte, l3, this.cboFunc, l4, this.txtObra,
                l5, this.cboStatus, l6, this.cboTipo, this.chkArquivo, this.btnPesquisar
            });

            this.dgvPonto = CriarGrid();
            this.dgvPonto.CellFormatting += this.DgvPonto_CellFormatting;
            this.dgvPonto.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) this.BtnEditar_Click(s, e); };
            this.tabApontamentos.Controls.AddRange(new Control[] { this.dgvPonto, this.pnlFiltros });

            this.tabResumoFunc = new TabPage("2. Resumo por Funcionário");
            this.dgvResumoFunc = CriarGrid();
            this.tabResumoFunc.Controls.Add(this.dgvResumoFunc);

            this.tabResumoObra = new TabPage("3. Resumo por Obra / Fornecimento");
            this.dgvResumoObra = CriarGrid();
            this.tabResumoObra.Controls.Add(this.dgvResumoObra);

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabApontamentos, this.tabResumoFunc, this.tabResumoObra });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1260, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlKpis, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F2) { e.Handled = true; this.BtnNovo_Click(s, e); } };
            this.Load += this.FrmControleHoras_Load;
            this.MinimumSize = new Size(1120, 640);
            this.Name = "FrmControleHoras";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Controle de Horas e Ponto — Tecnocril";
            this.WindowState = FormWindowState.Maximized;
        }

        private static Panel CriarKpi(int x, int w, string tit, out Label lblVal, out Label lblSub, Color cor)
        {
            var p = new Panel { Location = new Point(x, 6), Size = new Size(w, 64), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = cor };
            var lt = new Label { Text = tit, Location = new Point(10, 4), Size = new Size(w - 14, 15), Font = new Font("Segoe UI", 7.6F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            lblVal = new Label { Text = "0,00 h", Location = new Point(10, 20), Size = new Size(w - 14, 23), Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = cor };
            lblSub = new Label { Text = "-", Location = new Point(10, 44), Size = new Size(w - 14, 16), Font = new Font("Segoe UI", 7.6F), ForeColor = Color.FromArgb(100, 116, 139) };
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
