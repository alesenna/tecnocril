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
        private ToolStripMenuItem mnuSolicitacoesApp;

        private ToolStripMenuItem mnuIndustria;
        private ToolStripMenuItem mnuOrdemFabricacao;
        private ToolStripMenuItem mnuFormulacaoProduto;
        private ToolStripMenuItem mnuPosicaoEstoque;
        private ToolStripMenuItem mnuCadMateriaPrima;
        private ToolStripMenuItem mnuEntradaSaidaMp;
        private ToolStripMenuItem mnuDocTransferencia;
        private ToolStripMenuItem mnuConferirPedido;
        private ToolStripMenuItem mnuPosicaoFerramentas;
        private ToolStripMenuItem mnuCadFerramentas;
        private ToolStripMenuItem mnuCompraFerramenta;
        private ToolStripMenuItem mnuFerramentaFunc;
        private ToolStripMenuItem mnuFerramentasObra;
        private ToolStripMenuItem mnuRetornoFerramenta;
        private ToolStripMenuItem mnuPerdaFerramentas;

        private ToolStripMenuItem mnuObras;
        private ToolStripMenuItem mnuCadMedicao;
        private ToolStripMenuItem mnuMedicoesObra;
        private ToolStripMenuItem mnuMaoObraTerceirizada;
        private ToolStripMenuItem mnuFaturarMedicao;
        private ToolStripMenuItem mnuFichaObra;
        private ToolStripMenuItem mnuTransferenciasObra;
        private ToolStripMenuItem mnuFechamentoObra;
        private ToolStripMenuItem mnuPosicaoFinanceiraObra;
        private ToolStripMenuItem mnuFinanceiro;
        private ToolStripMenuItem mnuContasReceber;
        private ToolStripMenuItem mnuContasPagar;
        private ToolStripMenuItem mnuFluxoCaixa;
        private ToolStripMenuItem mnuComprasFornecedor;
        private ToolStripMenuItem mnuComissoesVendedores;
        private ToolStripMenuItem mnuFolha;
        private ToolStripMenuItem mnuControleHoras;
        private ToolStripMenuItem mnuFolhaPagamento;

        private ToolStripMenuItem mnuSistema;
        private ToolStripMenuItem mnuUsuarios;
        private ToolStripMenuItem mnuPerfis;
        private ToolStripMenuItem mnuLogs;
        private ToolStripMenuItem mnuTrocarUsuario;
        private ToolStripMenuItem mnuSair;

        private Panel pnlBanner;
        private Label lblTituloBanner;
        private Label lblSubBanner;
        private Panel pnlConteudo;

        private GroupBox grpComercial;
        private GroupBox grpObras;
        private GroupBox grpCadastros;
        private GroupBox grpSistema;
        private GroupBox grpFormulacao;
        private GroupBox grpEstoque;
        private GroupBox grpFechamento;
        private GroupBox grpFinanceiro;
        private GroupBox grpRhFolha;

        private Button btnProposta;
        private Button btnOrdemServico;
        private Button btnPedido;
        private Button btnConsumidorFinal;
        private Button btnSolicitacoesApp;

        private Button btnCadMedicao;
        private Button btnMedicoesObra;
        private Button btnMaoObraTerceirizada;
        private Button btnFaturarMedicao;
        private Button btnFichaObra;
        private Button btnTransferenciasObra;

        private Button btnOrdemFabricacao;
        private Button btnFormulacaoProduto;

        private Button btnPosicaoEstoque;
        private Button btnCadMateriaPrima;
        private Button btnEntradaSaidaMp;
        private Button btnDocTransferencia;
        private Button btnPosicaoFerramentas;
        private Button btnCadFerramentas;
        private Button btnCompraFerramenta;
        private Button btnFerramentaFunc;
        private Button btnFerramentasObra;
        private Button btnRetornoFerramenta;
        private Button btnPerdaFerramentas;
        private Button btnConferirPedido;
        private Button btnEstCadCor;
        private Button btnEstCadFornecedor;
        private Button btnFechamentoObra;
        private Button btnPosicaoFinanceiraObra;
        private Button btnContasReceber;
        private Button btnContasPagar;
        private Button btnFluxoCaixa;
        private Button btnComprasFornecedor;
        private Button btnComissoesVendedores;
        private Button btnControleHoras;
        private Button btnFolhaPagamento;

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
            this.mnuSolicitacoesApp = new ToolStripMenuItem("Medições de Clientes (App Play Store)", null, this.MnuSolicitacoesApp_Click);
            this.mnuComercial.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuProposta, this.mnuOrdemServico, this.mnuPedido, new ToolStripSeparator(),
                this.mnuConsumidorFinal, new ToolStripSeparator(), this.mnuSolicitacoesApp
            });

            this.mnuIndustria = new ToolStripMenuItem("Estoque / Formulação");
            this.mnuOrdemFabricacao = new ToolStripMenuItem("Ordem de Fabricação (OF)", null, this.MnuOrdemFabricacao_Click);
            this.mnuFormulacaoProduto = new ToolStripMenuItem("Formulação Produto / Cor", null, this.MnuFormulacaoProduto_Click);
            this.mnuPosicaoEstoque = new ToolStripMenuItem("Posição do Estoque", null, this.MnuPosicaoEstoque_Click);
            this.mnuCadMateriaPrima = new ToolStripMenuItem("Cadastro de Matéria-Prima", null, this.MnuCadMateriaPrima_Click);
            this.mnuEntradaSaidaMp = new ToolStripMenuItem("Entrada / Saída Matéria-Prima", null, this.MnuEntradaSaidaMp_Click);
            this.mnuDocTransferencia = new ToolStripMenuItem("Doc. Transferência [F4]", null, this.MnuTransferenciasObra_Click);
            this.mnuConferirPedido = new ToolStripMenuItem("Conferir Pedido (Recebimento)", null, this.MnuConferirPedido_Click);
            this.mnuPosicaoFerramentas = new ToolStripMenuItem("Posição Est. Ferramenta", null, this.MnuPosicaoFerramentas_Click);
            this.mnuCadFerramentas = new ToolStripMenuItem("Cadastro de Ferramentas", null, this.MnuCadFerramentas_Click);
            this.mnuCompraFerramenta = new ToolStripMenuItem("Compra de Ferramenta", null, this.MnuCompraFerramenta_Click);
            this.mnuFerramentaFunc = new ToolStripMenuItem("Ferramenta p/ Funcionário", null, this.MnuFerramentaFunc_Click);
            this.mnuFerramentasObra = new ToolStripMenuItem("Ferramentas em Obra / Func.", null, this.MnuFerramentasObra_Click);
            this.mnuRetornoFerramenta = new ToolStripMenuItem("Retorno de Ferramenta", null, this.MnuRetornoFerramenta_Click);
            this.mnuPerdaFerramentas = new ToolStripMenuItem("Perda de Ferramentas", null, this.MnuPerdaFerramentas_Click);
            this.mnuIndustria.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuOrdemFabricacao, this.mnuFormulacaoProduto, new ToolStripSeparator(),
                this.mnuPosicaoEstoque, this.mnuCadMateriaPrima, this.mnuEntradaSaidaMp, this.mnuDocTransferencia, this.mnuConferirPedido, new ToolStripSeparator(),
                this.mnuPosicaoFerramentas, this.mnuCadFerramentas, this.mnuCompraFerramenta, this.mnuFerramentaFunc,
                this.mnuFerramentasObra, this.mnuRetornoFerramenta, this.mnuPerdaFerramentas
            });

            this.mnuObras = new ToolStripMenuItem("Consumo de Obra");
            this.mnuCadMedicao = new ToolStripMenuItem("Cadastrar Medição", null, this.MnuCadMedicao_Click);
            this.mnuMedicoesObra = new ToolStripMenuItem("Medições de Obras", null, this.MnuMedicoesObra_Click);
            this.mnuMaoObraTerceirizada = new ToolStripMenuItem("Mão de Obra Terceirizada", null, this.MnuMaoObraTerceirizada_Click);
            this.mnuFaturarMedicao = new ToolStripMenuItem("Faturar Medição", null, this.MnuFaturarMedicao_Click);
            this.mnuFichaObra = new ToolStripMenuItem("Ficha de Obra", null, this.MnuFichaObra_Click);
            this.mnuTransferenciasObra = new ToolStripMenuItem("Relação Diária de Materiais Transferidos", null, this.MnuTransferenciasObra_Click);
            this.mnuFechamentoObra = new ToolStripMenuItem("Fechamento e Resultado de Obras [F6]", null, this.MnuFechamentoObra_Click);
            this.mnuPosicaoFinanceiraObra = new ToolStripMenuItem("Posição Financeira de Obra", null, this.MnuPosicaoFinanceiraObra_Click);
            this.mnuObras.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuCadMedicao, this.mnuMedicoesObra, this.mnuMaoObraTerceirizada, new ToolStripSeparator(),
                this.mnuFaturarMedicao, this.mnuFichaObra, new ToolStripSeparator(),
                this.mnuTransferenciasObra, new ToolStripSeparator(),
                this.mnuFechamentoObra, this.mnuPosicaoFinanceiraObra
            });

            this.mnuFinanceiro = new ToolStripMenuItem("Financeiro");
            this.mnuContasReceber = new ToolStripMenuItem("Contas a Receber [F7]", null, this.MnuContasReceber_Click);
            this.mnuContasPagar = new ToolStripMenuItem("Contas a Pagar & Despesas Fixas [F8]", null, this.MnuContasPagar_Click);
            this.mnuFluxoCaixa = new ToolStripMenuItem("Fluxo de Caixa & Projeção [F9]", null, this.MnuFluxoCaixa_Click);
            this.mnuComprasFornecedor = new ToolStripMenuItem("Compras de Fornecedor", null, this.MnuComprasFornecedor_Click);
            this.mnuComissoesVendedores = new ToolStripMenuItem("Comissões e Despesas de Vendedores", null, this.MnuComissoesVendedores_Click);
            this.mnuFinanceiro.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuContasReceber, this.mnuContasPagar, new ToolStripSeparator(),
                this.mnuFluxoCaixa, new ToolStripSeparator(),
                this.mnuComprasFornecedor, this.mnuComissoesVendedores
            });

            this.mnuFolha = new ToolStripMenuItem("RH / Folha");
            this.mnuControleHoras = new ToolStripMenuItem("Controle de Horas / Ponto [F10]", null, this.MnuControleHoras_Click);
            this.mnuFolhaPagamento = new ToolStripMenuItem("Folha de Pagamento & Adiantamento [F11]", null, this.MnuFolhaPagamento_Click);
            this.mnuFolha.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuControleHoras, this.mnuFolhaPagamento
            });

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
            this.pnlBanner = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTituloBanner = new Label { Text = "TECNOCRIL — INDÚSTRIA E COMÉRCIO DE TINTAS", Font = new Font("Segoe UI", 15.5F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(24, 12) };
            this.lblSubBanner = new Label { Text = "Sistema Administrativo ERP (.NET Framework 4.8 + MySQL 8.0 + ReportViewer RDLC)", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(26, 42) };
            this.pnlBanner.Controls.AddRange(new Control[] { this.lblTituloBanner, this.lblSubBanner });

            this.pnlConteudo = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(244, 246, 250) };

            // ========== COLUNA ESQUERDA ==========
            // Comercial (Etapa 3 + App Clientes Play Store)
            this.grpComercial = new GroupBox { Text = "PROPOSTA / NOTA FISCAL / APP CLIENTES", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(22, 16), Size = new Size(620, 92) };
            this.btnProposta = CriarBotao("PROPOSTA [F1]", 10, 28, 114, 48, this.MnuProposta_Click);
            this.btnOrdemServico = CriarBotao("ORD. SERVIÇO\n[F2]", 130, 28, 114, 48, this.MnuOrdemServico_Click);
            this.btnPedido = CriarBotao("PEDIDO [F3]", 250, 28, 114, 48, this.MnuPedido_Click);
            this.btnConsumidorFinal = CriarBotao("CONSUMIDOR\nFINAL", 370, 28, 114, 48, this.MnuConsumidorFinal_Click);
            this.btnSolicitacoesApp = CriarBotao("MEDIÇÕES APP\n(CLIENTES)", 490, 28, 118, 48, this.MnuSolicitacoesApp_Click);
            this.btnSolicitacoesApp.BackColor = Color.FromArgb(15, 118, 110);
            this.btnSolicitacoesApp.ForeColor = Color.White;
            this.btnSolicitacoesApp.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 148, 136);
            this.grpComercial.Controls.AddRange(new Control[] { this.btnProposta, this.btnOrdemServico, this.btnPedido, this.btnConsumidorFinal, this.btnSolicitacoesApp });

            // Consumo de Obra (Etapa 4)
            this.grpObras = new GroupBox { Text = "CONSUMO DE OBRA (ETAPA 4)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(22, 118), Size = new Size(620, 152) };
            this.btnCadMedicao = CriarBotao("CADASTRAR MEDIÇÃO", 14, 28, 192, 50, this.MnuCadMedicao_Click);
            this.btnMedicoesObra = CriarBotao("MEDIÇÕES DE OBRAS", 214, 28, 192, 50, this.MnuMedicoesObra_Click);
            this.btnMaoObraTerceirizada = CriarBotao("MÃO DE OBRA TERCEIRIZADA", 414, 28, 192, 50, this.MnuMaoObraTerceirizada_Click);
            this.btnFaturarMedicao = CriarBotao("FATURAR MEDIÇÃO", 14, 88, 192, 50, this.MnuFaturarMedicao_Click);
            this.btnFichaObra = CriarBotao("FICHA DE OBRA", 214, 88, 192, 50, this.MnuFichaObra_Click);
            this.btnTransferenciasObra = CriarBotao("RELAÇÃO DIÁRIA MATERIAIS", 414, 88, 192, 50, this.MnuTransferenciasObra_Click);
            this.grpObras.Controls.AddRange(new Control[]
            {
                this.btnCadMedicao, this.btnMedicoesObra, this.btnMaoObraTerceirizada,
                this.btnFaturarMedicao, this.btnFichaObra, this.btnTransferenciasObra
            });

            // Cadastros Base (Etapa 2)
            this.grpCadastros = new GroupBox { Text = "CADASTROS BASE (ETAPA 2)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(22, 280), Size = new Size(620, 186) };
            this.btnClientes = CriarBotao("CLIENTES", 14, 28, 192, 42, this.MnuClientes_Click);
            this.btnFornecedores = CriarBotao("FORNECEDORES", 214, 28, 192, 42, this.MnuFornecedores_Click);
            this.btnVendedores = CriarBotao("VENDEDORES", 414, 28, 192, 42, this.MnuVendedores_Click);
            this.btnProdutos = CriarBotao("PRODUTOS / ASSOCIADOS", 14, 78, 192, 42, this.MnuProdutos_Click);
            this.btnCores = CriarBotao("CORES", 214, 78, 192, 42, this.MnuCores_Click);
            this.btnCondPagto = CriarBotao("CONDIÇÕES DE PGTO", 414, 78, 192, 42, this.MnuCondPagto_Click);
            this.btnFuncionarios = CriarBotao("FUNCIONÁRIOS", 14, 128, 192, 42, this.MnuFuncionarios_Click);
            this.btnCargosSetores = CriarBotao("CARGOS E SETORES", 214, 128, 192, 42, this.MnuCargosSetores_Click);
            this.btnGuiaCep = CriarBotao("GUIA DE CEP", 414, 128, 192, 42, this.MnuGuiaCep_Click);
            this.grpCadastros.Controls.AddRange(new Control[]
            {
                this.btnClientes, this.btnFornecedores, this.btnVendedores,
                this.btnProdutos, this.btnCores, this.btnCondPagto,
                this.btnFuncionarios, this.btnCargosSetores, this.btnGuiaCep
            });

            // Administração (Etapa 1)
            this.grpSistema = new GroupBox { Text = "ADMINISTRAÇÃO E SEGURANÇA (ETAPA 1)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(22, 476), Size = new Size(620, 86) };
            this.btnUsuarios = CriarBotao("USUÁRIOS", 14, 28, 142, 42, this.MnuUsuarios_Click);
            this.btnPerfis = CriarBotao("PERFIS / NÍVEIS", 164, 28, 142, 42, this.MnuPerfis_Click);
            this.btnLogs = CriarBotao("LOGS AUDITORIA", 314, 28, 142, 42, this.MnuLogs_Click);
            this.btnTrocarUsuario = CriarBotao("TROCAR USUÁRIO", 464, 28, 142, 42, this.MnuTrocarUsuario_Click);
            this.grpSistema.Controls.AddRange(new Control[] { this.btnUsuarios, this.btnPerfis, this.btnLogs, this.btnTrocarUsuario });

            // ========== COLUNA DIREITA (ETAPA 5: FORMULAÇÃO + ESTOQUE) ==========
            this.grpFormulacao = new GroupBox { Text = "FORMULAÇÃO (ETAPA 5)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(658, 16), Size = new Size(592, 92) };
            this.btnOrdemFabricacao = CriarBotao("ORDEM DE FABRICAÇÃO (OF)", 16, 28, 272, 48, this.MnuOrdemFabricacao_Click);
            this.btnFormulacaoProduto = CriarBotao("FORMULAÇÃO PRODUTO / COR", 302, 28, 272, 48, this.MnuFormulacaoProduto_Click);
            this.grpFormulacao.Controls.AddRange(new Control[] { this.btnOrdemFabricacao, this.btnFormulacaoProduto });

            this.grpEstoque = new GroupBox { Text = "ESTOQUE E FERRAMENTAS (ETAPA 5)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(658, 118), Size = new Size(592, 348) };
            // Linha 1 (4 botões — Matéria-Prima / Transferência)
            this.btnPosicaoEstoque = CriarBotao("POSIÇÃO DO\nESTOQUE", 14, 30, 136, 68, this.MnuPosicaoEstoque_Click);
            this.btnCadMateriaPrima = CriarBotao("CAD. MATÉRIA\nPRIMA", 156, 30, 136, 68, this.MnuCadMateriaPrima_Click);
            this.btnEntradaSaidaMp = CriarBotao("ENTRADA / SAÍDA\nMAT. PRIMA", 298, 30, 136, 68, this.MnuEntradaSaidaMp_Click);
            this.btnDocTransferencia = CriarBotao("DOC.\nTRANSFERÊNCIA", 440, 30, 136, 68, this.MnuTransferenciasObra_Click);
            // Linha 2 (4 botões — Ferramentas Parte 1)
            this.btnPosicaoFerramentas = CriarBotao("POSIÇÃO EST.\nFERRAMENTA", 14, 108, 136, 68, this.MnuPosicaoFerramentas_Click);
            this.btnCadFerramentas = CriarBotao("CADASTRO DE\nFERRAMENTAS", 156, 108, 136, 68, this.MnuCadFerramentas_Click);
            this.btnCompraFerramenta = CriarBotao("COMPRA DE\nFERRAMENTA", 298, 108, 136, 68, this.MnuCompraFerramenta_Click);
            this.btnFerramentaFunc = CriarBotao("FERRAMENTA P/\nFUNCIONÁRIO", 440, 108, 136, 68, this.MnuFerramentaFunc_Click);
            // Linha 3 (3 botões — Ferramentas Parte 2)
            this.btnFerramentasObra = CriarBotao("FERRAMENTAS EM\nOBRA / FUNC.", 14, 186, 182, 68, this.MnuFerramentasObra_Click);
            this.btnRetornoFerramenta = CriarBotao("RETORNO DE\nFERRAMENTA", 204, 186, 182, 68, this.MnuRetornoFerramenta_Click);
            this.btnPerdaFerramentas = CriarBotao("PERDA DE\nFERRAMENTAS", 394, 186, 182, 68, this.MnuPerdaFerramentas_Click);
            // Linha 4 (3 botões — Conferir Pedido + Atalhos Cor / Fornecedor)
            this.btnConferirPedido = CriarBotao("CONFERIR\nPEDIDO", 14, 264, 182, 68, this.MnuConferirPedido_Click);
            this.btnEstCadCor = CriarBotao("CADASTRO\nDE COR", 204, 264, 182, 68, this.MnuCores_Click);
            this.btnEstCadFornecedor = CriarBotao("CADASTRO DE\nFORNECEDOR", 394, 264, 182, 68, this.MnuFornecedores_Click);
            this.grpEstoque.Controls.AddRange(new Control[]
            {
                this.btnPosicaoEstoque, this.btnCadMateriaPrima, this.btnEntradaSaidaMp, this.btnDocTransferencia,
                this.btnPosicaoFerramentas, this.btnCadFerramentas, this.btnCompraFerramenta, this.btnFerramentaFunc,
                this.btnFerramentasObra, this.btnRetornoFerramenta, this.btnPerdaFerramentas,
                this.btnConferirPedido, this.btnEstCadCor, this.btnEstCadFornecedor
            });

            this.grpFechamento = new GroupBox { Text = "FECHAMENTO E RESULTADO DE OBRAS (ETAPA 6)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(658, 476), Size = new Size(592, 86) };
            this.btnFechamentoObra = CriarBotao("FECHAMENTO / RESULTADO DE OBRA [F6]", 14, 28, 306, 42, this.MnuFechamentoObra_Click);
            this.btnFechamentoObra.BackColor = Color.FromArgb(22, 101, 52);
            this.btnFechamentoObra.ForeColor = Color.White;
            this.btnFechamentoObra.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            this.btnPosicaoFinanceiraObra = CriarBotao("POSIÇÃO FINANCEIRA DA OBRA", 330, 28, 246, 42, this.MnuPosicaoFinanceiraObra_Click);
            this.btnPosicaoFinanceiraObra.BackColor = Color.FromArgb(30, 64, 175);
            this.btnPosicaoFinanceiraObra.ForeColor = Color.White;
            this.btnPosicaoFinanceiraObra.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            this.grpFechamento.Controls.AddRange(new Control[] { this.btnFechamentoObra, this.btnPosicaoFinanceiraObra });

            this.grpFinanceiro = new GroupBox { Text = "FINANCEIRO — CONTAS, CAIXA, COMPRAS & COMISSÕES (ETAPA 7A / 7B)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(22, 570), Size = new Size(1228, 82) };
            this.btnContasReceber = CriarBotao("CONTAS A RECEBER [F7]", 14, 26, 232, 42, this.MnuContasReceber_Click);
            this.btnContasReceber.BackColor = Color.FromArgb(15, 118, 110);
            this.btnContasReceber.ForeColor = Color.White;
            this.btnContasReceber.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 148, 136);
            this.btnContasPagar = CriarBotao("CONTAS A PAGAR [F8]", 256, 26, 232, 42, this.MnuContasPagar_Click);
            this.btnContasPagar.BackColor = Color.FromArgb(153, 27, 27);
            this.btnContasPagar.ForeColor = Color.White;
            this.btnContasPagar.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            this.btnFluxoCaixa = CriarBotao("FLUXO DE CAIXA [F9]", 498, 26, 232, 42, this.MnuFluxoCaixa_Click);
            this.btnFluxoCaixa.BackColor = Color.FromArgb(30, 58, 138);
            this.btnFluxoCaixa.ForeColor = Color.White;
            this.btnFluxoCaixa.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            this.btnComprasFornecedor = CriarBotao("COMPRAS FORNECEDOR", 740, 26, 232, 42, this.MnuComprasFornecedor_Click);
            this.btnComprasFornecedor.BackColor = Color.FromArgb(180, 83, 9);
            this.btnComprasFornecedor.ForeColor = Color.White;
            this.btnComprasFornecedor.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 119, 6);
            this.btnComissoesVendedores = CriarBotao("COMISSÕES VENDEDORES", 982, 26, 232, 42, this.MnuComissoesVendedores_Click);
            this.btnComissoesVendedores.BackColor = Color.FromArgb(109, 40, 217);
            this.btnComissoesVendedores.ForeColor = Color.White;
            this.btnComissoesVendedores.FlatAppearance.MouseOverBackColor = Color.FromArgb(124, 58, 237);
            this.grpFinanceiro.Controls.AddRange(new Control[]
            {
                this.btnContasReceber, this.btnContasPagar, this.btnFluxoCaixa,
                this.btnComprasFornecedor, this.btnComissoesVendedores
            });

            this.grpRhFolha = new GroupBox { Text = "RH — CONTROLE DE HORAS / PONTO & FOLHA DE PAGAMENTO (ETAPA 7B)", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(22, 660), Size = new Size(1228, 78) };
            this.btnControleHoras = CriarBotao("CONTROLE DE HORAS / PONTO [F10]", 14, 24, 594, 42, this.MnuControleHoras_Click);
            this.btnControleHoras.BackColor = Color.FromArgb(3, 105, 161);
            this.btnControleHoras.ForeColor = Color.White;
            this.btnControleHoras.FlatAppearance.MouseOverBackColor = Color.FromArgb(2, 132, 199);
            this.btnFolhaPagamento = CriarBotao("FOLHA DE PAGAMENTO, ADIANTAMENTO & CONTRACHEQUES [F11]", 620, 24, 594, 42, this.MnuFolhaPagamento_Click);
            this.btnFolhaPagamento.BackColor = Color.FromArgb(15, 23, 42);
            this.btnFolhaPagamento.ForeColor = Color.White;
            this.btnFolhaPagamento.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            this.grpRhFolha.Controls.AddRange(new Control[] { this.btnControleHoras, this.btnFolhaPagamento });

            this.pnlConteudo.Controls.AddRange(new Control[]
            {
                this.grpComercial, this.grpObras, this.grpCadastros, this.grpSistema,
                this.grpFormulacao, this.grpEstoque, this.grpFechamento, this.grpFinanceiro, this.grpRhFolha
            });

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
            this.ClientSize = new Size(1280, 720);
            this.Controls.AddRange(new Control[] { this.pnlConteudo, this.pnlBanner, this.statusStrip, this.menuStrip });
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(this.FrmPrincipal_KeyDown);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new Size(960, 620);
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
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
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
