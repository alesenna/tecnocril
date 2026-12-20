using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmConsumidorFinal
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TabControl tabMain, tabDet;
        private TabPage tabConfirmacao, tabLocalizar;
        private TabPage tabDadosCliente, tabProdutos, tabObsPedido, tabDuplicatas;

        // Toolbar
        private Panel pnlToolbar;
        private Button btnPrimeiro, btnAnterior, btnProximo, btnUltimo, btnAlterar, btnNovo, btnApagar, btnSalvar, btnCancelar, btnImprimirPedido, btnSair;
        private TextBox txtMargem;

        // Cabeçalho
        private TextBox txtCodigo, txtPedidoN, txtObra, txtOrdemCompra, txtCodVendedor, txtTranspor, txtPlaca;
        private Button btnGerarNumPed;
        private DateTimePicker dtpDataEmissao, dtpDataSaida;
        private ComboBox cmbCondicao, cmbVendedor;

        // Sub-Aba 1: Cliente
        private Button btnBuscarCliente, btnBuscarCep;
        private TextBox txtRazaoSocial, txtCgc, txtCodCliente, txtInsc, txtEmissor, txtCep, txtEndereco, txtTelefone, txtContato, txtOutros;

        // Sub-Aba 2: Produtos
        private Button btnAddProduto, btnMudarProduto, btnPesqCor, btnApagarProduto, btnCalcular, btnCalcIcms;
        private DataGridView dgvItens;
        private TextBox txtTotalBruto, txtTotalLiquido, txtIcmsPct, txtValorIcms;

        // Sub-Aba 3: Observações / Pagamento
        private NumericUpDown numValorDinheiro;
        private TextBox txtTroco, txtVencimentoLivre, txtPracaPgto, txtObsPedido;
        private Button btnCalcTroco, btnImprimirDupObs;
        private ComboBox cmbCondPgto;
        private CheckBox chkVencLivre, chkImpLocalDup, chkImpObsDup;

        // Sub-Aba 4: Duplicatas
        private Button btnGerarDuplicatas, btnSalvarDuplicatas, btnApagarDuplicatas, btnImprimirDuplicata, btnImprimirRecibo;
        private DataGridView dgvDuplicatas;

        // Aba 2: Localizar
        private TextBox txtPesqPedidoN, txtPesqObra, txtPesqRazao, txtPesqVendedor;
        private CheckBox chkIncluirArquivo;
        private Button btnPesquisar;
        private Label lblTotalPesquisa;
        private DataGridView dgvPesquisa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider = new ErrorProvider(this.components);

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabConfirmacao = new TabPage("Confirmação");
            this.tabLocalizar = new TabPage("Localizar");

            // Toolbar
            this.pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnPrimeiro = new Button { Text = "|<", Location = new Point(10, 8), Size = new Size(34, 30) };
            this.btnPrimeiro.Click += new System.EventHandler(this.BtnPrimeiro_Click);
            this.btnAnterior = new Button { Text = "<", Location = new Point(48, 8), Size = new Size(34, 30) };
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            this.btnProximo = new Button { Text = ">", Location = new Point(86, 8), Size = new Size(34, 30) };
            this.btnProximo.Click += new System.EventHandler(this.BtnProximo_Click);
            this.btnUltimo = new Button { Text = ">|", Location = new Point(124, 8), Size = new Size(34, 30) };
            this.btnUltimo.Click += new System.EventHandler(this.BtnUltimo_Click);

            this.btnAlterar = new Button { Text = "Alterar [F5]", Location = new Point(170, 8), Size = new Size(88, 30) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnNovo = new Button { Text = "Novo [F6]", Location = new Point(264, 8), Size = new Size(84, 30) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnApagar = new Button { Text = "Apagar [F7]", Location = new Point(354, 8), Size = new Size(88, 30) };
            this.btnApagar.Click += new System.EventHandler(this.BtnApagar_Click);
            this.btnSalvar = new Button { Text = "Salvar [F8]", Location = new Point(448, 8), Size = new Size(88, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnCancelar = new Button { Text = "Cancelar [F9]", Location = new Point(542, 8), Size = new Size(94, 30) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            this.txtMargem = new TextBox { Location = new Point(794, 12), Size = new Size(42, 22), Text = "5" };
            this.btnImprimirPedido = new Button { Text = "Imprimir Pedido", Location = new Point(844, 8), Size = new Size(120, 30) };
            this.btnImprimirPedido.Click += new System.EventHandler(this.BtnImprimirPedido_Click);
            this.btnSair = new Button { Text = "Sair [ESC]", Location = new Point(972, 8), Size = new Size(92, 30) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);

            this.pnlToolbar.Controls.AddRange(new Control[]
            {
                this.btnPrimeiro, this.btnAnterior, this.btnProximo, this.btnUltimo,
                this.btnAlterar, this.btnNovo, this.btnApagar, this.btnSalvar, this.btnCancelar,
                new Label { Text = "Margem:", AutoSize = true, Location = new Point(740, 15) }, this.txtMargem,
                this.btnImprimirPedido, this.btnSair
            });

            // Cabeçalho
            this.txtCodigo = new TextBox { Location = new Point(12, 70), Size = new Size(74, 22), ReadOnly = true };
            this.txtPedidoN = new TextBox { Location = new Point(94, 70), Size = new Size(106, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnGerarNumPed = new Button { Text = "Ped Nº", Location = new Point(206, 68), Size = new Size(64, 26) };
            this.btnGerarNumPed.Click += new System.EventHandler(this.BtnGerarNumPed_Click);
            this.dtpDataEmissao = new DateTimePicker { Location = new Point(278, 70), Size = new Size(112, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.dtpDataSaida = new DateTimePicker { Location = new Point(398, 70), Size = new Size(112, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.cmbCondicao = new ComboBox { Location = new Point(518, 70), Size = new Size(68, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbCondicao.Items.AddRange(new object[] { "C", "S" });
            this.txtOrdemCompra = new TextBox { Location = new Point(594, 70), Size = new Size(146, 22), MaxLength = 20 };
            this.cmbVendedor = new ComboBox { Location = new Point(748, 70), Size = new Size(256, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.cmbVendedor.SelectedIndexChanged += new System.EventHandler(this.CmbVendedor_SelectedIndexChanged);
            this.txtCodVendedor = new TextBox { Location = new Point(1010, 70), Size = new Size(54, 22), ReadOnly = true };

            this.txtObra = new TextBox { Location = new Point(12, 114), Size = new Size(632, 22), MaxLength = 100 };
            this.txtTranspor = new TextBox { Location = new Point(652, 114), Size = new Size(292, 22), MaxLength = 50 };
            this.txtPlaca = new TextBox { Location = new Point(952, 114), Size = new Size(112, 22), MaxLength = 10, CharacterCasing = CharacterCasing.Upper };

            // Sub-Abas
            this.tabDet = new TabControl { Location = new Point(10, 146), Size = new Size(1056, 466), Alignment = TabAlignment.Bottom };
            this.tabDadosCliente = new TabPage("DADOS DO CLIENTE");
            this.tabProdutos = new TabPage("PRODUTOS");
            this.tabObsPedido = new TabPage("OBSERVAÇÕES PEDIDO");
            this.tabDuplicatas = new TabPage("DUPLICATAS");

            // Sub-Aba 1: Cliente
            this.btnBuscarCliente = new Button { Text = "Cliente...", Location = new Point(14, 14), Size = new Size(110, 26) };
            this.btnBuscarCliente.Click += new System.EventHandler(this.BtnBuscarCliente_Click);

            this.txtRazaoSocial = new TextBox { Location = new Point(14, 66), Size = new Size(660, 22), MaxLength = 150 };
            this.txtCodCliente = new TextBox { Location = new Point(682, 66), Size = new Size(110, 22), ReadOnly = true };
            this.txtEmissor = new TextBox { Location = new Point(800, 66), Size = new Size(234, 22), MaxLength = 20 };

            this.txtCgc = new TextBox { Location = new Point(14, 116), Size = new Size(220, 22), MaxLength = 18 };
            this.txtInsc = new TextBox { Location = new Point(242, 116), Size = new Size(210, 22), MaxLength = 50 };
            this.txtTelefone = new TextBox { Location = new Point(460, 116), Size = new Size(214, 22), MaxLength = 41 };
            this.txtContato = new TextBox { Location = new Point(682, 116), Size = new Size(352, 22), MaxLength = 100 };

            this.txtCep = new TextBox { Location = new Point(14, 166), Size = new Size(116, 22), MaxLength = 9 };
            this.txtCep.Leave += new System.EventHandler(this.TxtCep_Leave);
            this.btnBuscarCep = new Button { Text = "Buscar CEP (Correios)", Location = new Point(136, 164), Size = new Size(148, 26) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtEndereco = new TextBox { Location = new Point(292, 166), Size = new Size(742, 22), MaxLength = 200 };

            this.txtOutros = new TextBox { Location = new Point(14, 216), Size = new Size(1020, 22), MaxLength = 100 };

            this.tabDadosCliente.Controls.AddRange(new Control[]
            {
                this.btnBuscarCliente,
                new Label { Text = "Razão Social Cliente:", AutoSize = true, Location = new Point(14, 50) }, this.txtRazaoSocial,
                new Label { Text = "Cód. Cliente:", AutoSize = true, Location = new Point(682, 50) }, this.txtCodCliente,
                new Label { Text = "Emissor:", AutoSize = true, Location = new Point(800, 50) }, this.txtEmissor,
                new Label { Text = "CPF / CNPJ:", AutoSize = true, Location = new Point(14, 100) }, this.txtCgc,
                new Label { Text = "Inscrição Estadual:", AutoSize = true, Location = new Point(242, 100) }, this.txtInsc,
                new Label { Text = "Telefone:", AutoSize = true, Location = new Point(460, 100) }, this.txtTelefone,
                new Label { Text = "Contato:", AutoSize = true, Location = new Point(682, 100) }, this.txtContato,
                new Label { Text = "CEP:", AutoSize = true, Location = new Point(14, 150) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Endereço:", AutoSize = true, Location = new Point(292, 150) }, this.txtEndereco,
                new Label { Text = "Outros:", AutoSize = true, Location = new Point(14, 200) }, this.txtOutros
            });

            // Sub-Aba 2: Produtos
            this.btnAddProduto = new Button { Text = "Cadastrar Produto [F10]", Location = new Point(12, 10), Size = new Size(156, 28) };
            this.btnAddProduto.Click += new System.EventHandler(this.BtnAddProduto_Click);
            this.btnMudarProduto = new Button { Text = "Mudar Produto", Location = new Point(174, 10), Size = new Size(114, 28) };
            this.btnMudarProduto.Click += new System.EventHandler(this.BtnMudarProduto_Click);
            this.btnApagarProduto = new Button { Text = "Apagar Produto", Location = new Point(294, 10), Size = new Size(116, 28) };
            this.btnApagarProduto.Click += new System.EventHandler(this.BtnApagarProduto_Click);
            this.btnPesqCor = new Button { Text = "Pesquisar Cor", Location = new Point(416, 10), Size = new Size(110, 28) };
            this.btnPesqCor.Click += new System.EventHandler(this.BtnPesqCor_Click);
            this.btnCalcular = new Button { Text = "Calcular [F11]", Location = new Point(532, 10), Size = new Size(110, 28), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnCalcular.Click += new System.EventHandler(this.BtnCalcular_Click);

            this.dgvItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 46), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1024, 330)
            };
            this.dgvItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Unid", HeaderText = "Unid", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalKilos", HeaderText = "Qtde", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 32F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 16F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalProd", HeaderText = "Sub Total", FillWeight = 9F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorIpi", HeaderText = "IPI", FillWeight = 7F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorLiqPro", HeaderText = "Total", FillWeight = 9F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvItens.CellEndEdit += new DataGridViewCellEventHandler(this.DgvItens_CellEndEdit);

            this.txtIcmsPct = new TextBox { Location = new Point(56, 392), Size = new Size(54, 22), Text = "18%" };
            this.btnCalcIcms = new Button { Text = "Calc. ICMS", Location = new Point(116, 390), Size = new Size(80, 26) };
            this.btnCalcIcms.Click += new System.EventHandler(this.BtnCalcIcms_Click);
            this.txtValorIcms = new TextBox { Location = new Point(272, 392), Size = new Size(126, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right };
            this.txtTotalBruto = new TextBox { Location = new Point(682, 392), Size = new Size(134, 24), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            this.txtTotalLiquido = new TextBox { Location = new Point(902, 392), Size = new Size(134, 24), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            this.tabProdutos.Controls.AddRange(new Control[]
            {
                this.btnAddProduto, this.btnMudarProduto, this.btnApagarProduto, this.btnPesqCor, this.btnCalcular, this.dgvItens,
                new Label { Text = "ICMS:", AutoSize = true, Location = new Point(12, 395) }, this.txtIcmsPct, this.btnCalcIcms,
                new Label { Text = "Valor ICMS:", AutoSize = true, Location = new Point(204, 395) }, this.txtValorIcms,
                new Label { Text = "Total Bruto:", AutoSize = true, Location = new Point(608, 396), Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, this.txtTotalBruto,
                new Label { Text = "Total Líquido:", AutoSize = true, Location = new Point(822, 396), Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, this.txtTotalLiquido
            });

            // Sub-Aba 3: Observações Pedido (À Vista + Duplicata + Obs)
            var grpVista = new GroupBox { Text = "Opções de Pagamento à Vista", Location = new Point(12, 10), Size = new Size(1024, 68) };
            this.numValorDinheiro = new NumericUpDown { Location = new Point(116, 26), Size = new Size(140, 22), DecimalPlaces = 2, Maximum = 9999999 };
            this.btnCalcTroco = new Button { Text = "Calcular Troco", Location = new Point(268, 24), Size = new Size(116, 26) };
            this.btnCalcTroco.Click += new System.EventHandler(this.BtnCalcTroco_Click);
            this.txtTroco = new TextBox { Location = new Point(448, 26), Size = new Size(140, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            grpVista.Controls.AddRange(new Control[]
            {
                new Label { Text = "Valor Dinheiro:", AutoSize = true, Location = new Point(16, 29) }, this.numValorDinheiro,
                this.btnCalcTroco,
                new Label { Text = "Troco:", AutoSize = true, Location = new Point(400, 29) }, this.txtTroco
            });

            var grpDup = new GroupBox { Text = "Opções da Duplicata", Location = new Point(12, 86), Size = new Size(1024, 104) };
            this.cmbCondPgto = new ComboBox { Location = new Point(14, 40), Size = new Size(280, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.chkVencLivre = new CheckBox { Text = "Vencimento:", AutoSize = true, Location = new Point(312, 42) };
            this.txtVencimentoLivre = new TextBox { Location = new Point(406, 40), Size = new Size(164, 22), Text = "C/ APRESENTAÇÃO" };
            this.txtPracaPgto = new TextBox { Location = new Point(584, 40), Size = new Size(164, 22), Text = "O MESMO" };
            this.chkImpLocalDup = new CheckBox { Text = "Imprimir Local (Banco) na Duplicata", AutoSize = true, Location = new Point(14, 72) };
            this.chkImpObsDup = new CheckBox { Text = "Imprimir Obs. na Duplicata", AutoSize = true, Location = new Point(260, 72) };
            this.btnImprimirDupObs = new Button { Text = "Imprimir Duplicata Fat.", Location = new Point(850, 36), Size = new Size(156, 36) };
            this.btnImprimirDupObs.Click += new System.EventHandler(this.BtnImprimirDuplicata_Click);
            grpDup.Controls.AddRange(new Control[]
            {
                new Label { Text = "Condição de PGTO:", AutoSize = true, Location = new Point(14, 22) }, this.cmbCondPgto,
                this.chkVencLivre, this.txtVencimentoLivre,
                new Label { Text = "Praça de Pagamento:", AutoSize = true, Location = new Point(584, 22) }, this.txtPracaPgto,
                this.chkImpLocalDup, this.chkImpObsDup, this.btnImprimirDupObs
            });

            this.txtObsPedido = new TextBox { Location = new Point(12, 218), Size = new Size(1024, 206), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabObsPedido.Controls.AddRange(new Control[]
            {
                grpVista, grpDup,
                new Label { Text = "Observações do Pedido:", AutoSize = true, Location = new Point(12, 200) }, this.txtObsPedido
            });

            // Sub-Aba 4: Duplicatas
            this.btnGerarDuplicatas = new Button { Text = "Gerar Duplicata", Location = new Point(12, 10), Size = new Size(130, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarDuplicatas.Click += new System.EventHandler(this.BtnGerarDuplicatas_Click);
            this.btnSalvarDuplicatas = new Button { Text = "Salvar Alterações", Location = new Point(148, 10), Size = new Size(130, 30) };
            this.btnSalvarDuplicatas.Click += new System.EventHandler(this.BtnSalvarDuplicatas_Click);
            this.btnApagarDuplicatas = new Button { Text = "Apagar Duplicatas", Location = new Point(284, 10), Size = new Size(130, 30) };
            this.btnApagarDuplicatas.Click += new System.EventHandler(this.BtnApagarDuplicatas_Click);
            this.btnImprimirDuplicata = new Button { Text = "Imprimir Duplicata Fat.", Location = new Point(734, 10), Size = new Size(156, 30) };
            this.btnImprimirDuplicata.Click += new System.EventHandler(this.BtnImprimirDuplicata_Click);
            this.btnImprimirRecibo = new Button { Text = "Imprimir Recibo", Location = new Point(896, 10), Size = new Size(140, 30) };
            this.btnImprimirRecibo.Click += new System.EventHandler(this.BtnImprimirRecibo_Click);

            this.dgvDuplicatas = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 48), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1024, 378)
            };
            this.dgvDuplicatas.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodigoPedido", HeaderText = "N.F. nº", FillWeight = 8F, ReadOnly = true },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodVendedor", HeaderText = "Vend.", FillWeight = 6F, ReadOnly = true },
                new DataGridViewTextBoxColumn { DataPropertyName = "DupNumero", HeaderText = "Duplicata Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataEmissaoPed", HeaderText = "Emissão", FillWeight = 10F, ReadOnly = true, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vencimento", HeaderText = "Vencimento", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Valor", HeaderText = "Valor", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Local", HeaderText = "Local", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodPedido2", HeaderText = "Cód. Ped.", FillWeight = 8F, ReadOnly = true },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataPgto", HeaderText = "Data Pgto", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Posicao", HeaderText = "Pos.", FillWeight = 5F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Obs", FillWeight = 11F }
            });
            this.tabDuplicatas.Controls.AddRange(new Control[]
            {
                this.btnGerarDuplicatas, this.btnSalvarDuplicatas, this.btnApagarDuplicatas,
                this.btnImprimirDuplicata, this.btnImprimirRecibo, this.dgvDuplicatas
            });

            this.tabDet.TabPages.AddRange(new TabPage[] { this.tabDadosCliente, this.tabProdutos, this.tabObsPedido, this.tabDuplicatas });

            this.tabConfirmacao.Controls.AddRange(new Control[]
            {
                this.pnlToolbar,
                new Label { Text = "Código:", AutoSize = true, Location = new Point(12, 54) }, this.txtCodigo,
                new Label { Text = "Pedido Número:", AutoSize = true, Location = new Point(94, 54) }, this.txtPedidoN, this.btnGerarNumPed,
                new Label { Text = "Data Emissão:", AutoSize = true, Location = new Point(278, 54) }, this.dtpDataEmissao,
                new Label { Text = "Data Saída/Entrega:", AutoSize = true, Location = new Point(398, 54) }, this.dtpDataSaida,
                new Label { Text = "Cond. (C/S):", AutoSize = true, Location = new Point(518, 54) }, this.cmbCondicao,
                new Label { Text = "Ordem de Compra:", AutoSize = true, Location = new Point(594, 54) }, this.txtOrdemCompra,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(748, 54) }, this.cmbVendedor,
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(1010, 54) }, this.txtCodVendedor,
                new Label { Text = "Endereço de Entrega (Obra):", AutoSize = true, Location = new Point(12, 98) }, this.txtObra,
                new Label { Text = "Transportadora:", AutoSize = true, Location = new Point(652, 98) }, this.txtTranspor,
                new Label { Text = "Placa:", AutoSize = true, Location = new Point(952, 98) }, this.txtPlaca,
                this.tabDet
            });

            // === ABA 2: LOCALIZAR ===
            this.txtPesqPedidoN = new TextBox { Location = new Point(12, 28), Size = new Size(130, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPedidoN.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(150, 28), Size = new Size(250, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(408, 28), Size = new Size(260, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqVendedor = new TextBox { Location = new Point(676, 28), Size = new Size(156, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqVendedor.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(840, 26), Size = new Size(96, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.chkIncluirArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(12, 58) };
            this.lblTotalPesquisa = new Label { Text = "", AutoSize = true, Location = new Point(210, 60), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvPesquisa = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 84), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1052, 520)
            };
            this.dgvPesquisa.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Nº Pedido", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataEmiPedido", HeaderText = "Emissão", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 29F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 15F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra / Entrega", FillWeight = 20F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Condicao", HeaderText = "Cond.", FillWeight = 5F },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorLiquido", HeaderText = "Total", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvPesquisa.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesquisa_CellDoubleClick);
            this.dgvPesquisa.KeyDown += new KeyEventHandler(this.DgvPesquisa_KeyDown);

            this.tabLocalizar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº Pedido:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPedidoN,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(150, 12) }, this.txtPesqObra,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(408, 12) }, this.txtPesqRazao,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(676, 12) }, this.txtPesqVendedor,
                this.btnPesquisar, this.chkIncluirArquivo, this.lblTotalPesquisa, this.dgvPesquisa
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabConfirmacao, this.tabLocalizar });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1084, 644);
            this.Controls.Add(this.tabMain);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmConsumidorFinal";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Pedido Consumidor Final (Venda) — Tecnocril";
            this.Load += new System.EventHandler(this.FrmConsumidorFinal_Load);
            this.KeyDown += new KeyEventHandler(this.FrmConsumidorFinal_KeyDown);
            this.FormClosing += new FormClosingEventHandler(this.FrmConsumidorFinal_FormClosing);
        }
    }
}
