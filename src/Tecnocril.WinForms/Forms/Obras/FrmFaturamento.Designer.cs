using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmFaturamento
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private Label lblPedidoTopo, lblFatContagem, lblDupResumo;
        private TabControl tabMain, tabFatSub;
        private TabPage tabPedidos, tabFaturamento, tabDuplicatas, tabObservacoes;
        private TabPage tabSubDesc, tabSubAcres, tabSubTotais;

        // Aba 1
        private TextBox txtPesqPropN, txtPesqRazao, txtPesqObra;
        private CheckBox chkIncluirArquivo;
        private Button btnPesquisar;
        private DataGridView dgvPedidos, dgvProdPedido;

        // Aba 2
        private Button btnGerarFatInicial, btnProxFat, btnAlterar, btnConfirma, btnCancelar, btnExcluirFat, btnFatAnterior, btnFatProxima, btnMudarNFat, btnSair;
        private TextBox txtCodFatN, txtFatNum, txtPraca, txtMedicaoN, txtMedicaoCod, txtVendedorFat;
        private DateTimePicker dtpDataFat;
        private TextBox txtRazaoFat, txtEndFat, txtCidFat, txtCepFat, txtEstFat, txtInscFat, txtCnpjFat;
        private Button btnBuscarCep, btnIncMedicao, btnIncPedido, btnExcItemFat, btnCalcSeguridade;
        private ComboBox cmbCondPgto;
        private DataGridView dgvFatItens;

        // Sub-abas Descontos / Acréscimos / Totais
        private NumericUpDown numDesc1, numDesc2, numDesc3, numDesc4, numDesc5, numDesc6;
        private TextBox txtDescDesc1, txtDescDesc2, txtDescDesc3, txtDescDesc4, txtDescDesc5, txtDescDesc6;
        private TextBox txtPct1, txtPct2, txtPct3, txtPct4, txtPct5, txtPct6;
        private Button btnAplicarDescPct;
        private NumericUpDown numAcres1, numAcres2, numAcres3, numAcres4;
        private TextBox txtDescAcres1, txtDescAcres2, txtDescAcres3, txtDescAcres4;
        private NumericUpDown numTotalBruto;
        private TextBox txtTotalAcres, txtTotalDesc, txtTotalLiq, txtReajPct;
        private Button btnCalcBruto, btnReajUnit;

        // Aba 3 Duplicatas
        private Button btnGerarDup, btnSalvarDup, btnApagarDup, btnImprimirDup;
        private CheckBox chkVencLivre;
        private TextBox txtVencLivre, txtPracaDup;
        private DataGridView dgvDuplicatas;

        // Aba 4 Observações
        private TextBox txtDescServ, txtObsFat, txtObsDesc1, txtObsDesc2, txtObsDesc3, txtObsDesc4, txtObsDesc5, txtObsDesc6;
        private CheckBox chkObs1, chkObs2, chkObs3, chkObs4, chkObs5, chkObs6, chkOcultarQdeUnit;
        private Button btnTextoPadraoServ, btnSalvarObs, btnImprimirFatura;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider = new ErrorProvider(this.components);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(24, 38, 63) };
            pnlTop.Controls.Add(new Label { Text = "FATURAMENTO / FATURAR MEDIÇÃO", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 8) });
            this.lblPedidoTopo = new Label { Text = "", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.Gold, AutoSize = true, Location = new Point(360, 11) };
            pnlTop.Controls.Add(this.lblPedidoTopo);

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabPedidos = new TabPage("Pedidos e Propostas");
            this.tabFaturamento = new TabPage("Faturamento");
            this.tabDuplicatas = new TabPage("Duplicatas Cliente");
            this.tabObservacoes = new TabPage("Observações");

            // === ABA 1: PEDIDOS E PROPOSTAS ===
            this.txtPesqPropN = new TextBox { Location = new Point(12, 28), Size = new Size(140, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropN.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(160, 28), Size = new Size(300, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(468, 28), Size = new Size(290, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(766, 26), Size = new Size(94, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.chkIncluirArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(872, 30) };

            this.dgvPedidos = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 74), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1074, 290)
            };
            this.dgvPedidos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Proposta", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Nº Pedido", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 28F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 13F }
            });
            this.dgvPedidos.SelectionChanged += new System.EventHandler(this.DgvPedidos_SelectionChanged);
            this.dgvPedidos.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPedidos_CellDoubleClick);
            this.dgvPedidos.KeyDown += new KeyEventHandler(this.DgvPedidos_KeyDown);

            this.dgvProdPedido = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 388), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1074, 200)
            };
            this.dgvProdPedido.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 46F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Metros", FillWeight = 14F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço Base", FillWeight = 16F, DefaultCellStyle = { Format = "N2" } }
            });

            this.tabPedidos.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº Proposta:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPropN,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(160, 12) }, this.txtPesqRazao,
                new Label { Text = "Endereço da Obra:", AutoSize = true, Location = new Point(468, 12) }, this.txtPesqObra,
                this.btnPesquisar, this.chkIncluirArquivo,
                new Label { Text = "ESCOLHA O PEDIDO / OBRA (duplo clique para ir ao Faturamento):", AutoSize = true, Location = new Point(12, 56), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvPedidos,
                new Label { Text = "Produtos do Pedido Selecionado:", AutoSize = true, Location = new Point(12, 370), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvProdPedido
            });

            // === ABA 2: FATURAMENTO ===
            var pnlBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnGerarFatInicial = new Button { Text = "Gerar Fat. Inicial", Location = new Point(8, 7), Size = new Size(112, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarFatInicial.Click += new System.EventHandler(this.BtnGerarFatInicial_Click);
            this.btnProxFat = new Button { Text = "Incluir Próx. Fat.", Location = new Point(124, 7), Size = new Size(112, 30) };
            this.btnProxFat.Click += new System.EventHandler(this.BtnProxFat_Click);
            this.btnAlterar = new Button { Text = "Alterar", Location = new Point(240, 7), Size = new Size(68, 30) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnConfirma = new Button { Text = "Confirma", Location = new Point(312, 7), Size = new Size(76, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnConfirma.Click += new System.EventHandler(this.BtnConfirma_Click);
            this.btnCancelar = new Button { Text = "Cancelar", Location = new Point(392, 7), Size = new Size(72, 30) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            this.btnExcluirFat = new Button { Text = "Excluir Fat.", Location = new Point(468, 7), Size = new Size(82, 30) };
            this.btnExcluirFat.Click += new System.EventHandler(this.BtnExcluirFat_Click);
            this.btnFatAnterior = new Button { Text = "< Fat.", Location = new Point(558, 7), Size = new Size(56, 30) };
            this.btnFatAnterior.Click += new System.EventHandler(this.BtnFatAnterior_Click);
            this.btnFatProxima = new Button { Text = "Fat. >", Location = new Point(618, 7), Size = new Size(56, 30) };
            this.btnFatProxima.Click += new System.EventHandler(this.BtnFatProxima_Click);
            this.lblFatContagem = new Label { Text = "", AutoSize = true, Location = new Point(682, 15), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.Maroon };
            this.btnMudarNFat = new Button { Text = "Mudar Nº Fat.", Location = new Point(888, 7), Size = new Size(102, 30) };
            this.btnMudarNFat.Click += new System.EventHandler(this.BtnMudarNFat_Click);
            this.btnSair = new Button { Text = "Sair", Location = new Point(998, 7), Size = new Size(88, 30) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);
            pnlBar.Controls.AddRange(new Control[] { this.btnGerarFatInicial, this.btnProxFat, this.btnAlterar, this.btnConfirma, this.btnCancelar, this.btnExcluirFat, this.btnFatAnterior, this.btnFatProxima, this.lblFatContagem, this.btnMudarNFat, this.btnSair });

            // Cabeçalho Fatura + Sacado
            this.txtCodFatN = new TextBox { Location = new Point(12, 66), Size = new Size(124, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), MaxLength = 15 };
            this.txtFatNum = new TextBox { Location = new Point(144, 66), Size = new Size(52, 22), ReadOnly = true };
            this.dtpDataFat = new DateTimePicker { Location = new Point(204, 66), Size = new Size(106, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtPraca = new TextBox { Location = new Point(318, 66), Size = new Size(156, 22), MaxLength = 50 };
            this.txtMedicaoN = new TextBox { Location = new Point(482, 66), Size = new Size(76, 22), ReadOnly = true };
            this.txtMedicaoCod = new TextBox { Location = new Point(566, 66), Size = new Size(76, 22), ReadOnly = true };
            this.txtVendedorFat = new TextBox { Location = new Point(650, 66), Size = new Size(184, 22), ReadOnly = true };
            this.cmbCondPgto = new ComboBox { Location = new Point(842, 66), Size = new Size(244, 22), DropDownStyle = ComboBoxStyle.DropDown };

            this.txtRazaoFat = new TextBox { Location = new Point(12, 108), Size = new Size(364, 22), MaxLength = 100 };
            this.txtCnpjFat = new TextBox { Location = new Point(384, 108), Size = new Size(154, 22), MaxLength = 18 };
            this.txtInscFat = new TextBox { Location = new Point(546, 108), Size = new Size(126, 22), MaxLength = 30 };
            this.txtCepFat = new TextBox { Location = new Point(680, 108), Size = new Size(88, 22), MaxLength = 9 };
            this.btnBuscarCep = new Button { Text = "CEP", Location = new Point(772, 106), Size = new Size(44, 26) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtEndFat = new TextBox { Location = new Point(12, 150), Size = new Size(600, 22), MaxLength = 100 };
            this.txtCidFat = new TextBox { Location = new Point(620, 150), Size = new Size(230, 22), MaxLength = 50 };
            this.txtEstFat = new TextBox { Location = new Point(858, 150), Size = new Size(46, 22), MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            this.btnCalcSeguridade = new Button { Text = "Seguridade (11% s/ 50%)", Location = new Point(912, 148), Size = new Size(174, 26), Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            this.btnCalcSeguridade.Click += new System.EventHandler(this.BtnCalcSeguridade_Click);

            // Produtos Faturados
            this.btnIncMedicao = new Button { Text = "Incluir de Medição (60%/40%)", Location = new Point(12, 182), Size = new Size(188, 26), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnIncMedicao.Click += new System.EventHandler(this.BtnIncMedicao_Click);
            this.btnIncPedido = new Button { Text = "Incluir do Pedido", Location = new Point(206, 182), Size = new Size(126, 26) };
            this.btnIncPedido.Click += new System.EventHandler(this.BtnIncPedido_Click);
            this.btnExcItemFat = new Button { Text = "Excluir Item", Location = new Point(338, 182), Size = new Size(96, 26) };
            this.btnExcItemFat.Click += new System.EventHandler(this.BtnExcItemFat_Click);

            this.dgvFatItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 214), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1074, 150)
            };
            this.dgvFatItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Qtde", HeaderText = "Qtde", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Unid", HeaderText = "Unid", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DescProd", HeaderText = "Descrição do Produto / Serviço", FillWeight = 52F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Unitario", HeaderText = "Unitário", FillWeight = 15F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Total", HeaderText = "Total", FillWeight = 15F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvFatItens.CellEndEdit += new DataGridViewCellEventHandler(this.DgvFatItens_CellEndEdit);

            // Sub-Abas: Descontos / Acréscimos / Totais
            this.tabFatSub = new TabControl { Location = new Point(12, 372), Size = new Size(1074, 218) };
            this.tabSubDesc = new TabPage("Descontos (6)");
            this.tabSubAcres = new TabPage("Acréscimos (4)");
            this.tabSubTotais = new TabPage("Totais");

            this.numDesc1 = CriarNum(12, 26); this.txtDescDesc1 = new TextBox { Location = new Point(136, 26), Size = new Size(340, 22), MaxLength = 100 }; this.txtPct1 = new TextBox { Location = new Point(484, 26), Size = new Size(52, 22) };
            this.numDesc2 = CriarNum(12, 56); this.txtDescDesc2 = new TextBox { Location = new Point(136, 56), Size = new Size(340, 22), MaxLength = 100 }; this.txtPct2 = new TextBox { Location = new Point(484, 56), Size = new Size(52, 22) };
            this.numDesc3 = CriarNum(12, 86); this.txtDescDesc3 = new TextBox { Location = new Point(136, 86), Size = new Size(340, 22), MaxLength = 100 }; this.txtPct3 = new TextBox { Location = new Point(484, 86), Size = new Size(52, 22) };
            this.numDesc4 = CriarNum(554, 26); this.txtDescDesc4 = new TextBox { Location = new Point(678, 26), Size = new Size(306, 22), MaxLength = 100 }; this.txtPct4 = new TextBox { Location = new Point(992, 26), Size = new Size(52, 22) };
            this.numDesc5 = CriarNum(554, 56); this.txtDescDesc5 = new TextBox { Location = new Point(678, 56), Size = new Size(306, 22), MaxLength = 100 }; this.txtPct5 = new TextBox { Location = new Point(992, 56), Size = new Size(52, 22) };
            this.numDesc6 = CriarNum(554, 86); this.txtDescDesc6 = new TextBox { Location = new Point(678, 86), Size = new Size(306, 22), MaxLength = 100 }; this.txtPct6 = new TextBox { Location = new Point(992, 86), Size = new Size(52, 22) };
            this.btnAplicarDescPct = new Button { Text = "Calcular Descontos por %", Location = new Point(12, 122), Size = new Size(192, 28) };
            this.btnAplicarDescPct.Click += new System.EventHandler(this.BtnAplicarDescPct_Click);
            this.tabSubDesc.Controls.AddRange(new Control[]
            {
                new Label { Text = "Valor (R$)", AutoSize = true, Location = new Point(12, 8) }, new Label { Text = "Descrição Desconto 1..3", AutoSize = true, Location = new Point(136, 8) }, new Label { Text = "%", AutoSize = true, Location = new Point(496, 8) },
                new Label { Text = "Valor (R$)", AutoSize = true, Location = new Point(554, 8) }, new Label { Text = "Descrição Desconto 4..6", AutoSize = true, Location = new Point(678, 8) }, new Label { Text = "%", AutoSize = true, Location = new Point(1004, 8) },
                this.numDesc1, this.txtDescDesc1, this.txtPct1, this.numDesc2, this.txtDescDesc2, this.txtPct2, this.numDesc3, this.txtDescDesc3, this.txtPct3,
                this.numDesc4, this.txtDescDesc4, this.txtPct4, this.numDesc5, this.txtDescDesc5, this.txtPct5, this.numDesc6, this.txtDescDesc6, this.txtPct6,
                this.btnAplicarDescPct
            });

            this.numAcres1 = CriarNum(12, 28); this.txtDescAcres1 = new TextBox { Location = new Point(136, 28), Size = new Size(640, 22), MaxLength = 100 };
            this.numAcres2 = CriarNum(12, 58); this.txtDescAcres2 = new TextBox { Location = new Point(136, 58), Size = new Size(640, 22), MaxLength = 100 };
            this.numAcres3 = CriarNum(12, 88); this.txtDescAcres3 = new TextBox { Location = new Point(136, 88), Size = new Size(640, 22), MaxLength = 100 };
            this.numAcres4 = CriarNum(12, 118); this.txtDescAcres4 = new TextBox { Location = new Point(136, 118), Size = new Size(640, 22), MaxLength = 100 };
            this.tabSubAcres.Controls.AddRange(new Control[]
            {
                new Label { Text = "Valor Acréscimo (R$)", AutoSize = true, Location = new Point(12, 10) }, new Label { Text = "Descrição do Acréscimo", AutoSize = true, Location = new Point(136, 10) },
                this.numAcres1, this.txtDescAcres1, this.numAcres2, this.txtDescAcres2, this.numAcres3, this.txtDescAcres3, this.numAcres4, this.txtDescAcres4
            });

            this.btnCalcBruto = new Button { Text = "Calcular Total Bruto dos Itens", Location = new Point(16, 18), Size = new Size(210, 30) };
            this.btnCalcBruto.Click += new System.EventHandler(this.BtnCalcBruto_Click);
            this.numTotalBruto = CriarNum(16, 76, 160);
            this.txtTotalAcres = new TextBox { Location = new Point(194, 76), Size = new Size(150, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right };
            this.txtTotalDesc = new TextBox { Location = new Point(362, 76), Size = new Size(150, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right };
            this.txtTotalLiq = new TextBox { Location = new Point(530, 76), Size = new Size(170, 24), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.DarkGreen };
            this.txtReajPct = new TextBox { Location = new Point(16, 134), Size = new Size(76, 22) };
            this.btnReajUnit = new Button { Text = "Aumentar % no Valor Unitário dos Produtos", Location = new Point(100, 132), Size = new Size(280, 26) };
            this.btnReajUnit.Click += new System.EventHandler(this.BtnReajUnit_Click);
            this.tabSubTotais.Controls.AddRange(new Control[]
            {
                this.btnCalcBruto,
                new Label { Text = "Valor Bruto (R$):", AutoSize = true, Location = new Point(16, 58), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) }, this.numTotalBruto,
                new Label { Text = "Total Acréscimos (R$):", AutoSize = true, Location = new Point(194, 58) }, this.txtTotalAcres,
                new Label { Text = "Total Descontos (R$):", AutoSize = true, Location = new Point(362, 58) }, this.txtTotalDesc,
                new Label { Text = "TOTAL A PAGAR (R$):", AutoSize = true, Location = new Point(530, 58), Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, this.txtTotalLiq,
                new Label { Text = "Reajuste %:", AutoSize = true, Location = new Point(16, 116) }, this.txtReajPct, this.btnReajUnit
            });
            this.tabFatSub.TabPages.AddRange(new TabPage[] { this.tabSubDesc, this.tabSubAcres, this.tabSubTotais });

            this.tabFaturamento.Controls.AddRange(new Control[]
            {
                pnlBar,
                new Label { Text = "Fatura Nº *:", AutoSize = true, Location = new Point(12, 50) }, this.txtCodFatN,
                new Label { Text = "Nº:", AutoSize = true, Location = new Point(144, 50) }, this.txtFatNum,
                new Label { Text = "Data Fat.:", AutoSize = true, Location = new Point(204, 50) }, this.dtpDataFat,
                new Label { Text = "Praça Pgto:", AutoSize = true, Location = new Point(318, 50) }, this.txtPraca,
                new Label { Text = "Med. Nº:", AutoSize = true, Location = new Point(482, 50) }, this.txtMedicaoN,
                new Label { Text = "Cód. Med.:", AutoSize = true, Location = new Point(566, 50) }, this.txtMedicaoCod,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(650, 50) }, this.txtVendedorFat,
                new Label { Text = "Condição de Pagamento:", AutoSize = true, Location = new Point(842, 50) }, this.cmbCondPgto,
                new Label { Text = "Razão Social Faturamento:", AutoSize = true, Location = new Point(12, 92) }, this.txtRazaoFat,
                new Label { Text = "CPF / CNPJ:", AutoSize = true, Location = new Point(384, 92) }, this.txtCnpjFat,
                new Label { Text = "Insc. Est.:", AutoSize = true, Location = new Point(546, 92) }, this.txtInscFat,
                new Label { Text = "CEP:", AutoSize = true, Location = new Point(680, 92) }, this.txtCepFat, this.btnBuscarCep,
                new Label { Text = "Endereço Faturamento:", AutoSize = true, Location = new Point(12, 134) }, this.txtEndFat,
                new Label { Text = "Município:", AutoSize = true, Location = new Point(620, 134) }, this.txtCidFat,
                new Label { Text = "UF:", AutoSize = true, Location = new Point(858, 134) }, this.txtEstFat,
                this.btnCalcSeguridade, this.btnIncMedicao, this.btnIncPedido, this.btnExcItemFat,
                this.dgvFatItens, this.tabFatSub
            });

            // === ABA 3: DUPLICATAS CLIENTE ===
            this.lblDupResumo = new Label { Text = "", AutoSize = true, Location = new Point(12, 12), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon };
            this.btnGerarDup = new Button { Text = "Gerar Duplicata", Location = new Point(12, 40), Size = new Size(126, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarDup.Click += new System.EventHandler(this.BtnGerarDup_Click);
            this.btnSalvarDup = new Button { Text = "Salvar Edição", Location = new Point(144, 40), Size = new Size(110, 30) };
            this.btnSalvarDup.Click += new System.EventHandler(this.BtnSalvarDup_Click);
            this.btnApagarDup = new Button { Text = "Apagar Duplicatas", Location = new Point(260, 40), Size = new Size(126, 30) };
            this.btnApagarDup.Click += new System.EventHandler(this.BtnApagarDup_Click);
            this.chkVencLivre = new CheckBox { Text = "Vencimento:", AutoSize = true, Location = new Point(404, 46) };
            this.txtVencLivre = new TextBox { Location = new Point(496, 44), Size = new Size(146, 22), Text = "C/ APRESENTAÇÃO" };
            this.txtPracaDup = new TextBox { Location = new Point(706, 44), Size = new Size(146, 22), Text = "O MESMO" };
            this.btnImprimirDup = new Button { Text = "Imprimir Duplicata / Recibo", Location = new Point(868, 40), Size = new Size(218, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnImprimirDup.Click += new System.EventHandler(this.BtnImprimirDup_Click);

            this.dgvDuplicatas = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 82), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1074, 504)
            };
            this.dgvDuplicatas.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodVendedor", HeaderText = "Vend.", FillWeight = 6F, ReadOnly = true },
                new DataGridViewTextBoxColumn { DataPropertyName = "DupNumero", HeaderText = "Duplicata Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataEmissaoPed", HeaderText = "Emissão", FillWeight = 10F, ReadOnly = true, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vencimento", HeaderText = "Vencimento", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Valor", HeaderText = "Valor", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Local", HeaderText = "Local", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataPgto", HeaderText = "Data Pgto", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Posicao", HeaderText = "Pos.", FillWeight = 5F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Obs", FillWeight = 26F }
            });
            this.tabDuplicatas.Controls.AddRange(new Control[]
            {
                this.lblDupResumo, this.btnGerarDup, this.btnSalvarDup, this.btnApagarDup,
                this.chkVencLivre, this.txtVencLivre,
                new Label { Text = "Praça:", AutoSize = true, Location = new Point(656, 47) }, this.txtPracaDup,
                this.btnImprimirDup, this.dgvDuplicatas
            });

            // === ABA 4: OBSERVAÇÕES ===
            this.btnTextoPadraoServ = new Button { Text = "Preencher Texto Padrão >>", Location = new Point(160, 8), Size = new Size(184, 24) };
            this.btnTextoPadraoServ.Click += new System.EventHandler(this.BtnTextoPadraoServ_Click);
            this.txtDescServ = new TextBox { Location = new Point(12, 36), Size = new Size(1074, 72), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtObsFat = new TextBox { Location = new Point(12, 134), Size = new Size(1074, 112), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.chkObs1 = new CheckBox { Text = "Incluir Seguridade (Desc. 1)", AutoSize = true, Location = new Point(12, 260) }; this.chkObs1.CheckedChanged += new System.EventHandler(this.ChkObsDesc_CheckedChanged);
            this.txtObsDesc1 = new TextBox { Location = new Point(214, 258), Size = new Size(872, 22), MaxLength = 100 };
            this.chkObs2 = new CheckBox { Text = "Incluir Outros Desc. (Desc. 2)", AutoSize = true, Location = new Point(12, 290) }; this.chkObs2.CheckedChanged += new System.EventHandler(this.ChkObsDesc_CheckedChanged);
            this.txtObsDesc2 = new TextBox { Location = new Point(214, 288), Size = new Size(872, 22), MaxLength = 100 };
            this.chkObs3 = new CheckBox { Text = "Incluir Outros Desc. 2 (Desc. 3)", AutoSize = true, Location = new Point(12, 320) }; this.chkObs3.CheckedChanged += new System.EventHandler(this.ChkObsDesc_CheckedChanged);
            this.txtObsDesc3 = new TextBox { Location = new Point(214, 318), Size = new Size(872, 22), MaxLength = 100 };
            this.chkObs4 = new CheckBox { Text = "Incluir Outros Desc. 3 (Desc. 4)", AutoSize = true, Location = new Point(12, 350) }; this.chkObs4.CheckedChanged += new System.EventHandler(this.ChkObsDesc_CheckedChanged);
            this.txtObsDesc4 = new TextBox { Location = new Point(214, 348), Size = new Size(872, 22), MaxLength = 100 };
            this.chkObs5 = new CheckBox { Text = "Incluir Outros Desc. 4 (Desc. 5)", AutoSize = true, Location = new Point(12, 380) }; this.chkObs5.CheckedChanged += new System.EventHandler(this.ChkObsDesc_CheckedChanged);
            this.txtObsDesc5 = new TextBox { Location = new Point(214, 378), Size = new Size(872, 22), MaxLength = 100 };
            this.chkObs6 = new CheckBox { Text = "Incluir Outros Desc. 5 (Desc. 6)", AutoSize = true, Location = new Point(12, 410) }; this.chkObs6.CheckedChanged += new System.EventHandler(this.ChkObsDesc_CheckedChanged);
            this.txtObsDesc6 = new TextBox { Location = new Point(214, 408), Size = new Size(872, 22), MaxLength = 100 };

            this.chkOcultarQdeUnit = new CheckBox { Text = "Não sair: QDE - UNID - Valor Unitário na impressão da Fatura", AutoSize = true, Location = new Point(12, 452), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnSalvarObs = new Button { Text = "Salvar Fatura", Location = new Point(740, 492), Size = new Size(156, 36), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnSalvarObs.Click += new System.EventHandler(this.BtnConfirma_Click);
            this.btnImprimirFatura = new Button { Text = "Imprimir Fatura (RDLC)", Location = new Point(906, 492), Size = new Size(180, 36), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnImprimirFatura.Click += new System.EventHandler(this.BtnImprimirFatura_Click);

            this.tabObservacoes.Controls.AddRange(new Control[]
            {
                new Label { Text = "Descrição do Serviço:", AutoSize = true, Location = new Point(12, 12), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) }, this.btnTextoPadraoServ, this.txtDescServ,
                new Label { Text = "Observação da Fatura:", AutoSize = true, Location = new Point(12, 116), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) }, this.txtObsFat,
                this.chkObs1, this.txtObsDesc1, this.chkObs2, this.txtObsDesc2, this.chkObs3, this.txtObsDesc3,
                this.chkObs4, this.txtObsDesc4, this.chkObs5, this.txtObsDesc5, this.chkObs6, this.txtObsDesc6,
                this.chkOcultarQdeUnit, this.btnSalvarObs, this.btnImprimirFatura
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPedidos, this.tabFaturamento, this.tabDuplicatas, this.tabObservacoes });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1106, 660);
            this.Controls.AddRange(new Control[] { this.tabMain, pnlTop });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmFaturamento";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Faturamento / Faturar Medição — Tecnocril";
            this.Load += new System.EventHandler(this.FrmFaturamento_Load);
            this.FormClosing += new FormClosingEventHandler(this.FrmFaturamento_FormClosing);
        }

        private NumericUpDown CriarNum(int x, int y, int w = 116)
        {
            var n = new NumericUpDown { Location = new Point(x, y), Size = new Size(w, 22), DecimalPlaces = 2, Maximum = 99999999 };
            n.ValueChanged += new System.EventHandler(this.ValorTotais_ValueChanged);
            return n;
        }
    }
}
