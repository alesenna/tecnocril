using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Rh
{
    partial class FrmFolhaPagamento
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Panel pnlKpis;
        private Label lblKpiBrutoVal;
        private Label lblKpiBrutoSub;
        private Label lblKpiDescVal;
        private Label lblKpiDescSub;
        private Label lblKpiLiqVal;
        private Label lblKpiLiqSub;
        private Label lblKpiFinalVal;
        private Label lblKpiFinalSub;

        private TabControl tabMain;

        // Aba 1: Folha Mensal
        private TabPage tabFolha;
        private Panel pnlFiltros;
        private NumericUpDown numMes;
        private NumericUpDown numAno;
        private DateTimePicker dtpPontoDe;
        private DateTimePicker dtpPontoAte;
        private NumericUpDown numDsr;
        private NumericUpDown numHorasMes;
        private NumericUpDown numPctAdiant;
        private ComboBox cboFatorHe;
        private ComboBox cboTipoEnt;
        private CheckBox chkSoConfirmado;
        private CheckBox chkSindical;
        private Button btnConsultar;
        private Button btnGerarFolha;
        private Button btnEditarItem;
        private Button btnImprimirContracheque;
        private Button btnImprimirFolhaGeral;
        private Button btnEnviarContasPagar;
        private Button btnExportarCsv;
        private Button btnSair;
        private DataGridView dgvFolha;

        // Aba 2: Adiantamento Salarial
        private TabPage tabAdiantamento;
        private Panel pnlAdiantBar;
        private Label lblResumoAdiant;
        private Button btnLancarAdiantPagar;
        private DataGridView dgvAdiantamento;

        // Aba 3: Parâmetros da Folha
        private TabPage tabParametros;
        private TextBox txtSalMinimo;
        private TextBox txtSalServente;
        private TextBox txtCestaBasica;
        private TextBox txtInsalubridade;
        private TextBox txtValeTransp;
        private TextBox txtCafeManha;
        private TextBox txtContConfed;
        private TextBox txtInssMenor;
        private TextBox txtInssAcima;
        private TextBox txtInssV1;
        private TextBox txtInssV2;
        private TextBox txtInssV3;
        private TextBox txtSalFamV1;
        private TextBox txtSalFamV2;
        private TextBox txtSalFamPg1;
        private TextBox txtSalFamPg2;
        private Button btnSalvarParam;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "FOLHA DE PAGAMENTO, ADIANTAMENTO & CONTRACHEQUES", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Apuração integrada ao ponto (sem sobrescrever meses anteriores nem quebrar virada de ano), Salário-Família no líquido, FGTS 8% e integração ao Contas a Pagar", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.FromArgb(241, 245, 249) };
            var c1 = CriarKpi(10, 295, "TOTAL BRUTO DA FOLHA", out this.lblKpiBrutoVal, out this.lblKpiBrutoSub, Color.FromArgb(30, 64, 175));
            var c2 = CriarKpi(315, 295, "TOTAL DESCONTOS (INSS/ADIANT/VT)", out this.lblKpiDescVal, out this.lblKpiDescSub, Color.FromArgb(153, 27, 27));
            var c3 = CriarKpi(620, 295, "TOTAL LÍQUIDO (FOLHA)", out this.lblKpiLiqVal, out this.lblKpiLiqSub, Color.FromArgb(22, 101, 52));
            var c4 = CriarKpi(925, 295, "TOTAL A PAGAR FINAL (+ HE) / FGTS", out this.lblKpiFinalVal, out this.lblKpiFinalSub, Color.FromArgb(107, 33, 168));
            this.pnlKpis.Controls.AddRange(new Control[] { c1, c2, c3, c4 });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // Aba 1: Folha
            this.tabFolha = new TabPage("1. Folha de Pagamento Mensal");
            this.pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Color.White };

            var lM = new Label { Text = "Mês:", Location = new Point(10, 6), AutoSize = true };
            this.numMes = new NumericUpDown { Location = new Point(10, 24), Width = 52, Minimum = 1, Maximum = 12, Value = System.DateTime.Today.Month };
            var lA = new Label { Text = "Ano:", Location = new Point(68, 6), AutoSize = true };
            this.numAno = new NumericUpDown { Location = new Point(68, 24), Width = 66, Minimum = 2000, Maximum = 2099, Value = System.DateTime.Today.Year };

            var lP1 = new Label { Text = "Ponto De:", Location = new Point(142, 6), AutoSize = true };
            this.dtpPontoDe = new DateTimePicker { Location = new Point(142, 24), Width = 102, Format = DateTimePickerFormat.Short };
            var lP2 = new Label { Text = "Ponto Até:", Location = new Point(250, 6), AutoSize = true };
            this.dtpPontoAte = new DateTimePicker { Location = new Point(250, 24), Width = 102, Format = DateTimePickerFormat.Short };

            var lD = new Label { Text = "DSR (d):", Location = new Point(360, 6), AutoSize = true };
            this.numDsr = new NumericUpDown { Location = new Point(360, 24), Width = 54, Minimum = 0, Maximum = 12, Value = 5 };
            var lH = new Label { Text = "Horas Mês:", Location = new Point(422, 6), AutoSize = true };
            this.numHorasMes = new NumericUpDown { Location = new Point(422, 24), Width = 68, Minimum = 0, Maximum = 300, DecimalPlaces = 1, Value = 180 };

            var lAd = new Label { Text = "Adiant. %:", Location = new Point(498, 6), AutoSize = true };
            this.numPctAdiant = new NumericUpDown { Location = new Point(498, 24), Width = 60, Minimum = 0, Maximum = 60, DecimalPlaces = 0, Value = 40 };

            var lHe = new Label { Text = "Adicional HE:", Location = new Point(566, 6), AutoSize = true };
            this.cboFatorHe = new ComboBox { Location = new Point(566, 24), Width = 112, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboFatorHe.Items.AddRange(new object[] { "50% (1,5x)", "100% (2,0x)" });
            this.cboFatorHe.SelectedIndex = 0;

            var lTp = new Label { Text = "Entrega:", Location = new Point(686, 6), AutoSize = true };
            this.cboTipoEnt = new ComboBox { Location = new Point(686, 24), Width = 78, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboTipoEnt.Items.AddRange(new object[] { "TODOS", "CX", "ENV", "MET" });
            this.cboTipoEnt.SelectedIndex = 0;

            this.chkSoConfirmado = new CheckBox { Text = "Só Ponto Confirmado", Location = new Point(772, 26), AutoSize = true, Checked = true };
            this.chkSindical = new CheckBox { Text = "Desc. Sindical (1d)", Location = new Point(926, 26), AutoSize = true, Checked = false };

            // Linha 2 de botões
            this.btnConsultar = CriarBtn("Consultar Mês", 10, 114, this.BtnConsultar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnConsultar.Top = 62;
            this.btnGerarFolha = CriarBtn("Gerar / Apurar Folha", 130, 146, this.BtnGerarFolha_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnGerarFolha.Top = 62;
            this.btnEditarItem = CriarBtn("Editar Funcionário", 282, 128, this.BtnEditarItem_Click);
            this.btnEditarItem.Top = 62;
            this.btnImprimirContracheque = CriarBtn("Imprimir Contracheque", 416, 154, this.BtnImprimirContracheque_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnImprimirContracheque.Top = 62;
            this.btnImprimirFolhaGeral = CriarBtn("Imp. Folha Geral", 576, 122, this.BtnImprimirFolhaGeral_Click);
            this.btnImprimirFolhaGeral.Top = 62;
            this.btnEnviarContasPagar = CriarBtn("Lançar no Contas a Pagar", 704, 166, this.BtnEnviarContasPagar_Click, Color.FromArgb(153, 27, 27), Color.White);
            this.btnEnviarContasPagar.Top = 62;
            this.btnExportarCsv = CriarBtn("Exportar CSV", 876, 100, this.BtnExportarCsv_Click);
            this.btnExportarCsv.Top = 62;
            this.btnSair = CriarBtn("Sair [Esc]", 982, 82, (s, e) => Close());
            this.btnSair.Top = 62;

            this.pnlFiltros.Controls.AddRange(new Control[]
            {
                lM, this.numMes, lA, this.numAno, lP1, this.dtpPontoDe, lP2, this.dtpPontoAte,
                lD, this.numDsr, lH, this.numHorasMes, lAd, this.numPctAdiant, lHe, this.cboFatorHe,
                lTp, this.cboTipoEnt, this.chkSoConfirmado, this.chkSindical,
                this.btnConsultar, this.btnGerarFolha, this.btnEditarItem, this.btnImprimirContracheque,
                this.btnImprimirFolhaGeral, this.btnEnviarContasPagar, this.btnExportarCsv, this.btnSair
            });

            this.dgvFolha = CriarGrid();
            this.dgvFolha.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) this.BtnEditarItem_Click(s, e); };
            this.tabFolha.Controls.AddRange(new Control[] { this.dgvFolha, this.pnlFiltros });

            // Aba 2: Adiantamento Salarial
            this.tabAdiantamento = new TabPage("2. Adiantamento Salarial (Quinzena / Vale)");
            this.pnlAdiantBar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.White };
            this.btnLancarAdiantPagar = CriarBtn("Lançar Adiantamento no Contas a Pagar", 10, 248, this.BtnLancarAdiantPagar_Click, Color.FromArgb(153, 27, 27), Color.White);
            this.btnLancarAdiantPagar.Top = 8;
            this.lblResumoAdiant = new Label { Text = "Total Adiantamentos: R$ 0,00", Location = new Point(272, 14), AutoSize = true, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 64, 175) };
            this.pnlAdiantBar.Controls.AddRange(new Control[] { this.btnLancarAdiantPagar, this.lblResumoAdiant });
            this.dgvAdiantamento = CriarGrid();
            this.tabAdiantamento.Controls.AddRange(new Control[] { this.dgvAdiantamento, this.pnlAdiantBar });

            // Aba 3: Parâmetros da Folha
            this.tabParametros = new TabPage("3. Parâmetros da Folha (INSS / Sal. Família / Benefícios)");
            this.tabParametros.BackColor = Color.White;
            int y = 18;
            AddParamField(this.tabParametros, "Salário Mínimo (R$):", 20, y, out this.txtSalMinimo);
            AddParamField(this.tabParametros, "Salário Servente (R$):", 230, y, out this.txtSalServente);
            AddParamField(this.tabParametros, "Valor Cesta Básica (R$):", 440, y, out this.txtCestaBasica);
            y += 62;
            AddParamField(this.tabParametros, "Insalubridade (fator ex: 0,20):", 20, y, out this.txtInsalubridade);
            AddParamField(this.tabParametros, "Vale Transporte (fator ex: 0,06):", 230, y, out this.txtValeTransp);
            AddParamField(this.tabParametros, "Café da Manhã (fator ex: 0,01):", 440, y, out this.txtCafeManha);
            AddParamField(this.tabParametros, "Contrib. Confed. (fator ex: 0,01):", 650, y, out this.txtContConfed);
            y += 68;
            AddParamField(this.tabParametros, "INSS Faixa 1 Até (R$):", 20, y, out this.txtInssMenor);
            AddParamField(this.tabParametros, "INSS Faixa 2 Até (R$):", 230, y, out this.txtInssAcima);
            AddParamField(this.tabParametros, "INSS Alíq. 1 (ex: 0,075):", 440, y, out this.txtInssV1);
            AddParamField(this.tabParametros, "INSS Alíq. 2 (ex: 0,09):", 650, y, out this.txtInssV2);
            AddParamField(this.tabParametros, "INSS Alíq. 3 (ex: 0,12):", 860, y, out this.txtInssV3);
            y += 68;
            AddParamField(this.tabParametros, "Sal. Família Limite 1 (R$):", 20, y, out this.txtSalFamV1);
            AddParamField(this.tabParametros, "Sal. Família Limite 2 (R$):", 230, y, out this.txtSalFamV2);
            AddParamField(this.tabParametros, "Sal. Família Valor 1 (R$):", 440, y, out this.txtSalFamPg1);
            AddParamField(this.tabParametros, "Sal. Família Valor 2 (R$):", 650, y, out this.txtSalFamPg2);

            this.btnSalvarParam = CriarBtn("Salvar Parâmetros da Folha", 20, 220, this.BtnSalvarParam_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnSalvarParam.Top = y + 72;
            this.btnSalvarParam.Height = 34;
            this.tabParametros.Controls.Add(this.btnSalvarParam);

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabFolha, this.tabAdiantamento, this.tabParametros });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1260, 740);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlKpis, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            this.Load += this.FrmFolhaPagamento_Load;
            this.MinimumSize = new Size(1140, 640);
            this.Name = "FrmFolhaPagamento";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Folha de Pagamento e Adiantamentos — Tecnocril";
            this.WindowState = FormWindowState.Maximized;
        }

        private static void AddParamField(Control parent, string label, int x, int y, out TextBox txt)
        {
            var l = new Label { Text = label, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            txt = new TextBox { Location = new Point(x, y + 20), Width = 185 };
            parent.Controls.AddRange(new Control[] { l, txt });
        }

        private static Panel CriarKpi(int x, int w, string tit, out Label lblVal, out Label lblSub, Color cor)
        {
            var p = new Panel { Location = new Point(x, 6), Size = new Size(w, 64), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = cor };
            var lt = new Label { Text = tit, Location = new Point(10, 4), Size = new Size(w - 14, 15), Font = new Font("Segoe UI", 7.6F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            lblVal = new Label { Text = "R$ 0,00", Location = new Point(10, 20), Size = new Size(w - 14, 23), Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = cor };
            lblSub = new Label { Text = "-", Location = new Point(10, 44), Size = new Size(w - 14, 16), Font = new Font("Segoe UI", 7.6F), ForeColor = Color.FromArgb(100, 116, 139) };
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
