using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    partial class FrmRetornoFerramenta
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private TabControl tabMain;

        // Aba Pesquisa
        private TabPage tabPesquisa;
        private Panel pnlFiltros;
        private TextBox txtPesqFunc;
        private TextBox txtPesqObra;
        private DataGridView dgvPesquisa;

        // Aba Dados do Retorno
        private TabPage tabDados;
        private Panel pnlCab;
        private TextBox txtCodigo;
        private TextBox txtFunc;
        private TextBox txtCargo;
        private TextBox txtPropN;
        private TextBox txtEndObra;
        private TextBox txtDataDisp;
        private TextBox txtDataPrev;
        private TextBox txtObs;

        private GroupBox grpDevol;
        private Panel pnlAcoesDevol;
        private DateTimePicker dtpDataRetorno;
        private Button btnRetornoTotal;
        private TextBox txtQdeParcial;
        private Button btnRetornoParcial;
        private Button btnVoltar;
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
            this.lblTitulo = new Label { Text = "RETORNO / DEVOLUÇÃO DE FERRAMENTAS AO ESTOQUE", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) };
            this.pnlTopo.Controls.Add(this.lblTitulo);

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Pesquisa
            this.tabPesquisa = new TabPage("Pesquisa");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(248, 250, 252) };
            AddLbl(this.pnlFiltros, "Funcionário:", 12, 8);
            this.txtPesqFunc = new TextBox { Location = new Point(12, 26), Size = new Size(300, 23) };
            this.txtPesqFunc.TextChanged += this.Filtro_Changed;
            AddLbl(this.pnlFiltros, "Obra / Proposta:", 326, 8);
            this.txtPesqObra = new TextBox { Location = new Point(326, 26), Size = new Size(320, 23) };
            this.txtPesqObra.TextChanged += this.Filtro_Changed;
            this.pnlFiltros.Controls.AddRange(new Control[] { this.txtPesqFunc, this.txtPesqObra });

            this.dgvPesquisa = CriarGrid();
            this.dgvPesquisa.CellDoubleClick += this.DgvPesquisa_CellDoubleClick;
            this.dgvPesquisa.KeyDown += this.DgvPesquisa_KeyDown;
            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvPesquisa, this.pnlFiltros });

            // Dados do Retorno
            this.tabDados = new TabPage("Dados do Retorno");
            this.pnlCab = new Panel { Dock = DockStyle.Top, Height = 154, BackColor = Color.White };
            AddLbl(this.pnlCab, "Cód.:", 14, 8);
            this.txtCodigo = RoBox(14, 26, 70);
            AddLbl(this.pnlCab, "Funcionário:", 94, 8);
            this.txtFunc = RoBox(94, 26, 300);
            AddLbl(this.pnlCab, "Cargo:", 404, 8);
            this.txtCargo = RoBox(404, 26, 180);
            AddLbl(this.pnlCab, "Nº Prop.:", 594, 8);
            this.txtPropN = RoBox(594, 26, 100);
            AddLbl(this.pnlCab, "Data Disp.:", 704, 8);
            this.txtDataDisp = RoBox(704, 26, 100);
            AddLbl(this.pnlCab, "Prev. Entrega:", 814, 8);
            this.txtDataPrev = RoBox(814, 26, 100);

            AddLbl(this.pnlCab, "Endereço da Obra:", 14, 56);
            this.txtEndObra = RoBox(14, 74, 460);
            AddLbl(this.pnlCab, "Observações:", 486, 56);
            this.txtObs = new TextBox { Location = new Point(486, 74), Size = new Size(460, 68), ReadOnly = true, Multiline = true, BackColor = Color.FromArgb(241, 245, 249) };
            this.pnlCab.Controls.AddRange(new Control[] { this.txtCodigo, this.txtFunc, this.txtCargo, this.txtPropN, this.txtDataDisp, this.txtDataPrev, this.txtEndObra, this.txtObs });

            this.grpDevol = new GroupBox { Text = "DEVOLUÇÃO DE FERRAMENTAS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.pnlAcoesDevol = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(240, 253, 244) };
            AddLbl(this.pnlAcoesDevol, "Data da Devolução:", 10, 6);
            this.dtpDataRetorno = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(10, 24), Size = new Size(110, 23), Font = new Font("Segoe UI", 8.5F) };
            this.btnRetornoTotal = CriarBotao("Entregar TODAS Ferramentas", 132, 20, 204, 30, this.BtnRetornoTotal_Click);
            this.btnRetornoTotal.ForeColor = Color.DarkGreen;

            AddLbl(this.pnlAcoesDevol, "Qde Parcial (item selec.):", 360, 6);
            this.txtQdeParcial = new TextBox { Location = new Point(360, 24), Size = new Size(100, 23), TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 8.5F) };
            this.btnRetornoParcial = CriarBotao("Entrega Parcial", 468, 20, 134, 30, this.BtnRetornoParcial_Click);
            this.btnRetornoParcial.ForeColor = Color.Navy;
            this.btnVoltar = CriarBotao("<< Voltar p/ Pesquisa", 790, 20, 154, 30, this.BtnVoltar_Click);
            this.pnlAcoesDevol.Controls.AddRange(new Control[] { this.dtpDataRetorno, this.btnRetornoTotal, this.txtQdeParcial, this.btnRetornoParcial, this.btnVoltar });

            this.dgvItens = CriarGrid();
            this.grpDevol.Controls.AddRange(new Control[] { this.dgvItens, this.pnlAcoesDevol });
            this.tabDados.Controls.AddRange(new Control[] { this.grpDevol, this.pnlCab });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisa, this.tabDados });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(990, 630);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmRetornoFerramenta_Load;
            this.Name = "FrmRetornoFerramenta";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Retorno de Ferramentas — Tecnocril";
        }

        private static TextBox RoBox(int x, int y, int w) => new TextBox { Location = new Point(x, y), Size = new Size(w, 23), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
        private static void AddLbl(Control p, string txt, int x, int y) => p.Controls.Add(new Label { Text = txt, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 8.5F) });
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
