using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.Services.Validation;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmFaturamento : Form
    {
        private readonly PedidoRepository _pedRepo;
        private readonly FaturamentoRepository _fatRepo;
        private readonly MedicaoRepository _medRepo;
        private readonly CondicaoPagamentoRepository _condRepo;
        private readonly ClienteRepository _cliRepo;
        private readonly UsuarioRepository _userRepo;

        private Pedido _pedidoAtual;
        private List<PedidoItem> _itensPedido = new List<PedidoItem>();
        private List<Faturamento> _faturas = new List<Faturamento>();
        private int _fatIdx = -1;
        private Faturamento _fatAtual;
        private List<FaturamentoItem> _fatItens = new List<FaturamentoItem>();
        private List<DuplicataReceber> _duplicatas = new List<DuplicataReceber>();
        private List<CondicaoPagamento> _condicoes = new List<CondicaoPagamento>();
        private bool _emEdicao;

        public FrmFaturamento()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _pedRepo = new PedidoRepository(factory);
            _fatRepo = new FaturamentoRepository(factory);
            _medRepo = new MedicaoRepository(factory);
            _condRepo = new CondicaoPagamentoRepository(factory);
            _cliRepo = new ClienteRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCnpjFat, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCepFat);
            DefinirModoEdicao(false);
        }

        private async void FrmFaturamento_Load(object sender, EventArgs e)
        {
            await CarregarCondicoesAsync();
            await PesquisarPedidosAsync();
        }

        private async Task CarregarCondicoesAsync()
        {
            try
            {
                _condicoes = await _condRepo.ListarAsync();
                cmbCondPgto.Items.Clear();
                foreach (var c in _condicoes) cmbCondPgto.Items.Add(c.Descricao);
            }
            catch { }
        }

        private async Task PesquisarPedidosAsync()
        {
            try
            {
                var lista = await _pedRepo.ListarOrdensServicoAsync(
                    txtPesqPropN.Text, txtPesqObra.Text, txtPesqRazao.Text, "",
                    chkIncluirArquivo.Checked, 500);
                UiHelpers.BindSortableGrid(dgvPedidos, lista);
                if (lista.Count == 0)
                    UiHelpers.BindSortableGrid(dgvProdPedido, Array.Empty<PedidoItem>());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar pedidos/propostas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow?.DataBoundItem is Pedido p)
            {
                _pedidoAtual = p;
                lblPedidoTopo.Text = $"Proposta: {p.PropN} | Pedido: {p.PedidoN} | {p.RazaoSocial}";
                try
                {
                    _itensPedido = await _pedRepo.ListarItensAsync(p.Codigo);
                    UiHelpers.BindSortableGrid(dgvProdPedido, _itensPedido);
                    await CarregarFaturasDoPedidoAsync(p.Codigo);
                }
                catch { }
            }
        }

        private async Task CarregarFaturasDoPedidoAsync(int codProposta, int? selecionarCodigo = null)
        {
            _faturas = await _fatRepo.ListarPorPropostaAsync(codProposta);
            if (_faturas.Count == 0)
            {
                _fatIdx = -1;
                _fatAtual = null;
                LimparCamposFatura();
                return;
            }
            int idx = selecionarCodigo.HasValue ? _faturas.FindIndex(x => x.Codigo == selecionarCodigo.Value) : 0;
            _fatIdx = idx >= 0 ? idx : 0;
            await ExibirFaturaAsync(_faturas[_fatIdx]);
        }

        private async Task ExibirFaturaAsync(Faturamento f)
        {
            _fatAtual = f;
            lblFatContagem.Text = _faturas.Count > 0 ? $"Fatura {_fatIdx + 1} de {_faturas.Count}" : "Nova Fatura";
            txtCodFatN.Text = f.CodFatN;
            txtFatNum.Text = f.FatNum.ToString();
            UiHelpers.SetOptionalDate(dtpDataFat, f.DataFaturamento);
            txtPraca.Text = string.IsNullOrWhiteSpace(f.Local) ? "O MESMO" : f.Local;
            txtMedicaoN.Text = f.MedicaoN.HasValue ? f.MedicaoN.Value.ToString("N0") : string.Empty;
            txtMedicaoCod.Text = f.MedicaoCod.HasValue ? f.MedicaoCod.Value.ToString("N0") : string.Empty;
            txtVendedorFat.Text = f.Vendedor;

            txtRazaoFat.Text = f.RazaoFat;
            txtEndFat.Text = f.EndFat;
            txtCidFat.Text = f.CidFat;
            txtCepFat.Text = DocumentoValidator.FormatarCep(f.CepFat);
            txtEstFat.Text = f.EstFat;
            txtInscFat.Text = f.InscFat;
            txtCnpjFat.Text = DocumentoValidator.FormatarCpfOuCnpj(f.CnpjFat);
            errorProvider.SetError(txtCnpjFat, string.Empty);

            cmbCondPgto.Text = f.DescCondPgto;

            numDesc1.Value = Clamp(numDesc1, f.Desc1); txtDescDesc1.Text = f.DescDesc1;
            numDesc2.Value = Clamp(numDesc2, f.Desc2); txtDescDesc2.Text = f.DescDesc2;
            numDesc3.Value = Clamp(numDesc3, f.Desc3); txtDescDesc3.Text = f.DescDesc3;
            numDesc4.Value = Clamp(numDesc4, f.Desc4); txtDescDesc4.Text = f.DescDesc4;
            numDesc5.Value = Clamp(numDesc5, f.Desc5); txtDescDesc5.Text = f.DescDesc5;
            numDesc6.Value = Clamp(numDesc6, f.Desc6); txtDescDesc6.Text = f.DescDesc6;

            numAcres1.Value = Clamp(numAcres1, f.Acres1); txtDescAcres1.Text = f.DescAcres1;
            numAcres2.Value = Clamp(numAcres2, f.Acres2); txtDescAcres2.Text = f.DescAcres2;
            numAcres3.Value = Clamp(numAcres3, f.Acres3); txtDescAcres3.Text = f.DescAcres3;
            numAcres4.Value = Clamp(numAcres4, f.Acres4); txtDescAcres4.Text = f.DescAcres4;

            txtDescServ.Text = f.DescServ;
            txtObsFat.Text = f.ObsFat;
            txtObsDesc1.Text = f.ObsDesc1;
            txtObsDesc2.Text = f.ObsDesc2;
            txtObsDesc3.Text = f.ObsDesc3;
            txtObsDesc4.Text = f.DescDesc4;
            txtObsDesc5.Text = f.DescDesc5;
            txtObsDesc6.Text = f.DescDesc6;

            _fatItens = !string.IsNullOrWhiteSpace(f.CodFatN) ? await _fatRepo.ListarItensAsync(f.CodFatN) : new List<FaturamentoItem>();
            BindItensFatura();

            numTotalBruto.Value = Clamp(numTotalBruto, f.TotalBruto);
            AtualizarResumoTotais();

            _duplicatas = !string.IsNullOrWhiteSpace(f.CodFatN) ? await _fatRepo.ListarDuplicatasPorFaturaAsync(f.CodFatN) : new List<DuplicataReceber>();
            BindDuplicatas();

            // Resumo na Aba 3
            lblDupResumo.Text = $"Fatura: {f.CodFatN} | Prop.: {_pedidoAtual?.PropN} | Cliente: {f.RazaoFat} | Líquido: R$ {f.TotalLiquido:N2}";
            txtPracaDup.Text = string.IsNullOrWhiteSpace(f.Local) ? "O MESMO" : f.Local;
        }

        private void LimparCamposFatura()
        {
            _fatItens = new List<FaturamentoItem>();
            _duplicatas = new List<DuplicataReceber>();
            lblFatContagem.Text = "Sem faturas para esta obra";
            txtCodFatN.Clear(); txtFatNum.Clear(); txtPraca.Text = "O MESMO"; txtMedicaoN.Clear(); txtMedicaoCod.Clear(); txtVendedorFat.Clear();
            txtRazaoFat.Clear(); txtEndFat.Clear(); txtCidFat.Clear(); txtCepFat.Clear(); txtEstFat.Clear(); txtInscFat.Clear(); txtCnpjFat.Clear();
            cmbCondPgto.Text = string.Empty;
            numDesc1.Value = numDesc2.Value = numDesc3.Value = numDesc4.Value = numDesc5.Value = numDesc6.Value = 0;
            txtDescDesc1.Clear(); txtDescDesc2.Clear(); txtDescDesc3.Clear(); txtDescDesc4.Clear(); txtDescDesc5.Clear(); txtDescDesc6.Clear();
            numAcres1.Value = numAcres2.Value = numAcres3.Value = numAcres4.Value = 0;
            txtDescAcres1.Clear(); txtDescAcres2.Clear(); txtDescAcres3.Clear(); txtDescAcres4.Clear();
            numTotalBruto.Value = 0; txtTotalAcres.Text = "0,00"; txtTotalDesc.Text = "0,00"; txtTotalLiq.Text = "0,00";
            txtDescServ.Clear(); txtObsFat.Clear();
            txtObsDesc1.Clear(); txtObsDesc2.Clear(); txtObsDesc3.Clear(); txtObsDesc4.Clear(); txtObsDesc5.Clear(); txtObsDesc6.Clear();
            lblDupResumo.Text = string.Empty;
            UiHelpers.SetOptionalDate(dtpDataFat, null);
            BindItensFatura();
            BindDuplicatas();
        }

        private static decimal Clamp(NumericUpDown n, decimal v) => Math.Min(n.Maximum, Math.Max(n.Minimum, v));

        private void BindItensFatura()
        {
            UiHelpers.BindSortableGrid(dgvFatItens, _fatItens);
            dgvFatItens.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn c in dgvFatItens.Columns)
            {
                bool ed = c.DataPropertyName == "Qtde" || c.DataPropertyName == "Unid" || c.DataPropertyName == "DescProd" || c.DataPropertyName == "Unitario";
                c.ReadOnly = !_emEdicao || !ed;
            }
        }

        private void BindDuplicatas()
        {
            UiHelpers.BindSortableGrid(dgvDuplicatas, _duplicatas);
            foreach (DataGridViewColumn c in dgvDuplicatas.Columns)
            {
                bool ed = c.DataPropertyName == "DupNumero" || c.DataPropertyName == "Vencimento" || c.DataPropertyName == "Valor" || c.DataPropertyName == "Local" || c.DataPropertyName == "DataPgto" || c.DataPropertyName == "Posicao" || c.DataPropertyName == "Obs";
                c.ReadOnly = !ed;
            }
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;

            btnGerarFatInicial.Enabled = btnProxFat.Enabled = btnAlterar.Enabled = btnExcluirFat.Enabled = !editando;
            btnFatAnterior.Enabled = btnFatProxima.Enabled = btnMudarNFat.Enabled = !editando;
            btnConfirma.Enabled = btnCancelar.Enabled = btnSalvarObs.Enabled = editando;

            txtCodFatN.ReadOnly = !editando || (_fatAtual != null && _fatAtual.Codigo > 0 && _fatItens.Count > 0);
            dtpDataFat.Enabled = editando;
            txtPraca.ReadOnly = !editando;
            txtRazaoFat.ReadOnly = txtEndFat.ReadOnly = txtCidFat.ReadOnly = txtCepFat.ReadOnly = txtEstFat.ReadOnly = txtInscFat.ReadOnly = txtCnpjFat.ReadOnly = !editando;
            btnBuscarCep.Enabled = editando;
            cmbCondPgto.Enabled = editando;

            btnIncMedicao.Enabled = btnIncPedido.Enabled = btnExcItemFat.Enabled = btnCalcSeguridade.Enabled = btnCalcBruto.Enabled = btnAplicarDescPct.Enabled = btnReajUnit.Enabled = editando;
            numTotalBruto.Enabled = editando;

            numDesc1.Enabled = numDesc2.Enabled = numDesc3.Enabled = numDesc4.Enabled = numDesc5.Enabled = numDesc6.Enabled = editando;
            txtDescDesc1.ReadOnly = txtDescDesc2.ReadOnly = txtDescDesc3.ReadOnly = txtDescDesc4.ReadOnly = txtDescDesc5.ReadOnly = txtDescDesc6.ReadOnly = !editando;
            numAcres1.Enabled = numAcres2.Enabled = numAcres3.Enabled = numAcres4.Enabled = editando;
            txtDescAcres1.ReadOnly = txtDescAcres2.ReadOnly = txtDescAcres3.ReadOnly = txtDescAcres4.ReadOnly = !editando;

            txtDescServ.ReadOnly = txtObsFat.ReadOnly = !editando;
            btnTextoPadraoServ.Enabled = editando;
            txtObsDesc1.ReadOnly = txtObsDesc2.ReadOnly = txtObsDesc3.ReadOnly = txtObsDesc4.ReadOnly = txtObsDesc5.ReadOnly = txtObsDesc6.ReadOnly = !editando;

            BindItensFatura();
        }

        private void AtualizarResumoTotais()
        {
            decimal bruto = numTotalBruto.Value;
            decimal acres = numAcres1.Value + numAcres2.Value + numAcres3.Value + numAcres4.Value;
            decimal desc = numDesc1.Value + numDesc2.Value + numDesc3.Value + numDesc4.Value + numDesc5.Value + numDesc6.Value;
            decimal liq = Math.Round(bruto + acres - desc, 2, MidpointRounding.AwayFromZero);

            txtTotalAcres.Text = acres.ToString("N2");
            txtTotalDesc.Text = desc.ToString("N2");
            txtTotalLiq.Text = liq.ToString("N2");
        }

        private void ValorTotais_ValueChanged(object sender, EventArgs e) => AtualizarResumoTotais();

        // --- Gerar Fatura Inicial / Próxima Fatura ---
        private async void BtnGerarFatInicial_Click(object sender, EventArgs e)
        {
            if (_pedidoAtual == null) { MessageBox.Show("Selecione uma obra/proposta na aba Pedidos e Propostas.", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (_faturas.Count > 0) { MessageBox.Show("Esta proposta já possui fatura inicial. Use 'Incluir Próx. Fat.'.", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            await IniciarNovaFaturaAsync(1, $"{_pedidoAtual.Codigo}_A");
        }

        private async void BtnProxFat_Click(object sender, EventArgs e)
        {
            if (_pedidoAtual == null) return;
            if (_faturas.Count == 0) { MessageBox.Show("Gere a Fatura Inicial primeiro.", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int proxNum = _faturas.Max(x => x.FatNum) + 1;
            string sufixo = proxNum <= 26 ? ((char)('A' + proxNum - 1)).ToString() : proxNum.ToString();
            await IniciarNovaFaturaAsync(proxNum, $"{_pedidoAtual.Codigo}_{sufixo}");
        }

        private async Task IniciarNovaFaturaAsync(int fatNum, string codFatSugerido)
        {
            var f = new Faturamento
            {
                CodProposta = _pedidoAtual.Codigo,
                CodCliente = _pedidoAtual.CodCliente,
                FatNum = fatNum,
                CodFatN = codFatSugerido.Length > 15 ? codFatSugerido.Substring(0, 15) : codFatSugerido,
                DataFaturamento = DateTime.Today,
                Local = "O MESMO",
                PropN = _pedidoAtual.PropN,
                Obra = _pedidoAtual.Obra,
                Vendedor = _pedidoAtual.Vendedor,
                CodVendedor = _pedidoAtual.CodVendedor
            };

            if (MessageBox.Show("Os dados do sacado para faturamento serão os mesmos do cliente da proposta?", "Dados de Faturamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                f.RazaoFat = _pedidoAtual.RazaoSocial;
                f.EndFat = _pedidoAtual.Endereco;
                f.CepFat = _pedidoAtual.Cep;
                f.CnpjFat = _pedidoAtual.Cgc;
                f.InscFat = _pedidoAtual.Insc;
                if (_pedidoAtual.CodCliente.HasValue)
                {
                    try
                    {
                        var cli = await _cliRepo.ObterPorIdAsync(_pedidoAtual.CodCliente.Value);
                        if (cli != null)
                        {
                            f.CidFat = cli.Cidade;
                            f.EstFat = cli.Estado;
                            if (string.IsNullOrWhiteSpace(f.EndFat)) f.EndFat = cli.Endereco;
                        }
                    }
                    catch { }
                }
            }

            _fatItens = new List<FaturamentoItem>();
            _duplicatas = new List<DuplicataReceber>();
            await ExibirFaturaAsync(f);
            tabMain.SelectedTab = tabFaturamento;
            DefinirModoEdicao(true);
            txtCodFatN.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_fatAtual == null || _fatAtual.Codigo <= 0) { MessageBox.Show("Selecione uma fatura para alterar.", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DefinirModoEdicao(true);
        }

        private async void BtnFatAnterior_Click(object sender, EventArgs e) { if (_fatIdx > 0) await ExibirFaturaAsync(_faturas[--_fatIdx]); }
        private async void BtnFatProxima_Click(object sender, EventArgs e) { if (_fatIdx + 1 < _faturas.Count) await ExibirFaturaAsync(_faturas[++_fatIdx]); }

        // --- Incluir de Medição (60% / 40%) e Incluir do Pedido ---
        private async void BtnIncMedicao_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _pedidoAtual == null || _fatAtual == null) return;
            if (string.IsNullOrWhiteSpace(txtCodFatN.Text))
            {
                MessageBox.Show("Informe o Nº da Fatura antes de incluir itens.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodFatN.Focus();
                return;
            }

            var medicoes = await _medRepo.ListarPorPropostaAsync(_pedidoAtual.Codigo);
            if (medicoes.Count == 0)
            {
                MessageBox.Show("Não há medições cadastradas para esta obra.", "Incluir de Medição", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new Form { Text = "Selecionar Medição para Faturar", Size = new Size(760, 480), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false })
            {
                var dgvM = new DataGridView { Location = new Point(12, 12), Size = new Size(720, 150), ReadOnly = true, RowHeadersVisible = false, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
                dgvM.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { DataPropertyName = "MedNumero", HeaderText = "Med. Nº", FillWeight = 15F },
                    new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 18F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                    new DataGridViewTextBoxColumn { DataPropertyName = "FatParFinal", HeaderText = "Tipo", FillWeight = 12F },
                    new DataGridViewTextBoxColumn { DataPropertyName = "Faturada", HeaderText = "Status", FillWeight = 25F },
                    new DataGridViewTextBoxColumn { DataPropertyName = "QuantM2Total", HeaderText = "Total m²", FillWeight = 30F, DefaultCellStyle = { Format = "N2" } }
                });
                var dgvR = new DataGridView { Location = new Point(12, 174), Size = new Size(720, 210), ReadOnly = true, RowHeadersVisible = false, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
                dgvR.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { DataPropertyName = "QuantM2", HeaderText = "Quant m²", FillWeight = 15F, DefaultCellStyle = { Format = "N2" } },
                    new DataGridViewTextBoxColumn { DataPropertyName = "Uni", HeaderText = "Uni", FillWeight = 8F },
                    new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 45F },
                    new DataGridViewTextBoxColumn { DataPropertyName = "ValorProd", HeaderText = "Preço Base", FillWeight = 16F, DefaultCellStyle = { Format = "N2" } },
                    new DataGridViewTextBoxColumn { DataPropertyName = "Acumulado", HeaderText = "Acumulado", FillWeight = 16F, DefaultCellStyle = { Format = "N2" } }
                });
                var btnOk = new Button { Text = "Faturar Todos Itens da Medição", Location = new Point(400, 396), Size = new Size(220, 34), DialogResult = DialogResult.OK };
                var btnCan = new Button { Text = "Cancelar", Location = new Point(628, 396), Size = new Size(104, 34), DialogResult = DialogResult.Cancel };
                List<MedicaoResumo> resAtuais = new List<MedicaoResumo>();

                dgvM.SelectionChanged += async (s2, e2) =>
                {
                    if (dgvM.CurrentRow?.DataBoundItem is Medicao ms)
                    {
                        resAtuais = await _medRepo.ListarResumosAsync(ms.Codigo);
                        UiHelpers.BindSortableGrid(dgvR, resAtuais);
                    }
                };
                dlg.Controls.AddRange(new Control[] { dgvM, dgvR, btnOk, btnCan });
                UiHelpers.BindSortableGrid(dgvM, medicoes);

                if (dlg.ShowDialog(this) == DialogResult.OK && dgvM.CurrentRow?.DataBoundItem is Medicao medSel && resAtuais.Count > 0)
                {
                    decimal fator = _fatAtual.FatNum == 1 ? 0.60m : 0.40m;
                    foreach (var r in resAtuais)
                    {
                        var it = new FaturamentoItem
                        {
                            CodFat = txtCodFatN.Text.Trim(),
                            CodProposta = _pedidoAtual.Codigo,
                            CodProd = r.CodProd,
                            DescProd = r.Descricao,
                            Qtde = r.QuantM2,
                            Unid = string.IsNullOrWhiteSpace(r.Uni) ? "m²" : r.Uni,
                            Unitario = Math.Round(r.ValorProd * fator, 2, MidpointRounding.AwayFromZero)
                        };
                        it.Recalcular();
                        _fatItens.Add(it);
                    }
                    txtMedicaoN.Text = medSel.MedNumero?.ToString() ?? string.Empty;
                    txtMedicaoCod.Text = medSel.Codigo.ToString();
                    BindItensFatura();
                    RecalcularBrutoDosItens();
                }
            }
        }

        private void BtnIncPedido_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _pedidoAtual == null || _fatAtual == null) return;
            if (_itensPedido.Count == 0)
            {
                MessageBox.Show("Este pedido não possui itens cadastrados.", "Incluir do Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal fator = _fatAtual.FatNum == 1 ? 0.60m : 0.40m;
            foreach (var p in _itensPedido)
            {
                var it = new FaturamentoItem
                {
                    CodFat = txtCodFatN.Text.Trim(),
                    CodProposta = _pedidoAtual.Codigo,
                    CodProd = p.CodProd,
                    DescProd = p.Material,
                    Qtde = p.Metros,
                    Unid = string.IsNullOrWhiteSpace(p.Unid) ? "m²" : p.Unid,
                    Unitario = Math.Round(p.Preco * fator, 2, MidpointRounding.AwayFromZero)
                };
                it.Recalcular();
                _fatItens.Add(it);
            }
            BindItensFatura();
            RecalcularBrutoDosItens();
        }

        private void BtnExcItemFat_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvFatItens.CurrentRow?.DataBoundItem is FaturamentoItem it)) return;
            _fatItens.Remove(it);
            BindItensFatura();
            RecalcularBrutoDosItens();
        }

        private void DgvFatItens_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvFatItens.Rows[e.RowIndex].DataBoundItem is FaturamentoItem it) it.Recalcular();
            RecalcularBrutoDosItens();
            dgvFatItens.Refresh();
        }

        private void BtnCalcBruto_Click(object sender, EventArgs e) => RecalcularBrutoDosItens();

        private void RecalcularBrutoDosItens()
        {
            decimal soma = 0m;
            foreach (var it in _fatItens) { it.Recalcular(); soma += it.Total; }
            numTotalBruto.Value = Clamp(numTotalBruto, soma);
            AtualizarResumoTotais();
        }

        private void BtnCalcSeguridade_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            decimal seg = Math.Round((numTotalBruto.Value * 0.50m) * 0.11m, 2, MidpointRounding.AwayFromZero);
            numDesc1.Value = Clamp(numDesc1, seg);
            if (string.IsNullOrWhiteSpace(txtDescDesc1.Text))
                txtDescDesc1.Text = "Retenção INSS 11% s/ 50% Bruto";
            AtualizarResumoTotais();
        }

        private void BtnAplicarDescPct_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            if (_fatItens.Count > 0) RecalcularBrutoDosItens();
            decimal bruto = numTotalBruto.Value;
            AplicarPct(txtPct1, numDesc1, bruto);
            AplicarPct(txtPct2, numDesc2, bruto);
            AplicarPct(txtPct3, numDesc3, bruto);
            AplicarPct(txtPct4, numDesc4, bruto);
            AplicarPct(txtPct5, numDesc5, bruto);
            AplicarPct(txtPct6, numDesc6, bruto);
            AtualizarResumoTotais();
        }

        private static void AplicarPct(TextBox txtPct, NumericUpDown numAlvo, decimal bruto)
        {
            if (decimal.TryParse((txtPct.Text ?? string.Empty).Replace("%", "").Trim(), out decimal pct) && pct > 0)
                numAlvo.Value = Clamp(numAlvo, Math.Round(bruto * (pct / 100m), 2, MidpointRounding.AwayFromZero));
        }

        private void BtnReajUnit_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _fatItens.Count == 0) return;
            if (!decimal.TryParse((txtReajPct.Text ?? string.Empty).Replace("%", "").Trim(), out decimal pct)) return;
            foreach (var it in _fatItens)
            {
                it.Unitario = Math.Round(it.Unitario * (1m + pct / 100m), 2, MidpointRounding.AwayFromZero);
                it.Recalcular();
            }
            dgvFatItens.Refresh();
            RecalcularBrutoDosItens();
        }

        // --- Salvar / Cancelar / Excluir / Mudar Nº Fatura ---
        private async void BtnConfirma_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _fatAtual == null || _pedidoAtual == null) return;
            string codFatN = txtCodFatN.Text.Trim();
            if (string.IsNullOrWhiteSpace(codFatN))
            {
                MessageBox.Show("Informe o Número da Fatura (Fatura Nº).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodFatN.Focus();
                return;
            }
            string docDig = DocumentoValidator.SomenteDigitos(txtCnpjFat.Text);
            if (docDig.Length > 0 && !DocumentoValidator.ValidarCpfOuCnpj(docDig))
            {
                MessageBox.Show("O CPF/CNPJ de faturamento informado é inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCnpjFat.Focus();
                return;
            }
            if (await _fatRepo.ExisteCodFatNAsync(codFatN, _fatAtual.Codigo))
            {
                MessageBox.Show($"Já existe uma fatura com o número '{codFatN}'. Informe outro número.", "Duplicidade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodFatN.Focus();
                return;
            }

            btnConfirma.Enabled = false;
            try
            {
                dgvFatItens.EndEdit();
                _fatAtual.CodFatN = codFatN;
                _fatAtual.DataFaturamento = UiHelpers.GetOptionalDate(dtpDataFat) ?? DateTime.Today;
                _fatAtual.Local = txtPraca.Text.Trim();
                _fatAtual.MedicaoN = decimal.TryParse(txtMedicaoN.Text.Trim(), out decimal mn) ? mn : (decimal?)null;
                _fatAtual.MedicaoCod = decimal.TryParse(txtMedicaoCod.Text.Trim(), out decimal mc) ? mc : (decimal?)null;
                _fatAtual.RazaoFat = txtRazaoFat.Text.Trim();
                _fatAtual.EndFat = txtEndFat.Text.Trim();
                _fatAtual.CidFat = txtCidFat.Text.Trim();
                _fatAtual.CepFat = DocumentoValidator.FormatarCep(txtCepFat.Text);
                _fatAtual.EstFat = txtEstFat.Text.Trim().ToUpperInvariant();
                _fatAtual.InscFat = txtInscFat.Text.Trim();
                _fatAtual.CnpjFat = docDig.Length > 0 ? DocumentoValidator.FormatarCpfOuCnpj(docDig) : string.Empty;

                var cond = _condicoes.FirstOrDefault(x => string.Equals(x.Descricao, cmbCondPgto.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                _fatAtual.CodCondFat = cond?.CodCondPag;
                _fatAtual.DescCondPgto = cond?.Descricao ?? cmbCondPgto.Text.Trim();

                _fatAtual.Desc1 = numDesc1.Value; _fatAtual.DescDesc1 = txtDescDesc1.Text.Trim();
                _fatAtual.Desc2 = numDesc2.Value; _fatAtual.DescDesc2 = txtDescDesc2.Text.Trim();
                _fatAtual.Desc3 = numDesc3.Value; _fatAtual.DescDesc3 = txtDescDesc3.Text.Trim();
                _fatAtual.Desc4 = numDesc4.Value; _fatAtual.DescDesc4 = txtDescDesc4.Text.Trim();
                _fatAtual.Desc5 = numDesc5.Value; _fatAtual.DescDesc5 = txtDescDesc5.Text.Trim();
                _fatAtual.Desc6 = numDesc6.Value; _fatAtual.DescDesc6 = txtDescDesc6.Text.Trim();

                _fatAtual.Acres1 = numAcres1.Value; _fatAtual.DescAcres1 = txtDescAcres1.Text.Trim();
                _fatAtual.Acres2 = numAcres2.Value; _fatAtual.DescAcres2 = txtDescAcres2.Text.Trim();
                _fatAtual.Acres3 = numAcres3.Value; _fatAtual.DescAcres3 = txtDescAcres3.Text.Trim();
                _fatAtual.Acres4 = numAcres4.Value; _fatAtual.DescAcres4 = txtDescAcres4.Text.Trim();

                _fatAtual.TotalBruto = numTotalBruto.Value;
                _fatAtual.DescServ = txtDescServ.Text;
                _fatAtual.ObsFat = txtObsFat.Text;
                _fatAtual.ObsDesc1 = txtObsDesc1.Text.Trim();
                _fatAtual.ObsDesc2 = txtObsDesc2.Text.Trim();
                _fatAtual.ObsDesc3 = txtObsDesc3.Text.Trim();
                _fatAtual.Recalcular();

                int id = await _fatRepo.SalvarAsync(_fatAtual, _fatItens);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "FATURAMENTO_SALVO", $"Fat {codFatN} (Prop {_pedidoAtual.PropN}) - Líq R$ {_fatAtual.TotalLiquido:N2}");

                DefinirModoEdicao(false);
                await CarregarFaturasDoPedidoAsync(_pedidoAtual.Codigo, id);
                MessageBox.Show("Faturamento salvo com sucesso!", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar faturamento: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_emEdicao) btnConfirma.Enabled = true;
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_pedidoAtual != null) await CarregarFaturasDoPedidoAsync(_pedidoAtual.Codigo, _fatAtual?.Codigo);
        }

        private async void BtnExcluirFat_Click(object sender, EventArgs e)
        {
            if (_fatAtual == null || _fatAtual.Codigo <= 0 || _pedidoAtual == null) return;
            if (MessageBox.Show($"Confirma a exclusão da Fatura Nº '{_fatAtual.CodFatN}' (incluindo itens e duplicatas)?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                await _fatRepo.ExcluirFaturamentoAsync(_fatAtual.Codigo, _fatAtual.CodFatN, _fatAtual.MedicaoCod);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "FATURAMENTO_EXCLUIDO", $"Fat {_fatAtual.CodFatN}");
                MessageBox.Show("Fatura excluída com sucesso.", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarFaturasDoPedidoAsync(_pedidoAtual.Codigo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir fatura: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnMudarNFat_Click(object sender, EventArgs e)
        {
            if (_fatAtual == null || _fatAtual.Codigo <= 0 || _pedidoAtual == null) return;
            using (var dlg = new Form { Text = "Mudar Número da Fatura", Size = new Size(340, 145), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false })
            {
                var txt = new TextBox { Location = new Point(14, 34), Size = new Size(294, 22), Text = _fatAtual.CodFatN, MaxLength = 15 };
                var ok = new Button { Text = "Mudar", DialogResult = DialogResult.OK, Location = new Point(142, 68), Size = new Size(80, 28) };
                var can = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(228, 68), Size = new Size(80, 28) };
                dlg.Controls.AddRange(new Control[] { new Label { Text = "Digite o novo número da fatura:", AutoSize = true, Location = new Point(14, 14) }, txt, ok, can });
                dlg.AcceptButton = ok;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        await _fatRepo.MudarNumeroFaturaAsync(_fatAtual.Codigo, _fatAtual.CodFatN, txt.Text);
                        await CarregarFaturasDoPedidoAsync(_pedidoAtual.Codigo, _fatAtual.Codigo);
                        MessageBox.Show("Número da fatura alterado com sucesso em itens e duplicatas!", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        // --- CEP Correios no Sacado ---
        private async void BtnBuscarCep_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            var tmpBairro = new TextBox();
            await UiHelpers.BuscarCepApiAsync(this, txtCepFat, txtEndFat, tmpBairro, txtCidFat, txtEstFat, txtCnpjFat, false);
        }

        // --- Duplicatas (Aba 3) ---
        private async void BtnGerarDup_Click(object sender, EventArgs e)
        {
            if (_emEdicao) { MessageBox.Show("Confirme/Salve a fatura antes de gerar as duplicatas.", "Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (_fatAtual == null || _fatAtual.Codigo <= 0) return;

            if (_duplicatas.Count > 0)
            {
                if (MessageBox.Show("Já existem duplicatas para esta fatura. Deseja apagar e gerar novamente?", "Duplicatas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                await _fatRepo.ExcluirDuplicatasAsync(_fatAtual.CodFatN);
            }

            var cond = _condicoes.FirstOrDefault(x => _fatAtual.CodCondFat.HasValue && x.CodCondPag == _fatAtual.CodCondFat.Value)
                    ?? _condicoes.FirstOrDefault(x => string.Equals(x.Descricao, _fatAtual.DescCondPgto, StringComparison.OrdinalIgnoreCase));
            try
            {
                int qtd = await _fatRepo.GerarDuplicatasAsync(_fatAtual, cond, _pedidoAtual?.Fechado);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "FAT_DUPLICATAS_GERADAS", $"Fat {_fatAtual.CodFatN} -> {qtd} parcela(s)");
                _duplicatas = await _fatRepo.ListarDuplicatasPorFaturaAsync(_fatAtual.CodFatN);
                BindDuplicatas();
                MessageBox.Show($"{qtd} duplicata(s) gerada(s) com sucesso!", "Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Gerar Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async void BtnSalvarDup_Click(object sender, EventArgs e)
        {
            if (_duplicatas.Count == 0) return;
            try
            {
                dgvDuplicatas.EndEdit();
                foreach (var d in _duplicatas) await _pedRepo.AtualizarDuplicataAsync(d);
                MessageBox.Show("Duplicatas atualizadas com sucesso.", "Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar duplicatas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnApagarDup_Click(object sender, EventArgs e)
        {
            if (_fatAtual == null || _duplicatas.Count == 0) return;
            if (MessageBox.Show("Deseja apagar todas as duplicatas desta fatura?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await _fatRepo.ExcluirDuplicatasAsync(_fatAtual.CodFatN);
            _duplicatas.Clear();
            BindDuplicatas();
        }

        private void BtnImprimirDup_Click(object sender, EventArgs e)
        {
            if (_fatAtual == null) return;
            bool semNf = string.Equals((_pedidoAtual?.Fechado ?? "AC").Trim(), "AS", StringComparison.OrdinalIgnoreCase);
            if (semNf)
            {
                RelatorioObrasHelper.AbrirReciboFatura(this, _fatAtual, _fatItens);
                return;
            }
            if (_duplicatas.Count == 0)
            {
                MessageBox.Show("Gere as duplicatas antes de imprimir.", "Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioObrasHelper.AbrirDuplicatasFatura(this, _fatAtual, _duplicatas, chkVencLivre.Checked, txtVencLivre.Text, txtPracaDup.Text);
        }

        // --- Aba 4: Observações e Impressão Fatura ---
        private void BtnTextoPadraoServ_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            txtDescServ.Text = $"Nota Fiscal ref. Material e Mão de obra empregados na Obra conf. proposta Nº {_pedidoAtual?.PropN}";
        }

        private void ChkObsDesc_CheckedChanged(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            decimal base50 = Math.Round(numTotalBruto.Value * 0.50m, 2, MidpointRounding.AwayFromZero);
            txtObsDesc1.Text = chkObs1.Checked ? $"Retenção p/ Previdência Social 11% sobre R$ {base50:N2} ........ - R$ {numDesc1.Value:N2}" : string.Empty;
            txtObsDesc2.Text = chkObs2.Checked ? $"{txtDescDesc2.Text} ........ - R$ {numDesc2.Value:N2}".Trim() : string.Empty;
            txtObsDesc3.Text = chkObs3.Checked ? $"{txtDescDesc3.Text} ........ - R$ {numDesc3.Value:N2}".Trim() : string.Empty;
            txtObsDesc4.Text = chkObs4.Checked ? $"{txtDescDesc4.Text} ........ - R$ {numDesc4.Value:N2}".Trim() : string.Empty;
            txtObsDesc5.Text = chkObs5.Checked ? $"{txtDescDesc5.Text} ........ - R$ {numDesc5.Value:N2}".Trim() : string.Empty;
            txtObsDesc6.Text = chkObs6.Checked ? $"{txtDescDesc6.Text} ........ - R$ {numDesc6.Value:N2}".Trim() : string.Empty;
        }

        private void BtnImprimirFatura_Click(object sender, EventArgs e)
        {
            if (_fatAtual == null || _fatAtual.Codigo <= 0)
            {
                MessageBox.Show("Selecione ou salve uma fatura antes de imprimir.", "Fatura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var sb = new StringBuilder();
            foreach (var s in new[] { txtObsDesc1.Text, txtObsDesc2.Text, txtObsDesc3.Text, txtObsDesc4.Text, txtObsDesc5.Text, txtObsDesc6.Text })
                if (!string.IsNullOrWhiteSpace(s)) sb.AppendLine(s.Trim());
            RelatorioObrasHelper.AbrirFaturaMedicao(this, _fatAtual, _fatItens, sb.ToString().TrimEnd(), chkOcultarQdeUnit.Checked);
        }

        // --- Pesquisa ---
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarPedidosAsync();
        private async void Filtro_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarPedidosAsync(); dgvPedidos.Focus(); } }
        private void DgvPedidos_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) tabMain.SelectedTab = tabFaturamento; }
        private void DgvPedidos_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; tabMain.SelectedTab = tabFaturamento; } }

        private void FrmFaturamento_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Confirme ou cancele a edição da fatura antes de fechar.", "Faturamento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
