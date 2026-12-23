using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    partial class FrmContasReceber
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
        private Label lblKpiTotalVal;
        private Label lblKpiTotalSub;

        private Panel pnlAcoes;
        private Button btnNovo;
        private Button btnEditar;
        private Button btnBaixar;
        private Button btnEstornar;
        private Button btnCancelarTitulo;
        private Button btnImprimirDup;
        private Button btnImprimirRel;
        private Button btnExportarCsv;
        private Button btnSair;

        private TabControl tabMain;

        // Aba 1: Títulos a Receber
        private TabPage tabTitulos;
        private Panel pnlFiltros;
        private DateTimePicker dtpVencDe;
        private DateTimePicker dtpVencAte;
        private DateTimePicker dtpPgtoDe;
        private DateTimePicker dtpPgtoAte;
        private ComboBox cboStatus;
        private TextBox txtCliente;
        private TextBox txtDup;
        private TextBox txtLocal;
        private CheckBox chkArquivo;
        private Button btnPesquisar;
        private Button btnLimparFiltros;
        private DataGridView dgvTitulos;

        // Aba 2: Resumo por Cliente (Inadimplência)
        private TabPage tabResumoCliente;
        private DataGridView dgvResumoCliente;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "CONTAS A RECEBER — DUPLICATAS E RECEBIMENTOS", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Gestão de títulos, baixa total ou parcial com juros/desconto, integração automática com Fluxo de Caixa, estorno seguro e análise de inadimplência", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            // KPIs
            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.FromArgb(241, 245, 249) };
            var c1 = CriarKpi(10, 295, "EM ABERTO (A RECEBER)", out this.lblKpiAbertoVal, out this.lblKpiAbertoSub, Color.FromArgb(30, 64, 175));
            var c2 = CriarKpi(315, 295, "VENCIDOS / INADIMPLENTES", out this.lblKpiVencVal, out this.lblKpiVencSub, Color.FromArgb(153, 27, 27));
            var c3 = CriarKpi(620, 295, "RECEBIDO NO FILTRO", out this.lblKpiPagoVal, out this.lblKpiPagoSub, Color.FromArgb(22, 101, 52));
            var c4 = CriarKpi(925, 295, "TOTAL NOMINAL FILTRADO", out this.lblKpiTotalVal, out this.lblKpiTotalSub, Color.FromArgb(71, 85, 105));
            this.pnlKpis.Controls.AddRange(new Control[] { c1, c2, c3, c4 });

            // Barra de Ações
            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            this.btnNovo = CriarBtn("+ Novo / Parcelar [F2]", 10, 148, this.BtnNovo_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnEditar = CriarBtn("Editar Título", 164, 96, this.BtnEditar_Click);
            this.btnBaixar = CriarBtn("Receber / Baixar [F6]", 266, 152, this.BtnBaixar_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnEstornar = CriarBtn("Estornar Baixa", 424, 108, this.BtnEstornar_Click, Color.FromArgb(180, 83, 9), Color.White);
            this.btnCancelarTitulo = CriarBtn("Cancelar Título", 538, 112, this.BtnCancelarTitulo_Click);
            this.btnImprimirDup = CriarBtn("Imp. Duplicata", 656, 106, this.BtnImprimirDup_Click);
            this.btnImprimirRel = CriarBtn("Rel. Contas Receber", 768, 138, this.BtnImprimirRel_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnExportarCsv = CriarBtn("Exportar CSV", 912, 100, this.BtnExportarCsv_Click);
            this.btnSair = CriarBtn("Sair [Esc]", 1018, 82, (s, e) => Close());
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnEditar, this.btnBaixar, this.btnEstornar, this.btnCancelarTitulo,
                this.btnImprimirDup, this.btnImprimirRel, this.btnExportarCsv, this.btnSair
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Títulos
            this.tabTitulos = new TabPage("1. Títulos / Duplicatas a Receber");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(248, 250, 252) };

            var l1 = new Label { Text = "Venc. De:", Location = new Point(10, 6), AutoSize = true };
            this.dtpVencDe = new DateTimePicker { Location = new Point(10, 24), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            var l2 = new Label { Text = "Venc. Até:", Location = new Point(124, 6), AutoSize = true };
            this.dtpVencAte = new DateTimePicker { Location = new Point(124, 24), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

            var l3 = new Label { Text = "Pgto De:", Location = new Point(238, 6), AutoSize = true };
            this.dtpPgtoDe = new DateTimePicker { Location = new Point(238, 24), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            var l4 = new Label { Text = "Pgto Até:", Location = new Point(352, 6), AutoSize = true };
            this.dtpPgtoAte = new DateTimePicker { Location = new Point(352, 24), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

            var l5 = new Label { Text = "Situação:", Location = new Point(466, 6), AutoSize = true };
            this.cboStatus = new ComboBox { Location = new Point(466, 24), Width = 122, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboStatus.Items.AddRange(new object[] { "A - Em Aberto", "VENCIDOS", "P - Pago", "C - Cancelado", "TODOS" });
            this.cboStatus.SelectedIndex = 0;

            var l6 = new Label { Text = "Cliente / Obs:", Location = new Point(594, 6), AutoSize = true };
            this.txtCliente = new TextBox { Location = new Point(594, 24), Width = 180 };

            var l7 = new Label { Text = "Duplicata / Fat:", Location = new Point(780, 6), AutoSize = true };
            this.txtDup = new TextBox { Location = new Point(780, 24), Width = 96 };

            var l8 = new Label { Text = "Portador:", Location = new Point(882, 6), AutoSize = true };
            this.txtLocal = new TextBox { Location = new Point(882, 24), Width = 86 };

            this.chkArquivo = new CheckBox { Text = "Arquivo", Location = new Point(974, 26), AutoSize = true };

            this.btnPesquisar = CriarBtn("Pesquisar", 1046, 86, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.btnLimparFiltros = CriarBtn("Limpar", 1138, 66, this.BtnLimparFiltros_Click);
            this.btnLimparFiltros.Top = 20;

            this.pnlFiltros.Controls.AddRange(new Control[]
            {
                l1, this.dtpVencDe, l2, this.dtpVencAte, l3, this.dtpPgtoDe, l4, this.dtpPgtoAte,
                l5, this.cboStatus, l6, this.txtCliente, l7, this.txtDup, l8, this.txtLocal,
                this.chkArquivo, this.btnPesquisar, this.btnLimparFiltros
            });

            this.dgvTitulos = CriarGrid();
            this.dgvTitulos.CellFormatting += this.DgvTitulos_CellFormatting;
            this.dgvTitulos.CellDoubleClick += this.DgvTitulos_CellDoubleClick;
            this.tabTitulos.Controls.AddRange(new Control[] { this.dgvTitulos, this.pnlFiltros });

            // Aba 2: Resumo por Cliente
            this.tabResumoCliente = new TabPage("2. Resumo por Cliente (Inadimplência)");
            this.dgvResumoCliente = CriarGrid();
            this.tabResumoCliente.Controls.Add(this.dgvResumoCliente);

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabTitulos, this.tabResumoCliente });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1260, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlKpis, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmContasReceber_KeyDown;
            this.Load += this.FrmContasReceber_Load;
            this.MinimumSize = new Size(1160, 640);
            this.Name = "FrmContasReceber";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Contas a Receber — Tecnocril";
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
