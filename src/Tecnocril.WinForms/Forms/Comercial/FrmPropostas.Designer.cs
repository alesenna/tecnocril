using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmPropostas
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TabControl tabMain, tabCadastroDet, tabObsFixasSub;
        private TabPage tabCadastro, tabPesquisa, tabObsFixas, tabConfigPg1, tabConfigPg2;
        private TabPage tabDadosCliente, tabProdutos, tabObsProposta, tabFotos, tabEmail;
        private TabPage tabObsItens124, tabObsItens567;

        // Toolbar Cadastro
        private Panel pnlToolbar;
        private Button btnPrimeiro, btnAnterior, btnProximo, btnUltimo, btnAlterar, btnNovo, btnApagar, btnSalvar, btnCancelar, btnSair;

        // Cabeçalho Proposta
        private TextBox txtCodigo, txtPropN, txtCodVendedor, txtObra;
        private DateTimePicker dtpData;
        private ComboBox cmbVendedor;
        private GroupBox grpImprimir;
        private RadioButton rbPag1, rbPag2, rbPag3;
        private CheckBox chkSairProd2Via, chkSairPercMatMo, chkFormNovo, chkServClientePeq;
        private Button btnImprimir;

        // Sub-aba 1: Dados Cliente
        private Button btnBuscarCliente, btnBuscarCep, btnAtualizarSeqProp;
        private TextBox txtRazaoSocial, txtTratamento, txtCgc, txtCodCliente, txtInsc, txtCep, txtEndereco, txtTelefone, txtContato, txtOutros;
        private NumericUpDown numSalOficial;

        // Sub-aba 2: Produtos
        private Button btnAddProduto, btnMudarProduto, btnPesqCor, btnApagarProduto, btnCalcular;
        private DataGridView dgvItens;
        private TextBox txtTotalBruto;

        // Sub-aba 3: Obs Proposta
        private ComboBox cmbFechado;
        private TextBox txtOutrosPed;

        // Sub-aba 4: Fotos
        private Button btnIncluirFoto, btnSalvarFoto, btnExcluirFoto, btnImprimirFotos;
        private PictureBox picFoto;
        private TextBox txtFotoObs;
        private DataGridView dgvFotos;

        // Sub-aba 5: Email
        private TextBox txtEmail, txtCopiaEmail, txtEmailTitulo, txtEmailAnexos, txtEmailTexto;

        // Aba Pesquisa
        private TextBox txtPesqPropN, txtPesqObra, txtPesqRazao;
        private DateTimePicker dtpFiltroDe, dtpFiltroAte;
        private RadioButton rbFiltroTodas, rbFiltroAprovadas, rbFiltroNaoAprovadas;
        private CheckBox chkIncluirArquivo;
        private Button btnPesquisar, btnLimparFiltro, btnRelatorioLista;
        private Label lblTotalPesquisa;
        private DataGridView dgvPesquisa;

        // Aba Obs Fixas
        private TextBox txtObsFixaPropN, txtObsProp1, txtObsProp2, txtObsProp3, txtObsProp5, txtObsProp6, txtObsProp7;
        private Button btnTransfObs124, btnTransfObs567;

        // Abas Config Obs Padrão
        private Label lblObsNumero;
        private Button btnObsAnterior, btnObsProximo, btnObsNova, btnObsAlterar, btnObsSalvar, btnObsCancelar, btnObsExcluir;
        private TextBox txtCfgItem1, txtCfgItem2, txtCfgItem4, txtCfgItem5, txtCfgItem6, txtCfgItem7;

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
            this.tabCadastro = new TabPage("Cadastro");
            this.tabPesquisa = new TabPage("Pesquisa");
            this.tabObsFixas = new TabPage("Obs. Fixas.");
            this.tabConfigPg1 = new TabPage("Configuração Proposta 1 pg");
            this.tabConfigPg2 = new TabPage("Configuração Proposta 2 pg");

            // === ABA 1: CADASTRO ===
            this.pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnPrimeiro = new Button { Text = "|<", Location = new Point(10, 8), Size = new Size(36, 30) };
            this.btnPrimeiro.Click += new System.EventHandler(this.BtnPrimeiro_Click);
            this.btnAnterior = new Button { Text = "<", Location = new Point(50, 8), Size = new Size(36, 30) };
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            this.btnProximo = new Button { Text = ">", Location = new Point(90, 8), Size = new Size(36, 30) };
            this.btnProximo.Click += new System.EventHandler(this.BtnProximo_Click);
            this.btnUltimo = new Button { Text = ">|", Location = new Point(130, 8), Size = new Size(36, 30) };
            this.btnUltimo.Click += new System.EventHandler(this.BtnUltimo_Click);

            this.btnAlterar = new Button { Text = "Alterar [F5]", Location = new Point(180, 8), Size = new Size(92, 30) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnNovo = new Button { Text = "Novo [F6]", Location = new Point(278, 8), Size = new Size(90, 30) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnApagar = new Button { Text = "Apagar [F7]", Location = new Point(374, 8), Size = new Size(92, 30) };
            this.btnApagar.Click += new System.EventHandler(this.BtnApagar_Click);
            this.btnSalvar = new Button { Text = "Salvar [F8]", Location = new Point(472, 8), Size = new Size(92, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnCancelar = new Button { Text = "Cancelar [F9]", Location = new Point(570, 8), Size = new Size(98, 30) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            this.btnSair = new Button { Text = "Sair [ESC]", Location = new Point(974, 8), Size = new Size(92, 30) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);
            this.pnlToolbar.Controls.AddRange(new Control[] { this.btnPrimeiro, this.btnAnterior, this.btnProximo, this.btnUltimo, this.btnAlterar, this.btnNovo, this.btnApagar, this.btnSalvar, this.btnCancelar, this.btnSair });

            // Cabeçalho
            this.txtCodigo = new TextBox { Location = new Point(12, 70), Size = new Size(74, 22), ReadOnly = true };
            this.txtPropN = new TextBox { Location = new Point(94, 70), Size = new Size(134, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), MaxLength = 15 };
            this.dtpData = new DateTimePicker { Location = new Point(236, 70), Size = new Size(110, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.cmbVendedor = new ComboBox { Location = new Point(354, 70), Size = new Size(214, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.cmbVendedor.SelectedIndexChanged += new System.EventHandler(this.CmbVendedor_SelectedIndexChanged);
            this.txtCodVendedor = new TextBox { Location = new Point(574, 70), Size = new Size(54, 22), ReadOnly = true };
            this.txtObra = new TextBox { Location = new Point(12, 114), Size = new Size(616, 22), MaxLength = 100 };

            this.grpImprimir = new GroupBox { Text = "Imprimir Proposta", Location = new Point(640, 50), Size = new Size(426, 94) };
            this.rbPag1 = new RadioButton { Text = "Pág. 1", Checked = true, AutoSize = true, Location = new Point(10, 20) };
            this.rbPag2 = new RadioButton { Text = "Pág. 2", AutoSize = true, Location = new Point(72, 20) };
            this.rbPag3 = new RadioButton { Text = "Pág. 3", AutoSize = true, Location = new Point(134, 20) };
            this.chkSairProd2Via = new CheckBox { Text = "Prod. 2ª Via", AutoSize = true, Location = new Point(10, 44) };
            this.chkSairPercMatMo = new CheckBox { Text = "% Mat./M.O.", Checked = true, AutoSize = true, Location = new Point(108, 44) };
            this.chkFormNovo = new CheckBox { Text = "Form. Novo", AutoSize = true, Location = new Point(10, 68) };
            this.chkServClientePeq = new CheckBox { Text = "Serv. Cliente Pequeno", AutoSize = true, Location = new Point(108, 68) };
            this.btnImprimir = new Button { Text = "Imprimir", Location = new Point(318, 22), Size = new Size(96, 58) };
            this.btnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
            this.grpImprimir.Controls.AddRange(new Control[] { this.rbPag1, this.rbPag2, this.rbPag3, this.chkSairProd2Via, this.chkSairPercMatMo, this.chkFormNovo, this.chkServClientePeq, this.btnImprimir });

            // Sub-Abas do Cadastro
            this.tabCadastroDet = new TabControl { Location = new Point(10, 152), Size = new Size(1056, 464), Alignment = TabAlignment.Bottom };
            this.tabDadosCliente = new TabPage("DADOS DO CLIENTE");
            this.tabProdutos = new TabPage("PRODUTOS");
            this.tabObsProposta = new TabPage("OBSERVAÇÕES PROPOSTA");
            this.tabFotos = new TabPage("FOTOS TÉCNICAS");
            this.tabEmail = new TabPage("EMAIL DA PROPOSTA");

            // Sub-Aba 1: Dados do Cliente
            this.btnBuscarCliente = new Button { Text = "Buscar Cliente...", Location = new Point(14, 16), Size = new Size(124, 26) };
            this.btnBuscarCliente.Click += new System.EventHandler(this.BtnBuscarCliente_Click);
            this.btnAtualizarSeqProp = new Button { Text = "Atualizar Nº Proposta", Location = new Point(880, 16), Size = new Size(154, 26) };
            this.btnAtualizarSeqProp.Click += new System.EventHandler(this.BtnAtualizarSeqProp_Click);

            this.txtTratamento = new TextBox { Location = new Point(14, 68), Size = new Size(64, 22), MaxLength = 10, Text = "À" };
            this.txtRazaoSocial = new TextBox { Location = new Point(86, 68), Size = new Size(580, 22), MaxLength = 150 };
            this.txtCodCliente = new TextBox { Location = new Point(674, 68), Size = new Size(92, 22), ReadOnly = true };
            this.numSalOficial = new NumericUpDown { Location = new Point(774, 68), Size = new Size(134, 22), DecimalPlaces = 2, Maximum = 9999999 };

            this.txtCgc = new TextBox { Location = new Point(14, 118), Size = new Size(210, 22), MaxLength = 18 };
            this.txtInsc = new TextBox { Location = new Point(232, 118), Size = new Size(200, 22), MaxLength = 50 };
            this.txtTelefone = new TextBox { Location = new Point(440, 118), Size = new Size(226, 22), MaxLength = 41 };
            this.txtContato = new TextBox { Location = new Point(674, 118), Size = new Size(360, 22), MaxLength = 100 };

            this.txtCep = new TextBox { Location = new Point(14, 168), Size = new Size(116, 22), MaxLength = 9 };
            this.txtCep.Leave += new System.EventHandler(this.TxtCep_Leave);
            this.btnBuscarCep = new Button { Text = "Buscar CEP (Correios)", Location = new Point(136, 166), Size = new Size(148, 26) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtEndereco = new TextBox { Location = new Point(292, 168), Size = new Size(742, 22), MaxLength = 200 };

            this.txtOutros = new TextBox { Location = new Point(14, 218), Size = new Size(1020, 22), MaxLength = 100 };

            this.tabDadosCliente.Controls.AddRange(new Control[]
            {
                this.btnBuscarCliente, this.btnAtualizarSeqProp,
                new Label { Text = "Trat.:", AutoSize = true, Location = new Point(14, 52) }, this.txtTratamento,
                new Label { Text = "Razão Social do Cliente:", AutoSize = true, Location = new Point(86, 52) }, this.txtRazaoSocial,
                new Label { Text = "Cód. Cliente:", AutoSize = true, Location = new Point(674, 52) }, this.txtCodCliente,
                new Label { Text = "Salário Oficial:", AutoSize = true, Location = new Point(774, 52) }, this.numSalOficial,
                new Label { Text = "CPF / CNPJ:", AutoSize = true, Location = new Point(14, 102) }, this.txtCgc,
                new Label { Text = "Inscrição Estadual:", AutoSize = true, Location = new Point(232, 102) }, this.txtInsc,
                new Label { Text = "Telefone:", AutoSize = true, Location = new Point(440, 102) }, this.txtTelefone,
                new Label { Text = "Contato:", AutoSize = true, Location = new Point(674, 102) }, this.txtContato,
                new Label { Text = "CEP:", AutoSize = true, Location = new Point(14, 152) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Endereço Completo:", AutoSize = true, Location = new Point(292, 152) }, this.txtEndereco,
                new Label { Text = "Outros:", AutoSize = true, Location = new Point(14, 202) }, this.txtOutros
            });

            // Sub-Aba 2: Produtos
            this.btnAddProduto = new Button { Text = "Cadastrar Produto [F10]", Location = new Point(12, 10), Size = new Size(156, 28) };
            this.btnAddProduto.Click += new System.EventHandler(this.BtnAddProduto_Click);
            this.btnMudarProduto = new Button { Text = "Mudar Produto", Location = new Point(174, 10), Size = new Size(116, 28) };
            this.btnMudarProduto.Click += new System.EventHandler(this.BtnMudarProduto_Click);
            this.btnPesqCor = new Button { Text = "Pesquisar Cor", Location = new Point(296, 10), Size = new Size(112, 28) };
            this.btnPesqCor.Click += new System.EventHandler(this.BtnPesqCor_Click);
            this.btnApagarProduto = new Button { Text = "Apagar Produto", Location = new Point(414, 10), Size = new Size(116, 28) };
            this.btnApagarProduto.Click += new System.EventHandler(this.BtnApagarProduto_Click);
            this.btnCalcular = new Button { Text = "Calcular [F11]", Location = new Point(536, 10), Size = new Size(112, 28), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnCalcular.Click += new System.EventHandler(this.BtnCalcular_Click);

            this.dgvItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 46), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1024, 340)
            };
            this.dgvItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Unid", HeaderText = "Unid", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "QDE", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 33F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 18F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalProd", HeaderText = "Sub Total", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodCor", HeaderText = "Cód. Cor", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodProd", HeaderText = "Cód. Prod", FillWeight = 6F }
            });
            this.dgvItens.CellEndEdit += new DataGridViewCellEventHandler(this.DgvItens_CellEndEdit);

            this.txtTotalBruto = new TextBox { Location = new Point(886, 396), Size = new Size(150, 24), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            this.tabProdutos.Controls.AddRange(new Control[]
            {
                this.btnAddProduto, this.btnMudarProduto, this.btnPesqCor, this.btnApagarProduto, this.btnCalcular,
                this.dgvItens,
                new Label { Text = "TOTAL NF. (R$):", AutoSize = true, Location = new Point(776, 400), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) },
                this.txtTotalBruto
            });

            // Sub-Aba 3: Observações Proposta
            this.cmbFechado = new ComboBox { Location = new Point(120, 14), Size = new Size(120, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbFechado.Items.AddRange(new object[] { "NA", "AC", "AS" });
            this.txtOutrosPed = new TextBox { Location = new Point(14, 48), Size = new Size(1020, 372), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabObsProposta.Controls.AddRange(new Control[]
            {
                new Label { Text = "Situação (FECHADO):", AutoSize = true, Location = new Point(14, 17) },
                this.cmbFechado,
                new Label { Text = "(NA = Não Aprovada | AC = Aprovada Com NF | AS = Aprovada Sem NF)", AutoSize = true, Location = new Point(250, 17), ForeColor = Color.DimGray },
                this.txtOutrosPed
            });

            // Sub-Aba 4: Fotos Técnicas
            this.btnIncluirFoto = new Button { Text = "Incluir Foto...", Location = new Point(14, 14), Size = new Size(120, 28) };
            this.btnIncluirFoto.Click += new System.EventHandler(this.BtnIncluirFoto_Click);
            this.btnSalvarFoto = new Button { Text = "Salvar Legenda", Location = new Point(14, 48), Size = new Size(120, 28) };
            this.btnSalvarFoto.Click += new System.EventHandler(this.BtnSalvarFoto_Click);
            this.btnExcluirFoto = new Button { Text = "Excluir Foto", Location = new Point(14, 82), Size = new Size(120, 28) };
            this.btnExcluirFoto.Click += new System.EventHandler(this.BtnExcluirFoto_Click);
            this.btnImprimirFotos = new Button { Text = "Imprimir Fotos", Location = new Point(14, 122), Size = new Size(120, 30), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnImprimirFotos.Click += new System.EventHandler(this.BtnImprimirFotos_Click);
            this.picFoto = new PictureBox { Location = new Point(146, 14), Size = new Size(888, 250), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
            this.txtFotoObs = new TextBox { Location = new Point(146, 272), Size = new Size(888, 22), MaxLength = 255 };
            this.dgvFotos = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 302), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1020, 122)
            };
            this.dgvFotos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Descrição / Detalhes da Foto", FillWeight = 88F }
            });
            this.dgvFotos.SelectionChanged += new System.EventHandler(this.DgvFotos_SelectionChanged);
            this.tabFotos.Controls.AddRange(new Control[]
            {
                this.btnIncluirFoto, this.btnSalvarFoto, this.btnExcluirFoto, this.btnImprimirFotos, this.picFoto,
                new Label { Text = "Legenda:", AutoSize = true, Location = new Point(84, 275) }, this.txtFotoObs, this.dgvFotos
            });

            // Sub-Aba 5: Email da Proposta
            this.txtEmail = new TextBox { Location = new Point(14, 32), Size = new Size(496, 22), MaxLength = 100 };
            this.txtCopiaEmail = new TextBox { Location = new Point(526, 32), Size = new Size(508, 22), MaxLength = 100 };
            this.txtEmailTitulo = new TextBox { Location = new Point(14, 78), Size = new Size(1020, 22), MaxLength = 100 };
            this.txtEmailAnexos = new TextBox { Location = new Point(14, 124), Size = new Size(1020, 56), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtEmailTexto = new TextBox { Location = new Point(14, 204), Size = new Size(1020, 218), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabEmail.Controls.AddRange(new Control[]
            {
                new Label { Text = "E-mail Cliente:", AutoSize = true, Location = new Point(14, 16) }, this.txtEmail,
                new Label { Text = "Cópia (CC):", AutoSize = true, Location = new Point(526, 16) }, this.txtCopiaEmail,
                new Label { Text = "Título do E-mail:", AutoSize = true, Location = new Point(14, 62) }, this.txtEmailTitulo,
                new Label { Text = "Arquivos Anexados:", AutoSize = true, Location = new Point(14, 108) }, this.txtEmailAnexos,
                new Label { Text = "Texto do E-mail:", AutoSize = true, Location = new Point(14, 188) }, this.txtEmailTexto
            });

            this.tabCadastroDet.TabPages.AddRange(new TabPage[] { this.tabDadosCliente, this.tabProdutos, this.tabObsProposta, this.tabFotos, this.tabEmail });

            this.tabCadastro.Controls.AddRange(new Control[]
            {
                this.pnlToolbar,
                new Label { Text = "Código:", AutoSize = true, Location = new Point(12, 54) }, this.txtCodigo,
                new Label { Text = "Nº da Prop. *:", AutoSize = true, Location = new Point(94, 54) }, this.txtPropN,
                new Label { Text = "Data:", AutoSize = true, Location = new Point(236, 54) }, this.dtpData,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(354, 54) }, this.cmbVendedor,
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(574, 54) }, this.txtCodVendedor,
                new Label { Text = "Endereço da Obra:", AutoSize = true, Location = new Point(12, 98) }, this.txtObra,
                this.grpImprimir,
                this.tabCadastroDet
            });

            // === ABA 2: PESQUISA ===
            this.txtPesqPropN = new TextBox { Location = new Point(14, 28), Size = new Size(134, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropN.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(156, 28), Size = new Size(270, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(434, 28), Size = new Size(290, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(736, 26), Size = new Size(100, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.btnLimparFiltro = new Button { Text = "Tirar Filtro", Location = new Point(844, 26), Size = new Size(96, 26) };
            this.btnLimparFiltro.Click += new System.EventHandler(this.BtnLimparFiltro_Click);
            this.btnRelatorioLista = new Button { Text = "Imprimir Lista", Location = new Point(948, 26), Size = new Size(116, 26), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnRelatorioLista.Click += new System.EventHandler(this.BtnRelatorioLista_Click);

            this.dtpFiltroDe = new DateTimePicker { Location = new Point(40, 62), Size = new Size(110, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.dtpFiltroAte = new DateTimePicker { Location = new Point(188, 62), Size = new Size(110, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.rbFiltroTodas = new RadioButton { Text = "Todas", Checked = true, AutoSize = true, Location = new Point(316, 64) };
            this.rbFiltroAprovadas = new RadioButton { Text = "Aprovadas", AutoSize = true, Location = new Point(386, 64) };
            this.rbFiltroNaoAprovadas = new RadioButton { Text = "Não Aprovadas", AutoSize = true, Location = new Point(478, 64) };
            this.chkIncluirArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(604, 64) };
            this.lblTotalPesquisa = new Label { Text = "Total de Propostas: 0", AutoSize = true, Location = new Point(780, 66), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvPesquisa = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 96), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1050, 520)
            };
            this.dgvPesquisa.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Proposta", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 28F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 21F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Fechado", HeaderText = "Sit.", FillWeight = 5F },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorBruto", HeaderText = "Valor", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvPesquisa.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesquisa_CellDoubleClick);
            this.dgvPesquisa.KeyDown += new KeyEventHandler(this.DgvPesquisa_KeyDown);

            this.tabPesquisa.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº da Proposta:", AutoSize = true, Location = new Point(14, 12) }, this.txtPesqPropN,
                new Label { Text = "Endereço da Obra:", AutoSize = true, Location = new Point(156, 12) }, this.txtPesqObra,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(434, 12) }, this.txtPesqRazao,
                this.btnPesquisar, this.btnLimparFiltro, this.btnRelatorioLista,
                new Label { Text = "De:", AutoSize = true, Location = new Point(14, 65) }, this.dtpFiltroDe,
                new Label { Text = "Até:", AutoSize = true, Location = new Point(158, 65) }, this.dtpFiltroAte,
                this.rbFiltroTodas, this.rbFiltroAprovadas, this.rbFiltroNaoAprovadas, this.chkIncluirArquivo,
                this.lblTotalPesquisa, this.dgvPesquisa
            });

            // === ABA 3: OBS FIXAS ===
            this.txtObsFixaPropN = new TextBox { Location = new Point(98, 12), Size = new Size(136, 22), ReadOnly = true };
            this.btnTransfObs124 = new Button { Text = "Transferir Obs 01 - 02 - 04", Location = new Point(248, 10), Size = new Size(192, 26) };
            this.btnTransfObs124.Click += new System.EventHandler(this.BtnTransfObs124_Click);
            this.btnTransfObs567 = new Button { Text = "Transferir Obs 05 - 06 - 07", Location = new Point(448, 10), Size = new Size(192, 26) };
            this.btnTransfObs567.Click += new System.EventHandler(this.BtnTransfObs567_Click);

            this.tabObsFixasSub = new TabControl { Location = new Point(12, 46), Size = new Size(1052, 570) };
            this.tabObsItens124 = new TabPage("Ítens 01 - 02 - 04");
            this.tabObsItens567 = new TabPage("Ítens 05 - 06 - 07");

            this.txtObsProp1 = new TextBox { Location = new Point(12, 30), Size = new Size(1020, 152), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtObsProp2 = new TextBox { Location = new Point(12, 206), Size = new Size(1020, 152), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtObsProp3 = new TextBox { Location = new Point(12, 382), Size = new Size(1020, 152), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabObsItens124.Controls.AddRange(new Control[]
            {
                new Label { Text = "01 - Serviços a cargo de V. Sª(s):", AutoSize = true, Location = new Point(12, 12) }, this.txtObsProp1,
                new Label { Text = "02 - Serviços a nosso cargo:", AutoSize = true, Location = new Point(12, 188) }, this.txtObsProp2,
                new Label { Text = "04 - Condições de pagamento:", AutoSize = true, Location = new Point(12, 364) }, this.txtObsProp3
            });

            this.txtObsProp5 = new TextBox { Location = new Point(12, 30), Size = new Size(1020, 152), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtObsProp6 = new TextBox { Location = new Point(12, 206), Size = new Size(1020, 152), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtObsProp7 = new TextBox { Location = new Point(12, 382), Size = new Size(1020, 152), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabObsItens567.Controls.AddRange(new Control[]
            {
                new Label { Text = "05 - Critérios de medição:", AutoSize = true, Location = new Point(12, 12) }, this.txtObsProp5,
                new Label { Text = "06 - Considerações Gerais:", AutoSize = true, Location = new Point(12, 188) }, this.txtObsProp6,
                new Label { Text = "07 - Contratação:", AutoSize = true, Location = new Point(12, 364) }, this.txtObsProp7
            });
            this.tabObsFixasSub.TabPages.AddRange(new TabPage[] { this.tabObsItens124, this.tabObsItens567 });
            this.tabObsFixas.Controls.AddRange(new Control[]
            {
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(14, 15) },
                this.txtObsFixaPropN, this.btnTransfObs124, this.btnTransfObs567, this.tabObsFixasSub
            });

            // === ABAS 4 E 5: CONFIGURAÇÃO PROPOSTA 1 PG / 2 PG ===
            this.btnObsAnterior = new Button { Text = "<<", Location = new Point(12, 10), Size = new Size(44, 28) };
            this.btnObsAnterior.Click += new System.EventHandler(this.BtnObsAnterior_Click);
            this.btnObsProximo = new Button { Text = ">>", Location = new Point(62, 10), Size = new Size(44, 28) };
            this.btnObsProximo.Click += new System.EventHandler(this.BtnObsProximo_Click);
            this.lblObsNumero = new Label { Text = "Obs. Padrão", AutoSize = true, Location = new Point(118, 17), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnObsNova = new Button { Text = "Nova OBS.", Location = new Point(340, 10), Size = new Size(92, 28) };
            this.btnObsNova.Click += new System.EventHandler(this.BtnObsNova_Click);
            this.btnObsAlterar = new Button { Text = "Alterar OBS.", Location = new Point(438, 10), Size = new Size(96, 28) };
            this.btnObsAlterar.Click += new System.EventHandler(this.BtnObsAlterar_Click);
            this.btnObsSalvar = new Button { Text = "Salvar OBS.", Location = new Point(540, 10), Size = new Size(96, 28) };
            this.btnObsSalvar.Click += new System.EventHandler(this.BtnObsSalvar_Click);
            this.btnObsCancelar = new Button { Text = "Cancelar", Location = new Point(642, 10), Size = new Size(88, 28) };
            this.btnObsCancelar.Click += new System.EventHandler(this.BtnObsCancelar_Click);
            this.btnObsExcluir = new Button { Text = "Excluir", Location = new Point(736, 10), Size = new Size(88, 28) };
            this.btnObsExcluir.Click += new System.EventHandler(this.BtnObsExcluir_Click);

            this.txtCfgItem1 = new TextBox { Location = new Point(12, 66), Size = new Size(1048, 162), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtCfgItem2 = new TextBox { Location = new Point(12, 254), Size = new Size(1048, 162), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtCfgItem4 = new TextBox { Location = new Point(12, 442), Size = new Size(1048, 166), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabConfigPg1.Controls.AddRange(new Control[]
            {
                this.btnObsAnterior, this.btnObsProximo, this.lblObsNumero, this.btnObsNova, this.btnObsAlterar, this.btnObsSalvar, this.btnObsCancelar, this.btnObsExcluir,
                new Label { Text = "01 - Serviços a cargo de V. Sª(s):", AutoSize = true, Location = new Point(12, 48) }, this.txtCfgItem1,
                new Label { Text = "02 - Serviços a nosso cargo:", AutoSize = true, Location = new Point(12, 236) }, this.txtCfgItem2,
                new Label { Text = "04 - Condições de pagamento:", AutoSize = true, Location = new Point(12, 424) }, this.txtCfgItem4
            });

            this.txtCfgItem5 = new TextBox { Location = new Point(12, 34), Size = new Size(1048, 174), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtCfgItem6 = new TextBox { Location = new Point(12, 234), Size = new Size(1048, 174), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.txtCfgItem7 = new TextBox { Location = new Point(12, 434), Size = new Size(1048, 174), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.tabConfigPg2.Controls.AddRange(new Control[]
            {
                new Label { Text = "05 - Critérios de medição:", AutoSize = true, Location = new Point(12, 16) }, this.txtCfgItem5,
                new Label { Text = "06 - Considerações Gerais:", AutoSize = true, Location = new Point(12, 216) }, this.txtCfgItem6,
                new Label { Text = "07 - Contratação:", AutoSize = true, Location = new Point(12, 416) }, this.txtCfgItem7
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabCadastro, this.tabPesquisa, this.tabObsFixas, this.tabConfigPg1, this.tabConfigPg2 });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1084, 650);
            this.Controls.Add(this.tabMain);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmPropostas";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Proposta [F1] — Tecnocril";
            this.Load += new System.EventHandler(this.FrmPropostas_Load);
            this.KeyDown += new KeyEventHandler(this.FrmPropostas_KeyDown);
            this.FormClosing += new FormClosingEventHandler(this.FrmPropostas_FormClosing);
        }
    }
}
