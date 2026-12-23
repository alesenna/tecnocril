using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmTransferenciasObra
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabMain, tabRelDet;
        private TabPage tabRelPedidos, tabDocTransf, tabPesquisa;
        private TabPage tabSubOf, tabSubTransf, tabSubPedOrig;

        // Aba 1: Relação de Pedidos
        private RadioButton rbPosP, rbPosF, rbPosE, rbPosM, rbPosO, rbPosTodos;
        private Button btnSetP, btnSetF, btnSetE, btnSetM, btnSetO;
        private TextBox txtRelPedN, txtRelPropN, txtRelObra, txtRelCliente;
        private DateTimePicker dtpRelDe, dtpRelAte;
        private CheckBox chkRelArquivo;
        private Button btnRelPesquisar, btnTransferirPedido, btnImpPedidosPrev, btnImpResumoObra;
        private Label lblRelTotal;
        private DataGridView dgvRelPedidos, dgvProdOf, dgvTransfsPedido, dgvPedidoOrig;
        private RadioButton rbTrTodos, rbTrSaida, rbTrDevol;

        // Aba 2: Documentos de Transferência
        private TextBox txtTrCodigo, txtTrPedidoN, txtTrPropN, txtTrObra, txtTrMatNome, txtTrCorNome, txtTrVeiculo, txtTrResponsavel;
        private DateTimePicker dtpTrData;
        private NumericUpDown numEntregue, numDevolvido;
        private ComboBox cmbTrTipo;
        private DataGridView dgvMatOs;
        private Button btnOutrosMateriais, btnMudarCor, btnNovaTransf, btnMesmaTransf, btnSalvarTransf, btnExcluirTransf, btnImpDocTransf;

        // Aba 3: Pesquisa
        private TextBox txtPesqPropN, txtPesqPedN, txtPesqObra, txtPesqApilido;
        private DateTimePicker dtpPesqData;
        private CheckBox chkPesqArquivo;
        private Button btnPesqFiltrar, btnPesqLimpar, btnPesqImpDoc, btnImpBranco, btnFechar;
        private Label lblPesqTotal;
        private DataGridView dgvPesqTransfs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(24, 38, 63) };
            pnlTop.Controls.Add(new Label { Text = "RELAÇÃO DIÁRIA DE MATERIAIS TRANSFERIDOS (OBRAS)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 8) });
            this.btnFechar = new Button { Text = "Fechar [ESC]", Location = new Point(996, 6), Size = new Size(96, 26), BackColor = Color.White, FlatStyle = FlatStyle.Flat };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);
            pnlTop.Controls.Add(this.btnFechar);

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabRelPedidos = new TabPage("Relação de Pedidos");
            this.tabDocTransf = new TabPage("Documentos de Transferência");
            this.tabPesquisa = new TabPage("Pesquisa");

            // === ABA 1: RELAÇÃO DE PEDIDOS ===
            var grpPos = new GroupBox { Text = "Filtrar Posição", Location = new Point(10, 6), Size = new Size(572, 46) };
            this.rbPosP = new RadioButton { Text = "Pendentes", AutoSize = true, Location = new Point(10, 18) }; this.rbPosP.CheckedChanged += new System.EventHandler(this.FiltroPos_CheckedChanged);
            this.rbPosF = new RadioButton { Text = "Fabricando", Checked = true, AutoSize = true, Location = new Point(94, 18) }; this.rbPosF.CheckedChanged += new System.EventHandler(this.FiltroPos_CheckedChanged);
            this.rbPosE = new RadioButton { Text = "Entregues", AutoSize = true, Location = new Point(182, 18) }; this.rbPosE.CheckedChanged += new System.EventHandler(this.FiltroPos_CheckedChanged);
            this.rbPosM = new RadioButton { Text = "Morto", AutoSize = true, Location = new Point(264, 18) }; this.rbPosM.CheckedChanged += new System.EventHandler(this.FiltroPos_CheckedChanged);
            this.rbPosO = new RadioButton { Text = "Pronto", AutoSize = true, Location = new Point(328, 18) }; this.rbPosO.CheckedChanged += new System.EventHandler(this.FiltroPos_CheckedChanged);
            this.rbPosTodos = new RadioButton { Text = "Todos", AutoSize = true, Location = new Point(394, 18) }; this.rbPosTodos.CheckedChanged += new System.EventHandler(this.FiltroPos_CheckedChanged);
            this.chkRelArquivo = new CheckBox { Text = "+ Arquivo", AutoSize = true, Location = new Point(468, 18) };
            grpPos.Controls.AddRange(new Control[] { this.rbPosP, this.rbPosF, this.rbPosE, this.rbPosM, this.rbPosO, this.rbPosTodos, this.chkRelArquivo });

            var grpMan = new GroupBox { Text = "Mudar Posição Manual", Location = new Point(590, 6), Size = new Size(494, 46) };
            this.btnSetP = new Button { Text = "Pendente", Location = new Point(8, 16), Size = new Size(88, 24) }; this.btnSetP.Click += new System.EventHandler(this.BtnSetP_Click);
            this.btnSetF = new Button { Text = "Fabricando", Location = new Point(102, 16), Size = new Size(92, 24) }; this.btnSetF.Click += new System.EventHandler(this.BtnSetF_Click);
            this.btnSetE = new Button { Text = "Entregue", Location = new Point(200, 16), Size = new Size(88, 24) }; this.btnSetE.Click += new System.EventHandler(this.BtnSetE_Click);
            this.btnSetM = new Button { Text = "Morto", Location = new Point(294, 16), Size = new Size(88, 24) }; this.btnSetM.Click += new System.EventHandler(this.BtnSetM_Click);
            this.btnSetO = new Button { Text = "Pronto", Location = new Point(388, 16), Size = new Size(94, 24) }; this.btnSetO.Click += new System.EventHandler(this.BtnSetO_Click);
            grpMan.Controls.AddRange(new Control[] { this.btnSetP, this.btnSetF, this.btnSetE, this.btnSetM, this.btnSetO });

            this.txtRelPedN = new TextBox { Location = new Point(10, 72), Size = new Size(82, 22) }; this.txtRelPedN.KeyDown += new KeyEventHandler(this.RelFiltro_KeyDown);
            this.txtRelPropN = new TextBox { Location = new Point(98, 72), Size = new Size(96, 22) }; this.txtRelPropN.KeyDown += new KeyEventHandler(this.RelFiltro_KeyDown);
            this.txtRelObra = new TextBox { Location = new Point(200, 72), Size = new Size(170, 22) }; this.txtRelObra.KeyDown += new KeyEventHandler(this.RelFiltro_KeyDown);
            this.txtRelCliente = new TextBox { Location = new Point(376, 72), Size = new Size(176, 22) }; this.txtRelCliente.KeyDown += new KeyEventHandler(this.RelFiltro_KeyDown);
            this.dtpRelDe = new DateTimePicker { Location = new Point(558, 72), Size = new Size(100, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.dtpRelAte = new DateTimePicker { Location = new Point(664, 72), Size = new Size(100, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.btnRelPesquisar = new Button { Text = "Pesquisar", Location = new Point(770, 70), Size = new Size(76, 26) }; this.btnRelPesquisar.Click += new System.EventHandler(this.BtnRelPesquisar_Click);
            this.btnTransferirPedido = new Button { Text = "Transferir Pedido", Location = new Point(850, 70), Size = new Size(116, 26), Font = new Font("Segoe UI", 8F, FontStyle.Bold) }; this.btnTransferirPedido.Click += new System.EventHandler(this.BtnTransferirPedido_Click);
            this.btnImpPedidosPrev = new Button { Text = "Rel. Previstos", Location = new Point(970, 70), Size = new Size(114, 26) }; this.btnImpPedidosPrev.Click += new System.EventHandler(this.BtnImpPedidosPrev_Click);
            this.lblRelTotal = new Label { Text = "", AutoSize = true, Location = new Point(10, 98), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvRelPedidos = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(10, 116), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1074, 210)
            };
            this.dgvRelPedidos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PosiDep", HeaderText = "Pos.", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataEmiPedido", HeaderText = "Data Ped.", FillWeight = 11F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Prop. Nº", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Pedido Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 30F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Cliente", FillWeight = 30F }
            });
            this.dgvRelPedidos.SelectionChanged += new System.EventHandler(this.DgvRelPedidos_SelectionChanged);

            this.tabRelDet = new TabControl { Location = new Point(10, 334), Size = new Size(1074, 254) };
            this.tabSubTransf = new TabPage("Transferências do Pedido");
            this.tabSubPedOrig = new TabPage("Dados do Pedido Original");
            this.tabSubOf = new TabPage("Produtos em Fabricação");

            this.rbTrTodos = new RadioButton { Text = "Todos", Checked = true, AutoSize = true, Location = new Point(10, 10) }; this.rbTrTodos.CheckedChanged += new System.EventHandler(this.FiltroTrTipo_CheckedChanged);
            this.rbTrSaida = new RadioButton { Text = "Saída (S)", AutoSize = true, Location = new Point(80, 10) }; this.rbTrSaida.CheckedChanged += new System.EventHandler(this.FiltroTrTipo_CheckedChanged);
            this.rbTrDevol = new RadioButton { Text = "Devolução (D)", AutoSize = true, Location = new Point(164, 10) }; this.rbTrDevol.CheckedChanged += new System.EventHandler(this.FiltroTrTipo_CheckedChanged);
            this.btnImpResumoObra = new Button { Text = "Imprimir Resumo / Detalhado da Obra (RDLC)", Location = new Point(774, 6), Size = new Size(280, 26), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnImpResumoObra.Click += new System.EventHandler(this.BtnImpResumoObra_Click);

            this.dgvTransfsPedido = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(8, 36), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1048, 184)
            };
            this.dgvTransfsPedido.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "QudeMatEntregue", HeaderText = "Entregue", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "QudeMatDevol", HeaderText = "Devolvido", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeMaterial", HeaderText = "Material", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeCor", HeaderText = "Cor", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo", FillWeight = 5F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Veiculo", HeaderText = "Veículo", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Responsavel", HeaderText = "Responsável", FillWeight = 16F }
            });
            this.tabSubTransf.Controls.AddRange(new Control[] { this.rbTrTodos, this.rbTrSaida, this.rbTrDevol, this.btnImpResumoObra, this.dgvTransfsPedido });

            this.dgvPedidoOrig = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Dock = DockStyle.Fill, MultiSelect = false, ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.dgvPedidoOrig.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Metros", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalKilos", HeaderText = "Kilos", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kgr/m²", FillWeight = 9F, DefaultCellStyle = { Format = "N3" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 36F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 21F },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorUniKilo", HeaderText = "Valor Kg", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } }
            });
            this.tabSubPedOrig.Controls.Add(this.dgvPedidoOrig);

            this.dgvProdOf = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Dock = DockStyle.Fill, MultiSelect = false, ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.dgvProdOf.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Qude", HeaderText = "Qtde", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Unidade", HeaderText = "Unid", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 46F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Atualizado", HeaderText = "At.", FillWeight = 10F }
            });
            this.tabSubOf.Controls.Add(this.dgvProdOf);
            this.tabRelDet.TabPages.AddRange(new TabPage[] { this.tabSubTransf, this.tabSubPedOrig, this.tabSubOf });

            this.tabRelPedidos.Controls.AddRange(new Control[]
            {
                grpPos, grpMan,
                new Label { Text = "Nº Pedido:", AutoSize = true, Location = new Point(10, 56) }, this.txtRelPedN,
                new Label { Text = "Nº Prop.:", AutoSize = true, Location = new Point(98, 56) }, this.txtRelPropN,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(200, 56) }, this.txtRelObra,
                new Label { Text = "Cliente:", AutoSize = true, Location = new Point(376, 56) }, this.txtRelCliente,
                new Label { Text = "Emissão De:", AutoSize = true, Location = new Point(558, 56) }, this.dtpRelDe,
                new Label { Text = "Emissão Até:", AutoSize = true, Location = new Point(664, 56) }, this.dtpRelAte,
                this.btnRelPesquisar, this.btnTransferirPedido, this.btnImpPedidosPrev, this.lblRelTotal,
                this.dgvRelPedidos, this.tabRelDet
            });

            // === ABA 2: DOCUMENTOS DE TRANSFERÊNCIA ===
            this.txtTrCodigo = new TextBox { Location = new Point(14, 30), Size = new Size(76, 22), ReadOnly = true };
            this.dtpTrData = new DateTimePicker { Location = new Point(98, 30), Size = new Size(112, 22), Format = DateTimePickerFormat.Short };
            this.txtTrPedidoN = new TextBox { Location = new Point(218, 30), Size = new Size(100, 22) };
            this.txtTrPropN = new TextBox { Location = new Point(326, 30), Size = new Size(124, 22) };
            this.txtTrObra = new TextBox { Location = new Point(458, 30), Size = new Size(620, 22) };

            this.dgvMatOs = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 82), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(850, 236)
            };
            this.dgvMatOs.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalKilos", HeaderText = "Total Kilos", FillWeight = 16F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material Cadastrado na OS", FillWeight = 56F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 28F }
            });
            this.dgvMatOs.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvMatOs_CellDoubleClick);
            this.dgvMatOs.KeyDown += new KeyEventHandler(this.DgvMatOs_KeyDown);

            this.btnOutrosMateriais = new Button { Text = "Transferir Outros Materiais...", Location = new Point(878, 82), Size = new Size(200, 36) };
            this.btnOutrosMateriais.Click += new System.EventHandler(this.BtnOutrosMateriais_Click);
            this.btnMudarCor = new Button { Text = "Mudar Cor Material...", Location = new Point(878, 126), Size = new Size(200, 36) };
            this.btnMudarCor.Click += new System.EventHandler(this.BtnMudarCor_Click);

            this.txtTrMatNome = new TextBox { Location = new Point(14, 348), Size = new Size(650, 22), ReadOnly = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.txtTrCorNome = new TextBox { Location = new Point(672, 348), Size = new Size(406, 22), ReadOnly = true };

            this.numEntregue = new NumericUpDown { Location = new Point(14, 396), Size = new Size(134, 22), DecimalPlaces = 2, Maximum = 9999999 };
            this.numEntregue.Leave += new System.EventHandler(this.NumEntregue_Leave);
            this.numDevolvido = new NumericUpDown { Location = new Point(156, 396), Size = new Size(134, 22), DecimalPlaces = 2, Maximum = 9999999 };
            this.numDevolvido.Leave += new System.EventHandler(this.NumDevolvido_Leave);
            this.cmbTrTipo = new ComboBox { Location = new Point(298, 396), Size = new Size(76, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbTrTipo.Items.AddRange(new object[] { "S", "D" });
            this.txtTrVeiculo = new TextBox { Location = new Point(382, 396), Size = new Size(164, 22), MaxLength = 15 };
            this.txtTrResponsavel = new TextBox { Location = new Point(554, 396), Size = new Size(524, 22), MaxLength = 100 };

            this.btnNovaTransf = new Button { Text = "Nova Transferência", Location = new Point(14, 448), Size = new Size(146, 36) };
            this.btnNovaTransf.Click += new System.EventHandler(this.BtnNovaTransf_Click);
            this.btnMesmaTransf = new Button { Text = "Mesma Transferência", Location = new Point(168, 448), Size = new Size(156, 36) };
            this.btnMesmaTransf.Click += new System.EventHandler(this.BtnMesmaTransf_Click);
            this.btnSalvarTransf = new Button { Text = "Salvar Lançamento", Location = new Point(332, 448), Size = new Size(150, 36), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnSalvarTransf.Click += new System.EventHandler(this.BtnSalvarTransf_Click);
            this.btnExcluirTransf = new Button { Text = "Excluir Lançamento", Location = new Point(490, 448), Size = new Size(146, 36) };
            this.btnExcluirTransf.Click += new System.EventHandler(this.BtnExcluirTransf_Click);
            this.btnImpDocTransf = new Button { Text = "Imprimir Doc. Transferência (2 Vias)", Location = new Point(824, 448), Size = new Size(254, 36), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnImpDocTransf.Click += new System.EventHandler(this.BtnImpDocTransf_Click);

            this.tabDocTransf.Controls.AddRange(new Control[]
            {
                new Label { Text = "Código:", AutoSize = true, Location = new Point(14, 14) }, this.txtTrCodigo,
                new Label { Text = "Data:", AutoSize = true, Location = new Point(98, 14) }, this.dtpTrData,
                new Label { Text = "Pedido Nº:", AutoSize = true, Location = new Point(218, 14) }, this.txtTrPedidoN,
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(326, 14) }, this.txtTrPropN,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(458, 14) }, this.txtTrObra,
                new Label { Text = "Materiais Cadastrados na Ordem de Serviço (duplo clique para selecionar):", AutoSize = true, Location = new Point(14, 62), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvMatOs, this.btnOutrosMateriais, this.btnMudarCor,
                new Label { Text = "Material Escolhido:", AutoSize = true, Location = new Point(14, 330) }, this.txtTrMatNome,
                new Label { Text = "Cor:", AutoSize = true, Location = new Point(672, 330) }, this.txtTrCorNome,
                new Label { Text = "Qtde Entregue (Kg):", AutoSize = true, Location = new Point(14, 380) }, this.numEntregue,
                new Label { Text = "Qtde Devolvida (Kg):", AutoSize = true, Location = new Point(156, 380) }, this.numDevolvido,
                new Label { Text = "Tipo (S/D):", AutoSize = true, Location = new Point(298, 380) }, this.cmbTrTipo,
                new Label { Text = "Veículo:", AutoSize = true, Location = new Point(382, 380) }, this.txtTrVeiculo,
                new Label { Text = "Responsável:", AutoSize = true, Location = new Point(554, 380) }, this.txtTrResponsavel,
                this.btnNovaTransf, this.btnMesmaTransf, this.btnSalvarTransf, this.btnExcluirTransf, this.btnImpDocTransf
            });

            // === ABA 3: PESQUISA ===
            this.txtPesqPropN = new TextBox { Location = new Point(12, 28), Size = new Size(110, 22), CharacterCasing = CharacterCasing.Upper }; this.txtPesqPropN.KeyDown += new KeyEventHandler(this.PesqFiltro_KeyDown);
            this.txtPesqPedN = new TextBox { Location = new Point(128, 28), Size = new Size(92, 22) }; this.txtPesqPedN.KeyDown += new KeyEventHandler(this.PesqFiltro_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(226, 28), Size = new Size(216, 22), CharacterCasing = CharacterCasing.Upper }; this.txtPesqObra.KeyDown += new KeyEventHandler(this.PesqFiltro_KeyDown);
            this.txtPesqApilido = new TextBox { Location = new Point(448, 28), Size = new Size(146, 22), CharacterCasing = CharacterCasing.Upper }; this.txtPesqApilido.KeyDown += new KeyEventHandler(this.PesqFiltro_KeyDown);
            this.dtpPesqData = new DateTimePicker { Location = new Point(600, 28), Size = new Size(106, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            this.btnPesqFiltrar = new Button { Text = "Filtrar", Location = new Point(714, 26), Size = new Size(76, 26) }; this.btnPesqFiltrar.Click += new System.EventHandler(this.BtnPesqFiltrar_Click);
            this.btnPesqLimpar = new Button { Text = "Tirar Filtro", Location = new Point(794, 26), Size = new Size(84, 26) }; this.btnPesqLimpar.Click += new System.EventHandler(this.BtnPesqLimpar_Click);
            this.btnPesqImpDoc = new Button { Text = "Doc. Transf.", Location = new Point(884, 26), Size = new Size(92, 26) }; this.btnPesqImpDoc.Click += new System.EventHandler(this.BtnImpDocTransf_Click);
            this.btnImpBranco = new Button { Text = "Rel. Branco", Location = new Point(982, 26), Size = new Size(100, 26) }; this.btnImpBranco.Click += new System.EventHandler(this.BtnImpBranco_Click);
            this.chkPesqArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(12, 58) };
            this.lblPesqTotal = new Label { Text = "", AutoSize = true, Location = new Point(210, 60), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvPesqTransfs = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 82), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1072, 506)
            };
            this.dgvPesqTransfs.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Prop. Nº", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoNu", HeaderText = "Nº Pedido", FillWeight = 8F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 9F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "QudeMatEntregue", HeaderText = "Entregue", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "QudeMatDevol", HeaderText = "Devolvido", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeMaterial", HeaderText = "Material", FillWeight = 19F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeCor", HeaderText = "Cor", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tp", FillWeight = 4F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Veiculo", HeaderText = "Veículo", FillWeight = 10F }
            });
            this.dgvPesqTransfs.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesqTransfs_CellDoubleClick);

            this.tabPesquisa.Controls.AddRange(new Control[]
            {
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPropN,
                new Label { Text = "Pedido Nº:", AutoSize = true, Location = new Point(128, 12) }, this.txtPesqPedN,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(226, 12) }, this.txtPesqObra,
                new Label { Text = "Apelido:", AutoSize = true, Location = new Point(448, 12) }, this.txtPesqApilido,
                new Label { Text = "Data:", AutoSize = true, Location = new Point(600, 12) }, this.dtpPesqData,
                this.btnPesqFiltrar, this.btnPesqLimpar, this.btnPesqImpDoc, this.btnImpBranco,
                this.chkPesqArquivo, this.lblPesqTotal, this.dgvPesqTransfs
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabRelPedidos, this.tabDocTransf, this.tabPesquisa });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1106, 660);
            this.Controls.AddRange(new Control[] { this.tabMain, pnlTop });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmTransferenciasObra";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Relação Diária de Materiais Transferidos — Tecnocril";
            this.Load += new System.EventHandler(this.FrmTransferenciasObra_Load);
            this.KeyDown += new KeyEventHandler(this.FrmTransferenciasObra_KeyDown);
        }
    }
}
