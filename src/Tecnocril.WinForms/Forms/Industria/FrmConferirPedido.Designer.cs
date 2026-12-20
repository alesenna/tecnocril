using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Industria
{
    partial class FrmConferirPedido
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private TabControl tabMain;

        // Aba 1: Visualização Geral dos Pedidos
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqPedido;
        private TextBox txtPesqFornecedor;
        private RadioButton rbPendentes;
        private RadioButton rbEntregues;
        private RadioButton rbTodos;
        private DataGridView dgvPedidos;

        // Aba 2: Dados do Pedido
        private TabPage tabDados;
        private Panel pnlAcoesDados;
        private Button btnSalvarAtualizar;
        private Button btnEstornarRecebimento;
        private Button btnVoltar;
        private Label lblStatusPedido;
        private Panel pnlFormDados;
        private TextBox txtPedidoN;
        private TextBox txtDataPedido;
        private TextBox txtFornecedor;
        private TextBox txtTransporte;
        private TextBox txtPrazoEntrega;
        private CheckBox chkTemDataChegada;
        private DateTimePicker dtpDataChegada;
        private TextBox txtNumeroNf;
        private CheckBox chkTemDataNf;
        private DateTimePicker dtpDataEmissaoNf;
        private ComboBox cboPosicao;
        private TextBox txtConhecimento;
        private TextBox txtObsCompra;
        private GroupBox grpItens;
        private DataGridView dgvItens;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "CONFERIR PEDIDO / RECEBIMENTO DE FORNECEDOR", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Visualização Geral
            this.tabPesquisa = new TabPage("Visualização Geral dos Pedidos");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Pedido Número / NF:", 12, 8);
            this.txtPesqPedido = new TextBox { Location = new Point(12, 26), Size = new Size(150, 23) };
            this.txtPesqPedido.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Fornecedor:", 176, 8);
            this.txtPesqFornecedor = new TextBox { Location = new Point(176, 26), Size = new Size(300, 23) };
            this.txtPesqFornecedor.TextChanged += this.Filtro_Changed;
            this.rbPendentes = new RadioButton { Text = "Pendentes", Checked = true, AutoSize = true, Location = new Point(500, 28), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.DarkOrange };
            this.rbPendentes.CheckedChanged += this.Filtro_Changed;
            this.rbEntregues = new RadioButton { Text = "Entregues", AutoSize = true, Location = new Point(598, 28), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.DarkGreen };
            this.rbEntregues.CheckedChanged += this.Filtro_Changed;
            this.rbTodos = new RadioButton { Text = "Todos", AutoSize = true, Location = new Point(692, 28) };
            this.rbTodos.CheckedChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqPedido, this.txtPesqFornecedor, this.rbPendentes, this.rbEntregues, this.rbTodos });

            this.dgvPedidos = CriarGrid();
            this.dgvPedidos.CellDoubleClick += this.DgvPedidos_CellDoubleClick;
            this.dgvPedidos.KeyDown += this.DgvPedidos_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPedidos, this.pnlFiltros });

            // Aba 2: Dados do Pedido
            this.tabDados = new TabPage("Dados do Pedido");
            this.pnlAcoesDados = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(220, 252, 231) };
            this.btnSalvarAtualizar = CriarBotao("Salvar / Atualizar Estoque [F1]", 12, 8, 224, 32, this.BtnSalvarAtualizar_Click);
            this.btnSalvarAtualizar.ForeColor = Color.DarkGreen;
            this.btnEstornarRecebimento = CriarBotao("Estornar Recebimento (Reabrir)", 246, 8, 220, 32, this.BtnEstornarRecebimento_Click);
            this.btnEstornarRecebimento.ForeColor = Color.DarkRed;
            this.btnVoltar = CriarBotao("<< Voltar p/ Lista", 476, 8, 134, 32, this.BtnVoltar_Click);
            this.lblStatusPedido = new Label { Text = "", AutoSize = true, Location = new Point(624, 15), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.Navy };
            this.pnlAcoesDados.Controls.AddRange(new Control[] { this.btnSalvarAtualizar, this.btnEstornarRecebimento, this.btnVoltar, this.lblStatusPedido });

            this.pnlFormDados = new Panel { Dock = DockStyle.Top, Height = 216, BackColor = Color.White };
            AddLbl(this.pnlFormDados, "Pedido Nº:", 14, 10);
            this.txtPedidoN = new TextBox { Location = new Point(14, 28), Size = new Size(100, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlFormDados, "Data do Pedido:", 124, 10);
            this.txtDataPedido = new TextBox { Location = new Point(124, 28), Size = new Size(105, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlFormDados, "Fornecedor:", 240, 10);
            this.txtFornecedor = new TextBox { Location = new Point(240, 28), Size = new Size(390, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlFormDados, "Transporte:", 640, 10);
            this.txtTransporte = new TextBox { Location = new Point(640, 28), Size = new Size(175, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.pnlFormDados, "Prazo Entrega:", 825, 10);
            this.txtPrazoEntrega = new TextBox { Location = new Point(825, 28), Size = new Size(160, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            this.chkTemDataChegada = new CheckBox { Text = "Data Chegada:", AutoSize = true, Location = new Point(14, 62) };
            this.chkTemDataChegada.CheckedChanged += this.ChkTemDataChegada_CheckedChanged;
            this.dtpDataChegada = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(14, 82), Size = new Size(115, 23), Enabled = false };
            AddLbl(this.pnlFormDados, "Nº da Nota (NF):", 140, 64);
            this.txtNumeroNf = new TextBox { Location = new Point(140, 82), Size = new Size(135, 23), MaxLength = 15 };
            this.chkTemDataNf = new CheckBox { Text = "Data Emissão NF:", AutoSize = true, Location = new Point(286, 62) };
            this.chkTemDataNf.CheckedChanged += (s, e) => this.dtpDataEmissaoNf.Enabled = this.chkTemDataNf.Checked;
            this.dtpDataEmissaoNf = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(286, 82), Size = new Size(115, 23), Enabled = false };
            AddLbl(this.pnlFormDados, "Posição do Pedido:", 412, 64);
            this.cboPosicao = new ComboBox { Location = new Point(412, 82), Size = new Size(140, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboPosicao.Items.AddRange(new object[] { "PENDENTE", "ENTREGUE" });
            AddLbl(this.pnlFormDados, "Nº Conhecimento de Embarque:", 564, 64);
            this.txtConhecimento = new TextBox { Location = new Point(564, 82), Size = new Size(421, 23), MaxLength = 100 };

            AddLbl(this.pnlFormDados, "Observações da Compra / Conferência:", 14, 118);
            this.txtObsCompra = new TextBox { Location = new Point(14, 136), Size = new Size(971, 68), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.pnlFormDados.Controls.AddRange(new Control[]
            {
                this.txtPedidoN, this.txtDataPedido, this.txtFornecedor, this.txtTransporte, this.txtPrazoEntrega,
                this.chkTemDataChegada, this.dtpDataChegada, this.txtNumeroNf, this.chkTemDataNf, this.dtpDataEmissaoNf,
                this.cboPosicao, this.txtConhecimento, this.txtObsCompra
            });

            this.grpItens = new GroupBox { Text = "ITENS DO PEDIDO DE COMPRA (MATÉRIAS-PRIMAS)", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.dgvItens = CriarGrid();
            this.grpItens.Controls.Add(this.dgvItens);
            this.tabDados.Controls.AddRange(new Control[] { this.grpItens, this.pnlFormDados, this.pnlAcoesDados });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1030, 660);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmConferirPedido_KeyDown;
            this.Load += this.FrmConferirPedido_Load;
            this.Name = "FrmConferirPedido";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Conferir Pedido / Recebimento Fornecedor — Tecnocril";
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
