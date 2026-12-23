using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmFerramentas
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

        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqDesc;
        private TextBox txtPesqMarca;
        private DataGridView dgvPesquisa;

        private TabPage tabDados;
        private TextBox txtCodigo;
        private TextBox txtDescricao;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtValor;
        private TextBox txtEstoque;
        private ComboBox cboObra;
        private CheckBox chkDataCompra;
        private DateTimePicker dtpDataCompra;
        private CheckBox chkDataPerda;
        private DateTimePicker dtpDataPerda;
        private TextBox txtObs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "CADASTRO DE FERRAMENTAS / EQUIPAMENTOS", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBotao("Novo [F2]", 10, 7, 84, 32, this.BtnNovo_Click);
            this.btnAlterar = CriarBotao("Alterar", 98, 7, 72, 32, this.BtnAlterar_Click);
            this.btnSalvar = CriarBotao("Salvar [F5]", 174, 7, 88, 32, this.BtnSalvar_Click);
            this.btnCancelar = CriarBotao("Cancelar [F3]", 266, 7, 96, 32, this.BtnCancelar_Click);
            this.btnExcluir = CriarBotao("Excluir [F4]", 366, 7, 88, 32, this.BtnExcluir_Click);
            this.btnLocalizar = CriarBotao("Localizar", 458, 7, 78, 32, this.BtnLocalizar_Click);
            this.btnAnterior = CriarBotao("< Ant.", 542, 7, 62, 32, this.BtnAnterior_Click);
            this.btnProximo = CriarBotao("Próx. >", 608, 7, 62, 32, this.BtnProximo_Click);
            this.btnSair = CriarBotao("Sair [Esc]", 676, 7, 78, 32, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Modo Consulta", AutoSize = true, ForeColor = Color.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(764, 15) };
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir,
                this.btnLocalizar, this.btnAnterior, this.btnProximo, this.btnSair, this.lblStatus
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Pesquisa
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Descrição:", 12, 8);
            this.txtPesqDesc = new TextBox { Location = new Point(12, 26), Size = new Size(340, 23) };
            this.txtPesqDesc.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Marca:", 366, 8);
            this.txtPesqMarca = new TextBox { Location = new Point(366, 26), Size = new Size(260, 23) };
            this.txtPesqMarca.TextChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqDesc, this.txtPesqMarca });

            this.dgvPesquisa = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false
            };
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Dados
            this.tabDados = new TabPage("Dados da Ferramenta") { BackColor = Color.White };
            AddLbl(this.tabDados, "Código:", 18, 18);
            this.txtCodigo = new TextBox { Location = new Point(18, 36), Size = new Size(88, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            AddLbl(this.tabDados, "Descrição da Ferramenta:", 118, 18);
            this.txtDescricao = new TextBox { Location = new Point(118, 36), Size = new Size(540, 23), MaxLength = 100 };
            AddLbl(this.tabDados, "Estoque Atual:", 672, 18);
            this.txtEstoque = new TextBox { Location = new Point(672, 36), Size = new Size(110, 23), TextAlign = HorizontalAlignment.Right };
            AddLbl(this.tabDados, "Valor Unit. (R$):", 794, 18);
            this.txtValor = new TextBox { Location = new Point(794, 36), Size = new Size(120, 23), TextAlign = HorizontalAlignment.Right };

            AddLbl(this.tabDados, "Marca:", 18, 72);
            this.txtMarca = new TextBox { Location = new Point(18, 90), Size = new Size(260, 23), MaxLength = 50 };
            AddLbl(this.tabDados, "Modelo:", 290, 72);
            this.txtModelo = new TextBox { Location = new Point(290, 90), Size = new Size(260, 23), MaxLength = 50 };
            AddLbl(this.tabDados, "Uso em Obra (S/N):", 564, 72);
            this.cboObra = new ComboBox { Location = new Point(564, 90), Size = new Size(94, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboObra.Items.AddRange(new object[] { "N", "S" });

            this.chkDataCompra = new CheckBox { Text = "Data da Compra:", AutoSize = true, Location = new Point(18, 128) };
            this.chkDataCompra.CheckedChanged += (s, e) => this.dtpDataCompra.Enabled = this.chkDataCompra.Checked && !this.txtDescricao.ReadOnly;
            this.dtpDataCompra = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(18, 148), Size = new Size(125, 23), Enabled = false };
            this.chkDataPerda = new CheckBox { Text = "Data Última Perda:", AutoSize = true, Location = new Point(170, 128) };
            this.chkDataPerda.CheckedChanged += (s, e) => this.dtpDataPerda.Enabled = this.chkDataPerda.Checked && !this.txtDescricao.ReadOnly;
            this.dtpDataPerda = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(170, 148), Size = new Size(125, 23), Enabled = false };

            AddLbl(this.tabDados, "Observações:", 18, 188);
            this.txtObs = new TextBox { Location = new Point(18, 206), Size = new Size(896, 200), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.tabDados.Controls.AddRange(new Control[]
            {
                this.txtCodigo, this.txtDescricao, this.txtEstoque, this.txtValor,
                this.txtMarca, this.txtModelo, this.cboObra,
                this.chkDataCompra, this.dtpDataCompra, this.chkDataPerda, this.dtpDataPerda, this.txtObs
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(960, 560);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmFerramentas_KeyDown;
            this.Load += this.FrmFerramentas_Load;
            this.Name = "FrmFerramentas";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Ferramentas — Tecnocril";
        }

        private static void AddLbl(Control p, string txt, int x, int y) =>
            p.Controls.Add(new Label { Text = txt, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 8.5F) });

        private static Button CriarBotao(string txt, int x, int y, int w, int h, System.EventHandler click)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Size = new Size(w, h), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(180, 195, 210);
            b.Click += click;
            return b;
        }
    }
}
