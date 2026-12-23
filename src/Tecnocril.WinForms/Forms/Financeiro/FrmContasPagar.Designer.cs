using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    partial class FrmContasPagar
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Panel pnlKpis;
        private Label lblKpiAbertoVal;
        private Label lblKpiAbertoSub;
        private Label lblKpiVencVal;
        private Label lblKpiVencSub;
        private Label lblKpiPagoVal;
        private Label lblKpiPagoSub;
        private Label lblKpiFixaVal;
        private Label lblKpiFixaSub;

        private Panel pnlAcoes;
        private Button btnNovo;
        private Button btnEditar;
        private Button btnPagar;
        private Button btnEstornar;
        private Button btnCancelarTitulo;
        private Button btnImprimirRel;
        private Button btnExportarCsv;
        private Button btnSair;

        private TabControl tabMain;

        // Aba 1: Contas a Pagar
        private TabPage tabContas;
        private Panel pnlFiltros;
        private DateTimePicker dtpVencDe;
        private DateTimePicker dtpVencAte;
        private DateTimePicker dtpPgtoDe;
        private DateTimePicker dtpPgtoAte;
        private ComboBox cboStatus;
        private ComboBox cboOrigem;
        private TextBox txtFornecedor;
        private TextBox txtDup;
        private TextBox txtForma;
        private Button btnPesquisar;
        private Button btnLimpar;
        private DataGridView dgvContas;

        // Aba 2: Despesas Fixas Mensais
        private TabPage tabDespFixas;
        private Panel pnlFixasFiltros;
        private TextBox txtFixaMes;
        private ComboBox cboFixaStatus;
        private TextBox txtFixaDesc;
        private Button btnFixaPesq;
        private Button btnFixaNova;
        private Button btnFixaEditar;
        private Button btnFixaQuitar;
        private Button btnFixaLancarPagar;
        private Button btnFixaGerarProxMes;
        private Button btnFixaExcluir;
        private DataGridView dgvFixas;

        // Aba 3: Resumo por Fornecedor
        private TabPage tabResumoForn;
        private DataGridView dgvResumoForn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "CONTAS A PAGAR & DESPESAS FIXAS", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Duplicatas de fornecedores, pagamentos parciais/totais com integração automática ao Fluxo de Caixa, estorno seguro e despesas fixas recorrentes", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            // KPIs
            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.FromArgb(241, 245, 249) };
            var c1 = CriarKpi(10, 295, "A PAGAR (EM ABERTO)", out this.lblKpiAbertoVal, out this.lblKpiAbertoSub, Color.FromArgb(30, 64, 175));
            var c2 = CriarKpi(315, 295, "ATRASADAS / VENCIDAS", out this.lblKpiVencVal, out this.lblKpiVencSub, Color.FromArgb(153, 27, 27));
            var c3 = CriarKpi(620, 295, "PAGO NO FILTRO", out this.lblKpiPagoVal, out this.lblKpiPagoSub, Color.FromArgb(22, 101, 52));
            var c4 = CriarKpi(925, 295, "DESPESAS FIXAS EM ABERTO", out this.lblKpiFixaVal, out this.lblKpiFixaSub, Color.FromArgb(180, 83, 9));
            this.pnlKpis.Controls.AddRange(new Control[] { c1, c2, c3, c4 });

            // Barra de Ações
            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            this.btnNovo = CriarBtn("+ Nova Conta / Parcelar [F2]", 10, 174, this.BtnNovo_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnEditar = CriarBtn("Editar Conta", 190, 96, this.BtnEditar_Click);
            this.btnPagar = CriarBtn("Pagar / Baixar [F6]", 292, 138, this.BtnPagar_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnEstornar = CriarBtn("Estornar Pgto", 436, 106, this.BtnEstornar_Click, Color.FromArgb(180, 83, 9), Color.White);
            this.btnCancelarTitulo = CriarBtn("Cancelar Conta", 548, 110, this.BtnCancelarTitulo_Click);
            this.btnImprimirRel = CriarBtn("Rel. Contas a Pagar", 664, 136, this.BtnImprimirRel_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnExportarCsv = CriarBtn("Exportar CSV", 806, 100, this.BtnExportarCsv_Click);
            this.btnSair = CriarBtn("Sair [Esc]", 912, 82, (s, e) => Close());
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnEditar, this.btnPagar, this.btnEstornar, this.btnCancelarTitulo,
                this.btnImprimirRel, this.btnExportarCsv, this.btnSair
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Contas a Pagar
            this.tabContas = new TabPage("1. Contas a Pagar (Duplicatas / Boletos)");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(248, 250, 252) };

            var l1 = new Label { Text = "Venc. De:", Location = new Point(10, 6), AutoSize = true };
            this.dtpVencDe = new DateTimePicker { Location = new Point(10, 24), Width = 104, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            var l2 = new Label { Text = "Venc. Até:", Location = new Point(120, 6), AutoSize = true };
            this.dtpVencAte = new DateTimePicker { Location = new Point(120, 24), Width = 104, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

            var l3 = new Label { Text = "Pgto De:", Location = new Point(230, 6), AutoSize = true };
            this.dtpPgtoDe = new DateTimePicker { Location = new Point(230, 24), Width = 104, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            var l4 = new Label { Text = "Pgto Até:", Location = new Point(340, 6), AutoSize = true };
            this.dtpPgtoAte = new DateTimePicker { Location = new Point(340, 24), Width = 104, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

            var l5 = new Label { Text = "Situação:", Location = new Point(450, 6), AutoSize = true };
            this.cboStatus = new ComboBox { Location = new Point(450, 24), Width = 114, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboStatus.Items.AddRange(new object[] { "A - Em Aberto", "VENCIDOS", "P - Pago", "C - Cancelado", "TODOS" });
            this.cboStatus.SelectedIndex = 0;

            var lOri = new Label { Text = "Origem:", Location = new Point(570, 6), AutoSize = true };
            this.cboOrigem = new ComboBox { Location = new Point(570, 24), Width = 108, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboOrigem.Items.AddRange(new object[] { "TODAS", "FORNECEDORES", "FIXAS (FIXA)" });
            this.cboOrigem.SelectedIndex = 0;

            var l6 = new Label { Text = "Fornecedor / Obs:", Location = new Point(684, 6), AutoSize = true };
            this.txtFornecedor = new TextBox { Location = new Point(684, 24), Width = 166 };

            var l7 = new Label { Text = "Doc / Dup:", Location = new Point(856, 6), AutoSize = true };
            this.txtDup = new TextBox { Location = new Point(856, 24), Width = 86 };

            var l8 = new Label { Text = "Forma Pgto:", Location = new Point(948, 6), AutoSize = true };
            this.txtForma = new TextBox { Location = new Point(948, 24), Width = 86 };

            this.btnPesquisar = CriarBtn("Pesquisar", 1042, 86, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.btnLimpar = CriarBtn("Limpar", 1134, 68, this.BtnLimpar_Click);
            this.btnLimpar.Top = 20;

            this.pnlFiltros.Controls.AddRange(new Control[]
            {
                l1, this.dtpVencDe, l2, this.dtpVencAte, l3, this.dtpPgtoDe, l4, this.dtpPgtoAte,
                l5, this.cboStatus, lOri, this.cboOrigem, l6, this.txtFornecedor, l7, this.txtDup, l8, this.txtForma,
                this.btnPesquisar, this.btnLimpar
            });

            this.dgvContas = CriarGrid();
            this.dgvContas.CellFormatting += this.DgvContas_CellFormatting;
            this.dgvContas.CellDoubleClick += this.DgvContas_CellDoubleClick;
            this.tabContas.Controls.AddRange(new Control[] { this.dgvContas, this.pnlFiltros });

            // Aba 2: Despesas Fixas Mensais
            this.tabDespFixas = new TabPage("2. Despesas Fixas Mensais (Recorrentes)");
            this.pnlFixasFiltros = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(248, 250, 252) };

            var lf1 = new Label { Text = "Mês (MM/AAAA):", Location = new Point(10, 6), AutoSize = true };
            this.txtFixaMes = new TextBox { Location = new Point(10, 24), Width = 86 };

            var lf2 = new Label { Text = "Status:", Location = new Point(102, 6), AutoSize = true };
            this.cboFixaStatus = new ComboBox { Location = new Point(102, 24), Width = 96, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboFixaStatus.Items.AddRange(new object[] { "TODAS", "A - Aberta", "P - Paga" });
            this.cboFixaStatus.SelectedIndex = 0;

            var lf3 = new Label { Text = "Descrição:", Location = new Point(204, 6), AutoSize = true };
            this.txtFixaDesc = new TextBox { Location = new Point(204, 24), Width = 170 };

            this.btnFixaPesq = CriarBtn("Filtrar", 380, 68, this.BtnFixaPesq_Click);
            this.btnFixaPesq.Top = 20;
            this.btnFixaNova = CriarBtn("+ Nova Despesa", 454, 114, this.BtnFixaNova_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnFixaNova.Top = 20;
            this.btnFixaEditar = CriarBtn("Editar", 574, 64, this.BtnFixaEditar_Click);
            this.btnFixaEditar.Top = 20;
            this.btnFixaQuitar = CriarBtn("Quitar Despesa", 644, 112, this.BtnFixaQuitar_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnFixaQuitar.Top = 20;
            this.btnFixaLancarPagar = CriarBtn("Enviar p/ Pagar", 762, 116, this.BtnFixaLancarPagar_Click);
            this.btnFixaLancarPagar.Top = 20;
            this.btnFixaGerarProxMes = CriarBtn("Replicar Próx. Mês", 884, 134, this.BtnFixaGerarProxMes_Click, Color.FromArgb(180, 83, 9), Color.White);
            this.btnFixaGerarProxMes.Top = 20;
            this.btnFixaExcluir = CriarBtn("Excluir", 1024, 72, this.BtnFixaExcluir_Click);
            this.btnFixaExcluir.Top = 20;

            this.pnlFixasFiltros.Controls.AddRange(new Control[]
            {
                lf1, this.txtFixaMes, lf2, this.cboFixaStatus, lf3, this.txtFixaDesc,
                this.btnFixaPesq, this.btnFixaNova, this.btnFixaEditar, this.btnFixaQuitar,
                this.btnFixaLancarPagar, this.btnFixaGerarProxMes, this.btnFixaExcluir
            });

            this.dgvFixas = CriarGrid();
            this.dgvFixas.CellFormatting += this.DgvFixas_CellFormatting;
            this.tabDespFixas.Controls.AddRange(new Control[] { this.dgvFixas, this.pnlFixasFiltros });

            // Aba 3: Resumo por Fornecedor
            this.tabResumoForn = new TabPage("3. Resumo por Fornecedor");
            this.dgvResumoForn = CriarGrid();
            this.tabResumoForn.Controls.Add(this.dgvResumoForn);

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabContas, this.tabDespFixas, this.tabResumoForn });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1260, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlKpis, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmContasPagar_KeyDown;
            this.Load += this.FrmContasPagar_Load;
            this.MinimumSize = new Size(1160, 640);
            this.Name = "FrmContasPagar";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Contas a Pagar e Despesas Fixas — Tecnocril";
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
