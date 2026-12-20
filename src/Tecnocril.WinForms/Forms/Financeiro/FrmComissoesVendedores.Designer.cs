using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    partial class FrmComissoesVendedores
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private TabControl tabMain;

        // Aba 1: Apuração & Fechamentos
        private TabPage tabApuracao;
        private Panel pnlGerar;
        private ComboBox cboVendedor;
        private DateTimePicker dtpMesRef;
        private DateTimePicker dtpPgtoDe;
        private DateTimePicker dtpPgtoAte;
        private NumericUpDown numComissaoPct;
        private Button btnGerarComissao;
        private Button btnEnviarContasPagar;
        private Button btnImprimirComissao;
        private Button btnExcluirFechamento;
        private Button btnSair;

        private SplitContainer splApuracao;
        private DataGridView dgvFechamentos;
        private Panel pnlItensBar;
        private Label lblResumoComissao;
        private Button btnEditarFrete;
        private DataGridView dgvItensComissao;

        // Aba 2: Despesas / Vales de Vendedores
        private TabPage tabDespesas;
        private Panel pnlDespBar;
        private ComboBox cboDespVend;
        private Button btnDespNova;
        private Button btnDespExcluir;
        private Label lblTotalDesp;
        private DataGridView dgvDespesas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "COMISSÕES E DESPESAS DE VENDEDORES", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Apuração sobre títulos efetivamente pagos (sem bugs de 2001/2002 nem truncamento de centavos), abatimento de frete/despesas e envio ao Contas a Pagar", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Apuração
            this.tabApuracao = new TabPage("1. Apuração e Fechamento de Comissões");
            this.pnlGerar = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Color.White };

            var l1 = new Label { Text = "Vendedor:", Location = new Point(10, 6), AutoSize = true };
            this.cboVendedor = new ComboBox { Location = new Point(10, 24), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboVendedor.SelectedIndexChanged += this.CboVendedor_SelectedIndexChanged;

            var l2 = new Label { Text = "Mês/Ano Ref.:", Location = new Point(260, 6), AutoSize = true };
            this.dtpMesRef = new DateTimePicker { Location = new Point(260, 24), Width = 92, Format = DateTimePickerFormat.Custom, CustomFormat = "MM/yyyy", ShowUpDown = true };

            var l3 = new Label { Text = "Pagamentos De:", Location = new Point(362, 6), AutoSize = true };
            this.dtpPgtoDe = new DateTimePicker { Location = new Point(362, 24), Width = 108, Format = DateTimePickerFormat.Short };
            var l4 = new Label { Text = "Pagamentos Até:", Location = new Point(478, 6), AutoSize = true };
            this.dtpPgtoAte = new DateTimePicker { Location = new Point(478, 24), Width = 108, Format = DateTimePickerFormat.Short };

            var l5 = new Label { Text = "Comissão (%):", Location = new Point(596, 6), AutoSize = true };
            this.numComissaoPct = new NumericUpDown { Location = new Point(596, 24), Width = 74, DecimalPlaces = 2, Minimum = 0, Maximum = 50, Value = 3.00M };

            this.btnGerarComissao = CriarBtn("Gerar / Recalcular Comissão", 682, 184, this.BtnGerarComissao_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnGerarComissao.Top = 20;

            this.btnEnviarContasPagar = CriarBtn("Enviar Líquido p/ Contas a Pagar", 10, 212, this.BtnEnviarContasPagar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnEnviarContasPagar.Top = 58;
            this.btnImprimirComissao = CriarBtn("Imprimir Comissões (RDLC)", 228, 176, this.BtnImprimirComissao_Click);
            this.btnImprimirComissao.Top = 58;
            this.btnExcluirFechamento = CriarBtn("Excluir Fechamento", 410, 134, this.BtnExcluirFechamento_Click);
            this.btnExcluirFechamento.Top = 58;
            this.btnSair = CriarBtn("Sair [Esc]", 550, 82, (s, e) => Close());
            this.btnSair.Top = 58;

            this.pnlGerar.Controls.AddRange(new Control[]
            {
                l1, this.cboVendedor, l2, this.dtpMesRef, l3, this.dtpPgtoDe, l4, this.dtpPgtoAte,
                l5, this.numComissaoPct, this.btnGerarComissao, this.btnEnviarContasPagar,
                this.btnImprimirComissao, this.btnExcluirFechamento, this.btnSair
            });

            this.splApuracao = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 210 };
            this.dgvFechamentos = CriarGrid();
            this.dgvFechamentos.SelectionChanged += this.DgvFechamentos_SelectionChanged;
            this.splApuracao.Panel1.Controls.Add(this.dgvFechamentos);

            this.pnlItensBar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnEditarFrete = CriarBtn("Editar Frete / % do Item", 8, 168, this.BtnEditarFrete_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnEditarFrete.Top = 5;
            this.lblResumoComissao = new Label { Text = "Selecione um fechamento acima.", Location = new Point(188, 11), AutoSize = true, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = Color.FromArgb(22, 101, 52) };
            this.pnlItensBar.Controls.AddRange(new Control[] { this.btnEditarFrete, this.lblResumoComissao });
            this.dgvItensComissao = CriarGrid();
            this.splApuracao.Panel2.Controls.AddRange(new Control[] { this.dgvItensComissao, this.pnlItensBar });

            this.tabApuracao.Controls.AddRange(new Control[] { this.splApuracao, this.pnlGerar });

            // Aba 2: Despesas de Vendedores
            this.tabDespesas = new TabPage("2. Despesas e Vales de Vendedores");
            this.pnlDespBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            var ld = new Label { Text = "Filtrar Vendedor:", Location = new Point(10, 16), AutoSize = true };
            this.cboDespVend = new ComboBox { Location = new Point(114, 12), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboDespVend.SelectedIndexChanged += this.CboDespVend_SelectedIndexChanged;
            this.btnDespNova = CriarBtn("+ Nova Despesa / Vale", 356, 152, this.BtnDespNova_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnDespNova.Top = 10;
            this.btnDespExcluir = CriarBtn("Excluir Despesa", 514, 118, this.BtnDespExcluir_Click);
            this.btnDespExcluir.Top = 10;
            this.lblTotalDesp = new Label { Text = "Total: R$ 0,00", Location = new Point(646, 16), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(153, 27, 27) };
            this.pnlDespBar.Controls.AddRange(new Control[] { ld, this.cboDespVend, this.btnDespNova, this.btnDespExcluir, this.lblTotalDesp });
            this.dgvDespesas = CriarGrid();
            this.tabDespesas.Controls.AddRange(new Control[] { this.dgvDespesas, this.pnlDespBar });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabApuracao, this.tabDespesas });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1240, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmComissoesVendedores_Load;
            this.MinimumSize = new Size(1100, 620);
            this.Name = "FrmComissoesVendedores";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Comissões e Despesas de Vendedores — Tecnocril";
            this.WindowState = FormWindowState.Maximized;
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
