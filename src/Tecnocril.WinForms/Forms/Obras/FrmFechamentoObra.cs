using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmFechamentoObra : Form
    {
        private readonly FechamentoObraRepository _repo;
        private readonly PedidoRepository _pedRepo;
        private readonly FuncionarioRepository _funcRepo;
        private readonly UsuarioRepository _userRepo;

        private List<FechamentoObra> _obras = new List<FechamentoObra>();
        private FechamentoObraDetalhes _atual;
        private List<FechamentoFuncionarioAlocacao> _mobilizacao = new List<FechamentoFuncionarioAlocacao>();
        private List<PlanoFaturamentoItem> _planoGlobal = new List<PlanoFaturamentoItem>();
        private bool _emEdicao;

        public FrmFechamentoObra()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new FechamentoObraRepository(factory);
            _pedRepo = new PedidoRepository(factory);
            _funcRepo = new FuncionarioRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            DefinirModoEdicao(false);
        }

        private async void FrmFechamentoObra_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarObrasAsync();
        }

        private FechamentoCalculoOpcoes LerOpcoesCalculo() => new FechamentoCalculoOpcoes
        {
            PercentualEncargos = numEncargos.Value,
            AdicionalHoraExtraPct = numHoraExtra.Value,
            JornadaHorasDia = numJornada.Value,
            IncluirEmpreiteiros = chkIncluirEmpreiteiros.Checked,
            DescontarDevolucoesNoCustoMp = chkDescontarDevol.Checked,
            IncluirArquivo = chkIncluirArqCalc.Checked
        };

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;
            txtObra.ReadOnly = !editando;
            txtEndereco.ReadOnly = !editando;
            dtpInicio.Enabled = editando;
            dtpTermino.Enabled = editando;
            cboPosicao.Enabled = editando;
            cboTipo.Enabled = editando;

            btnNovo.Enabled = !editando;
            btnAlterar.Enabled = !editando && _atual?.Resumo != null && _atual.Resumo.Codigo > 0;
            btnSalvar.Enabled = editando;
            btnCancelar.Enabled = editando;
            btnExcluir.Enabled = !editando && _atual?.Resumo != null && _atual.Resumo.Codigo > 0;
            btnRecalcular.Enabled = !editando && _atual?.Resumo != null && _atual.Resumo.Codigo > 0;
            btnImprimirDetalhado.Enabled = !editando && _atual?.Resumo != null && _atual.Resumo.Codigo > 0;
            btnImprimirConsumo.Enabled = !editando && _atual?.Resumo != null && _atual.Resumo.Codigo > 0;

            bool temObraSalva = !editando && _atual?.Resumo != null && _atual.Resumo.Codigo > 0;
            btnVincularPedido.Enabled = temObraSalva;
            btnDesvincularPedido.Enabled = temObraSalva;
            btnAlocarFunc.Enabled = temObraSalva;
            btnReservarFuncObra.Enabled = temObraSalva;
            btnRemoverFunc.Enabled = temObraSalva;
            btnNovaParcela.Enabled = temObraSalva;
            btnAlternarStatusParcela.Enabled = temObraSalva;
            btnExcluirParcela.Enabled = temObraSalva;
            btnImprimirPlanoObra.Enabled = temObraSalva;

            lblStatus.Text = editando
                ? "Modo Edição (F5 para Salvar | F3 para Cancelar)"
                : (_atual?.Resumo != null && _atual.Resumo.Codigo > 0 ? $"Obra #{_atual.Resumo.Codigo} — {_atual.Resumo.Posicao}" : "Modo Consulta");
        }

        // ==================== 1. PESQUISA DE OBRAS ====================
        private async Task PesquisarObrasAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string pos = cboPesqPosicao.SelectedItem?.ToString() ?? "TODAS";
                if (pos == "TODAS") pos = string.Empty;

                _obras = await _repo.ListarAsync(txtPesqObra.Text, pos, chkPesqArquivo.Checked, limit: 1000);
                UiHelpers.BindSortableGrid(dgvObras, _obras);
                FormatarGridObras();

                decimal totPrev = _obras.Sum(x => x.ValorTotalPrevisto);
                decimal totFat = _obras.Sum(x => x.TotalFaturado);
                decimal totRec = _obras.Sum(x => x.RecebTotais);
                decimal totGast = _obras.Sum(x => x.GastosTotais);
                decimal totLucro = _obras.Sum(x => x.LucroObra);
                int qLucro = _obras.Count(x => x.LucroObra > 0);
                int qPrej = _obras.Count(x => x.SituacaoResultado == "PREJUÍZO");

                lblResumoPesq.Text =
                    $"Obras: {_obras.Count} (Lucro: {qLucro} | Prejuízo: {qPrej})   |   " +
                    $"Previsto: {totPrev:C2}   |   Faturado: {totFat:C2}   |   Recebido: {totRec:C2}   |   " +
                    $"Gastos: {totGast:C2}   |   Resultado Caixa: {totLucro:C2}";

                AtualizarGraficoComparativo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar fechamentos de obra: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void FormatarGridObras()
        {
            OcultarTodasColunas(dgvObras);
            int ord = 0;
            ShowCol(dgvObras, nameof(FechamentoObra.Codigo), "Cód.", 54, displayIndex: ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.Obra), "Obra", 220, displayIndex: ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.Posicao), "Posição", 88, displayIndex: ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.SituacaoResultado), "Diagnóstico", 92, displayIndex: ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.LucroObra), "Lucro/Prej. Caixa", 114, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.MargemCaixaPct), "Marg. %", 68, "N1", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.RecebTotais), "Recebido (R$)", 104, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.TotalFaturado), "Faturado (R$)", 104, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.GastosTotais), "Gastos (R$)", 104, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.ValorTotalPrevisto), "Previsto (R$)", 104, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.DataInicio), "Início", 80, "dd/MM/yyyy", false, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.DataTermino), "Término", 80, "dd/MM/yyyy", false, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.MetragemFinal), "Medido m²", 84, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.Kgrm2), "kg/m²", 64, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.Prodm2Dia), "m²/Dia", 68, "N2", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.PorcMedido), "% Med.", 64, "N1", true, ord++);
            ShowCol(dgvObras, nameof(FechamentoObra.PorcPago), "% Pago", 64, "N1", true, ord++);
        }

        private void DgvObras_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvObras.Rows.Count) return;
            var item = dgvObras.Rows[e.RowIndex].DataBoundItem as FechamentoObra;
            if (item == null) return;

            string col = dgvObras.Columns[e.ColumnIndex].DataPropertyName;
            if (col == nameof(FechamentoObra.SituacaoResultado) || col == nameof(FechamentoObra.LucroObra) || col == nameof(FechamentoObra.MargemCaixaPct))
            {
                if (item.SituacaoResultado == "LUCRO")
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                    e.CellStyle.Font = new Font(dgvObras.Font, FontStyle.Bold);
                }
                else if (item.SituacaoResultado == "A RECEBER")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.Font = new Font(dgvObras.Font, FontStyle.Bold);
                }
                else if (item.SituacaoResultado == "PREJUÍZO")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.Font = new Font(dgvObras.Font, FontStyle.Bold);
                }
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarObrasAsync();

        private async void DgvObras_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var sel = dgvObras.Rows[e.RowIndex].DataBoundItem as FechamentoObra;
            if (sel == null) return;

            // Correção de bug crítico do legado: abrir uma obra NUNCA sobrescreve nem recalcula destrutivamente!
            await CarregarObraAsync(sel.Codigo, recalcularEPersistir: false);
            tabMain.SelectedTab = tabFechamento;
        }

        private async void BtnAtualizarTodas_Click(object sender, EventArgs e)
        {
            var andamento = _obras.Where(o => string.Equals(o.Posicao, "ANDAMENTO", StringComparison.OrdinalIgnoreCase)).ToList();
            if (andamento.Count == 0)
            {
                MessageBox.Show("Nenhuma obra em ANDAMENTO na listagem atual.", "Fechamento de Obra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Deseja recalcular e salvar todas as {andamento.Count} obra(s) em ANDAMENTO com os parâmetros atuais (Encargos {numEncargos.Value:N1}%, HE {numHoraExtra.Value:N0}%, Jornada {numJornada.Value:N1}h)?",
                "Atualizar Obras em Andamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Cursor = Cursors.WaitCursor;
            var opcoes = LerOpcoesCalculo();
            int ok = 0;
            try
            {
                foreach (var o in andamento)
                {
                    lblStatus.Text = $"Recalculando ({++ok}/{andamento.Count}): {o.Obra}...";
                    Application.DoEvents();
                    await _repo.CarregarDetalhesECalcularAsync(o.Codigo, opcoes, persistirNoBanco: true);
                }
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "RECALCULO_LOTE", "OBRA_FECHAMENTO", null, $"Recalculadas {ok} obras em andamento.");
                await PesquisarObrasAsync();
                MessageBox.Show($"{ok} obra(s) em andamento atualizadas com sucesso!", "Fechamento de Obra", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao recalcular lote: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                lblStatus.Text = "Pronto";
            }
        }

        // ==================== 2. CARREGAMENTO, EXIBIÇÃO E CRUD DA OBRA ====================
        private async Task CarregarObraAsync(int codFechaObra, bool recalcularEPersistir)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var opcoes = LerOpcoesCalculo();
                _atual = await _repo.CarregarDetalhesECalcularAsync(codFechaObra, opcoes, persistirNoBanco: recalcularEPersistir);
                if (_atual == null) return;

                PreencherTelaObra();
                DefinirModoEdicao(false);
                AtualizarGraficosObra();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar obra: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void PreencherTelaObra()
        {
            var o = _atual?.Resumo;
            if (o == null) return;

            txtCodigo.Text = o.Codigo > 0 ? o.Codigo.ToString() : string.Empty;
            txtObra.Text = o.Obra ?? string.Empty;
            txtEndereco.Text = o.Endereco ?? string.Empty;
            UiHelpers.SetOptionalDate(dtpInicio, o.DataInicio);
            UiHelpers.SetOptionalDate(dtpTermino, o.DataTermino);
            SelecionarCombo(cboPosicao, o.Posicao, "ANDAMENTO");
            SelecionarCombo(cboTipo, o.Tipo, "CN");

            AtualizarCardsKpi(o);

            // Propostas
            UiHelpers.BindSortableGrid(dgvPropostas, _atual.Propostas);
            OcultarTodasColunas(dgvPropostas);
            ShowCol(dgvPropostas, nameof(FechamentoObraProposta.NProposta), "Proposta", 82);
            ShowCol(dgvPropostas, nameof(FechamentoObraProposta.PedidoN), "Ped. Nº", 64);
            ShowCol(dgvPropostas, nameof(FechamentoObraProposta.TipoPed), "Cód. Forn.", 76);
            ShowCol(dgvPropostas, nameof(FechamentoObraProposta.RazaoSocial), "Cliente", 200);
            ShowCol(dgvPropostas, nameof(FechamentoObraProposta.ValorBruto), "Valor Previsto", 104, "N2", true);

            // DRE
            UiHelpers.BindSortableGrid(dgvDre, _atual.Dre);
            OcultarTodasColunas(dgvDre);
            ShowCol(dgvDre, nameof(FechamentoDreRow.Categoria), "Grupo", 160);
            ShowCol(dgvDre, nameof(FechamentoDreRow.Descricao), "Descrição Gerencial", 420);
            ShowCol(dgvDre, nameof(FechamentoDreRow.Valor), "Valor (R$)", 140, "C2", true);
            ShowCol(dgvDre, nameof(FechamentoDreRow.PercentualTexto), "Indicador / %", 160);

            // Itens Previstos
            UiHelpers.BindSortableGrid(dgvItensPrevistos, _atual.ItensPrevistos);
            OcultarTodasColunas(dgvItensPrevistos);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.CodProposta), "Cód. Ped.", 74);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.Material), "Material / Revestimento", 280);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.Cor), "Cor", 110);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.Metros), "Prev. m²", 90, "N2", true);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.KgrM2), "Prev. kg/m²", 86, "N2", true);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.TotalKilos), "Prev. kg", 90, "N2", true);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.Preco), "Preço Unit.", 92, "N2", true);
            ShowCol(dgvItensPrevistos, nameof(PedidoItem.TotalProd), "Total Prev. R$", 112, "N2", true);

            // Materiais Custo Líquido
            UiHelpers.BindSortableGrid(dgvMateriaisCusto, _atual.MateriaisCusto);
            OcultarTodasColunas(dgvMateriaisCusto);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.CodMaterial), "Cód.", 62);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.Material), "Material", 280);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.EntregueKg), "Entregue (kg)", 106, "N2", true);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.DevolvidoKg), "Devolvido (kg)", 106, "N2", true);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.ConsumoLiquidoKg), "Líquido (kg)", 106, "N2", true);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.CustoUnitarioKg), "Custo R$/kg", 100, "N2", true);
            ShowCol(dgvMateriaisCusto, nameof(FechamentoMaterialCustoRow.CustoTotal), "Custo Total R$", 118, "N2", true);

            // Transferências
            UiHelpers.BindSortableGrid(dgvTransferencias, _atual.Transferencias);
            OcultarTodasColunas(dgvTransferencias);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.Data), "Data", 86, "dd/MM/yyyy");
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.PedidoNu), "Pedido", 68);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.PropN), "Proposta", 82);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.NomeMaterial), "Material", 240);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.NomeCor), "Cor", 110);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.QudeMatEntregue), "Entregue kg", 94, "N2", true);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.QudeMatDevol), "Devolvido kg", 94, "N2", true);
            ShowCol(dgvTransferencias, nameof(TransferenciaObra.Responsavel), "Responsável", 150);

            // OF Matérias-Primas
            UiHelpers.BindSortableGrid(dgvOfMp, _atual.OfMateriasPrimas);
            OcultarTodasColunas(dgvOfMp);
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.CodOf), "OF Nº", 70);
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.DataOf), "Data OF", 88, "dd/MM/yyyy");
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.NomeMateriaP), "Matéria-Prima", 280);
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.Unidade), "Un.", 52);
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.QuantidadeTotalFab), "Qtd. Fabricada", 108, "N3", true);
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.PrecoUnitario), "Preço Unit.", 96, "N2", true);
            ShowCol(dgvOfMp, nameof(FechamentoOfMpRow.CustoTotal), "Custo Total R$", 112, "N2", true);

            // Horas & Mão de Obra
            UiHelpers.BindSortableGrid(dgvHoras, _atual.HorasPorFuncionario);
            OcultarTodasColunas(dgvHoras);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.CodFunc), "Cód.", 56);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.NomeFunc), "Funcionário", 230);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.Funcao), "Função", 140);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.CodForne), "Cód. Forn.", 82);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.HorasNormais), "H. Normais", 88, "N2", true);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.HorasExtras), "H. Extras", 82, "N2", true);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.TotalHoras), "Total (h)", 84, "N2", true);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.SalHora), "Sal./Hora", 84, "N2", true);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.CustoBase), "Sal. Base R$", 100, "N2", true);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.CustoEncargos), "Encargos R$", 100, "N2", true);
            ShowCol(dgvHoras, nameof(FechamentoHoraFuncRow.CustoTotal), "Custo Total R$", 112, "N2", true);

            // Medições e Resumos
            UiHelpers.BindSortableGrid(dgvMedicoes, _atual.Medicoes);
            OcultarTodasColunas(dgvMedicoes);
            ShowCol(dgvMedicoes, nameof(Medicao.MedNumero), "Med. Nº", 74);
            ShowCol(dgvMedicoes, nameof(Medicao.NProp), "Proposta", 86);
            ShowCol(dgvMedicoes, nameof(Medicao.Data), "Data", 88, "dd/MM/yyyy");
            ShowCol(dgvMedicoes, nameof(Medicao.FatParFinal), "Tipo", 64);
            ShowCol(dgvMedicoes, nameof(Medicao.Faturada), "Situação", 130);
            ShowCol(dgvMedicoes, nameof(Medicao.QuantM2Total), "Total m²", 104, "N2", true);

            UiHelpers.BindSortableGrid(dgvMedResumos, _atual.MedicoesResumo);
            OcultarTodasColunas(dgvMedResumos);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.CodMed), "Cód. Med.", 76);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.Descricao), "Serviço / Produto", 280);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.Uni), "Un.", 52);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.QuantM2), "Medido", 92, "N2", true);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.Acumulado), "Acumulado", 96, "N2", true);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.Previsao), "Previsto", 96, "N2", true);
            ShowCol(dgvMedResumos, nameof(MedicaoResumo.Saldo), "Saldo", 96, "N2", true);

            // Faturamentos e Duplicatas
            UiHelpers.BindSortableGrid(dgvFaturamentos, _atual.Faturamentos);
            OcultarTodasColunas(dgvFaturamentos);
            ShowCol(dgvFaturamentos, nameof(Faturamento.FatNum), "Fat. Nº", 70);
            ShowCol(dgvFaturamentos, nameof(Faturamento.CodFatN), "Cód. Fat.", 88);
            ShowCol(dgvFaturamentos, nameof(Faturamento.DataFaturamento), "Data", 88, "dd/MM/yyyy");
            ShowCol(dgvFaturamentos, nameof(Faturamento.RazaoFat), "Razão Social", 240);
            ShowCol(dgvFaturamentos, nameof(Faturamento.TotalBruto), "Bruto R$", 100, "N2", true);
            ShowCol(dgvFaturamentos, nameof(Faturamento.TotalAcres), "Acrésc. R$", 92, "N2", true);
            ShowCol(dgvFaturamentos, nameof(Faturamento.TotalDesc), "Desc. R$", 92, "N2", true);
            ShowCol(dgvFaturamentos, nameof(Faturamento.TotalLiquido), "Líquido R$", 106, "N2", true);

            UiHelpers.BindSortableGrid(dgvDuplicatas, _atual.Duplicatas);
            OcultarTodasColunas(dgvDuplicatas);
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.DupNumero), "Duplicata", 98);
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.DataEmissaoPed), "Emissão", 84, "dd/MM/yyyy");
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.Vencimento), "Vencimento", 86, "dd/MM/yyyy");
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.Valor), "Valor R$", 100, "N2", true);
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.TotalPago), "Pago R$", 100, "N2", true);
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.FaltaPagar), "Em Aberto R$", 104, "N2", true);
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.DataPgto), "Dt. Pgto", 86, "dd/MM/yyyy");
            ShowCol(dgvDuplicatas, nameof(DuplicataReceber.Posicao), "Pos.", 50);

            // Empreiteiros
            UiHelpers.BindSortableGrid(dgvEmpreiteiros, _atual.Empreiteiros);
            OcultarTodasColunas(dgvEmpreiteiros);
            ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.Codigo), "Cód.", 64);
            ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.Data), "Data", 88, "dd/MM/yyyy");
            ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.PropostaN), "Proposta", 84);
            ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.Empresa), "Empreiteiro / Equipe", 260);
            ShowCol(dgvEmpreiteiros, nameof(EmpreiteiroLevantamento.ValorTotalGeral), "Valor Total R$", 120, "N2", true);

            // Funcionários Alocados
            UiHelpers.BindSortableGrid(dgvFuncObra, _atual.FuncionariosAlocados);
            OcultarTodasColunas(dgvFuncObra);
            ShowCol(dgvFuncObra, nameof(FechamentoFuncionarioAlocacao.CodFunc), "Cód.", 58);
            ShowCol(dgvFuncObra, nameof(FechamentoFuncionarioAlocacao.NomeFunc), "Funcionário", 220);
            ShowCol(dgvFuncObra, nameof(FechamentoFuncionarioAlocacao.Funcao), "Função", 140);
            ShowCol(dgvFuncObra, nameof(FechamentoFuncionarioAlocacao.DataEntrada), "Entrada", 88, "dd/MM/yyyy");
            ShowCol(dgvFuncObra, nameof(FechamentoFuncionarioAlocacao.StatusReserva), "Status", 96);
            ShowCol(dgvFuncObra, nameof(FechamentoFuncionarioAlocacao.Obs), "Observação", 260);

            // Plano de Faturamento da Obra
            UiHelpers.BindSortableGrid(dgvPlanoObra, _atual.PlanoFaturamento);
            FormatarGridPlano(dgvPlanoObra);
        }

        private void AtualizarCardsKpi(FechamentoObra o)
        {
            Color corCaixa = o.SituacaoResultado == "LUCRO" ? Color.FromArgb(22, 101, 52)
                : o.SituacaoResultado == "A RECEBER" ? Color.FromArgb(180, 83, 9)
                : o.SituacaoResultado == "PREJUÍZO" ? Color.FromArgb(153, 27, 27)
                : Color.FromArgb(71, 85, 105);

            lblKpiCaixaTitulo.Text = $"CAIXA — {o.SituacaoResultado}";
            lblKpiCaixaValor.Text = o.LucroObra.ToString("C2");
            lblKpiCaixaValor.ForeColor = corCaixa;
            lblKpiCaixaSub.Text = $"Margem Caixa: {o.MargemCaixaPct:N1}%";

            Color corComp = o.LucroCompetencia >= 0 ? Color.FromArgb(30, 64, 175) : Color.FromArgb(153, 27, 27);
            lblKpiCompValor.Text = o.LucroCompetencia.ToString("C2");
            lblKpiCompValor.ForeColor = corComp;
            lblKpiCompSub.Text = $"Marg.: {o.MargemCompetenciaPct:N1}% | A Rec.: {o.SaldoAReceber:C2}";

            lblKpiRecValor.Text = o.RecebTotais.ToString("C2");
            lblKpiRecSub.Text = $"Fat: {o.TotalFaturado:C2} ({o.PorcPago:N0}% pago)";

            lblKpiGastosValor.Text = o.GastosTotais.ToString("C2");
            lblKpiGastosSub.Text = $"MP:{o.TotalGastoMatPrima:N0} | MO:{o.TotalHorasRS:N0} | Terc:{o.TotalEmpreiteiros:N0}";

            lblKpiProdValor.Text = $"{o.Prodm2Dia:N2} m²/dia";
            lblKpiProdSub.Text = $"{o.Prodm2Hora:N2} m²/h | {o.TotalHorasHomem:N1}h (HE:{o.HorasExtras:N1}h)";

            string desvio = o.DesvioKgrm2 == 0 ? "ok" : (o.DesvioKgrm2 > 0 ? $"+{o.DesvioKgrm2:N2}" : $"{o.DesvioKgrm2:N2}");
            lblKpiConsValor.Text = $"{o.Kgrm2:N2} kg/m²";
            lblKpiConsSub.Text = $"Prev:{o.Kgrm2Previsto:N2} ({desvio}) | {o.PorcMedido:N1}% med.";
        }

        private void DgvDre_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvDre.Rows[e.RowIndex].DataBoundItem as FechamentoDreRow;
            if (r == null) return;
            if (r.Categoria.StartsWith("RESULTADO"))
            {
                e.CellStyle.Font = new Font(dgvDre.Font, FontStyle.Bold);
                e.CellStyle.BackColor = r.Valor >= 0 ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
                e.CellStyle.ForeColor = r.Valor >= 0 ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27);
            }
            else if (r.Categoria == "TOTAL CUSTOS")
            {
                e.CellStyle.Font = new Font(dgvDre.Font, FontStyle.Bold);
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
            }
        }

        // ==================== 3. BOTÕES CRUD E RECÁLCULO ====================
        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new FechamentoObraDetalhes { Resumo = new FechamentoObra { Posicao = "ANDAMENTO", Tipo = "CN", DataInicio = DateTime.Today } };
            PreencherTelaObra();
            tabMain.SelectedTab = tabFechamento;
            DefinirModoEdicao(true);
            txtObra.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || _atual.Resumo.Codigo <= 0) return;
            tabMain.SelectedTab = tabFechamento;
            DefinirModoEdicao(true);
            txtObra.Focus();
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtObra.Text))
            {
                MessageBox.Show("Informe o nome da obra.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtObra.Focus();
                return;
            }
            var o = _atual?.Resumo ?? new FechamentoObra();
            o.Obra = txtObra.Text.Trim();
            o.Endereco = txtEndereco.Text.Trim();
            o.DataInicio = UiHelpers.GetOptionalDate(dtpInicio);
            o.DataTermino = UiHelpers.GetOptionalDate(dtpTermino);
            o.Posicao = cboPosicao.SelectedItem?.ToString() ?? "ANDAMENTO";
            o.Tipo = cboTipo.SelectedItem?.ToString() ?? "CN";

            try
            {
                bool novo = o.Codigo <= 0;
                int id = await _repo.SalvarCabecalhoAsync(o);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INCLUSAO" : "ALTERACAO", "OBRA_FECHAMENTO", id.ToString(), $"Obra: {o.Obra} ({o.Posicao})");
                await CarregarObraAsync(id, recalcularEPersistir: false);
                await PesquisarObrasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar obra: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo != null && _atual.Resumo.Codigo > 0)
                await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
            else
            {
                _atual = null;
                DefinirModoEdicao(false);
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || _atual.Resumo.Codigo <= 0) return;
            if (MessageBox.Show($"Excluir permanentemente o fechamento da obra '{_atual.Resumo.Obra}' e seus vínculos?",
                "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                int id = _atual.Resumo.Codigo;
                string nome = _atual.Resumo.Obra;
                await _repo.ExcluirObraAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "EXCLUSAO", "OBRA_FECHAMENTO", id.ToString(), $"Obra: {nome}");
                _atual = null;
                DefinirModoEdicao(false);
                await PesquisarObrasAsync();
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir fechamento: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnRecalcular_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || _atual.Resumo.Codigo <= 0) return;
            if (string.Equals(_atual.Resumo.Posicao, "FECHADA", StringComparison.OrdinalIgnoreCase))
            {
                if (MessageBox.Show("Esta obra está com posição FECHADA. Deseja realmente recalcular e atualizar seus valores consolidados com os custos/parâmetros atuais?",
                    "Obra Fechada", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
            }
            await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: true);
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "RECALCULO", "OBRA_FECHAMENTO", _atual.Resumo.Codigo.ToString(),
                $"Obra: {_atual.Resumo.Obra} | Lucro Caixa: {_atual.Resumo.LucroObra:N2}");
            await PesquisarObrasAsync();
            MessageBox.Show($"Obra recalculada com sucesso!\n\nSituação: {_atual.Resumo.SituacaoResultado}\nLucro/Prejuízo Caixa: {_atual.Resumo.LucroObra:C2}\nLucro/Prejuízo Competência: {_atual.Resumo.LucroCompetencia:C2}",
                "Recálculo Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==================== 4. VINCULAR / DESVINCULAR PEDIDOS ====================
        private async void BtnVincularPedido_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || _atual.Resumo.Codigo <= 0) return;
            var pedido = SelecionarPedidoDialog();
            if (pedido == null) return;
            try
            {
                await _repo.VincularPedidoAsync(_atual.Resumo.Codigo, pedido.Codigo, pedido.PropN);
                await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: true);
                await PesquisarObrasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Vincular Pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnDesvincularPedido_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || dgvPropostas.CurrentRow == null) return;
            var item = dgvPropostas.CurrentRow.DataBoundItem as FechamentoObraProposta;
            if (item == null) return;
            if (MessageBox.Show($"Desvincular proposta/pedido '{item.NProposta}' (Ped. {item.PedidoN}) desta obra?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                await _repo.DesvincularPedidoAsync(item.Codigo);
                await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: true);
                await PesquisarObrasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao desvincular: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Pedido SelecionarPedidoDialog()
        {
            using (var dlg = new Form { Text = "Selecionar Pedido / Proposta para Vincular", Size = new Size(860, 520), StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false })
            {
                var pnl = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
                var txtFiltro = new TextBox { Location = new Point(10, 10), Width = 420 };
                var btnBus = new Button { Text = "Pesquisar", Location = new Point(440, 8), Size = new Size(92, 26) };
                var chkArq = new CheckBox { Text = "Incluir Arquivo", Location = new Point(544, 12), AutoSize = true, Checked = true };
                pnl.Controls.AddRange(new Control[] { txtFiltro, btnBus, chkArq });

                var grid = CriarGridPadrao();
                var pnlRod = new Panel { Dock = DockStyle.Bottom, Height = 42 };
                var btnOk = new Button { Text = "Vincular Selecionado", DialogResult = DialogResult.OK, Location = new Point(620, 7), Size = new Size(140, 28) };
                var btnCan = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(766, 7), Size = new Size(76, 28) };
                pnlRod.Controls.AddRange(new Control[] { btnOk, btnCan });
                dlg.Controls.AddRange(new Control[] { grid, pnlRod, pnl });

                Pedido escolhido = null;
                async Task Buscar()
                {
                    var lista = await _pedRepo.ListarPedidosAsync(filtroObra: txtFiltro.Text, incluirArquivo: chkArq.Checked, limit: 300);
                    if (lista.Count == 0 && !string.IsNullOrWhiteSpace(txtFiltro.Text))
                        lista = await _pedRepo.ListarPedidosAsync(filtroPropN: txtFiltro.Text, incluirArquivo: chkArq.Checked, limit: 300);
                    if (lista.Count == 0 && !string.IsNullOrWhiteSpace(txtFiltro.Text))
                        lista = await _pedRepo.ListarPedidosAsync(filtroRazao: txtFiltro.Text, incluirArquivo: chkArq.Checked, limit: 300);
                    UiHelpers.BindSortableGrid(grid, lista);
                    OcultarTodasColunas(grid);
                    ShowCol(grid, nameof(Pedido.Codigo), "Cód.", 62);
                    ShowCol(grid, nameof(Pedido.PropN), "Proposta", 84);
                    ShowCol(grid, nameof(Pedido.PedidoN), "Pedido Nº", 74);
                    ShowCol(grid, nameof(Pedido.RazaoSocial), "Cliente", 240);
                    ShowCol(grid, nameof(Pedido.Obra), "Obra", 240);
                    ShowCol(grid, nameof(Pedido.ValorBruto), "Valor R$", 100, "N2", true);
                }

                btnBus.Click += async (s, ev) => await Buscar();
                txtFiltro.KeyDown += async (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; await Buscar(); } };
                grid.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) { escolhido = grid.Rows[ev.RowIndex].DataBoundItem as Pedido; dlg.DialogResult = DialogResult.OK; } };
                dlg.Load += async (s, ev) => { txtFiltro.Text = txtObra.Text.Trim(); await Buscar(); };

                if (dlg.ShowDialog(this) == DialogResult.OK)
                    return escolhido ?? grid.CurrentRow?.DataBoundItem as Pedido;
                return null;
            }
        }

        // ==================== 5. FUNCIONÁRIOS ALOCADOS & MOBILIZAÇÃO ====================
        private async void BtnAlocarFunc_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || _atual.Resumo.Codigo <= 0) return;
            var func = SelecionarFuncionarioDialog();
            if (func == null) return;
            try
            {
                await _repo.AlocarFuncionarioAsync(_atual.Resumo.Codigo, func.CodFunc, DateTime.Today);
                await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao alocar funcionário: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnRemoverFunc_Click(object sender, EventArgs e)
        {
            if (dgvFuncObra.CurrentRow == null || _atual?.Resumo == null) return;
            var item = dgvFuncObra.CurrentRow.DataBoundItem as FechamentoFuncionarioAlocacao;
            if (item == null) return;
            if (MessageBox.Show($"Remover '{item.NomeFunc}' desta obra?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await _repo.RemoverAlocacaoFuncionarioAsync(item.Codigo);
            await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
        }

        private async void BtnReservarFuncObra_Click(object sender, EventArgs e)
        {
            var item = dgvFuncObra.CurrentRow?.DataBoundItem as FechamentoFuncionarioAlocacao;
            if (item == null || _atual?.Resumo == null) return;
            if (AbrirDialogoReserva(item, out bool reservar, out string obs))
            {
                await _repo.AtualizarReservaFuncionarioAsync(item.Codigo, reservar, obs);
                await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
            }
        }

        private Funcionario SelecionarFuncionarioDialog()
        {
            using (var dlg = new Form { Text = "Selecionar Funcionário", Size = new Size(700, 480), StartPosition = FormStartPosition.CenterParent })
            {
                var pnl = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.White };
                var txt = new TextBox { Location = new Point(10, 9), Width = 340 };
                var btn = new Button { Text = "Pesquisar", Location = new Point(358, 7), Size = new Size(88, 26) };
                pnl.Controls.AddRange(new Control[] { txt, btn });
                var grid = CriarGridPadrao();
                var rod = new Panel { Dock = DockStyle.Bottom, Height = 40 };
                var ok = new Button { Text = "Alocar", DialogResult = DialogResult.OK, Location = new Point(510, 6), Size = new Size(84, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(600, 6), Size = new Size(80, 28) };
                rod.Controls.AddRange(new Control[] { ok, can });
                dlg.Controls.AddRange(new Control[] { grid, rod, pnl });

                Funcionario sel = null;
                async Task Buscar()
                {
                    var lista = await _funcRepo.ListarAsync(txt.Text, somenteAtivos: true, limit: 300);
                    UiHelpers.BindSortableGrid(grid, lista);
                    OcultarTodasColunas(grid);
                    ShowCol(grid, nameof(Funcionario.CodFunc), "Cód.", 60);
                    ShowCol(grid, nameof(Funcionario.Nome), "Nome", 260);
                    ShowCol(grid, nameof(Funcionario.Funcao), "Função", 160);
                    ShowCol(grid, nameof(Funcionario.Setor), "Setor", 120);
                }
                btn.Click += async (s, ev) => await Buscar();
                txt.KeyDown += async (s, ev) => { if (ev.KeyCode == Keys.Enter) { ev.SuppressKeyPress = true; await Buscar(); } };
                grid.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) { sel = grid.Rows[ev.RowIndex].DataBoundItem as Funcionario; dlg.DialogResult = DialogResult.OK; } };
                dlg.Load += async (s, ev) => await Buscar();
                return dlg.ShowDialog(this) == DialogResult.OK ? (sel ?? grid.CurrentRow?.DataBoundItem as Funcionario) : null;
            }
        }

        private static bool AbrirDialogoReserva(FechamentoFuncionarioAlocacao item, out bool reservar, out string obs)
        {
            reservar = string.Equals(item.Reserva, "S", StringComparison.OrdinalIgnoreCase);
            obs = item.Obs ?? string.Empty;
            using (var dlg = new Form { Text = $"Mobilização / Reserva — {item.NomeFunc}", Size = new Size(460, 210), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var chk = new CheckBox { Text = "Funcionário RESERVADO para próxima obra", Location = new Point(16, 16), AutoSize = true, Checked = true };
                var lbl = new Label { Text = "Observação / Destino:", Location = new Point(16, 48), AutoSize = true };
                var txt = new TextBox { Location = new Point(16, 68), Size = new Size(410, 52), Multiline = true, Text = obs };
                var ok = new Button { Text = "Salvar", DialogResult = DialogResult.OK, Location = new Point(260, 130), Size = new Size(80, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(346, 130), Size = new Size(80, 28) };
                dlg.Controls.AddRange(new Control[] { chk, lbl, txt, ok, can });
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    reservar = chk.Checked;
                    obs = txt.Text.Trim();
                    return true;
                }
                return false;
            }
        }

        private async Task CarregarMobilizacaoAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _mobilizacao = await _repo.ListarMobilizacaoGlobalAsync(dtpMobAte.Value, chkMobFechadas.Checked);
                UiHelpers.BindSortableGrid(dgvMobilizacao, _mobilizacao);
                OcultarTodasColunas(dgvMobilizacao);
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.NomeFunc), "Funcionário", 220);
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.Funcao), "Função", 140);
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.NomeObra), "Obra Atual", 220);
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.PosicaoObra), "Posição", 90);
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.DataTerminoObra), "Prev. Término", 96, "dd/MM/yyyy");
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.StatusReserva), "Status", 100);
                ShowCol(dgvMobilizacao, nameof(FechamentoFuncionarioAlocacao.Obs), "Observação", 250);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void DgvMobilizacao_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvMobilizacao.Rows[e.RowIndex].DataBoundItem as FechamentoFuncionarioAlocacao;
            if (item == null) return;
            if (dgvMobilizacao.Columns[e.ColumnIndex].DataPropertyName == nameof(FechamentoFuncionarioAlocacao.StatusReserva))
            {
                bool res = item.StatusReserva == "RESERVADO";
                e.CellStyle.BackColor = res ? Color.FromArgb(254, 243, 199) : Color.FromArgb(220, 252, 231);
                e.CellStyle.ForeColor = res ? Color.FromArgb(146, 64, 14) : Color.FromArgb(22, 101, 52);
                e.CellStyle.Font = new Font(dgvMobilizacao.Font, FontStyle.Bold);
            }
        }

        private async void BtnMobAtualizar_Click(object sender, EventArgs e) => await CarregarMobilizacaoAsync();

        private async void BtnMobReservar_Click(object sender, EventArgs e)
        {
            var item = dgvMobilizacao.CurrentRow?.DataBoundItem as FechamentoFuncionarioAlocacao;
            if (item == null) return;
            if (AbrirDialogoReserva(item, out bool res, out string obs))
            {
                await _repo.AtualizarReservaFuncionarioAsync(item.Codigo, res, obs);
                await CarregarMobilizacaoAsync();
            }
        }

        private async void BtnMobLiberar_Click(object sender, EventArgs e)
        {
            var item = dgvMobilizacao.CurrentRow?.DataBoundItem as FechamentoFuncionarioAlocacao;
            if (item == null) return;
            await _repo.AtualizarReservaFuncionarioAsync(item.Codigo, false, string.Empty);
            await CarregarMobilizacaoAsync();
        }

        private void BtnMobExportar_Click(object sender, EventArgs e) => ExportarGridCsv(dgvMobilizacao, "mobilizacao_funcionarios.csv");

        // ==================== 6. PLANO DE FATURAMENTO (OBRA & GLOBAL) ====================
        private void FormatarGridPlano(DataGridView dgv)
        {
            OcultarTodasColunas(dgv);
            ShowCol(dgv, nameof(PlanoFaturamentoItem.DupNumero), "Plano / Dup.", 100);
            ShowCol(dgv, nameof(PlanoFaturamentoItem.RazaoSocial), "Cliente / Obra", 240);
            ShowCol(dgv, nameof(PlanoFaturamentoItem.Parcelamento), "Parc.", 54);
            ShowCol(dgv, nameof(PlanoFaturamentoItem.Vencimento), "Vencimento", 88, "dd/MM/yyyy");
            ShowCol(dgv, nameof(PlanoFaturamentoItem.Valor), "Valor (R$)", 110, "N2", true);
            ShowCol(dgv, nameof(PlanoFaturamentoItem.DataPgto), "Dt. Pgto", 88, "dd/MM/yyyy");
            ShowCol(dgv, nameof(PlanoFaturamentoItem.Posicao), "Pos.", 50);
            ShowCol(dgv, nameof(PlanoFaturamentoItem.Obs), "Observação", 260);
        }

        private async void BtnNovaParcela_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null || _atual.Resumo.Codigo <= 0) return;
            using (var dlg = new Form { Text = "Nova Parcela do Plano de Faturamento", Size = new Size(440, 290), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var l1 = new Label { Text = "Nº Plano / Parcela:", Location = new Point(14, 14), AutoSize = true };
                var txtDup = new TextBox { Location = new Point(14, 32), Width = 180, Text = $"PL-{_atual.Resumo.Codigo}/{(_atual.PlanoFaturamento.Count + 1)}" };
                var l2 = new Label { Text = "Vencimento:", Location = new Point(210, 14), AutoSize = true };
                var dtpV = new DateTimePicker { Location = new Point(210, 32), Width = 190, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(30) };
                var l3 = new Label { Text = "Valor Previsto (R$):", Location = new Point(14, 66), AutoSize = true };
                var txtVal = new TextBox { Location = new Point(14, 84), Width = 180, Text = "0,00" };
                var l4 = new Label { Text = "Cliente / Obra:", Location = new Point(14, 118), AutoSize = true };
                var txtRaz = new TextBox { Location = new Point(14, 136), Width = 386, Text = _atual.Propostas.FirstOrDefault()?.RazaoSocial ?? _atual.Resumo.Obra };
                var l5 = new Label { Text = "Observação:", Location = new Point(14, 170), AutoSize = true };
                var txtObs = new TextBox { Location = new Point(14, 188), Width = 386 };
                var ok = new Button { Text = "Salvar", DialogResult = DialogResult.OK, Location = new Point(234, 222), Size = new Size(80, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(320, 222), Size = new Size(80, 28) };
                dlg.Controls.AddRange(new Control[] { l1, txtDup, l2, dtpV, l3, txtVal, l4, txtRaz, l5, txtObs, ok, can });

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (!decimal.TryParse(txtVal.Text.Trim(), NumberStyles.Any, new CultureInfo("pt-BR"), out decimal val) || val <= 0)
                {
                    MessageBox.Show("Informe um valor válido maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var item = new PlanoFaturamentoItem
                {
                    CodigoPedido = _atual.Propostas.FirstOrDefault()?.CodProp,
                    CodPedido2 = _atual.Resumo.Codigo.ToString(),
                    RazaoSocial = txtRaz.Text.Trim(),
                    DataEmissaoPed = DateTime.Today,
                    Parcelamento = _atual.PlanoFaturamento.Count + 1,
                    Vencimento = dtpV.Value.Date,
                    Valor = val,
                    DupNumero = txtDup.Text.Trim(),
                    Obs = txtObs.Text.Trim(),
                    Local = _atual.Resumo.Obra,
                    Posicao = "A"
                };
                await _repo.SalvarPlanoItemAsync(item);
                await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
            }
        }

        private async void BtnAlternarStatusParcela_Click(object sender, EventArgs e)
        {
            var item = dgvPlanoObra.CurrentRow?.DataBoundItem as PlanoFaturamentoItem;
            if (item == null || _atual?.Resumo == null) return;
            bool marcarPago = !string.Equals(item.Posicao, "P", StringComparison.OrdinalIgnoreCase);
            item.Posicao = marcarPago ? "P" : "A";
            item.DataPgto = marcarPago ? DateTime.Today : (DateTime?)null;
            await _repo.SalvarPlanoItemAsync(item);
            await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
        }

        private async void BtnExcluirParcela_Click(object sender, EventArgs e)
        {
            var item = dgvPlanoObra.CurrentRow?.DataBoundItem as PlanoFaturamentoItem;
            if (item == null || _atual?.Resumo == null) return;
            if (MessageBox.Show($"Excluir parcela '{item.DupNumero}' ({item.Valor:C2})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await _repo.ExcluirPlanoItemAsync(item.CodigoDup);
            await CarregarObraAsync(_atual.Resumo.Codigo, recalcularEPersistir: false);
        }

        private void BtnImprimirPlanoObra_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null) return;
            RelatorioFechamentoHelper.AbrirPlanoFaturamento(this, $"PLANO DE FATURAMENTO — {_atual.Resumo.Obra}", _atual.PlanoFaturamento);
        }

        private async Task PesquisarPlanoGlobalAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string st = cboPlanoStatus.SelectedItem?.ToString() ?? "TODAS";
                string statusCod = st.StartsWith("A") ? "A" : (st.StartsWith("P") ? "P" : string.Empty);
                _planoGlobal = await _repo.PesquisarPlanoGlobalAsync(
                    UiHelpers.GetOptionalDate(dtpPlanoDe),
                    UiHelpers.GetOptionalDate(dtpPlanoAte),
                    statusCod,
                    txtPlanoProp.Text,
                    txtPlanoRazao.Text,
                    txtPlanoObs.Text,
                    cboPlanoOrdem.SelectedItem?.ToString() ?? "VENCIMENTO");

                UiHelpers.BindSortableGrid(dgvPlanoGlobal, _planoGlobal);
                FormatarGridPlano(dgvPlanoGlobal);

                decimal totGeral = _planoGlobal.Sum(x => x.Valor);
                decimal totPago = _planoGlobal.Where(x => string.Equals(x.Posicao, "P", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Valor);
                decimal totAberto = totGeral - totPago;
                lblPlanoResumo.Text = $"Parcelas: {_planoGlobal.Count}   |   Total Geral: {totGeral:C2}   |   Pago: {totPago:C2}   |   Em Aberto: {totAberto:C2}";
            }
            finally { Cursor = Cursors.Default; }
        }

        private async void BtnPlanoPesquisar_Click(object sender, EventArgs e) => await PesquisarPlanoGlobalAsync();
        private void BtnPlanoImprimir_Click(object sender, EventArgs e) => RelatorioFechamentoHelper.AbrirPlanoFaturamento(this, "PLANO DE FATURAMENTO (GLOBAL)", _planoGlobal);
        private void BtnPlanoExportar_Click(object sender, EventArgs e) => ExportarGridCsv(dgvPlanoGlobal, "plano_faturamento.csv");

        // ==================== 7. GRÁFICOS COMPARATIVOS ====================
        private void AtualizarGraficoComparativo()
        {
            chartFinanceiro.Series.Clear();
            var top = _obras
                .Where(o => o.TotalFaturado > 0 || o.GastosTotais > 0 || o.RecebTotais > 0)
                .OrderByDescending(o => Math.Max(o.TotalFaturado, o.GastosTotais))
                .Take(12)
                .ToList();

            var sFat = new Series("Faturado") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(59, 130, 246) };
            var sRec = new Series("Recebido") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(16, 185, 129) };
            var sGas = new Series("Gastos") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(239, 68, 68) };
            var sLuc = new Series("Lucro Caixa") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(245, 158, 11) };

            foreach (var o in top)
            {
                string nome = (o.Obra ?? $"#{o.Codigo}");
                if (nome.Length > 18) nome = nome.Substring(0, 18) + "…";
                sFat.Points.AddXY(nome, (double)o.TotalFaturado);
                sRec.Points.AddXY(nome, (double)o.RecebTotais);
                sGas.Points.AddXY(nome, (double)o.GastosTotais);
                sLuc.Points.AddXY(nome, (double)o.LucroObra);
            }
            chartFinanceiro.Series.Add(sFat);
            chartFinanceiro.Series.Add(sRec);
            chartFinanceiro.Series.Add(sGas);
            chartFinanceiro.Series.Add(sLuc);
            chartFinanceiro.ChartAreas[0].AxisX.Interval = 1;
            chartFinanceiro.ChartAreas[0].AxisX.LabelStyle.Angle = -35;
        }

        private void AtualizarGraficosObra()
        {
            chartCustosObra.Series.Clear();
            chartFisicoObra.Series.Clear();
            var o = _atual?.Resumo;
            if (o == null) return;

            chartCustosObra.Titles[0].Text = $"COMPOSIÇÃO DE CUSTOS — {o.Obra}";
            var sPie = new Series("Custos") { ChartType = SeriesChartType.Doughnut, IsValueShownAsLabel = true, LabelFormat = "C0" };
            if (o.TotalGastoMatPrima > 0) sPie.Points.AddXY("Matéria-Prima", (double)o.TotalGastoMatPrima);
            if (o.SalarioBase > 0) sPie.Points.AddXY("Salário Base", (double)o.SalarioBase);
            if (o.SalarioEncargos > 0) sPie.Points.AddXY("Encargos", (double)o.SalarioEncargos);
            if (o.TotalEmpreiteiros > 0) sPie.Points.AddXY("Empreiteiros", (double)o.TotalEmpreiteiros);
            if (sPie.Points.Count == 0) sPie.Points.AddXY("Sem Gastos", 1);
            chartCustosObra.Series.Add(sPie);

            var sPrev = new Series("Previsto") { ChartType = SeriesChartType.Bar, Color = Color.FromArgb(148, 163, 184), IsValueShownAsLabel = true, LabelFormat = "N0" };
            var sReal = new Series("Realizado") { ChartType = SeriesChartType.Bar, Color = Color.FromArgb(30, 64, 175), IsValueShownAsLabel = true, LabelFormat = "N0" };
            sPrev.Points.AddXY("Metragem (m²)", (double)o.Previsao);
            sReal.Points.AddXY("Metragem (m²)", (double)o.MetragemFinal);
            sPrev.Points.AddXY("Consumo (kg)", (double)o.PrevisaoKg);
            sReal.Points.AddXY("Consumo (kg)", (double)o.ConsumoMat);
            chartFisicoObra.Series.Add(sPrev);
            chartFisicoObra.Series.Add(sReal);
        }

        // ==================== 8. RELATÓRIOS RDLC & EXPORTAÇÃO ====================
        private void BtnImprimirDetalhado_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null) return;
            RelatorioFechamentoHelper.AbrirFechamentoDetalhado(this, _atual);
        }

        private void BtnImprimirConsumo_Click(object sender, EventArgs e)
        {
            if (_atual?.Resumo == null) return;
            RelatorioFechamentoHelper.AbrirConsumoObra(this, _atual);
        }

        private void BtnRelProdutividade_Click(object sender, EventArgs e)
        {
            string filtro = $"Posição: {cboPesqPosicao.SelectedItem} | Filtro: {(string.IsNullOrWhiteSpace(txtPesqObra.Text) ? "Todas" : txtPesqObra.Text)}";
            RelatorioFechamentoHelper.AbrirResumoProdutividade(this, filtro, _obras);
        }

        private void BtnRelFinanceiro_Click(object sender, EventArgs e)
        {
            string filtro = $"Posição: {cboPesqPosicao.SelectedItem} | Filtro: {(string.IsNullOrWhiteSpace(txtPesqObra.Text) ? "Todas" : txtPesqObra.Text)}";
            RelatorioFechamentoHelper.AbrirResumoFinanceiro(this, filtro, _obras);
        }

        private void BtnExportarObras_Click(object sender, EventArgs e) => ExportarGridCsv(dgvObras, "fechamento_obras.csv");

        private void ExportarGridCsv(DataGridView dgv, string nomePadrao)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Não há registros na grade para exportar.", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var sfd = new SaveFileDialog { Filter = "CSV (Excel)|*.csv", FileName = nomePadrao })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                var cols = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(";", cols.Select(c => EscaparCsv(c.HeaderText))));
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    sb.AppendLine(string.Join(";", cols.Select(c => EscaparCsv(Convert.ToString(row.Cells[c.Index].FormattedValue ?? string.Empty)))));
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show($"Arquivo exportado com sucesso:\n{sfd.FileName}", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string EscaparCsv(string s)
        {
            s = (s ?? string.Empty).Replace("\"", "\"\"");
            return $"\"{s}\"";
        }

        // ==================== 9. EVENTOS GERAIS & HELPERS ====================
        private async void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabMobilizacao && _mobilizacao.Count == 0)
                await CarregarMobilizacaoAsync();
            else if (tabMain.SelectedTab == tabPlanoGlobal && _planoGlobal.Count == 0)
                await PesquisarPlanoGlobalAsync();
            else if (tabMain.SelectedTab == tabGraficos)
            {
                AtualizarGraficoComparativo();
                AtualizarGraficosObra();
            }
        }

        private void FrmFechamentoObra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { Close(); }
            else if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();

        private static void SelecionarCombo(ComboBox cbo, string valor, string padrao)
        {
            string v = string.IsNullOrWhiteSpace(valor) ? padrao : valor.Trim().ToUpperInvariant();
            int idx = cbo.FindStringExact(v);
            cbo.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private static void OcultarTodasColunas(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns) col.Visible = false;
        }

        private static void ShowCol(DataGridView dgv, string prop, string header, int width, string fmt = null, bool right = false, int? displayIndex = null)
        {
            var col = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => string.Equals(c.DataPropertyName, prop, StringComparison.OrdinalIgnoreCase));
            if (col == null) return;
            col.Visible = true;
            col.HeaderText = header;
            col.Width = width;
            if (!string.IsNullOrEmpty(fmt)) col.DefaultCellStyle.Format = fmt;
            if (right) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (displayIndex.HasValue && displayIndex.Value < dgv.Columns.Count) col.DisplayIndex = displayIndex.Value;
        }
    }
}
