using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Comercial
{
    partial class FrmPedidos
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TabControl tabMain;
        private TabPage tabConfirmacao, tabLocalizar;

        // Toolbar
        private Panel pnlToolbar;
        private Button btnAlterar, btnCancelar, btnConfirma, btnAnterior, btnProximo, btnImprimir, btnSair;
        private RadioButton rbPedCliente, rbPedConsumoProprio;
        private TextBox txtMargem;

        // Cabeçalho
        private TextBox txtCliente, txtCgc, txtPedidoN, txtCep, txtObra, txtFechado, txtPropN, txtVendedor, txtTranspor, txtPlaca;
        private Button btnGerarNumPed, btnBuscarCep;
        private DateTimePicker dtpDataEmissao, dtpDataSaida;

        // Itens e Rodapé
        private DataGridView dgvItens;
        private ComboBox cmbCondPgto;
        private Button btnGerarTotais, btnCalcKgr, btnCalcIcms, btnIncluirDependentes;
        private TextBox txtTotalBruto, txtTotalLiquido, txtIcmsPct, txtValorIcms, txtObsPedido;
        private RadioButton rbObra, rbVendaMercantil;

        // Aba Localizar
        private TextBox txtPesqPropN, txtPesqObra, txtPesqRazao, txtPesqPedidoN;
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
            this.pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnAlterar = new Button { Text = "Alterar", Location = new Point(10, 10), Size = new Size(78, 32) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnConfirma = new Button { Text = "Confirma", Location = new Point(94, 10), Size = new Size(84, 32), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnConfirma.Click += new System.EventHandler(this.BtnConfirma_Click);
            this.btnCancelar = new Button { Text = "Cancelar", Location = new Point(184, 10), Size = new Size(78, 32) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            this.btnAnterior = new Button { Text = "<", Location = new Point(274, 10), Size = new Size(36, 32) };
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            this.btnProximo = new Button { Text = ">", Location = new Point(314, 10), Size = new Size(36, 32) };
            this.btnProximo.Click += new System.EventHandler(this.BtnProximo_Click);

            this.rbPedCliente = new RadioButton { Text = "PEDIDO CLIENTE", Checked = true, AutoSize = true, Location = new Point(370, 8) };
            this.rbPedConsumoProprio = new RadioButton { Text = "PEDIDO C. PRÓPRIO", AutoSize = true, Location = new Point(370, 28) };
            this.txtMargem = new TextBox { Location = new Point(584, 16), Size = new Size(44, 22), Text = "5" };
            this.btnImprimir = new Button { Text = "Imprimir", Location = new Point(640, 10), Size = new Size(88, 32) };
            this.btnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
            this.btnSair = new Button { Text = "Sair [ESC]", Location = new Point(972, 10), Size = new Size(92, 32) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);
            this.pnlToolbar.Controls.AddRange(new Control[]
            {
                this.btnAlterar, this.btnConfirma, this.btnCancelar, this.btnAnterior, this.btnProximo,
                this.rbPedCliente, this.rbPedConsumoProprio,
                new Label { Text = "Margem:", AutoSize = true, Location = new Point(528, 19) }, this.txtMargem,
                this.btnImprimir, this.btnSair
            });

            // Cabeçalho
            this.txtCliente = new TextBox { Location = new Point(12, 74), Size = new Size(390, 22), ReadOnly = true };
            this.txtCgc = new TextBox { Location = new Point(410, 74), Size = new Size(156, 22), MaxLength = 18 };
            this.txtPedidoN = new TextBox { Location = new Point(574, 74), Size = new Size(110, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnGerarNumPed = new Button { Text = "Nº Ped.", Location = new Point(690, 72), Size = new Size(68, 26) };
            this.btnGerarNumPed.Click += new System.EventHandler(this.BtnGerarNumPed_Click);
            this.dtpDataEmissao = new DateTimePicker { Location = new Point(766, 74), Size = new Size(116, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.dtpDataSaida = new DateTimePicker { Location = new Point(890, 74), Size = new Size(116, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtFechado = new TextBox { Location = new Point(1014, 74), Size = new Size(50, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Center };

            this.txtCep = new TextBox { Location = new Point(12, 118), Size = new Size(92, 22), MaxLength = 9 };
            this.btnBuscarCep = new Button { Text = "CEP", Location = new Point(108, 116), Size = new Size(46, 26) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtObra = new TextBox { Location = new Point(160, 118), Size = new Size(340, 22), ReadOnly = true };
            this.txtPropN = new TextBox { Location = new Point(508, 118), Size = new Size(106, 22), ReadOnly = true };
            this.txtVendedor = new TextBox { Location = new Point(622, 118), Size = new Size(160, 22), ReadOnly = true };
            this.txtTranspor = new TextBox { Location = new Point(790, 118), Size = new Size(176, 22), MaxLength = 50 };
            this.txtPlaca = new TextBox { Location = new Point(974, 118), Size = new Size(90, 22), MaxLength = 10, CharacterCasing = CharacterCasing.Upper };

            // Grid Itens
            this.dgvItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 150), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1052, 250)
            };
            this.dgvItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "UnidPedido", HeaderText = "Unid", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Metragem", FillWeight = 9F, ReadOnly = true, DefaultCellStyle = { Format = "N2", BackColor = Color.FromArgb(240, 240, 240) } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalKilos", HeaderText = "Total Kgr.", FillWeight = 9F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 13F },
                new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kgr/m²", FillWeight = 7F, DefaultCellStyle = { Format = "N3" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorUniKilo", HeaderText = "Preço Kgr.", FillWeight = 9F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalProd", HeaderText = "Total", FillWeight = 8F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorIpi", HeaderText = "IPI (5%)", FillWeight = 7F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorLiqPro", HeaderText = "Valor Líq.", FillWeight = 8F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvItens.CellEndEdit += new DataGridViewCellEventHandler(this.DgvItens_CellEndEdit);

            // Rodapé Totais, ICMS, Condição e Obs
            this.cmbCondPgto = new ComboBox { Location = new Point(12, 426), Size = new Size(276, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.btnCalcKgr = new Button { Text = "Calcular Total de Kgr.", Location = new Point(12, 456), Size = new Size(136, 28) };
            this.btnCalcKgr.Click += new System.EventHandler(this.BtnCalcKgr_Click);
            this.btnGerarTotais = new Button { Text = "Gerar Totais", Location = new Point(154, 456), Size = new Size(134, 28), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarTotais.Click += new System.EventHandler(this.BtnGerarTotais_Click);

            this.txtTotalBruto = new TextBox { Location = new Point(12, 506), Size = new Size(136, 24), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            this.txtTotalLiquido = new TextBox { Location = new Point(154, 506), Size = new Size(134, 24), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            this.txtIcmsPct = new TextBox { Location = new Point(12, 554), Size = new Size(64, 22), Text = "18%" };
            this.btnCalcIcms = new Button { Text = "Calc. ICMS", Location = new Point(82, 552), Size = new Size(80, 26) };
            this.btnCalcIcms.Click += new System.EventHandler(this.BtnCalcIcms_Click);
            this.txtValorIcms = new TextBox { Location = new Point(168, 554), Size = new Size(120, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right };

            this.txtObsPedido = new TextBox { Location = new Point(304, 426), Size = new Size(760, 126), Multiline = true, ScrollBars = ScrollBars.Vertical };
            this.rbObra = new RadioButton { Text = "OBRA", Checked = true, AutoSize = true, Location = new Point(304, 562) };
            this.rbVendaMercantil = new RadioButton { Text = "VENDA MERCANTIL", AutoSize = true, Location = new Point(386, 562) };
            this.btnIncluirDependentes = new Button { Text = "Incluir Produto(s) Dependente(s) para aplicação dos produtos acima", Location = new Point(560, 558), Size = new Size(504, 28) };
            this.btnIncluirDependentes.Click += new System.EventHandler(this.BtnIncluirDependentes_Click);

            this.tabConfirmacao.Controls.AddRange(new Control[]
            {
                this.pnlToolbar,
                new Label { Text = "Cliente:", AutoSize = true, Location = new Point(12, 58) }, this.txtCliente,
                new Label { Text = "CPF / CNPJ:", AutoSize = true, Location = new Point(410, 58) }, this.txtCgc,
                new Label { Text = "Pedido Número:", AutoSize = true, Location = new Point(574, 58) }, this.txtPedidoN, this.btnGerarNumPed,
                new Label { Text = "Data Emissão:", AutoSize = true, Location = new Point(766, 58) }, this.dtpDataEmissao,
                new Label { Text = "Data de Saída:", AutoSize = true, Location = new Point(890, 58) }, this.dtpDataSaida,
                new Label { Text = "Sit.:", AutoSize = true, Location = new Point(1014, 58) }, this.txtFechado,
                new Label { Text = "CEP:", AutoSize = true, Location = new Point(12, 102) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Endereço de Entrega (Obra):", AutoSize = true, Location = new Point(160, 102) }, this.txtObra,
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(508, 102) }, this.txtPropN,
                new Label { Text = "Vendedor:", AutoSize = true, Location = new Point(622, 102) }, this.txtVendedor,
                new Label { Text = "Transportadora:", AutoSize = true, Location = new Point(790, 102) }, this.txtTranspor,
                new Label { Text = "Placa:", AutoSize = true, Location = new Point(974, 102) }, this.txtPlaca,
                this.dgvItens,
                new Label { Text = "Condição de PGTO:", AutoSize = true, Location = new Point(12, 408) }, this.cmbCondPgto,
                this.btnCalcKgr, this.btnGerarTotais,
                new Label { Text = "Total Bruto (R$):", AutoSize = true, Location = new Point(12, 490) }, this.txtTotalBruto,
                new Label { Text = "Total Líquido (R$):", AutoSize = true, Location = new Point(154, 490) }, this.txtTotalLiquido,
                new Label { Text = "ICMS:", AutoSize = true, Location = new Point(12, 538) }, this.txtIcmsPct, this.btnCalcIcms,
                new Label { Text = "Valor ICMS:", AutoSize = true, Location = new Point(168, 538) }, this.txtValorIcms,
                new Label { Text = "Obs. Pedido:", AutoSize = true, Location = new Point(304, 408) }, this.txtObsPedido,
                this.rbObra, this.rbVendaMercantil, this.btnIncluirDependentes
            });

            // === ABA 2: LOCALIZAR ===
            this.txtPesqPropN = new TextBox { Location = new Point(12, 28), Size = new Size(130, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropN.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(150, 28), Size = new Size(250, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(408, 28), Size = new Size(260, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqPedidoN = new TextBox { Location = new Point(676, 28), Size = new Size(130, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPedidoN.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(814, 26), Size = new Size(96, 26) };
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
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Prop.", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Nº Pedido", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 26F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 21F },
                new DataGridViewTextBoxColumn { DataPropertyName = "InicioObra", HeaderText = "Início Obra", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Código", FillWeight = 8F }
            });
            this.dgvPesquisa.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesquisa_CellDoubleClick);
            this.dgvPesquisa.KeyDown += new KeyEventHandler(this.DgvPesquisa_KeyDown);

            this.tabLocalizar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº Prop.:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPropN,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(150, 12) }, this.txtPesqObra,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(408, 12) }, this.txtPesqRazao,
                new Label { Text = "Nº Pedido:", AutoSize = true, Location = new Point(676, 12) }, this.txtPesqPedidoN,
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
            this.Name = "FrmPedidos";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Emissão de Pedido [F3] — Tecnocril";
            this.Load += new System.EventHandler(this.FrmPedidos_Load);
            this.KeyDown += new KeyEventHandler(this.FrmPedidos_KeyDown);
            this.FormClosing += new FormClosingEventHandler(this.FrmPedidos_FormClosing);
        }
    }
}
