using System;
using System.Globalization;
using System.Windows.Forms;
using Tecnocril.Domain.Enums;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Forms.Cadastros;
using Tecnocril.WinForms.Forms.Comercial;
using Tecnocril.WinForms.Forms.Ferramentas;
using Tecnocril.WinForms.Forms.Financeiro;
using Tecnocril.WinForms.Forms.Industria;
using Tecnocril.WinForms.Forms.Obras;
using Tecnocril.WinForms.Forms.Rh;
using Tecnocril.WinForms.Forms.Sistema;

namespace Tecnocril.WinForms.Forms
{
    public partial class FrmPrincipal : Form
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        public bool SolicitarTrocaUsuario { get; private set; }

        public FrmPrincipal()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode)
                return;

            DoubleBuffered = true;
            AplicarPermissoes();
            AtualizarDataHoraStatus();
        }

        private void AplicarPermissoes()
        {
            bool podeCad = SessaoAtual.PodeAcessar(ModuloSistema.Cadastro);
            bool podeProp = SessaoAtual.PodeAcessar(ModuloSistema.Proposta);
            bool podeForm = SessaoAtual.PodeAcessar(ModuloSistema.Formulacao);
            bool podeEst = SessaoAtual.PodeAcessar(ModuloSistema.Estoque);
            bool podeCons = SessaoAtual.PodeAcessar(ModuloSistema.Consumo);
            bool podeProd = SessaoAtual.PodeAcessar(ModuloSistema.Produtividade);
            bool podeCRec = SessaoAtual.PodeAcessar(ModuloSistema.CReceber);
            bool podeCPag = SessaoAtual.PodeAcessar(ModuloSistema.CPagar);
            bool podeFolha = SessaoAtual.PodeAcessar(ModuloSistema.Folha);
            bool podeUtil = SessaoAtual.PodeAcessar(ModuloSistema.Utilitario);

            lblStatusBoasVindas.Text = "Bem-Vindo ao Sistema Tecnocril";
            lblStatusUsuario.Text = SessaoAtual.Login;
            lblStatusPerfil.Text = SessaoAtual.PerfilDescricao;
            lblStatusPerfilId.Text = SessaoAtual.Usuario?.CodNivel?.ToString() ?? "-";

            mnuCadastros.Enabled = podeCad;
            mnuComercial.Enabled = podeProp;
            mnuIndustria.Enabled = podeForm || podeEst;
            mnuObras.Enabled = podeCons || podeProd;
            mnuFinanceiro.Enabled = podeCRec || podeCPag;
            mnuFolha.Enabled = podeFolha || podeProd;
            mnuUsuarios.Enabled = podeUtil;
            mnuPerfis.Enabled = podeUtil;
            mnuLogs.Enabled = podeUtil;

            // Cadastros Base
            btnClientes.Enabled = podeCad;
            btnFornecedores.Enabled = podeCad;
            btnVendedores.Enabled = podeCad;
            btnProdutos.Enabled = podeCad;
            btnCores.Enabled = podeCad;
            btnCondPagto.Enabled = podeCad;
            btnFuncionarios.Enabled = podeCad;
            btnCargosSetores.Enabled = podeCad;
            btnGuiaCep.Enabled = podeCad;

            // Comercial
            btnProposta.Enabled = podeProp;
            btnOrdemServico.Enabled = podeProp;
            btnPedido.Enabled = podeProp;
            btnConsumidorFinal.Enabled = podeProp;
            btnSolicitacoesApp.Enabled = podeProp || podeCons;
            mnuSolicitacoesApp.Enabled = podeProp || podeCons;

            // Consumo de Obra
            btnCadMedicao.Enabled = podeCons;
            btnMedicoesObra.Enabled = podeCons;
            btnMaoObraTerceirizada.Enabled = podeCons;
            btnFaturarMedicao.Enabled = podeCons;
            btnFichaObra.Enabled = podeCons;
            btnTransferenciasObra.Enabled = podeCons;

            mnuCadMedicao.Enabled = podeCons;
            mnuMedicoesObra.Enabled = podeCons;
            mnuMaoObraTerceirizada.Enabled = podeCons;
            mnuFaturarMedicao.Enabled = podeCons;
            mnuFichaObra.Enabled = podeCons;
            mnuTransferenciasObra.Enabled = podeCons;

            // Fechamento de Obra (Etapa 6)
            bool podeFechamento = podeProd || podeCons;
            btnFechamentoObra.Enabled = podeFechamento;
            btnPosicaoFinanceiraObra.Enabled = podeFechamento || podeCRec;
            mnuFechamentoObra.Enabled = podeFechamento;
            mnuPosicaoFinanceiraObra.Enabled = podeFechamento || podeCRec;

            // Financeiro (Etapa 7A / 7B)
            btnContasReceber.Enabled = podeCRec;
            mnuContasReceber.Enabled = podeCRec;
            btnContasPagar.Enabled = podeCPag;
            mnuContasPagar.Enabled = podeCPag;
            btnFluxoCaixa.Enabled = podeCRec || podeCPag;
            mnuFluxoCaixa.Enabled = podeCRec || podeCPag;
            btnComprasFornecedor.Enabled = podeCPag;
            mnuComprasFornecedor.Enabled = podeCPag;
            btnComissoesVendedores.Enabled = podeCPag || podeCRec;
            mnuComissoesVendedores.Enabled = podeCPag || podeCRec;

            // RH / Controle de Horas / Folha (Etapa 7B)
            btnControleHoras.Enabled = podeFolha || podeProd;
            mnuControleHoras.Enabled = podeFolha || podeProd;
            btnFolhaPagamento.Enabled = podeFolha;
            mnuFolhaPagamento.Enabled = podeFolha;

            // Formulação (Etapa 5)
            btnOrdemFabricacao.Enabled = podeForm;
            btnFormulacaoProduto.Enabled = podeForm;
            mnuOrdemFabricacao.Enabled = podeForm;
            mnuFormulacaoProduto.Enabled = podeForm;

            // Estoque e Ferramentas (Etapa 5)
            btnPosicaoEstoque.Enabled = podeEst;
            btnCadMateriaPrima.Enabled = podeEst;
            btnEntradaSaidaMp.Enabled = podeEst;
            btnDocTransferencia.Enabled = podeEst || podeCons;
            btnPosicaoFerramentas.Enabled = podeEst;
            btnCadFerramentas.Enabled = podeEst;
            btnCompraFerramenta.Enabled = podeEst;
            btnFerramentaFunc.Enabled = podeEst;
            btnFerramentasObra.Enabled = podeEst;
            btnRetornoFerramenta.Enabled = podeEst;
            btnPerdaFerramentas.Enabled = podeEst;
            btnConferirPedido.Enabled = podeEst;
            btnEstCadCor.Enabled = podeEst || podeCad;
            btnEstCadFornecedor.Enabled = podeEst || podeCad;

            mnuPosicaoEstoque.Enabled = podeEst;
            mnuCadMateriaPrima.Enabled = podeEst;
            mnuEntradaSaidaMp.Enabled = podeEst;
            mnuDocTransferencia.Enabled = podeEst || podeCons;
            mnuPosicaoFerramentas.Enabled = podeEst;
            mnuCadFerramentas.Enabled = podeEst;
            mnuCompraFerramenta.Enabled = podeEst;
            mnuFerramentaFunc.Enabled = podeEst;
            mnuFerramentasObra.Enabled = podeEst;
            mnuRetornoFerramenta.Enabled = podeEst;
            mnuPerdaFerramentas.Enabled = podeEst;
            mnuConferirPedido.Enabled = podeEst;

            // Utilitários
            btnUsuarios.Enabled = podeUtil;
            btnPerfis.Enabled = podeUtil;
            btnLogs.Enabled = podeUtil;
        }

        private void TimerRelogio_Tick(object sender, EventArgs e) => AtualizarDataHoraStatus();

        private void AtualizarDataHoraStatus()
        {
            DateTime agora = DateTime.Now;
            lblStatusHora.Text = agora.ToString("HH:mm");
            lblStatusData.Text = agora.ToString("dd/MM/yyyy");
            lblStatusDiaSemana.Text = PtBr.TextInfo.ToTitleCase(agora.ToString("dddd", PtBr));
        }

        private void AbrirDialogo(Form frm)
        {
            using (frm)
                frm.ShowDialog(this);
        }

        // Cadastros
        private void MnuClientes_Click(object sender, EventArgs e) => AbrirDialogo(new FrmClientes());
        private void MnuFornecedores_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFornecedores());
        private void MnuVendedores_Click(object sender, EventArgs e) => AbrirDialogo(new FrmVendedores());
        private void MnuProdutos_Click(object sender, EventArgs e) => AbrirDialogo(new FrmProdutos());
        private void MnuCores_Click(object sender, EventArgs e) => AbrirDialogo(new FrmCores());
        private void MnuCondPagto_Click(object sender, EventArgs e) => AbrirDialogo(new FrmCondicoesPagamento());
        private void MnuFuncionarios_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFuncionarios());
        private void MnuCargosSetores_Click(object sender, EventArgs e) => AbrirDialogo(new FrmCargosSetores());
        private void MnuGuiaCep_Click(object sender, EventArgs e) => AbrirDialogo(new FrmGuiaCep());

        // Comercial
        private void MnuProposta_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPropostas());
        private void MnuOrdemServico_Click(object sender, EventArgs e) => AbrirDialogo(new FrmOrdemServico());
        private void MnuPedido_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPedidos());
        private void MnuConsumidorFinal_Click(object sender, EventArgs e) => AbrirDialogo(new FrmConsumidorFinal());
        private void MnuSolicitacoesApp_Click(object sender, EventArgs e) => AbrirDialogo(new FrmSolicitacoesApp());

        // Consumo de Obra
        private void MnuCadMedicao_Click(object sender, EventArgs e) => AbrirDialogo(new FrmMedicoes());
        private void MnuMedicoesObra_Click(object sender, EventArgs e) => AbrirDialogo(new FrmMedicoesObra());
        private void MnuMaoObraTerceirizada_Click(object sender, EventArgs e) => AbrirDialogo(new FrmMaoObraTerceirizada());
        private void MnuFaturarMedicao_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFaturamento());
        private void MnuFichaObra_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFichaObra());
        private void MnuTransferenciasObra_Click(object sender, EventArgs e) => AbrirDialogo(new FrmTransferenciasObra());
        private void MnuFechamentoObra_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFechamentoObra());
        private void MnuPosicaoFinanceiraObra_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPosicaoFinanceiraObra());

        // Financeiro (Etapa 7A / 7B)
        private void MnuContasReceber_Click(object sender, EventArgs e) => AbrirDialogo(new FrmContasReceber());
        private void MnuContasPagar_Click(object sender, EventArgs e) => AbrirDialogo(new FrmContasPagar());
        private void MnuFluxoCaixa_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFluxoCaixa());
        private void MnuComprasFornecedor_Click(object sender, EventArgs e) => AbrirDialogo(new FrmComprasFornecedor());
        private void MnuComissoesVendedores_Click(object sender, EventArgs e) => AbrirDialogo(new FrmComissoesVendedores());

        // RH / Folha de Pagamento (Etapa 7B)
        private void MnuControleHoras_Click(object sender, EventArgs e) => AbrirDialogo(new FrmControleHoras());
        private void MnuFolhaPagamento_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFolhaPagamento());

        // Formulação e Estoque (Etapa 5)
        private void MnuOrdemFabricacao_Click(object sender, EventArgs e) => AbrirDialogo(new FrmOrdemFabricacao());
        private void MnuFormulacaoProduto_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFormulacao());
        private void MnuPosicaoEstoque_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPosicaoEstoque());
        private void MnuCadMateriaPrima_Click(object sender, EventArgs e) => AbrirDialogo(new FrmMateriasPrimas());
        private void MnuEntradaSaidaMp_Click(object sender, EventArgs e) => AbrirDialogo(new FrmEntradaMateriaPrima());
        private void MnuConferirPedido_Click(object sender, EventArgs e) => AbrirDialogo(new FrmConferirPedido());
        private void MnuPosicaoFerramentas_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPosicaoFerramentas());
        private void MnuCadFerramentas_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFerramentas());
        private void MnuCompraFerramenta_Click(object sender, EventArgs e) => AbrirDialogo(new FrmCompraFerramenta());
        private void MnuFerramentaFunc_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFerramentaFunc());
        private void MnuFerramentasObra_Click(object sender, EventArgs e) => AbrirDialogo(new FrmFerramentasObra());
        private void MnuRetornoFerramenta_Click(object sender, EventArgs e) => AbrirDialogo(new FrmRetornoFerramenta());
        private void MnuPerdaFerramentas_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPerdaFerramenta());

        // Sistema
        private void MnuUsuarios_Click(object sender, EventArgs e) => AbrirDialogo(new FrmUsuarios());
        private void MnuPerfis_Click(object sender, EventArgs e) => AbrirDialogo(new FrmPerfis());
        private void MnuLogs_Click(object sender, EventArgs e) => AbrirDialogo(new FrmLogs());

        private void FrmPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1 && btnProposta.Enabled) { e.Handled = true; MnuProposta_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F2 && btnOrdemServico.Enabled) { e.Handled = true; MnuOrdemServico_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnPedido.Enabled) { e.Handled = true; MnuPedido_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnDocTransferencia.Enabled) { e.Handled = true; MnuTransferenciasObra_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F6 && btnFechamentoObra.Enabled) { e.Handled = true; MnuFechamentoObra_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F7 && btnContasReceber.Enabled) { e.Handled = true; MnuContasReceber_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F8 && btnContasPagar.Enabled) { e.Handled = true; MnuContasPagar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F9 && btnFluxoCaixa.Enabled) { e.Handled = true; MnuFluxoCaixa_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F10 && btnControleHoras.Enabled) { e.Handled = true; MnuControleHoras_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F11 && btnFolhaPagamento.Enabled) { e.Handled = true; MnuFolhaPagamento_Click(this, EventArgs.Empty); }
        }

        private void MnuTrocarUsuario_Click(object sender, EventArgs e)
        {
            SolicitarTrocaUsuario = true;
            Close();
        }

        private void MnuSair_Click(object sender, EventArgs e) => Close();
    }
}
