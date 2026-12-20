using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmOrdemServico
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TabControl tabMain;
        private TabPage tabConfirmacao, tabLocalizar;

        // Toolbar
        private Panel pnlToolbar;
        private Button btnAprovarProposta, btnApagar, btnAlterar, btnCancelar, btnConfirma, btnPrimeiro, btnAnterior, btnProximo, btnUltimo, btnImprimir, btnSair;

        // Cabeçalho
        private TextBox txtCodigo, txtCliente, txtCgc, txtCep, txtObra, txtApilido, txtTipoPed, txtPropN, txtEmissor, txtEngenheiro, txtTelEnge, txtCelular, txtVendedor, txtPedidoN;
        private Button btnBuscarCep;
        private DateTimePicker dtpData, dtpInicioObra;
        private ComboBox cmbFechado;

        // Materiais e ações
        private DataGridView dgvItens;
        private Button btnInserirItem, btnPesqMaterial, btnPesqCor, btnApagarItem, btnIncluirDependentes, btnGerarProdutividade;
        private RadioButton rbM2, rbMLinear;
        private TextBox txtObsServico;
        private Label lblProdutividade;

        // Aba Localizar
        private TextBox txtPesqPropN, txtPesqObra, txtPesqRazao, txtPesqVendedor;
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
            this.tabLocalizar = new TabPage("Localizar Ordem de Serviço");

            // Toolbar
            this.pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnAprovarProposta = new Button { Text = "Aprovar Proposta", Location = new Point(10, 8), Size = new Size(124, 32), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            this.btnAprovarProposta.Click += new System.EventHandler(this.BtnAprovarProposta_Click);
            this.btnAlterar = new Button { Text = "Alterar", Location = new Point(142, 8), Size = new Size(78, 32) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnConfirma = new Button { Text = "Confirma", Location = new Point(226, 8), Size = new Size(84, 32), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnConfirma.Click += new System.EventHandler(this.BtnConfirma_Click);
            this.btnCancelar = new Button { Text = "Cancelar", Location = new Point(316, 8), Size = new Size(78, 32) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            this.btnApagar = new Button { Text = "Apagar", Location = new Point(400, 8), Size = new Size(78, 32) };
            this.btnApagar.Click += new System.EventHandler(this.BtnApagar_Click);

            this.btnPrimeiro = new Button { Text = "|<", Location = new Point(494, 8), Size = new Size(36, 32) };
            this.btnPrimeiro.Click += new System.EventHandler(this.BtnPrimeiro_Click);
            this.btnAnterior = new Button { Text = "<", Location = new Point(534, 8), Size = new Size(36, 32) };
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            this.btnProximo = new Button { Text = ">", Location = new Point(574, 8), Size = new Size(36, 32) };
            this.btnProximo.Click += new System.EventHandler(this.BtnProximo_Click);
            this.btnUltimo = new Button { Text = ">|", Location = new Point(614, 8), Size = new Size(36, 32) };
            this.btnUltimo.Click += new System.EventHandler(this.BtnUltimo_Click);

            this.btnImprimir = new Button { Text = "Imprimir OS", Location = new Point(862, 8), Size = new Size(102, 32) };
            this.btnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
            this.btnSair = new Button { Text = "Sair [ESC]", Location = new Point(972, 8), Size = new Size(92, 32) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);
            this.pnlToolbar.Controls.AddRange(new Control[]
            {
                this.btnAprovarProposta, this.btnAlterar, this.btnConfirma, this.btnCancelar, this.btnApagar,
                this.btnPrimeiro, this.btnAnterior, this.btnProximo, this.btnUltimo, this.btnImprimir, this.btnSair
            });

            // Cabeçalho
            this.txtCodigo = new TextBox { Location = new Point(12, 70), Size = new Size(64, 22), ReadOnly = true };
            this.txtCliente = new TextBox { Location = new Point(84, 70), Size = new Size(380, 22), MaxLength = 150 };
            this.txtCgc = new TextBox { Location = new Point(472, 70), Size = new Size(156, 22), MaxLength = 18 };
            this.txtCep = new TextBox { Location = new Point(636, 70), Size = new Size(92, 22), MaxLength = 9 };
            this.txtCep.Leave += new System.EventHandler(this.TxtCep_Leave);
            this.btnBuscarCep = new Button { Text = "CEP", Location = new Point(732, 68), Size = new Size(46, 26) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtObra = new TextBox { Location = new Point(784, 70), Size = new Size(280, 22), MaxLength = 100 };

            this.txtApilido = new TextBox { Location = new Point(12, 114), Size = new Size(240, 22), MaxLength = 100 };
            this.txtTipoPed = new TextBox { Location = new Point(260, 114), Size = new Size(110, 22), MaxLength = 15 };
            this.txtPropN = new TextBox { Location = new Point(378, 114), Size = new Size(116, 22), MaxLength = 15, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.txtEmissor = new TextBox { Location = new Point(502, 114), Size = new Size(134, 22), MaxLength = 20 };
            this.dtpData = new DateTimePicker { Location = new Point(644, 114), Size = new Size(106, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.dtpInicioObra = new DateTimePicker { Location = new Point(758, 114), Size = new Size(106, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.cmbFechado = new ComboBox { Location = new Point(872, 114), Size = new Size(76, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbFechado.Items.AddRange(new object[] { "AC", "AS" });
            this.txtPedidoN = new TextBox { Location = new Point(956, 114), Size = new Size(108, 22), ReadOnly = true };

            this.txtEngenheiro = new TextBox { Location = new Point(12, 158), Size = new Size(240, 22), MaxLength = 30 };
            this.txtTelEnge = new TextBox { Location = new Point(260, 158), Size = new Size(150, 22), MaxLength = 20 };
            this.txtCelular = new TextBox { Location = new Point(418, 158), Size = new Size(150, 22), MaxLength = 20 };
            this.txtVendedor = new TextBox { Location = new Point(576, 158), Size = new Size(290, 22), MaxLength = 100 };
            this.rbM2 = new RadioButton { Text = "m²", Checked = true, AutoSize = true, Location = new Point(884, 160) };
            this.rbMLinear = new RadioButton { Text = "M. Linear", AutoSize = true, Location = new Point(942, 160) };

            // Ações de Itens
            this.btnInserirItem = new Button { Text = "Inserir Produto", Location = new Point(12, 192), Size = new Size(118, 28) };
            this.btnInserirItem.Click += new System.EventHandler(this.BtnInserirItem_Click);
            this.btnPesqMaterial = new Button { Text = "Pesquisar Material", Location = new Point(136, 192), Size = new Size(132, 28) };
            this.btnPesqMaterial.Click += new System.EventHandler(this.BtnPesqMaterial_Click);
            this.btnPesqCor = new Button { Text = "Pesquisar Cor", Location = new Point(274, 192), Size = new Size(110, 28) };
            this.btnPesqCor.Click += new System.EventHandler(this.BtnPesqCor_Click);
            this.btnApagarItem = new Button { Text = "Apagar Produto", Location = new Point(390, 192), Size = new Size(116, 28) };
            this.btnApagarItem.Click += new System.EventHandler(this.BtnApagarItem_Click);
            this.btnIncluirDependentes = new Button { Text = "Incluir Produto(s) Dependente(s) (MATERIALJUNTO)", Location = new Point(522, 192), Size = new Size(344, 28), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnIncluirDependentes.Click += new System.EventHandler(this.BtnIncluirDependentes_Click);

            // Grid Itens
            this.dgvItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 228), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1052, 224)
            };
            this.dgvItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Metragem", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 28F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 18F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cartela", HeaderText = "Cartela", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kgr/m²", FillWeight = 10F, DefaultCellStyle = { Format = "N3" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalKilos", HeaderText = "Total Kilos", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodCor", HeaderText = "Cód. Cor", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodProd", HeaderText = "Cód. Prod", FillWeight = 7F }
            });
            this.dgvItens.CellEndEdit += new DataGridViewCellEventHandler(this.DgvItens_CellEndEdit);

            // Rodapé Obs e Produtividade
            this.txtObsServico = new TextBox { Location = new Point(12, 474), Size = new Size(760, 128), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.lblProdutividade = new Label { Text = "", Location = new Point(784, 474), Size = new Size(280, 48), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarProdutividade = new Button { Text = "Gerar Produtividade (CADOFORNE)", Location = new Point(784, 530), Size = new Size(280, 40), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnGerarProdutividade.Click += new System.EventHandler(this.BtnGerarProdutividade_Click);

            this.tabConfirmacao.Controls.AddRange(new Control[]
            {
                this.pnlToolbar,
                new Label { Text = "Cód. OS:", AutoSize = true, Location = new Point(12, 54) }, this.txtCodigo,
                new Label { Text = "Cliente:", AutoSize = true, Location = new Point(84, 54) }, this.txtCliente,
                new Label { Text = "CPF / CNPJ:", AutoSize = true, Location = new Point(472, 54) }, this.txtCgc,
                new Label { Text = "CEP Obra:", AutoSize = true, Location = new Point(636, 54) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(784, 54) }, this.txtObra,
                new Label { Text = "Apelido *:", AutoSize = true, Location = new Point(12, 98) }, this.txtApilido,
                new Label { Text = "Cód. Apelido *:", AutoSize = true, Location = new Point(260, 98) }, this.txtTipoPed,
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(378, 98) }, this.txtPropN,
                new Label { Text = "Emissor:", AutoSize = true, Location = new Point(502, 98) }, this.txtEmissor,
                new Label { Text = "Data Emissão:", AutoSize = true, Location = new Point(644, 98) }, this.dtpData,
                new Label { Text = "Início Obra:", AutoSize = true, Location = new Point(758, 98) }, this.dtpInicioObra,
                new Label { Text = "Situação:", AutoSize = true, Location = new Point(872, 98) }, this.cmbFechado,
                new Label { Text = "Pedido Nº:", AutoSize = true, Location = new Point(956, 98) }, this.txtPedidoN,
                new Label { Text = "Engenheiro:", AutoSize = true, Location = new Point(12, 142) }, this.txtEngenheiro,
                new Label { Text = "Fone:", AutoSize = true, Location = new Point(260, 142) }, this.txtTelEnge,
                new Label { Text = "Celular:", AutoSize = true, Location = new Point(418, 142) }, this.txtCelular,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(576, 142) }, this.txtVendedor,
                new Label { Text = "Unidade OS:", AutoSize = true, Location = new Point(884, 142) }, this.rbM2, this.rbMLinear,
                this.btnInserirItem, this.btnPesqMaterial, this.btnPesqCor, this.btnApagarItem, this.btnIncluirDependentes,
                this.dgvItens,
                new Label { Text = "Observações do Serviço:", AutoSize = true, Location = new Point(12, 456) }, this.txtObsServico,
                this.lblProdutividade, this.btnGerarProdutividade
            });

            // === ABA 2: LOCALIZAR ORDEM DE SERVIÇO ===
            this.txtPesqPropN = new TextBox { Location = new Point(12, 28), Size = new Size(130, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropN.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(150, 28), Size = new Size(250, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(408, 28), Size = new Size(250, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqVendedor = new TextBox { Location = new Point(666, 28), Size = new Size(160, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqVendedor.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(834, 26), Size = new Size(96, 26) };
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
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Prop.", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Nº Pedido", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 28F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Fechado", HeaderText = "Sit.", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód. OS", FillWeight = 8F }
            });
            this.dgvPesquisa.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesquisa_CellDoubleClick);
            this.dgvPesquisa.KeyDown += new KeyEventHandler(this.DgvPesquisa_KeyDown);

            this.tabLocalizar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº Prop.:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPropN,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(150, 12) }, this.txtPesqObra,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(408, 12) }, this.txtPesqRazao,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(666, 12) }, this.txtPesqVendedor,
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
            this.Name = "FrmOrdemServico";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Ordem de Serviço [F2] — Tecnocril";
            this.Load += new System.EventHandler(this.FrmOrdemServico_Load);
            this.KeyDown += new KeyEventHandler(this.FrmOrdemServico_KeyDown);
            this.FormClosing += new FormClosingEventHandler(this.FrmOrdemServico_FormClosing);
        }
    }
}
