using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuCadastros;
        private ToolStripMenuItem mnuClientes;
        private ToolStripMenuItem mnuFornecedores;
        private ToolStripMenuItem mnuVendedores;
        private ToolStripMenuItem mnuProdutos;
        private ToolStripMenuItem mnuCores;
        private ToolStripMenuItem mnuCondPagto;
        private ToolStripMenuItem mnuFuncionarios;
        private ToolStripMenuItem mnuCargosSetores;
        private ToolStripMenuItem mnuGuiaCep;

        private ToolStripMenuItem mnuComercial;
        private ToolStripMenuItem mnuProposta;
        private ToolStripMenuItem mnuOrdemServico;
        private ToolStripMenuItem mnuPedido;
        private ToolStripMenuItem mnuConsumidorFinal;
        private ToolStripMenuItem mnuIndustria;
        private ToolStripMenuItem mnuObras;
        private ToolStripMenuItem mnuCadMedicao;
        private ToolStripMenuItem mnuMedicoesObra;
        private ToolStripMenuItem mnuMaoObraTerceirizada;
        private ToolStripMenuItem mnuFaturarMedicao;
        private ToolStripMenuItem mnuFichaObra;
        private ToolStripMenuItem mnuTransferenciasObra;
        private ToolStripMenuItem mnuFinanceiro;
        private ToolStripMenuItem mnuFolha;

        private ToolStripMenuItem mnuSistema;
        private ToolStripMenuItem mnuUsuarios;
        private ToolStripMenuItem mnuPerfis;
        private ToolStripMenuItem mnuLogs;
        private ToolStripMenuItem mnuTrocarUsuario;
        private ToolStripMenuItem mnuSair;

        private Panel pnlBanner;
        private Label lblTituloBanner;
        private Label lblSubBanner;
        private GroupBox grpComercial;
        private GroupBox grpObras;
        private GroupBox grpCadastros;
        private GroupBox grpSistema;
        private Button btnProposta;
        private Button btnOrdemServico;
        private Button btnPedido;
        private Button btnConsumidorFinal;
        private Button btnCadMedicao;
        private Button btnMedicoesObra;
        private Button btnMaoObraTerceirizada;
        private Button btnFaturarMedicao;
        private Button btnFichaObra;
        private Button btnTransferenciasObra;
        private Button btnClientes;
        private Button btnFornecedores;
        private Button btnVendedores;
        private Button btnProdutos;
        private Button btnCores;
        private Button btnCondPagto;
        private Button btnFuncionarios;
        private Button btnCargosSetores;
        private Button btnGuiaCep;
        private Button btnUsuarios;
        private Button btnPerfis;
        private Button btnLogs;
        private Button btnTrocarUsuario;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatusBoasVindas;
        private ToolStripStatusLabel lblStatusHora;
        private ToolStripStatusLabel lblStatusData;
        private ToolStripStatusLabel lblStatusDiaSemana;
        private ToolStripStatusLabel lblStatusUsuario;
        private ToolStripStatusLabel lblStatusPerfil;
        private ToolStripStatusLabel lblStatusPerfilId;
        private Timer timerRelogio;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new MenuStrip();

            this.mnuCadastros = new ToolStripMenuItem("Cadastro");
            this.mnuClientes = new ToolStripMenuItem("Clientes", null, this.MnuClientes_Click);
            this.mnuFornecedores = new ToolStripMenuItem("Fornecedores", null, this.MnuFornecedores_Click);
            this.mnuVendedores = new ToolStripMenuItem("Vendedores", null, this.MnuVendedores_Click);
            this.mnuProdutos = new ToolStripMenuItem("Produtos e Associados", null, this.MnuProdutos_Click);
            this.mnuCores = new ToolStripMenuItem("Cores", null, this.MnuCores_Click);
            this.mnuCondPagto = new ToolStripMenuItem("Condições de Pagamento", null, this.MnuCondPagto_Click);
            this.mnuFuncionarios = new ToolStripMenuItem("Funcionários", null, this.MnuFuncionarios_Click);
            this.mnuCargosSetores = new ToolStripMenuItem("Cargos / Funções e Setores", null, this.MnuCargosSetores_Click);
            this.mnuGuiaCep = new ToolStripMenuItem("Guia de CEP", null, this.MnuGuiaCep_Click);
            this.mnuCadastros.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuClientes, this.mnuFornecedores, this.mnuVendedores, new ToolStripSeparator(),
                this.mnuProdutos, this.mnuCores, this.mnuCondPagto, new ToolStripSeparator(),
                this.mnuFuncionarios, this.mnuCargosSetores, this.mnuGuiaCep
            });

            this.mnuComercial = new ToolStripMenuItem("Comercial");
            this.mnuProposta = new ToolStripMenuItem("Proposta [F1]", null, this.MnuProposta_Click);
            this.mnuOrdemServico = new ToolStripMenuItem("Ordem de Serviço [F2]", null, this.MnuOrdemServico_Click);
            this.mnuPedido = new ToolStripMenuItem("Pedido [F3]", null, this.MnuPedido_Click);
            this.mnuConsumidorFinal = new ToolStripMenuItem("Consumidor Final (Venda)", null, this.MnuConsumidorFinal_Click);
            this.mnuComercial.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuProposta, this.mnuOrdemServico, this.mnuPedido, new ToolStripSeparator(), this.mnuConsumidorFinal
            });

            this.mnuIndustria = new ToolStripMenuItem("Indústria / Estoque");
            this.mnuIndustria.DropDownItems.Add(new ToolStripMenuItem("Formulação / OF / Estoque / Ferramentas (Etapa 5)", null, this.MnuEtapaFutura_Click));

            this.mnuObras = new ToolStripMenuItem("Consumo de Obra");
            this.mnuCadMedicao = new ToolStripMenuItem("Cadastrar Medição", null, this.MnuCadMedicao_Click);
            this.mnuMedicoesObra = new ToolStripMenuItem("Medições de Obras", null, this.MnuMedicoesObra_Click);
            this.mnuMaoObraTerceirizada = new ToolStripMenuItem("Mão de Obra Terceirizada", null, this.MnuMaoObraTerceirizada_Click);
            this.mnuFaturarMedicao = new ToolStripMenuItem("Faturar Medição", null, this.MnuFaturarMedicao_Click);
            this.mnuFichaObra = new ToolStripMenuItem("Ficha de Obra", null, this.MnuFichaObra_Click);
            this.mnuTransferenciasObra = new ToolStripMenuItem("Relação Diária de Materiais Transferidos", null, this.MnuTransferenciasObra_Click);
            this.mnuObras.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuCadMedicao, this.mnuMedicoesObra, this.mnuMaoObraTerceirizada, new ToolStripSeparator(),
                this.mnuFaturarMedicao, this.mnuFichaObra, new ToolStripSeparator(),
                this.mnuTransferenciasObra
            });

            this.mnuFinanceiro = new ToolStripMenuItem("Financeiro");
            this.mnuFinanceiro.DropDownItems.Add(new ToolStripMenuItem("Faturamento / Receber / Pagar / Fluxo (Etapa 6)", null, this.MnuEtapaFutura_Click));

            this.mnuFolha = new ToolStripMenuItem("RH / Folha");
            this.mnuFolha.DropDownItems.Add(new ToolStripMenuItem("Controle de Horas / Folha de Pagamento (Etapa 7)", null, this.MnuEtapaFutura_Click));

            this.mnuSistema = new ToolStripMenuItem("Utilitários");
            this.mnuUsuarios = new ToolStripMenuItem("Usuários", null, this.MnuUsuarios_Click);
            this.mnuPerfis = new ToolStripMenuItem("Perfis / Níveis de Acesso", null, this.MnuPerfis_Click);
            this.mnuLogs = new ToolStripMenuItem("Logs de Auditoria", null, this.MnuLogs_Click);
            this.mnuTrocarUsuario = new ToolStripMenuItem("Trocar de Usuário", null, this.MnuTrocarUsuario_Click);
            this.mnuSair = new ToolStripMenuItem("Sair", null, this.MnuSair_Click);
            this.mnuSistema.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuUsuarios, this.mnuPerfis, this.mnuLogs, new ToolStripSeparator(),
                this.mnuTrocarUsuario, this.mnuSair
            });

            this.menuStrip.Items.AddRange(new ToolStripItem[]
            {
                this.mnuCadastros, this.mnuComercial, this.mnuIndustria, this.mnuObras,
                this.mnuFinanceiro, this.mnuFolha, this.mnuSistema
            });

            // Banner
            this.pnlBanner = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTituloBanner = new Label { Text = "TECNOCRIL — INDÚSTRIA E COMÉRCIO DE TINTAS", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(28, 16) };
            this.lblSubBanner = new Label { Text = "Sistema Administrativo ERP (.NET Framework 4.8 + MySQL 8.0 + ReportViewer RDLC)", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(30, 48) };
            this.pnlBanner.Controls.AddRange(new Control[] { this.lblTituloBanner, this.lblSubBanner });

            // Atalhos Fluxo Principal Comercial (Etapa 3 — igual à barra do legado)
            this.grpComercial = new GroupBox { Text = "PROPOSTA / NOTA FISCAL (ETAPA 3)", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(28, 122), Size = new Size(636, 100) };
            this.btnProposta = CriarBotao("PROPOSTA [F1]", 18, 32, 144, 48, this.MnuProposta_Click);
            this.btnOrdemServico = CriarBotao("ORD. SERVIÇO [F2]", 172, 32, 144, 48, this.MnuOrdemServico_Click);
            this.btnPedido = CriarBotao("PEDIDO [F3]", 326, 32, 144, 48, this.MnuPedido_Click);
            this.btnConsumidorFinal = CriarBotao("CONSUMIDOR FINAL", 480, 32, 138, 48, this.MnuConsumidorFinal_Click);
            this.grpComercial.Controls.AddRange(new Control[] { this.btnProposta, this.btnOrdemServico, this.btnPedido, this.btnConsumidorFinal });

            // Atalhos Consumo de Obra (Etapa 4 — igual ao Panel7 do legado)
            this.grpObras = new GroupBox { Text = "CONSUMO DE OBRA (ETAPA 4)", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(684, 122), Size = new Size(452, 338) };
            this.btnCadMedicao = CriarBotao("CADASTRAR MEDIÇÃO", 18, 36, 202, 76, this.MnuCadMedicao_Click);
            this.btnMedicoesObra = CriarBotao("MEDIÇÕES DE OBRAS", 232, 36, 202, 76, this.MnuMedicoesObra_Click);
            this.btnMaoObraTerceirizada = CriarBotao("MÃO DE OBRA\nTERCEIRIZADA", 18, 128, 202, 76, this.MnuMaoObraTerceirizada_Click);
            this.btnFaturarMedicao = CriarBotao("FATURAR MEDIÇÃO", 232, 128, 202, 76, this.MnuFaturarMedicao_Click);
            this.btnFichaObra = CriarBotao("FICHA DE OBRA", 18, 220, 202, 76, this.MnuFichaObra_Click);
            this.btnTransferenciasObra = CriarBotao("RELAÇÃO DIÁRIA DE\nMATERIAIS TRANSFERIDOS", 232, 220, 202, 76, this.MnuTransferenciasObra_Click);
            this.grpObras.Controls.AddRange(new Control[]
            {
                this.btnCadMedicao, this.btnMedicoesObra, this.btnMaoObraTerceirizada,
                this.btnFaturarMedicao, this.btnFichaObra, this.btnTransferenciasObra
            });

            // Atalhos Cadastros Base (Etapa 2)
            this.grpCadastros = new GroupBox { Text = "CADASTROS BASE (ETAPA 2)", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(28, 236), Size = new Size(636, 224) };
            this.btnClientes = CriarBotao("CLIENTES", 18, 34, 190, 44, this.MnuClientes_Click);
            this.btnFornecedores = CriarBotao("FORNECEDORES", 222, 34, 190, 44, this.MnuFornecedores_Click);
            this.btnVendedores = CriarBotao("VENDEDORES", 426, 34, 190, 44, this.MnuVendedores_Click);
            this.btnProdutos = CriarBotao("PRODUTOS / ASSOCIADOS", 18, 94, 190, 44, this.MnuProdutos_Click);
            this.btnCores = CriarBotao("CORES", 222, 94, 190, 44, this.MnuCores_Click);
            this.btnCondPagto = CriarBotao("CONDIÇÕES DE PGTO", 426, 94, 190, 44, this.MnuCondPagto_Click);
            this.btnFuncionarios = CriarBotao("FUNCIONÁRIOS", 18, 154, 190, 44, this.MnuFuncionarios_Click);
            this.btnCargosSetores = CriarBotao("CARGOS E SETORES", 222, 154, 190, 44, this.MnuCargosSetores_Click);
            this.btnGuiaCep = CriarBotao("GUIA DE CEP", 426, 154, 190, 44, this.MnuGuiaCep_Click);
            this.grpCadastros.Controls.AddRange(new Control[]
            {
                this.btnClientes, this.btnFornecedores, this.btnVendedores,
                this.btnProdutos, this.btnCores, this.btnCondPagto,
                this.btnFuncionarios, this.btnCargosSetores, this.btnGuiaCep
            });

            // Atalhos Administração (Etapa 1)
            this.grpSistema = new GroupBox { Text = "ADMINISTRAÇÃO E SEGURANÇA (ETAPA 1)", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(28, 474), Size = new Size(636, 102) };
            this.btnUsuarios = CriarBotao("USUÁRIOS", 18, 34, 144, 42, this.MnuUsuarios_Click);
            this.btnPerfis = CriarBotao("PERFIS / NÍVEIS", 172, 34, 144, 42, this.MnuPerfis_Click);
            this.btnLogs = CriarBotao("LOGS AUDITORIA", 326, 34, 144, 42, this.MnuLogs_Click);
            this.btnTrocarUsuario = CriarBotao("TROCAR USUÁRIO", 480, 34, 136, 42, this.MnuTrocarUsuario_Click);
            this.grpSistema.Controls.AddRange(new Control[] { this.btnUsuarios, this.btnPerfis, this.btnLogs, this.btnTrocarUsuario });

            // StatusStrip clássico (padrão Boa Vista)
            this.statusStrip = new StatusStrip();
            this.lblStatusBoasVindas = new ToolStripStatusLabel { BorderSides = ToolStripStatusLabelBorderSides.Right, AutoSize = false, Width = 220, TextAlign = ContentAlignment.MiddleLeft };
            this.lblStatusHora = new ToolStripStatusLabel { BorderSides = ToolStripStatusLabelBorderSides.Right, AutoSize = false, Width = 64, TextAlign = ContentAlignment.MiddleCenter };
            this.lblStatusData = new ToolStripStatusLabel { BorderSides = ToolStripStatusLabelBorderSides.Right, AutoSize = false, Width = 92, TextAlign = ContentAlignment.MiddleCenter };
            this.lblStatusDiaSemana = new ToolStripStatusLabel { BorderSides = ToolStripStatusLabelBorderSides.Right, AutoSize = false, Width = 120, TextAlign = ContentAlignment.MiddleCenter };
            this.lblStatusUsuario = new ToolStripStatusLabel { BorderSides = ToolStripStatusLabelBorderSides.Right, AutoSize = false, Width = 120, TextAlign = ContentAlignment.MiddleCenter };
            this.lblStatusPerfil = new ToolStripStatusLabel { BorderSides = ToolStripStatusLabelBorderSides.Right, AutoSize = false, Width = 140, TextAlign = ContentAlignment.MiddleCenter };
            this.lblStatusPerfilId = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            this.statusStrip.Items.AddRange(new ToolStripItem[]
            {
                this.lblStatusBoasVindas, this.lblStatusHora, this.lblStatusData, this.lblStatusDiaSemana,
                this.lblStatusUsuario, this.lblStatusPerfil, this.lblStatusPerfilId
            });

            this.timerRelogio = new Timer(this.components) { Interval = 1000, Enabled = true };
            this.timerRelogio.Tick += new System.EventHandler(this.TimerRelogio_Tick);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 250);
            this.ClientSize = new Size(1180, 640);
            this.Controls.AddRange(new Control[] { this.grpComercial, this.grpObras, this.grpCadastros, this.grpSistema, this.pnlBanner, this.statusStrip, this.menuStrip });
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(this.FrmPrincipal_KeyDown);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new Size(1180, 640);
            this.Name = "FrmPrincipal";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sistema Administrativo — Tecnocril Indústria e Comércio de Tintas";
            this.WindowState = FormWindowState.Maximized;
        }

        private static Button CriarBotao(string texto, int x, int y, int width, int height, System.EventHandler onClick)
        {
            var btn = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btn.Click += onClick;
            return btn;
        }
    }
}
