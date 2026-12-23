using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmFechamentoObra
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
        private Button btnRecalcular;
        private Button btnImprimirDetalhado;
        private Button btnImprimirConsumo;
        private Button btnSair;
        private Label lblStatus;

        private TabControl tabMain;

        // ===== ABA 1: PESQUISA =====
        private TabPage tabPesquisa;
        private Panel pnlFiltrosPesq;
        private TextBox txtPesqObra;
        private ComboBox cboPesqPosicao;
        private CheckBox chkPesqArquivo;
        private Button btnPesquisar;
        private Button btnAtualizarTodas;
        private Button btnRelProdutividade;
        private Button btnRelFinanceiro;
        private Button btnExportarObras;
        private DataGridView dgvObras;
        private Panel pnlResumoPesq;
        private Label lblResumoPesq;

        // ===== ABA 2: FECHAMENTO & DIAGNÓSTICO =====
        private TabPage tabFechamento;
        private Panel pnlKpis;
        private Panel cardResultadoCaixa;
        private Label lblKpiCaixaTitulo;
        private Label lblKpiCaixaValor;
        private Label lblKpiCaixaSub;
        private Panel cardResultadoComp;
        private Label lblKpiCompTitulo;
        private Label lblKpiCompValor;
        private Label lblKpiCompSub;
        private Panel cardReceita;
        private Label lblKpiRecTitulo;
        private Label lblKpiRecValor;
        private Label lblKpiRecSub;
        private Panel cardGastos;
        private Label lblKpiGastosTitulo;
        private Label lblKpiGastosValor;
        private Label lblKpiGastosSub;
        private Panel cardProdutividade;
        private Label lblKpiProdTitulo;
        private Label lblKpiProdValor;
        private Label lblKpiProdSub;
        private Panel cardConsumo;
        private Label lblKpiConsTitulo;
        private Label lblKpiConsValor;
        private Label lblKpiConsSub;

        private Panel pnlCabecalho;
        private TextBox txtCodigo;
        private TextBox txtObra;
        private TextBox txtEndereco;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpTermino;
        private ComboBox cboPosicao;
        private ComboBox cboTipo;
        private NumericUpDown numEncargos;
        private NumericUpDown numHoraExtra;
        private NumericUpDown numJornada;
        private CheckBox chkIncluirEmpreiteiros;
        private CheckBox chkDescontarDevol;
        private CheckBox chkIncluirArqCalc;

        private GroupBox grpPropostas;
        private Button btnVincularPedido;
        private Button btnDesvincularPedido;
        private DataGridView dgvPropostas;

        private TabControl tabDetalhes;
        private TabPage tabDre;
        private DataGridView dgvDre;

        private TabPage tabItens;
        private DataGridView dgvItensPrevistos;

        private TabPage tabMateriais;
        private SplitContainer splMateriais;
        private DataGridView dgvMateriaisCusto;
        private TabControl tabMatInferior;
        private TabPage tabTransf;
        private DataGridView dgvTransferencias;
        private TabPage tabOfMp;
        private DataGridView dgvOfMp;

        private TabPage tabHoras;
        private DataGridView dgvHoras;

        private TabPage tabMedicoes;
        private SplitContainer splMedicoes;
        private DataGridView dgvMedicoes;
        private DataGridView dgvMedResumos;

        private TabPage tabFaturamentos;
        private SplitContainer splFat;
        private DataGridView dgvFaturamentos;
        private DataGridView dgvDuplicatas;

        private TabPage tabEmpreiteiros;
        private DataGridView dgvEmpreiteiros;

        private TabPage tabFuncObra;
        private Panel pnlFuncObraAcoes;
        private Button btnAlocarFunc;
        private Button btnRemoverFunc;
        private Button btnReservarFuncObra;
        private DataGridView dgvFuncObra;

        private TabPage tabPlanoObra;
        private Panel pnlPlanoObraAcoes;
        private Button btnNovaParcela;
        private Button btnAlternarStatusParcela;
        private Button btnExcluirParcela;
        private Button btnImprimirPlanoObra;
        private DataGridView dgvPlanoObra;

        // ===== ABA 3: GRÁFICOS & COMPARATIVO =====
        private TabPage tabGraficos;
        private SplitContainer splGraficos;
        private Chart chartFinanceiro;
        private SplitContainer splGrafDireita;
        private Chart chartCustosObra;
        private Chart chartFisicoObra;

        // ===== ABA 4: MOBILIZAÇÃO DE FUNCIONÁRIOS =====
        private TabPage tabMobilizacao;
        private Panel pnlMobFiltros;
        private DateTimePicker dtpMobAte;
        private CheckBox chkMobFechadas;
        private Button btnMobAtualizar;
        private Button btnMobReservar;
        private Button btnMobLiberar;
        private Button btnMobExportar;
        private DataGridView dgvMobilizacao;

        // ===== ABA 5: PLANO DE FATURAMENTO GLOBAL =====
        private TabPage tabPlanoGlobal;
        private Panel pnlPlanoFiltros;
        private DateTimePicker dtpPlanoDe;
        private DateTimePicker dtpPlanoAte;
        private ComboBox cboPlanoStatus;
        private ComboBox cboPlanoOrdem;
        private TextBox txtPlanoProp;
        private TextBox txtPlanoRazao;
        private TextBox txtPlanoObs;
        private Button btnPlanoPesquisar;
        private Button btnPlanoImprimir;
        private Button btnPlanoExportar;
        private DataGridView dgvPlanoGlobal;
        private Panel pnlPlanoResumo;
        private Label lblPlanoResumo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Topo
            this.pnlTopo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "FECHAMENTO E RESULTADO DE OBRAS", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 7) };
            this.lblSubtitulo = new Label { Text = "Análise de Lucro / Prejuízo (Caixa e Competência), Produtividade, Consumo Real, Mão de Obra e Plano de Faturamento", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(18, 30) };
            this.pnlTopo.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            // Barra de Ações
            this.pnlAcoes = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(241, 245, 249) };
            this.btnNovo = CriarBtnAcao("Novo [F2]", 10, 88, this.BtnNovo_Click);
            this.btnAlterar = CriarBtnAcao("Alterar", 104, 76, this.BtnAlterar_Click);
            this.btnSalvar = CriarBtnAcao("Salvar [F5]", 186, 88, this.BtnSalvar_Click);
            this.btnCancelar = CriarBtnAcao("Cancelar [F3]", 280, 94, this.BtnCancelar_Click);
            this.btnExcluir = CriarBtnAcao("Excluir [F4]", 380, 86, this.BtnExcluir_Click);
            this.btnRecalcular = CriarBtnAcao("Recalcular Obra", 474, 124, this.BtnRecalcular_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnImprimirDetalhado = CriarBtnAcao("Imp. Fechamento", 604, 122, this.BtnImprimirDetalhado_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnImprimirConsumo = CriarBtnAcao("Imp. Consumo", 732, 108, this.BtnImprimirConsumo_Click);
            this.btnSair = CriarBtnAcao("Sair [Esc]", 846, 82, this.BtnSair_Click);
            this.lblStatus = new Label { Text = "Pronto", AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138), Location = new Point(940, 14) };
            this.pnlAcoes.Controls.AddRange(new Control[]
            {
                this.btnNovo, this.btnAlterar, this.btnSalvar, this.btnCancelar, this.btnExcluir,
                this.btnRecalcular, this.btnImprimirDetalhado, this.btnImprimirConsumo, this.btnSair, this.lblStatus
            });

            this.tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };

            // =========================================================================
            // ABA 1: PESQUISA DE OBRAS
            // =========================================================================
            this.tabPesquisa = new TabPage("1. Pesquisa de Obras");
            this.pnlFiltrosPesq = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            var lblPObra = new Label { Text = "Obra / Endereço / Cód:", Location = new Point(10, 6), AutoSize = true };
            this.txtPesqObra = new TextBox { Location = new Point(10, 24), Width = 240 };
            this.txtPesqObra.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; this.BtnPesquisar_Click(s, e); } };

            var lblPPos = new Label { Text = "Posição:", Location = new Point(260, 6), AutoSize = true };
            this.cboPesqPosicao = new ComboBox { Location = new Point(260, 24), Width = 128, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboPesqPosicao.Items.AddRange(new object[] { "TODAS", "ANDAMENTO", "PARADA", "FECHADA" });
            this.cboPesqPosicao.SelectedIndex = 0;

            this.chkPesqArquivo = new CheckBox { Text = "Incluir Arquivo", Location = new Point(398, 26), AutoSize = true, Checked = true };

            this.btnPesquisar = CriarBtnAcao("Pesquisar", 506, 84, this.BtnPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPesquisar.Top = 20;
            this.btnAtualizarTodas = CriarBtnAcao("Atualizar Obras (Andamento)", 596, 192, this.BtnAtualizarTodas_Click, Color.FromArgb(22, 101, 52), Color.White);
            this.btnAtualizarTodas.Top = 20;
            this.btnRelProdutividade = CriarBtnAcao("Rel. Produtividade", 794, 128, this.BtnRelProdutividade_Click);
            this.btnRelProdutividade.Top = 20;
            this.btnRelFinanceiro = CriarBtnAcao("Rel. Financeiro", 928, 114, this.BtnRelFinanceiro_Click);
            this.btnRelFinanceiro.Top = 20;
            this.btnExportarObras = CriarBtnAcao("Exportar CSV", 1048, 98, this.BtnExportarObras_Click);
            this.btnExportarObras.Top = 20;

            this.pnlFiltrosPesq.Controls.AddRange(new Control[]
            {
                lblPObra, this.txtPesqObra, lblPPos, this.cboPesqPosicao, this.chkPesqArquivo,
                this.btnPesquisar, this.btnAtualizarTodas, this.btnRelProdutividade, this.btnRelFinanceiro, this.btnExportarObras
            });

            this.dgvObras = CriarGridPadrao();
            this.dgvObras.CellDoubleClick += this.DgvObras_CellDoubleClick;
            this.dgvObras.CellFormatting += this.DgvObras_CellFormatting;

            this.pnlResumoPesq = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.FromArgb(226, 232, 240) };
            this.lblResumoPesq = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            this.pnlResumoPesq.Controls.Add(this.lblResumoPesq);

            this.tabPesquisa.Controls.AddRange(new Control[] { this.dgvObras, this.pnlResumoPesq, this.pnlFiltrosPesq });

            // =========================================================================
            // ABA 2: FECHAMENTO & DIAGNÓSTICO
            // =========================================================================
            this.tabFechamento = new TabPage("2. Fechamento & Diagnóstico");

            // Faixa de KPIs Executivos
            this.pnlKpis = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(6) };
            this.cardResultadoCaixa = CriarKpiCard(8, 206, "RESULTADO CAIXA (PAGO - GASTOS)", out this.lblKpiCaixaTitulo, out this.lblKpiCaixaValor, out this.lblKpiCaixaSub, Color.FromArgb(22, 101, 52));
            this.cardResultadoComp = CriarKpiCard(220, 206, "PROJETADO (FATURADO - GASTOS)", out this.lblKpiCompTitulo, out this.lblKpiCompValor, out this.lblKpiCompSub, Color.FromArgb(30, 64, 175));
            this.cardReceita = CriarKpiCard(432, 206, "RECEBIDO / FATURADO", out this.lblKpiRecTitulo, out this.lblKpiRecValor, out this.lblKpiRecSub, Color.FromArgb(15, 118, 110));
            this.cardGastos = CriarKpiCard(644, 206, "GASTOS TOTAIS DA OBRA", out this.lblKpiGastosTitulo, out this.lblKpiGastosValor, out this.lblKpiGastosSub, Color.FromArgb(153, 27, 27));
            this.cardProdutividade = CriarKpiCard(856, 206, "PRODUTIVIDADE", out this.lblKpiProdTitulo, out this.lblKpiProdValor, out this.lblKpiProdSub, Color.FromArgb(107, 33, 168));
            this.cardConsumo = CriarKpiCard(1068, 206, "CONSUMO / METRAGEM", out this.lblKpiConsTitulo, out this.lblKpiConsValor, out this.lblKpiConsSub, Color.FromArgb(180, 83, 9));
            this.pnlKpis.Controls.AddRange(new Control[]
            {
                this.cardResultadoCaixa, this.cardResultadoComp, this.cardReceita,
                this.cardGastos, this.cardProdutividade, this.cardConsumo
            });

            // Cabeçalho + Parâmetros + Propostas Vinculadas
            this.pnlCabecalho = new Panel { Dock = DockStyle.Top, Height = 152, BackColor = Color.White };

            var lblCod = new Label { Text = "Cód:", Location = new Point(10, 6), AutoSize = true };
            this.txtCodigo = new TextBox { Location = new Point(10, 23), Width = 62, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            var lblObra = new Label { Text = "Nome da Obra:", Location = new Point(78, 6), AutoSize = true };
            this.txtObra = new TextBox { Location = new Point(78, 23), Width = 330 };

            var lblPos = new Label { Text = "Posição:", Location = new Point(414, 6), AutoSize = true };
            this.cboPosicao = new ComboBox { Location = new Point(414, 23), Width = 114, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboPosicao.Items.AddRange(new object[] { "ANDAMENTO", "PARADA", "FECHADA" });

            var lblTipo = new Label { Text = "Tipo:", Location = new Point(534, 6), AutoSize = true };
            this.cboTipo = new ComboBox { Location = new Point(534, 23), Width = 72, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboTipo.Items.AddRange(new object[] { "CN", "SN", "CSN" });

            var lblEnd = new Label { Text = "Endereço:", Location = new Point(10, 50), AutoSize = true };
            this.txtEndereco = new TextBox { Location = new Point(10, 67), Width = 330 };

            var lblDtIni = new Label { Text = "Início:", Location = new Point(346, 50), AutoSize = true };
            this.dtpInicio = new DateTimePicker { Location = new Point(346, 67), Width = 126, Format = DateTimePickerFormat.Short, ShowCheckBox = true };

            var lblDtTer = new Label { Text = "Término:", Location = new Point(478, 50), AutoSize = true };
            this.dtpTermino = new DateTimePicker { Location = new Point(478, 67), Width = 128, Format = DateTimePickerFormat.Short, ShowCheckBox = true };

            // Linha de Parâmetros do Motor de Cálculo
            var lblEnc = new Label { Text = "Encargos (%):", Location = new Point(10, 100), AutoSize = true, Font = new Font("Segoe UI", 8.2F, FontStyle.Bold) };
            this.numEncargos = new NumericUpDown { Location = new Point(10, 118), Width = 68, Minimum = 0, Maximum = 300, DecimalPlaces = 1, Value = 135M };

            var lblHe = new Label { Text = "HE (%):", Location = new Point(84, 100), AutoSize = true, Font = new Font("Segoe UI", 8.2F, FontStyle.Bold) };
            this.numHoraExtra = new NumericUpDown { Location = new Point(84, 118), Width = 60, Minimum = 0, Maximum = 200, DecimalPlaces = 0, Value = 50M };

            var lblJor = new Label { Text = "Jornada (h):", Location = new Point(150, 100), AutoSize = true, Font = new Font("Segoe UI", 8.2F, FontStyle.Bold) };
            this.numJornada = new NumericUpDown { Location = new Point(150, 118), Width = 58, Minimum = 1, Maximum = 24, DecimalPlaces = 1, Value = 9M };

            this.chkIncluirEmpreiteiros = new CheckBox { Text = "Somar Empreiteiros", Location = new Point(216, 120), AutoSize = true, Checked = true };
            this.chkDescontarDevol = new CheckBox { Text = "Descontar Devol. MP", Location = new Point(352, 120), AutoSize = true, Checked = true };
            this.chkIncluirArqCalc = new CheckBox { Text = "Base Unificada", Location = new Point(494, 120), AutoSize = true, Checked = true };

            // Painel direito: Propostas / Pedidos Vinculados
            this.grpPropostas = new GroupBox { Text = "PROPOSTAS / PEDIDOS VINCULADOS À OBRA", Font = new Font("Segoe UI", 8.3F, FontStyle.Bold), Location = new Point(618, 4), Size = new Size(654, 144), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            this.btnVincularPedido = CriarBtnAcao("+ Vincular Pedido", 8, 130, this.BtnVincularPedido_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnVincularPedido.Top = 18; this.btnVincularPedido.Height = 25;
            this.btnDesvincularPedido = CriarBtnAcao("- Desvincular", 144, 100, this.BtnDesvincularPedido_Click);
            this.btnDesvincularPedido.Top = 18; this.btnDesvincularPedido.Height = 25;
            this.dgvPropostas = CriarGridPadrao();
            this.dgvPropostas.Dock = DockStyle.None;
            this.dgvPropostas.Location = new Point(8, 48);
            this.dgvPropostas.Size = new Size(638, 90);
            this.dgvPropostas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grpPropostas.Controls.AddRange(new Control[] { this.btnVincularPedido, this.btnDesvincularPedido, this.dgvPropostas });

            this.pnlCabecalho.Controls.AddRange(new Control[]
            {
                lblCod, this.txtCodigo, lblObra, this.txtObra, lblPos, this.cboPosicao, lblTipo, this.cboTipo,
                lblEnd, this.txtEndereco, lblDtIni, this.dtpInicio, lblDtTer, this.dtpTermino,
                lblEnc, this.numEncargos, lblHe, this.numHoraExtra, lblJor, this.numJornada,
                this.chkIncluirEmpreiteiros, this.chkDescontarDevol, this.chkIncluirArqCalc, this.grpPropostas
            });

            // 9 Sub-abas de Detalhamento
            this.tabDetalhes = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.8F) };

            this.tabDre = new TabPage("DRE / Resultado");
            this.dgvDre = CriarGridPadrao();
            this.dgvDre.CellFormatting += this.DgvDre_CellFormatting;
            this.tabDre.Controls.Add(this.dgvDre);

            this.tabItens = new TabPage("Pedidos & Previsto");
            this.dgvItensPrevistos = CriarGridPadrao();
            this.tabItens.Controls.Add(this.dgvItensPrevistos);

            this.tabMateriais = new TabPage("Consumo & Custo MP");
            this.splMateriais = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 175 };
            this.dgvMateriaisCusto = CriarGridPadrao();
            this.splMateriais.Panel1.Controls.Add(this.dgvMateriaisCusto);
            this.tabMatInferior = new TabControl { Dock = DockStyle.Fill };
            this.tabTransf = new TabPage("Transferências da Obra (Entregue / Devolvido)");
            this.dgvTransferencias = CriarGridPadrao();
            this.tabTransf.Controls.Add(this.dgvTransferencias);
            this.tabOfMp = new TabPage("Matérias-Primas das OFs (Produção)");
            this.dgvOfMp = CriarGridPadrao();
            this.tabOfMp.Controls.Add(this.dgvOfMp);
            this.tabMatInferior.TabPages.AddRange(new TabPage[] { this.tabTransf, this.tabOfMp });
            this.splMateriais.Panel2.Controls.Add(this.tabMatInferior);
            this.tabMateriais.Controls.Add(this.splMateriais);

            this.tabHoras = new TabPage("Horas & Mão de Obra");
            this.dgvHoras = CriarGridPadrao();
            this.tabHoras.Controls.Add(this.dgvHoras);

            this.tabMedicoes = new TabPage("Medições");
            this.splMedicoes = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 155 };
            this.dgvMedicoes = CriarGridPadrao();
            this.dgvMedResumos = CriarGridPadrao();
            this.splMedicoes.Panel1.Controls.Add(this.dgvMedicoes);
            this.splMedicoes.Panel2.Controls.Add(this.dgvMedResumos);
            this.tabMedicoes.Controls.Add(this.splMedicoes);

            this.tabFaturamentos = new TabPage("Faturamentos & Duplicatas");
            this.splFat = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 155 };
            this.dgvFaturamentos = CriarGridPadrao();
            this.dgvDuplicatas = CriarGridPadrao();
            this.splFat.Panel1.Controls.Add(this.dgvFaturamentos);
            this.splFat.Panel2.Controls.Add(this.dgvDuplicatas);
            this.tabFaturamentos.Controls.Add(this.splFat);

            this.tabEmpreiteiros = new TabPage("Empreiteiros (Terceiros)");
            this.dgvEmpreiteiros = CriarGridPadrao();
            this.tabEmpreiteiros.Controls.Add(this.dgvEmpreiteiros);

            this.tabFuncObra = new TabPage("Funcionários Alocados");
            this.pnlFuncObraAcoes = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            this.btnAlocarFunc = CriarBtnAcao("+ Alocar Funcionário", 8, 146, this.BtnAlocarFunc_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnAlocarFunc.Top = 5;
            this.btnReservarFuncObra = CriarBtnAcao("Reservar / Obs", 160, 120, this.BtnReservarFuncObra_Click);
            this.btnReservarFuncObra.Top = 5;
            this.btnRemoverFunc = CriarBtnAcao("Remover Alocação", 286, 134, this.BtnRemoverFunc_Click);
            this.btnRemoverFunc.Top = 5;
            this.pnlFuncObraAcoes.Controls.AddRange(new Control[] { this.btnAlocarFunc, this.btnReservarFuncObra, this.btnRemoverFunc });
            this.dgvFuncObra = CriarGridPadrao();
            this.tabFuncObra.Controls.AddRange(new Control[] { this.dgvFuncObra, this.pnlFuncObraAcoes });

            this.tabPlanoObra = new TabPage("Plano de Faturamento");
            this.pnlPlanoObraAcoes = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            this.btnNovaParcela = CriarBtnAcao("+ Nova Parcela", 8, 118, this.BtnNovaParcela_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnNovaParcela.Top = 5;
            this.btnAlternarStatusParcela = CriarBtnAcao("Marcar Pago / Aberto", 132, 152, this.BtnAlternarStatusParcela_Click);
            this.btnAlternarStatusParcela.Top = 5;
            this.btnExcluirParcela = CriarBtnAcao("Excluir Parcela", 290, 116, this.BtnExcluirParcela_Click);
            this.btnExcluirParcela.Top = 5;
            this.btnImprimirPlanoObra = CriarBtnAcao("Imprimir Plano", 412, 116, this.BtnImprimirPlanoObra_Click);
            this.btnImprimirPlanoObra.Top = 5;
            this.pnlPlanoObraAcoes.Controls.AddRange(new Control[] { this.btnNovaParcela, this.btnAlternarStatusParcela, this.btnExcluirParcela, this.btnImprimirPlanoObra });
            this.dgvPlanoObra = CriarGridPadrao();
            this.tabPlanoObra.Controls.AddRange(new Control[] { this.dgvPlanoObra, this.pnlPlanoObraAcoes });

            this.tabDetalhes.TabPages.AddRange(new TabPage[]
            {
                this.tabDre, this.tabItens, this.tabMateriais, this.tabHoras,
                this.tabMedicoes, this.tabFaturamentos, this.tabEmpreiteiros,
                this.tabFuncObra, this.tabPlanoObra
            });

            this.tabFechamento.Controls.AddRange(new Control[] { this.tabDetalhes, this.pnlCabecalho, this.pnlKpis });

            // =========================================================================
            // ABA 3: GRÁFICOS & COMPARATIVO
            // =========================================================================
            this.tabGraficos = new TabPage("3. Gráficos & Comparativo");
            this.splGraficos = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 760 };
            this.chartFinanceiro = CriarChartBase("COMPARATIVO FINANCEIRO DAS OBRAS (TOP 12)");
            this.splGraficos.Panel1.Controls.Add(this.chartFinanceiro);

            this.splGrafDireita = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 280 };
            this.chartCustosObra = CriarChartBase("COMPOSIÇÃO DE CUSTOS DA OBRA SELECIONADA");
            this.chartFisicoObra = CriarChartBase("PREVISTO vs REALIZADO (m² e kg)");
            this.splGrafDireita.Panel1.Controls.Add(this.chartCustosObra);
            this.splGrafDireita.Panel2.Controls.Add(this.chartFisicoObra);
            this.splGraficos.Panel2.Controls.Add(this.splGrafDireita);
            this.tabGraficos.Controls.Add(this.splGraficos);

            // =========================================================================
            // ABA 4: MOBILIZAÇÃO DE FUNCIONÁRIOS
            // =========================================================================
            this.tabMobilizacao = new TabPage("4. Mobilização de Funcionários");
            this.pnlMobFiltros = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            var lblMobAte = new Label { Text = "Obras com término até:", Location = new Point(10, 17), AutoSize = true };
            this.dtpMobAte = new DateTimePicker { Location = new Point(152, 13), Width = 114, Format = DateTimePickerFormat.Short, Value = System.DateTime.Today.AddDays(30) };
            this.chkMobFechadas = new CheckBox { Text = "Incluir obras fechadas", Location = new Point(278, 16), AutoSize = true };
            this.btnMobAtualizar = CriarBtnAcao("Pesquisar", 436, 90, this.BtnMobAtualizar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnMobAtualizar.Top = 10;
            this.btnMobReservar = CriarBtnAcao("Reservar / Alterar Obs", 532, 152, this.BtnMobReservar_Click);
            this.btnMobReservar.Top = 10;
            this.btnMobLiberar = CriarBtnAcao("Liberar Reserva", 690, 118, this.BtnMobLiberar_Click);
            this.btnMobLiberar.Top = 10;
            this.btnMobExportar = CriarBtnAcao("Exportar CSV", 814, 102, this.BtnMobExportar_Click);
            this.btnMobExportar.Top = 10;
            this.pnlMobFiltros.Controls.AddRange(new Control[]
            {
                lblMobAte, this.dtpMobAte, this.chkMobFechadas,
                this.btnMobAtualizar, this.btnMobReservar, this.btnMobLiberar, this.btnMobExportar
            });
            this.dgvMobilizacao = CriarGridPadrao();
            this.dgvMobilizacao.CellFormatting += this.DgvMobilizacao_CellFormatting;
            this.tabMobilizacao.Controls.AddRange(new Control[] { this.dgvMobilizacao, this.pnlMobFiltros });

            // =========================================================================
            // ABA 5: PLANO DE FATURAMENTO GLOBAL
            // =========================================================================
            this.tabPlanoGlobal = new TabPage("5. Plano de Faturamento (Global)");
            this.pnlPlanoFiltros = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };
            var lblPDe = new Label { Text = "Venc. De:", Location = new Point(10, 6), AutoSize = true };
            this.dtpPlanoDe = new DateTimePicker { Location = new Point(10, 24), Width = 114, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            var lblPAte = new Label { Text = "Venc. Até:", Location = new Point(130, 6), AutoSize = true };
            this.dtpPlanoAte = new DateTimePicker { Location = new Point(130, 24), Width = 114, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            var lblPSt = new Label { Text = "Status:", Location = new Point(250, 6), AutoSize = true };
            this.cboPlanoStatus = new ComboBox { Location = new Point(250, 24), Width = 106, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboPlanoStatus.Items.AddRange(new object[] { "TODAS", "A - Aberto", "P - Pago" });
            this.cboPlanoStatus.SelectedIndex = 0;

            var lblPOrd = new Label { Text = "Ordenar por:", Location = new Point(362, 6), AutoSize = true };
            this.cboPlanoOrdem = new ComboBox { Location = new Point(362, 24), Width = 108, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboPlanoOrdem.Items.AddRange(new object[] { "VENCIMENTO", "PROPOSTA", "PLANO", "RAZAO" });
            this.cboPlanoOrdem.SelectedIndex = 0;

            var lblPProp = new Label { Text = "Prop./Plano:", Location = new Point(476, 6), AutoSize = true };
            this.txtPlanoProp = new TextBox { Location = new Point(476, 24), Width = 98 };
            var lblPRaz = new Label { Text = "Razão Social:", Location = new Point(580, 6), AutoSize = true };
            this.txtPlanoRazao = new TextBox { Location = new Point(580, 24), Width = 160 };
            var lblPObs = new Label { Text = "Obs / Local:", Location = new Point(746, 6), AutoSize = true };
            this.txtPlanoObs = new TextBox { Location = new Point(746, 24), Width = 140 };

            this.btnPlanoPesquisar = CriarBtnAcao("Pesquisar", 894, 86, this.BtnPlanoPesquisar_Click, Color.FromArgb(30, 64, 175), Color.White);
            this.btnPlanoPesquisar.Top = 20;
            this.btnPlanoImprimir = CriarBtnAcao("Imprimir", 986, 86, this.BtnPlanoImprimir_Click);
            this.btnPlanoImprimir.Top = 20;
            this.btnPlanoExportar = CriarBtnAcao("Exportar CSV", 1078, 98, this.BtnPlanoExportar_Click);
            this.btnPlanoExportar.Top = 20;

            this.pnlPlanoFiltros.Controls.AddRange(new Control[]
            {
                lblPDe, this.dtpPlanoDe, lblPAte, this.dtpPlanoAte, lblPSt, this.cboPlanoStatus,
                lblPOrd, this.cboPlanoOrdem, lblPProp, this.txtPlanoProp, lblPRaz, this.txtPlanoRazao,
                lblPObs, this.txtPlanoObs, this.btnPlanoPesquisar, this.btnPlanoImprimir, this.btnPlanoExportar
            });

            this.dgvPlanoGlobal = CriarGridPadrao();
            this.pnlPlanoResumo = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.FromArgb(226, 232, 240) };
            this.lblPlanoResumo = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Font = new Font("Segoe UI", 8.8F, FontStyle.Bold) };
            this.pnlPlanoResumo.Controls.Add(this.lblPlanoResumo);
            this.tabPlanoGlobal.Controls.AddRange(new Control[] { this.dgvPlanoGlobal, this.pnlPlanoResumo, this.pnlPlanoFiltros });

            this.tabMain.TabPages.AddRange(new TabPage[]
            {
                this.tabPesquisa, this.tabFechamento, this.tabGraficos, this.tabMobilizacao, this.tabPlanoGlobal
            });
            this.tabMain.SelectedIndexChanged += this.TabMain_SelectedIndexChanged;

            // Form
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1300, 760);
            this.Controls.AddRange(new Control[] { this.tabMain, this.pnlAcoes, this.pnlTopo });
            this.KeyPreview = true;
            this.KeyDown += this.FrmFechamentoObra_KeyDown;
            this.Load += this.FrmFechamentoObra_Load;
            this.MinimumSize = new Size(1180, 680);
            this.Name = "FrmFechamentoObra";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Fechamento e Resultado de Obras — Tecnocril";
            this.WindowState = FormWindowState.Maximized;
        }

        private static Button CriarBtnAcao(string texto, int x, int w, System.EventHandler onClick, Color? bg = null, Color? fg = null)
        {
            var btn = new Button
            {
                Text = texto,
                Location = new Point(x, 7),
                Size = new Size(w, 29),
                Font = new Font("Segoe UI", 8.3F, FontStyle.Bold),
                BackColor = bg ?? Color.White,
                ForeColor = fg ?? Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.Click += onClick;
            return btn;
        }

        private static Panel CriarKpiCard(int x, int w, string titulo, out Label lblTit, out Label lblVal, out Label lblSub, Color accent)
        {
            var card = new Panel
            {
                Location = new Point(x, 6),
                Size = new Size(w, 70),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            lblTit = new Label { Text = titulo, Location = new Point(10, 4), Size = new Size(w - 14, 15), Font = new Font("Segoe UI", 7.2F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            lblVal = new Label { Text = "R$ 0,00", Location = new Point(10, 21), Size = new Size(w - 14, 24), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = accent };
            lblSub = new Label { Text = "-", Location = new Point(10, 48), Size = new Size(w - 14, 17), Font = new Font("Segoe UI", 7.6F), ForeColor = Color.FromArgb(100, 116, 139) };
            card.Controls.AddRange(new Control[] { lblTit, lblVal, lblSub, bar });
            return card;
        }

        private static DataGridView CriarGridPadrao()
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

        private static Chart CriarChartBase(string titulo)
        {
            var ch = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            var area = new ChartArea("Main") { BackColor = Color.FromArgb(248, 250, 252) };
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            ch.ChartAreas.Add(area);
            ch.Legends.Add(new Legend("Leg") { Docking = Docking.Bottom });
            ch.Titles.Add(new Title(titulo, Docking.Top, new Font("Segoe UI", 9.5F, FontStyle.Bold), Color.FromArgb(30, 41, 59)));
            return ch;
        }
    }
}
