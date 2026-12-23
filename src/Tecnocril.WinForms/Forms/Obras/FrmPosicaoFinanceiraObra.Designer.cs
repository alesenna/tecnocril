using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmPosicaoFinanceiraObra
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Panel pnlResumo;
        private Label lblObraSelecionada;
        private Label lblTotaisResumo;
        private Button btnImprimirFechamento;
        private Button btnImprimirFicha;
        private Button btnImprimirEmpreiteiro;
        private Button btnSair;

        private TabControl tabMain;

        // Aba 1: Pesquisar Obra
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPropN;
        private TextBox txtPedidoN;
        private TextBox txtObra;
        private TextBox txtRazao;
        private CheckBox chkArquivo;
        private Button btnPesquisar;
        private DataGridView dgvPedidos;

        // Aba 2: Faturas & Duplicatas
        private TabPage tabFaturas;
        private SplitContainer splFaturas;
        private DataGridView dgvFaturas;
        private DataGridView dgvDuplicatas;

        // Aba 3: Medições da Obra
        private TabPage tabMedicoes;
        private SplitContainer splMedicoes;
        private DataGridView dgvMedicoes;
        private DataGridView dgvMedResumos;

        // Aba 4: Mão de Obra Terceirizada
        private TabPage tabEmpreiteiros;
        private SplitContainer splEmpreiteiros;
        private DataGridView dgvEmpreiteiros;
        private DataGridView dgvEmpItens;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "POSIÇÃO FINANCEIRA DA OBRA", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Consulta consolidada de Faturas, Duplicatas (Recebido / Em Aberto), Medições e Mão de Obra Terceirizada por Pedido", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.pnlResumo = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(241, 245, 249) };
            this.lblObraSelecionada = new Label { Text = "Nenhuma obra selecionada (dê duplo clique na aba Pesquisa).", Location = new Point(14, 7), AutoSize = true, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            this.lblTotaisResumo = new Label { Text = "Faturado: R$ 0,00 | Recebido: R$ 0,00 | A Receber: R$ 0,00 | Empreiteiros: R$ 0,00", Location = new Point(14, 30), AutoSize = true, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 64, 175) };

            this.btnImprimirFechamento = CriarBtn("Imp. Fechamento", 746, 128, this.BtnImprimirFechamento_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnImprimirFechamento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnImprimirFicha = CriarBtn("Imprimir Ficha", 880, 118, this.BtnImprimirFicha_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnImprimirFicha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnImprimirEmpreiteiro = CriarBtn("Acerto Terceiro", 1004, 118, this.BtnImprimirEmpreiteiro_Click);
            this.btnImprimirEmpreiteiro.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSair = CriarBtn("Sair [Esc]", 1128, 86, (s, e) => Close());
            this.btnSair.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.pnlResumo.Controls.AddRange(new Control[] { this.lblObraSelecionada, this.lblTotaisResumo, this.btnImprimirFechamento, this.btnImprimirFicha, this.btnImprimirEmpreiteiro, this.btnSair });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Pesquisa
            this.tabPesquisa = new TabPage("1. Pesquisar Obra / Pedido");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            var l1 = new Label { Text = "Proposta Nº:", Location = new Point(10, 6), AutoSize = true };
            this.txtPropN = new TextBox { Location = new Point(10, 24), Width = 110 };
            var l2 = new Label { Text = "Pedido Nº:", Location = new Point(126, 6), AutoSize = true };
            this.txtPedidoN = new TextBox { Location = new Point(126, 24), Width = 96 };
            var l3 = new Label { Text = "Obra:", Location = new Point(228, 6), AutoSize = true };
            this.txtObra = new TextBox { Location = new Point(228, 24), Width = 240 };
            var l4 = new Label { Text = "Razão Social:", Location = new Point(474, 6), AutoSize = true };
            this.txtRazao = new TextBox { Location = new Point(474, 24), Width = 240 };
            this.chkArquivo = new CheckBox { Text = "Incluir Arquivo", Location = new Point(724, 26), AutoSize = true, Checked = true };
            this.btnPesquisar = CriarBtn("Pesquisar", 834, 98, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.pnlFiltros.Controls.AddRange(new Control[]
            {
                l1, this.txtPropN, l2, this.txtPedidoN, l3, this.txtObra, l4, this.txtRazao, this.chkArquivo, this.btnPesquisar
            });
            this.dgvPedidos = CriarGrid();
            this.dgvPedidos.CellDoubleClick += this.DgvPedidos_CellDoubleClick;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPedidos, this.pnlFiltros });

            // Aba 2: Faturas & Duplicatas
            this.tabFaturas = new TabPage("2. Faturas & Duplicatas");
            this.splFaturas = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 240 };
            this.dgvFaturas = CriarGrid();
            this.dgvDuplicatas = CriarGrid();
            this.splFaturas.Panel1.Controls.Add(this.dgvFaturas);
            this.splFaturas.Panel2.Controls.Add(this.dgvDuplicatas);
            this.tabFaturas.Controls.Add(this.splFaturas);

            // Aba 3: Medições
            this.tabMedicoes = new TabPage("3. Medições da Obra");
            this.splMedicoes = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 220 };
            this.dgvMedicoes = CriarGrid();
            this.dgvMedResumos = CriarGrid();
            this.splMedicoes.Panel1.Controls.Add(this.dgvMedicoes);
            this.splMedicoes.Panel2.Controls.Add(this.dgvMedResumos);
            this.tabMedicoes.Controls.Add(this.splMedicoes);

            // Aba 4: Empreiteiros
            this.tabEmpreiteiros = new TabPage("4. Mão de Obra Terceirizada");
            this.splEmpreiteiros = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 220 };
            this.dgvEmpreiteiros = CriarGrid();
            this.dgvEmpItens = CriarGrid();
            this.splEmpreiteiros.Panel1.Controls.Add(this.dgvEmpreiteiros);
            this.splEmpreiteiros.Panel2.Controls.Add(this.dgvEmpItens);
            this.tabEmpreiteiros.Controls.Add(this.splEmpreiteiros);

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabFaturas, this.tabMedicoes, this.tabEmpreiteiros });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1230, 720);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlResumo, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmPosicaoFinanceiraObra_Load;
            this.MinimumSize = new Size(1020, 620);
            this.Name = "FrmPosicaoFinanceiraObra";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Posição Financeira da Obra — Tecnocril";
            this.WindowState = FormWindowState.Maximized;
        }

        private static Button CriarBtn(string texto, int x, int w, System.EventHandler onClick, Color? bg = null, Color? fg = null)
        {
            var b = new Button
            {
                Text = texto,
                Location = new Point(x, 12),
                Size = new Size(w, 30),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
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
