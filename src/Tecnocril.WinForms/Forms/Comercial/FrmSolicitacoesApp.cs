using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Comercial
{
    public partial class FrmSolicitacoesApp : Form
    {
        private readonly AppClienteObraRepository _repo;
        private readonly VendedorRepository _vendRepo;
        private readonly UsuarioRepository _userRepo;

        private List<AppClienteObraRow> _lista = new List<AppClienteObraRow>();
        private List<Vendedor> _vendedores = new List<Vendedor>();
        private AppCalculoObraResult _calcAtual;

        public FrmSolicitacoesApp()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new AppClienteObraRepository(factory);
            _vendRepo = new VendedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmSolicitacoesApp_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            try
            {
                _vendedores = await _vendRepo.ListarAsync();
                cboVendedor.DisplayMember = nameof(Vendedor.NomeCompleto);
                cboVendedor.ValueMember = nameof(Vendedor.CodVendedor);
                cboVendedor.DataSource = _vendedores;
            }
            catch { }

            await CarregarListaAsync();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarListaAsync();

        private async Task CarregarListaAsync(int? selecionarId = null)
        {
            try
            {
                string st = cboStatus.SelectedItem?.ToString() ?? "TODAS";
                _lista = await _repo.ListarSolicitacoesAsync(st, txtBusca.Text);
                UiHelpers.BindSortableGrid(dgvSolicitacoes, _lista);
                OcultarTodas(dgvSolicitacoes);
                int i = 0;
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.Codigo), "Cód.", 52, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.Status), "Status", 124, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.ClienteNome), "Cliente", 190, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.ClienteTelefone), "WhatsApp / Tel.", 120, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.TituloObra), "Obra", 220, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.Cidade), "Cidade", 130, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.TotalM2), "Total m²", 86, "N2", true, i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.ValorOrcadoVenda), "Venda Orç. (R$)", 110, "N2", true, i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.PropNGerada), "Proposta", 90, displayIndex: i++);
                ShowCol(dgvSolicitacoes, nameof(AppClienteObraRow.EnviadaEm), "Enviada em", 120, "dd/MM/yy HH:mm", false, i++);

                if (selecionarId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvSolicitacoes.Rows)
                    {
                        if (r.DataBoundItem is AppClienteObraRow o && o.Codigo == selecionarId.Value)
                        {
                            r.Selected = true;
                            dgvSolicitacoes.CurrentCell = r.Cells[0];
                            break;
                        }
                    }
                }

                if (_lista.Count > 0)
                    await RecalcularSelecionadaAsync();
                else
                    LimparDetalhe();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar medições do App: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvSolicitacoes_SelectionChanged(object sender, EventArgs e) => await RecalcularSelecionadaAsync();
        private async void BtnRecalcular_Click(object sender, EventArgs e) => await RecalcularSelecionadaAsync();

        private async Task RecalcularSelecionadaAsync()
        {
            var sel = dgvSolicitacoes.CurrentRow?.DataBoundItem as AppClienteObraRow;
            if (sel == null) { LimparDetalhe(); return; }

            try
            {
                _calcAtual = await _repo.CalcularCustoPorFormulacaoAsync(
                    sel.Codigo,
                    numDiaria.Value,
                    numEncargos.Value,
                    numExtras.Value,
                    numMargem.Value);

                if (_calcAtual == null) { LimparDetalhe(); return; }
                ExibirCalculo(_calcAtual);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao calcular custo por formulação: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExibirCalculo(AppCalculoObraResult c)
        {
            lblKpiM2.Text = $"ÁREA / PESO\n{c.TotalM2:N1} m²\n{c.TotalKg:N0} kg";
            lblKpiCustoMp.Text = $"CUSTO MP (FORM.)\n{c.CustoTotalMp:C2}\n{c.MateriasPrimas.Count} insumo(s)";
            lblKpiCustoTotal.Text = $"CUSTO TOTAL OBRA\n{c.CustoTotalObra:C2}\n{c.TotalDiasHomem:N1} dias-H";
            lblKpiVendaTabela.Text = $"VENDA (TABELA)\n{c.VendaPorTabela:C2}";
            lblKpiVendaMargem.Text = $"VENDA (MARGEM {numMargem.Value:N0}%)\n{c.VendaSugeridaMargem:C2}";

            decimal vendaRef = chkUsarMargem.Checked ? c.VendaSugeridaMargem : c.VendaPorTabela;
            decimal lucroRef = Math.Round(vendaRef - c.CustoTotalObra, 2);
            decimal margemRef = vendaRef > 0 ? Math.Round((lucroRef * 100m) / vendaRef, 1) : 0m;
            lblKpiLucro.Text = $"LUCRO ESTIMADO\n{lucroRef:C2}\n({margemRef:N1}%)";
            lblKpiLucro.BackColor = lucroRef < 0 ? Color.FromArgb(153, 27, 27)
                : (margemRef >= 20m ? Color.FromArgb(22, 101, 52) : Color.FromArgb(180, 83, 9));

            bool jaGerou = string.Equals(c.Obra.Status, "PROPOSTA_GERADA", StringComparison.OrdinalIgnoreCase);
            btnGerarProposta.Enabled = !jaGerou && c.ProdutosCusto.Count > 0;
            btnGerarProposta.Text = jaGerou ? $"Proposta Gerada\n({c.Obra.PropNGerada})" : "Gerar Proposta Oficial";

            // Grid 1: Produtos & Formulação
            UiHelpers.BindSortableGrid(dgvProdutosCusto, c.ProdutosCusto);
            OcultarTodas(dgvProdutosCusto);
            int i = 0;
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.Material), "Produto", 180, displayIndex: i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.TotalM2), "Medido", 80, "N2", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.KgrM2), "kg/m²", 64, "N2", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.KgNecessarios), "Kg Nec.", 80, "N2", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.NomeFormulacao), "Formulação", 175, displayIndex: i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.CustoKgFormulacao), "Custo/kg", 78, "N2", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.CustoTotalMp), "Custo MP (R$)", 96, "N2", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.DiasHomemEstimados), "Dias-H", 64, "N1", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.PrecoVendaM2), "Preço/m²", 78, "N2", true, i++);
            ShowCol(dgvProdutosCusto, nameof(AppCustoProdutoRow.ValorVendaTabela), "Venda (R$)", 96, "N2", true, i++);

            // Grid 2: Matérias-Primas explodidas
            UiHelpers.BindSortableGrid(dgvMateriasPrimas, c.MateriasPrimas);
            OcultarTodas(dgvMateriasPrimas);
            i = 0;
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.CodMateriaPrima), "Cód.", 58, displayIndex: i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.NomeMateriaPrima), "Matéria-Prima (Formulação)", 240, displayIndex: i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.Unidade), "Un.", 46, displayIndex: i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.QtdeNecessaria), "Qtde Nec.", 96, "N4", true, i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.CustoUnitario), "Custo Unit.", 86, "N2", true, i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.CustoTotal), "Custo Total (R$)", 106, "N2", true, i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.EstoqueAtual), "Estoque Atual", 96, "N2", true, i++);
            ShowCol(dgvMateriasPrimas, nameof(AppCustoMateriaPrimaRow.SituacaoEstoque), "Situação Estoque", 130, displayIndex: i++);

            // Grid 3: Memorial lançado pelo cliente
            UiHelpers.BindSortableGrid(dgvMemorial, c.ItensMedidos);
            OcultarTodas(dgvMemorial);
            i = 0;
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.Local), "Local Medido", 150, displayIndex: i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.NomeProduto), "Produto", 180, displayIndex: i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.Faixa), "Fx", 36, displayIndex: i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.Comp), "Comp", 70, "N2", true, i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.Altura), "Altura", 70, "N2", true, i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.X), "X", 55, "N2", true, i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.TotalM2), "Total m²", 88, "N4", true, i++);
            ShowCol(dgvMemorial, nameof(AppClienteObraItemRow.Obs), "Observação", 180, displayIndex: i++);
        }

        private void LimparDetalhe()
        {
            _calcAtual = null;
            lblKpiM2.Text = "ÁREA / PESO\n—";
            lblKpiCustoMp.Text = "CUSTO MP (FORM.)\n—";
            lblKpiCustoTotal.Text = "CUSTO TOTAL OBRA\n—";
            lblKpiVendaTabela.Text = "VENDA (TABELA)\n—";
            lblKpiVendaMargem.Text = "VENDA (MARGEM)\n—";
            lblKpiLucro.Text = "LUCRO ESTIMADO\n—";
            btnGerarProposta.Enabled = false;
            dgvProdutosCusto.DataSource = null;
            dgvMateriasPrimas.DataSource = null;
            dgvMemorial.DataSource = null;
        }

        private async void BtnMarcarOrcada_Click(object sender, EventArgs e)
        {
            if (_calcAtual?.Obra == null) return;
            decimal venda = chkUsarMargem.Checked ? _calcAtual.VendaSugeridaMargem : _calcAtual.VendaPorTabela;
            await _repo.SalvarAnaliseOrcamentoAsync(_calcAtual.Obra.Codigo, "ORCADA", venda, _calcAtual.CustoTotalMp);
            await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "APP_OBRA_ORCADA", $"Solicitação #{_calcAtual.Obra.Codigo} orçada: Custo MP {_calcAtual.CustoTotalMp:N2} | Venda {venda:N2}");
            MessageBox.Show("Análise salva! O cliente já visualiza o status 'Orçamento Calculado' no App Android.", "Orçamento Salvo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CarregarListaAsync(_calcAtual.Obra.Codigo);
        }

        private async void BtnGerarProposta_Click(object sender, EventArgs e)
        {
            if (_calcAtual?.Obra == null) return;
            var vend = cboVendedor.SelectedItem as Vendedor;
            decimal venda = chkUsarMargem.Checked ? _calcAtual.VendaSugeridaMargem : _calcAtual.VendaPorTabela;

            if (MessageBox.Show(
                $"Gerar Proposta Oficial no ERP para '{_calcAtual.Obra.ClienteNome}' — Obra '{_calcAtual.Obra.TituloObra}'?\n\n" +
                $"Área total: {_calcAtual.TotalM2:N2} m²\n" +
                $"Custo estimado MP/Formulação: {_calcAtual.CustoTotalMp:C2}\n" +
                $"Valor estimado da Proposta: {venda:C2}",
                "Gerar Proposta Oficial",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var res = await _repo.GerarPropostaOficialAsync(
                    _calcAtual,
                    vend?.NomeCompleto ?? string.Empty,
                    vend?.CodVendedor,
                    chkUsarMargem.Checked,
                    SessaoAtual.Login);

                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "APP_PROPOSTA_GERADA",
                    $"Solicitação #{_calcAtual.Obra.Codigo} -> Proposta {res.PropN} (Cód {res.CodProposta})");

                MessageBox.Show(
                    $"Proposta Nº {res.PropN} gerada com sucesso no sistema!\n\n" +
                    "O cliente já vê o número da Proposta no aplicativo Android e você pode abrir/imprimir em Comercial → Proposta [F1].",
                    "Proposta Gerada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await CarregarListaAsync(_calcAtual.Obra.Codigo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar proposta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void OcultarTodas(DataGridView dgv)
        {
            foreach (DataGridViewColumn c in dgv.Columns) c.Visible = false;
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
