using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Financeiro
{
    partial class FrmComprasFornecedor
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Panel pnlAcoes;
        private Button btnNovo;
        private Button btnAlterar;
        private Button btnSalvar;
        private Button btnCancelar;
        private Button btnExcluir;
        private Button btnGerarDuplicatas;
        private Button btnImprimir;
        private Button btnSair;
        private Label lblStatus;

        private TabControl tabMain;

        // Aba 1: Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqForn;
        private TextBox txtPesqDoc;
        private ComboBox cboPesqStatus;
        private Button btnPesquisar;
        private DataGridView dgvCompras;

        // Aba 2: Cadastro / Itens / Duplicatas
        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private TextBox txtPedidoN;
        private TextBox txtNf;
        private ComboBox cboStatus;
        private DateTimePicker dtpPedido;
        private DateTimePicker dtpSaida;
        private DateTimePicker dtpFechamento;
        private TextBox txtFornecedor;
        private Button btnBuscarForn;
        private ComboBox cboCondPagto;
        private TextBox txtTransp;
        private TextBox txtPrazo;
        private TextBox txtFrete;
        private TextBox txtIpi;
        private TextBox txtDesc1;
        private TextBox txtValorBruto;
        private TextBox txtValorLiquido;
        private TextBox txtObs;

        private TabControl tabSub;
        private TabPage tabItens;
        private Panel pnlItensAcoes;
        private Button btnAddMp;
        private Button btnAddLivre;
        private Button btnRemItem;
        private DataGridView dgvItens;

        private TabPage tabDuplicatas;
        private DataGridView dgvDuplicatas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "COMPRAS DE FORNECEDOR — PEDIDO, CONFERÊNCIA & FINANCEIRO", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Fluxo unificado PENDENTE → ENTREGUE → LIBERADO com itens, acréscimos/descontos e geração transacional de Contas a Pagar", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBtn("Novo [F2]", 10, 88, this.BtnNovo_Click);
            this.btnAlterar = CriarBtn("Alterar", 104, 76, this.BtnAlterar_Click);
            this.btnSalvar = CriarBtn("Salvar [F5]", 186, 88, this.BtnSalvar_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnCancelar = CriarBtn("Cancelar [F3]", 280, 94, this.BtnCancelar_Click);
            this.btnExcluir = CriarBtn("Excluir [F4]", 380, 86, this.BtnExcluir_Click);
            this.btnGerarDuplicatas = CriarBtn("Gerar Duplicatas Pagar", 474, 158, this.BtnGerarDuplicatas_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnImprimir = CriarBtn("Imprimir Pedido", 638, 118, this.BtnImprimir_Click);
            this.btnSair = CriarBtn("Sair [Esc]", 762, 82, (s, e) => Close());
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138), Location = new Point(858, 14) };
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir,
                this.btnGerarDuplicatas, this.btnImprimir, this.btnSair, this.lblStatus
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Pesquisa
            this.tabPesquisa = new TabPage("1. Pesquisa de Compras");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
            var lp1 = new Label { Text = "Fornecedor / Obs:", Location = new Point(10, 6), AutoSize = true };
            this.txtPesqForn = new TextBox { Location = new Point(10, 24), Width = 260 };
            var lp2 = new Label { Text = "Pedido / NF / Cód:", Location = new Point(280, 6), AutoSize = true };
            this.txtPesqDoc = new TextBox { Location = new Point(280, 24), Width = 140 };
            var lp3 = new Label { Text = "Status:", Location = new Point(430, 6), AutoSize = true };
            this.cboPesqStatus = new ComboBox { Location = new Point(430, 24), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboPesqStatus.Items.AddRange(new object[] { "TODOS", "PENDENTE", "ENTREGUE", "LIBERADO" });
            this.cboPesqStatus.SelectedIndex = 0;
            this.btnPesquisar = CriarBtn("Pesquisar", 570, 96, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.pnlFiltros.Controls.AddRange(new Control[] { lp1, this.txtPesqForn, lp2, this.txtPesqDoc, lp3, this.cboPesqStatus, this.btnPesquisar });
            this.dgvCompras = CriarGrid();
            this.dgvCompras.CellDoubleClick += this.DgvCompras_CellDoubleClick;
            this.dgvCompras.CellFormatting += this.DgvCompras_CellFormatting;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvCompras, this.pnlFiltros });

            // Aba 2: Dados
            this.tabDados = new TabPage("2. Pedido de Compra & Financeiro");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 196, BackColor = Color.White };

            var l1 = new Label { Text = "Cód:", Location = new Point(10, 6), AutoSize = true };
            this.txtCodigo = new TextBox { Location = new Point(10, 23), Width = 62, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            var l2 = new Label { Text = "Pedido Nº:", Location = new Point(78, 6), AutoSize = true };
            this.txtPedidoN = new TextBox { Location = new Point(78, 23), Width = 86 };
            var l3 = new Label { Text = "NF Fornecedor:", Location = new Point(170, 6), AutoSize = true };
            this.txtNf = new TextBox { Location = new Point(170, 23), Width = 104 };
            var l4 = new Label { Text = "Status:", Location = new Point(280, 6), AutoSize = true };
            this.cboStatus = new ComboBox { Location = new Point(280, 23), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboStatus.Items.AddRange(new object[] { "PENDENTE", "ENTREGUE", "LIBERADO" });
            var l5 = new Label { Text = "Data Pedido:", Location = new Point(398, 6), AutoSize = true };
            this.dtpPedido = new DateTimePicker { Location = new Point(398, 23), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            var l6 = new Label { Text = "Data Entrega:", Location = new Point(512, 6), AutoSize = true };
            this.dtpSaida = new DateTimePicker { Location = new Point(512, 23), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            var l7 = new Label { Text = "Data Fechamento:", Location = new Point(626, 6), AutoSize = true };
            this.dtpFechamento = new DateTimePicker { Location = new Point(626, 23), Width = 108, Format = DateTimePickerFormat.Short, ShowCheckBox = true };

            var l8 = new Label { Text = "Fornecedor:", Location = new Point(10, 50), AutoSize = true };
            this.txtFornecedor = new TextBox { Location = new Point(10, 67), Width = 380 };
            this.btnBuscarForn = CriarBtn("Buscar...", 396, 76, this.BtnBuscarForn_Click);
            this.btnBuscarForn.Top = 65; this.btnBuscarForn.Height = 24;

            var l9 = new Label { Text = "Condição Pgto:", Location = new Point(480, 50), AutoSize = true };
            this.cboCondPagto = new ComboBox { Location = new Point(480, 67), Width = 254, DropDownStyle = ComboBoxStyle.DropDownList };

            var l10 = new Label { Text = "Transportadora:", Location = new Point(744, 50), AutoSize = true };
            this.txtTransp = new TextBox { Location = new Point(744, 67), Width = 210 };
            var l11 = new Label { Text = "Prazo Entrega:", Location = new Point(962, 50), AutoSize = true };
            this.txtPrazo = new TextBox { Location = new Point(962, 67), Width = 140 };

            var l12 = new Label { Text = "Valor Bruto (R$):", Location = new Point(10, 96), AutoSize = true };
            this.txtValorBruto = new TextBox { Location = new Point(10, 113), Width = 114, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Text = "0,00" };
            var l13 = new Label { Text = "Frete (R$):", Location = new Point(132, 96), AutoSize = true };
            this.txtFrete = new TextBox { Location = new Point(132, 113), Width = 96, Text = "0,00" };
            var l14 = new Label { Text = "IPI (R$):", Location = new Point(236, 96), AutoSize = true };
            this.txtIpi = new TextBox { Location = new Point(236, 113), Width = 96, Text = "0,00" };
            var l15 = new Label { Text = "Desconto (R$):", Location = new Point(340, 96), AutoSize = true };
            this.txtDesc1 = new TextBox { Location = new Point(340, 113), Width = 96, Text = "0,00" };
            var l16 = new Label { Text = "VALOR LÍQUIDO (R$):", Location = new Point(444, 96), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(22, 101, 52) };
            this.txtValorLiquido = new TextBox { Location = new Point(444, 113), Width = 132, ReadOnly = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), BackColor = Color.FromArgb(220, 252, 231), ForeColor = Color.FromArgb(22, 101, 52), Text = "0,00" };

            var l17 = new Label { Text = "Observações:", Location = new Point(10, 142), AutoSize = true };
            this.txtObs = new TextBox { Location = new Point(10, 159), Width = 1092 };

            this.pnlCab.Controls.AddRange(new Control[]
            {
                l1, this.txtCodigo, l2, this.txtPedidoN, l3, this.txtNf, l4, this.cboStatus,
                l5, this.dtpPedido, l6, this.dtpSaida, l7, this.dtpFechamento,
                l8, this.txtFornecedor, this.btnBuscarForn, l9, this.cboCondPagto, l10, this.txtTransp, l11, this.txtPrazo,
                l12, this.txtValorBruto, l13, this.txtFrete, l14, this.txtIpi, l15, this.txtDesc1, l16, this.txtValorLiquido,
                l17, this.txtObs
            });

            this.tabSub = new TabControl { Dock = DockStyle.Fill };
            this.tabItens = new TabPage("Itens do Pedido de Compra");
            this.pnlItensAcoes = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(248, 250, 252) };
            this.btnAddMp = CriarBtn("+ Incluir Matéria-Prima", 8, 156, this.BtnAddMp_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnAddMp.Top = 5;
            this.btnAddLivre = CriarBtn("+ Item Livre / Serviço", 170, 144, this.BtnAddLivre_Click);
            this.btnAddLivre.Top = 5;
            this.btnRemItem = CriarBtn("Remover Item", 320, 108, this.BtnRemItem_Click);
            this.btnRemItem.Top = 5;
            this.pnlItensAcoes.Controls.AddRange(new Control[] { this.btnAddMp, this.btnAddLivre, this.btnRemItem });
            this.dgvItens = CriarGrid();
            this.tabItens.Controls.AddRange(new Control[] { this.dgvItens, this.pnlItensAcoes });

            this.tabDuplicatas = new TabPage("Duplicatas a Pagar Geradas (fin_contas_pagar)");
            this.dgvDuplicatas = CriarGrid();
            this.tabDuplicatas.Controls.Add(this.dgvDuplicatas);

            this.tabSub.TabPages.AddRange(new TabPage[] { this.tabItens, this.tabDuplicatas });
            this.tabDados.Controls.AddRange(new Control[] { this.tabSub, this.pnlCab });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1240, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmComprasFornecedor_KeyDown;
            this.Load += this.FrmComprasFornecedor_Load;
            this.MinimumSize = new Size(1120, 640);
            this.Name = "FrmComprasFornecedor";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Compras de Fornecedor — Tecnocril";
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
