using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Industria
{
    partial class FrmOrdemFabricacao
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private Panel pnlAcoes;
        private Button btnNovo;
        private Button btnAlterar;
        private Button btnSalvar;
        private Button btnCancelar;
        private Button btnExcluir;
        private Button btnLocalizar;
        private Button btnImprimir;
        private Button btnSair;
        private Label lblStatus;
        private TabControl tabMain;

        // Aba Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqPed;
        private TextBox txtPesqRazao;
        private TextBox txtPesqProp;
        private TextBox txtPesqObra;
        private CheckBox chkIncluirArq;
        private DataGridView dgvPesquisa;

        // Aba Dados da OF
        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigoOf;
        private DateTimePicker dtpData;
        private TextBox txtResponsavel;
        private Button btnBuscarPedido;
        private TextBox txtPedidoN;
        private TextBox txtPropN;
        private TextBox txtCliente;
        private TextBox txtObra;
        private TextBox txtObs;

        // Sub-abas inferiores (idêntico ao PageControl2 do Delphi)
        private TabControl tabSub;
        private TabPage tabProdPedido;
        private Panel pnlAcoesProdPed;
        private Button btnFabricarSelecionado;
        private DataGridView dgvProdPedido;

        private TabPage tabFabricacao;
        private Panel pnlAcoesFab;
        private ComboBox cboFormProd;
        private ComboBox cboFormCor;
        private TextBox txtQdeFab;
        private TextBox txtUnidFab;
        private Button btnIncluirProdFab;
        private Button btnExcluirProdFab;
        private Button btnAlterarFormulacao;
        private Button btnEntradaProdPronto;
        private Button btnEstornarProdPronto;
        private DataGridView dgvProdOf;

        private TabPage tabMateriasOf;
        private Panel pnlAcoesMpOf;
        private Button btnExplodirMp;
        private Button btnExcluirMpOf;
        private Button btnBaixarMpEstoque;
        private Button btnEstornarMpEstoque;
        private DataGridView dgvMpOf;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "ORDEM DE FABRICAÇÃO (OF)", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 84, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 98, 7, 72, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar [F5]", 174, 7, 88, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 266, 7, 96, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 366, 7, 88, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 458, 7, 78, 32, this.BtnLocalizar_Click);
            this.btnImprimir = CriarBotao("Imprimir OF", 542, 7, 98, 32, this.BtnImprimir_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 646, 7, 78, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(736, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[] { this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir, this.btnLocalizar, this.btnImprimir, this.btnSair, this.lblStatus });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // ===== ABA PESQUISA =====
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Pedido Nº / OF:", 12, 8);
            this.txtPesqPed = new TextBox { Location = new Point(12, 26), Size = new Size(110, 23) };
            this.txtPesqPed.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Razão Social:", 132, 8);
            this.txtPesqRazao = new TextBox { Location = new Point(132, 26), Size = new Size(260, 23) };
            this.txtPesqRazao.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Proposta Nº:", 402, 8);
            this.txtPesqProp = new TextBox { Location = new Point(402, 26), Size = new Size(110, 23) };
            this.txtPesqProp.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Obra:", 522, 8);
            this.txtPesqObra = new TextBox { Location = new Point(522, 26), Size = new Size(260, 23) };
            this.txtPesqObra.TextChanged += this.Filtro_Changed;
            this.chkIncluirArq = new CheckBox { Text = "Incluir Arquivo", AutoSize = true, Location = new Point(794, 28) };
            this.chkIncluirArq.CheckedChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqPed, this.txtPesqRazao, this.txtPesqProp, this.txtPesqObra, this.chkIncluirArq });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // ===== ABA DADOS DA OF =====
            this.tabDados = new TabPage("Dados da OF");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 152, BackColor = Color.White };
            AddLbl(this.pnlCab, "OF Nº:", 14, 8);
            this.txtCodigoOf = new TextBox { Location = new Point(14, 26), Size = new Size(76, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            AddLbl(this.pnlCab, "Data:", 100, 8);
            this.dtpData = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(100, 26), Size = new Size(105, 23) };
            AddLbl(this.pnlCab, "Responsável pela OF:", 214, 8);
            this.txtResponsavel = new TextBox { Location = new Point(214, 26), Size = new Size(210, 23), MaxLength = 50 };
            this.btnBuscarPedido = CriarBotao("Vincular Pedido...", 434, 23, 128, 28, this.BtnBuscarPedido_Click);
            AddLbl(this.pnlCab, "Pedido Nº:", 572, 8);
            this.txtPedidoN = new TextBox { Location = new Point(572, 26), Size = new Size(92, 23), MaxLength = 10 };
            AddLbl(this.pnlCab, "Proposta Nº:", 674, 8);
            this.txtPropN = new TextBox { Location = new Point(674, 26), Size = new Size(105, 23), MaxLength = 15 };

            AddLbl(this.pnlCab, "Cliente:", 14, 56);
            this.txtCliente = new TextBox { Location = new Point(14, 74), Size = new Size(410, 23), MaxLength = 150 };
            AddLbl(this.pnlCab, "Obra:", 434, 56);
            this.txtObra = new TextBox { Location = new Point(434, 74), Size = new Size(345, 23), MaxLength = 100 };
            AddLbl(this.pnlCab, "Observações da OF:", 790, 8);
            this.txtObs = new TextBox { Location = new Point(790, 26), Size = new Size(265, 114), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.pnlCab.Controls.AddRange(new Control[]
            {
                this.txtCodigoOf, this.dtpData, this.txtResponsavel, this.btnBuscarPedido,
                this.txtPedidoN, this.txtPropN, this.txtCliente, this.txtObra, this.txtObs
            });

            // Sub-abas
            this.tabSub = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Sub-aba 1: Produtos do Pedido
            this.tabProdPedido = new TabPage("Produtos do Pedido");
            this.pnlAcoesProdPed = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(248, 250, 252) };
            this.btnFabricarSelecionado = CriarBotao("Fabricar Produto Abaixo Selecionado >>", 10, 7, 260, 30, this.BtnFabricarSelecionado_Click);
            this.pnlAcoesProdPed.Controls.Add(this.btnFabricarSelecionado);
            this.dgvProdPedido = CriarGrid();
            this.tabProdPedido.Controls.AddRange(new Control[] { this.dgvProdPedido, this.pnlAcoesProdPed });

            // Sub-aba 2: Fabricação de Produtos
            this.tabFabricacao = new TabPage("Fabricação de Produtos");
            this.pnlAcoesFab = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlAcoesFab, "Formulação Produto:", 10, 6);
            this.cboFormProd = new ComboBox { Location = new Point(10, 24), Size = new Size(270, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLbl(this.pnlAcoesFab, "Formulação Cor (opcional):", 288, 6);
            this.cboFormCor = new ComboBox { Location = new Point(288, 24), Size = new Size(240, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLbl(this.pnlAcoesFab, "Qde:", 536, 6);
            this.txtQdeFab = new TextBox { Location = new Point(536, 24), Size = new Size(84, 23), TextAlign = HorizontalAlignment.Right };
            AddLbl(this.pnlAcoesFab, "Unid:", 628, 6);
            this.txtUnidFab = new TextBox { Location = new Point(628, 24), Size = new Size(52, 23), Text = "Kgr", MaxLength = 3 };
            this.btnIncluirProdFab = CriarBotao("+ Incluir", 688, 21, 84, 28, this.BtnIncluirProdFab_Click);
            this.btnExcluirProdFab = CriarBotao("- Excluir", 778, 21, 84, 28, this.BtnExcluirProdFab_Click);
            this.btnAlterarFormulacao = CriarBotao("Formulação...", 868, 21, 108, 28, this.BtnAlterarFormulacao_Click);

            this.btnEntradaProdPronto = CriarBotao("Acrescentar Estoque Produto Pronto", 10, 56, 250, 28, this.BtnEntradaProdPronto_Click);
            this.btnEntradaProdPronto.ForeColor = Color.DarkGreen;
            this.btnEstornarProdPronto = CriarBotao("Estornar Produto Acabado do Estoque", 268, 56, 250, 28, this.BtnEstornarProdPronto_Click);
            this.btnEstornarProdPronto.ForeColor = Color.DarkRed;
            this.pnlAcoesFab.Controls.AddRange(new Control[]
            {
                this.cboFormProd, this.cboFormCor, this.txtQdeFab, this.txtUnidFab,
                this.btnIncluirProdFab, this.btnExcluirProdFab, this.btnAlterarFormulacao,
                this.btnEntradaProdPronto, this.btnEstornarProdPronto
            });
            this.dgvProdOf = CriarGrid();
            this.tabFabricacao.Controls.AddRange(new Control[] { this.dgvProdOf, this.pnlAcoesFab });

            // Sub-aba 3: Qude de Matéria Prima
            this.tabMateriasOf = new TabPage("Qude de Matéria Prima");
            this.pnlAcoesMpOf = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(248, 250, 252) };
            this.btnExplodirMp = CriarBotao("Gerar Relatório de Matéria Prima", 10, 8, 224, 30, this.BtnExplodirMp_Click);
            this.btnExcluirMpOf = CriarBotao("Excluir Relatório", 240, 8, 126, 30, this.BtnExcluirMpOf_Click);
            this.btnBaixarMpEstoque = CriarBotao("Baixar OF no Estoque", 384, 8, 168, 30, this.BtnBaixarMpEstoque_Click);
            this.btnBaixarMpEstoque.ForeColor = Color.DarkGreen;
            this.btnEstornarMpEstoque = CriarBotao("Retornar OF p/ Estoque", 558, 8, 174, 30, this.BtnEstornarMpEstoque_Click);
            this.btnEstornarMpEstoque.ForeColor = Color.DarkRed;
            this.pnlAcoesMpOf.Controls.AddRange(new Control[] { this.btnExplodirMp, this.btnExcluirMpOf, this.btnBaixarMpEstoque, this.btnEstornarMpEstoque });
            this.dgvMpOf = CriarGrid();
            this.tabMateriasOf.Controls.AddRange(new Control[] { this.dgvMpOf, this.pnlAcoesMpOf });

            this.tabSub.TabPages.AddRange(new TabPage[] { this.tabProdPedido, this.tabFabricacao, this.tabMateriasOf });
            this.tabSub.SelectedTab = this.tabFabricacao;

            this.tabDados.Controls.AddRange(new Control[] { this.tabSub, this.pnlCab });
            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1090, 700);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmOrdemFabricacao_KeyDown;
            this.Load += this.FrmOrdemFabricacao_Load;
            this.Name = "FrmOrdemFabricacao";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Ordem de Fabricação (OF) — Tecnocril";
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
