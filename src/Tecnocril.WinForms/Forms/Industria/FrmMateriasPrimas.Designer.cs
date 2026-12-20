using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Industria
{
    partial class FrmMateriasPrimas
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
        private Button btnAnterior;
        private Button btnProximo;
        private Button btnSair;
        private Label lblStatus;
        private TabControl tabMain;

        // Aba Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private Label lblPesqDesc;
        private TextBox txtPesqDesc;
        private Label lblPesqForn;
        private TextBox txtPesqForn;
        private DataGridView dgvPesquisa;

        // Aba Dados
        private TabPage tabDados;
        private TextBox txtCodigo;
        private TextBox txtDescricao;
        private TextBox txtCodFornecedor;
        private ComboBox cboFornecedor;
        private GroupBox grpCustos;
        private Label lblAvisoUnid;
        private TextBox txtPreco;
        private TextBox txtIpiPct;
        private Button btnCalcIpi;
        private TextBox txtValorIpi;
        private TextBox txtIcmsPct;
        private Button btnCalcIcms;
        private TextBox txtValorIcms;
        private TextBox txtValorFrete;
        private TextBox txtValorTotal;
        private TextBox txtUnidade;
        private TextBox txtEstoque;
        private TextBox txtEstoqueMinimo;
        private TextBox txtCondPgto;
        private TextBox txtLaudoTecnico;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "CADASTRO DE MATÉRIA-PRIMA", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 86, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 102, 7, 74, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar [F5]", 182, 7, 90, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 278, 7, 100, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 384, 7, 90, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 480, 7, 82, 32, this.BtnLocalizar_Click);
            this.btnAnterior = CriarBotao("< Ant.", 568, 7, 64, 32, this.BtnAnterior_Click);
            this.btnProximo = CriarBotao("Próx. >", 638, 7, 64, 32, this.BtnProximo_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 708, 7, 80, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Pronto", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(800, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir,
                this.btnLocalizar, this.btnAnterior, this.btnProximo, this.btnSair, this.lblStatus
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba Pesquisar (inicial)
            this.tabPesquisa = new TabPage("Pesquisar");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            this.lblPesqDesc = new Label { Text = "Descrição:", AutoSize = true, Location = new Point(12, 8) };
            this.txtPesqDesc = new TextBox { Location = new Point(12, 26), Size = new Size(340, 23) };
            this.txtPesqDesc.TextChanged += this.Filtro_Changed;
            this.lblPesqForn = new Label { Text = "Fornecedor:", AutoSize = true, Location = new Point(366, 8) };
            this.txtPesqForn = new TextBox { Location = new Point(366, 26), Size = new Size(320, 23) };
            this.txtPesqForn.TextChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.lblPesqDesc, this.txtPesqDesc, this.lblPesqForn, this.txtPesqForn });

            this.dgvPesquisa = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false
            };
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Aba Dados da Matéria Prima
            this.tabDados = new TabPage("Dados da Matéria Prima") { AutoScroll = true, BackColor = Color.White };
            AddLbl(this.tabDados, "Código:", 16, 16);
            this.txtCodigo = new TextBox { Location = new Point(16, 34), Size = new Size(88, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.tabDados, "Descrição da Matéria-Prima:", 116, 16);
            this.txtDescricao = new TextBox { Location = new Point(116, 34), Size = new Size(520, 23), MaxLength = 100 };

            AddLbl(this.tabDados, "Cód. Forn.:", 16, 68);
            this.txtCodFornecedor = new TextBox { Location = new Point(16, 86), Size = new Size(88, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.tabDados, "Razão Social Fornecedor:", 116, 68);
            this.cboFornecedor = new ComboBox { Location = new Point(116, 86), Size = new Size(520, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboFornecedor.SelectedIndexChanged += this.CboFornecedor_SelectedIndexChanged;

            AddLbl(this.tabDados, "Unidade:", 652, 16);
            this.txtUnidade = new TextBox { Location = new Point(652, 34), Size = new Size(85, 23), MaxLength = 10 };
            AddLbl(this.tabDados, "Estoque Atual:", 748, 16);
            this.txtEstoque = new TextBox { Location = new Point(748, 34), Size = new Size(105, 23), TextAlign = HorizontalAlignment.Right };
            AddLbl(this.tabDados, "Estoque Mínimo:", 864, 16);
            this.txtEstoqueMinimo = new TextBox { Location = new Point(864, 34), Size = new Size(105, 23), TextAlign = HorizontalAlignment.Right };
            AddLbl(this.tabDados, "Cond. Pgto Fornecedor:", 652, 68);
            this.txtCondPgto = new TextBox { Location = new Point(652, 86), Size = new Size(317, 23), MaxLength = 30 };

            this.grpCustos = new GroupBox { Text = "COMPOSIÇÃO DE CUSTO UNITÁRIO", Location = new Point(16, 124), Size = new Size(953, 134), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.lblAvisoUnid = new Label { Text = "Atenção: os valores abaixo devem corresponder à UNIDADE escolhida (Valor Total = Preço + IPI + Frete − ICMS).", ForeColor = Color.DarkRed, AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Italic), Location = new Point(14, 22) };
            AddLbl(this.grpCustos, "Preço de Custo (R$):", 14, 48);
            this.txtPreco = new TextBox { Location = new Point(14, 66), Size = new Size(120, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F) };
            this.txtPreco.Leave += this.Custo_Leave;

            AddLbl(this.grpCustos, "% IPI:", 148, 48);
            this.txtIpiPct = new TextBox { Location = new Point(148, 66), Size = new Size(64, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F) };
            this.txtIpiPct.Leave += this.Custo_Leave;
            this.btnCalcIpi = CriarBotao("%", 216, 65, 28, 25, this.BtnCalcCustos_Click);
            AddLbl(this.grpCustos, "Valor IPI (+):", 250, 48);
            this.txtValorIpi = new TextBox { Location = new Point(250, 66), Size = new Size(100, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F) };
            this.txtValorIpi.Leave += this.CustoManual_Leave;

            AddLbl(this.grpCustos, "% ICMS:", 364, 48);
            this.txtIcmsPct = new TextBox { Location = new Point(364, 66), Size = new Size(64, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F) };
            this.txtIcmsPct.Leave += this.Custo_Leave;
            this.btnCalcIcms = CriarBotao("%", 432, 65, 28, 25, this.BtnCalcCustos_Click);
            AddLbl(this.grpCustos, "Valor ICMS (−):", 466, 48);
            this.txtValorIcms = new TextBox { Location = new Point(466, 66), Size = new Size(100, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F) };
            this.txtValorIcms.Leave += this.CustoManual_Leave;

            AddLbl(this.grpCustos, "Valor Frete (+):", 580, 48);
            this.txtValorFrete = new TextBox { Location = new Point(580, 66), Size = new Size(110, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F) };
            this.txtValorFrete.Leave += this.CustoManual_Leave;

            AddLbl(this.grpCustos, "Valor Total Produto (R$):", 710, 48);
            this.txtValorTotal = new TextBox { Location = new Point(710, 66), Size = new Size(150, 25), TextAlign = HorizontalAlignment.Right, ReadOnly = true, BackColor = Color.FromArgb(239, 246, 255), ForeColor = Color.Navy, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            this.grpCustos.Controls.AddRange(new Control[]
            {
                this.lblAvisoUnid, this.txtPreco, this.txtIpiPct, this.btnCalcIpi, this.txtValorIpi,
                this.txtIcmsPct, this.btnCalcIcms, this.txtValorIcms, this.txtValorFrete, this.txtValorTotal
            });

            AddLbl(this.tabDados, "Laudo Técnico / Especificações:", 16, 272);
            this.txtLaudoTecnico = new TextBox { Location = new Point(16, 290), Size = new Size(953, 190), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.tabDados.Controls.AddRange(new Control[]
            {
                this.txtCodigo, this.txtDescricao, this.txtCodFornecedor, this.cboFornecedor,
                this.txtUnidade, this.txtEstoque, this.txtEstoqueMinimo, this.txtCondPgto,
                this.grpCustos, this.txtLaudoTecnico
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 620);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmMateriasPrimas_KeyDown;
            this.Load += this.FrmMateriasPrimas_Load;
            this.Name = "FrmMateriasPrimas";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Matéria-Prima — Tecnocril";
        }

        private static void AddLbl(Control parent, string txt, int x, int y) =>
            parent.Controls.Add(new Label { Text = txt, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 8.5F) });

        private static Button CriarBotao(string txt, int x, int y, int w, int h, System.EventHandler click)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Size = new Size(w, h), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(180, 195, 210);
            b.Click += click;
            return b;
        }
    }
}
