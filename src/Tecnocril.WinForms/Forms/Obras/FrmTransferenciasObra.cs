using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Forms.Comercial;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmTransferenciasObra : Form
    {
        private readonly TransferenciaObraRepository _repo;
        private readonly PedidoRepository _pedRepo;
        private readonly ProdutoRepository _prodRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Pedido> _relacaoPedidos = new List<Pedido>();
        private Pedido _pedidoSel;
        private List<PedidoItem> _itensPedidoSel = new List<PedidoItem>();
        private List<TransferenciaObra> _transfsPedidoSel = new List<TransferenciaObra>();
        private TransferenciaObra _transfAtual;
        private List<TransferenciaObra> _pesqTransfs = new List<TransferenciaObra>();
        private Dictionary<int, Produto> _prodsCache = new Dictionary<int, Produto>();

        public FrmTransferenciasObra()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new TransferenciaObraRepository(factory);
            _pedRepo = new PedidoRepository(factory);
            _prodRepo = new ProdutoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmTransferenciasObra_Load(object sender, EventArgs e)
        {
            try
            {
                var ps = await _prodRepo.ListarAsync();
                _prodsCache = ps.ToDictionary(x => x.CodigoMat, x => x);
            }
            catch { }

            await CarregarRelacaoPedidosAsync();
            await PesquisarTransferenciasAsync();
        }

        private string ObterPosicaoFiltro()
        {
            if (rbPosP.Checked) return "P";
            if (rbPosF.Checked) return "F";
            if (rbPosE.Checked) return "E";
            if (rbPosM.Checked) return "M";
            if (rbPosO.Checked) return "O";
            return "TODOS";
        }

        private string ObterTituloPosicao()
        {
            if (rbPosP.Checked) return "RELAÇÃO DE PEDIDOS PENDENTES";
            if (rbPosF.Checked) return "RELAÇÃO DE PEDIDOS EM FABRICAÇÃO";
            if (rbPosE.Checked) return "RELAÇÃO DE PEDIDOS ENTREGUES";
            if (rbPosM.Checked) return "RELAÇÃO DE PEDIDOS MORTOS";
            if (rbPosO.Checked) return "RELAÇÃO DE PEDIDOS PRONTOS";
            return "RELAÇÃO DE TODOS OS PEDIDOS";
        }

        private async Task CarregarRelacaoPedidosAsync()
        {
            try
            {
                DateTime? de = dtpRelDe.Checked ? dtpRelDe.Value.Date : (DateTime?)null;
                DateTime? ate = dtpRelAte.Checked ? dtpRelAte.Value.Date : (DateTime?)null;
                _relacaoPedidos = await _repo.ListarRelacaoPedidosAsync(
                    ObterPosicaoFiltro(), txtRelPedN.Text, txtRelPropN.Text, txtRelObra.Text, txtRelCliente.Text,
                    de, ate, chkRelArquivo.Checked, 500);
                UiHelpers.BindSortableGrid(dgvRelPedidos, _relacaoPedidos);
                lblRelTotal.Text = $"{_relacaoPedidos.Count} pedido(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar relação de pedidos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvRelPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRelPedidos.CurrentRow?.DataBoundItem is Pedido p)
            {
                _pedidoSel = p;
                await CarregarDetalhesPedidoAsync(p.Codigo);
            }
        }

        private async Task CarregarDetalhesPedidoAsync(int codPedido)
        {
            try
            {
                _itensPedidoSel = await _pedRepo.ListarItensAsync(codPedido);
                UiHelpers.BindSortableGrid(dgvPedidoOrig, _itensPedidoSel);
                UiHelpers.BindSortableGrid(dgvMatOs, _itensPedidoSel);

                var ofItens = await _repo.ListarProdutosOfPorPedidoAsync(codPedido);
                UiHelpers.BindSortableGrid(dgvProdOf, ofItens);

                await CarregarTransfsDoPedidoAsync();
            }
            catch { }
        }

        private async Task CarregarTransfsDoPedidoAsync()
        {
            if (_pedidoSel == null) return;
            string tipo = rbTrSaida.Checked ? "S" : rbTrDevol.Checked ? "D" : "TODOS";
            _transfsPedidoSel = await _repo.ListarPorPedidoAsync(_pedidoSel.Codigo, tipo);
            UiHelpers.BindSortableGrid(dgvTransfsPedido, _transfsPedidoSel);
        }

        private async void FiltroPos_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked) await CarregarRelacaoPedidosAsync();
        }

        private async void BtnRelPesquisar_Click(object sender, EventArgs e) => await CarregarRelacaoPedidosAsync();
        private async void RelFiltro_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await CarregarRelacaoPedidosAsync(); } }
        private async void FiltroTrTipo_CheckedChanged(object sender, EventArgs e) { if (((RadioButton)sender).Checked) await CarregarTransfsDoPedidoAsync(); }

        private async void AlterarPosicaoManualAsync(string novaPos)
        {
            if (_pedidoSel == null) return;
            try
            {
                await _repo.AtualizarPosicaoPedidoAsync(_pedidoSel.Codigo, novaPos);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "PEDIDO_POSICAO_MANUAL", $"Ped {_pedidoSel.PedidoN} (Cód {_pedidoSel.Codigo}) -> {novaPos}");
                await CarregarRelacaoPedidosAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao mudar posição: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSetP_Click(object sender, EventArgs e) => AlterarPosicaoManualAsync("P");
        private void BtnSetF_Click(object sender, EventArgs e) => AlterarPosicaoManualAsync("F");
        private void BtnSetE_Click(object sender, EventArgs e) => AlterarPosicaoManualAsync("E");
        private void BtnSetM_Click(object sender, EventArgs e) => AlterarPosicaoManualAsync("M");
        private void BtnSetO_Click(object sender, EventArgs e) => AlterarPosicaoManualAsync("O");

        private void BtnTransferirPedido_Click(object sender, EventArgs e)
        {
            if (_pedidoSel == null)
            {
                MessageBox.Show("Selecione um pedido na relação.", "Transferência", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            IniciarNovaTransferencia(_pedidoSel, false);
            tabMain.SelectedTab = tabDocTransf;
        }

        // --- Aba 2: Documentos de Transferência ---
        private void IniciarNovaTransferencia(Pedido ped, bool manterCabecalhoAnterior)
        {
            var prev = _transfAtual;
            _transfAtual = new TransferenciaObra
            {
                Data = manterCabecalhoAnterior && prev?.Data != null ? prev.Data : DateTime.Today,
                CodProposta = ped?.Codigo ?? prev?.CodProposta,
                PedidoNu = ped?.PedidoN ?? prev?.PedidoNu,
                PropN = ped?.PropN ?? prev?.PropN ?? string.Empty,
                Obra = ped?.Obra ?? prev?.Obra ?? string.Empty,
                Apilido = ped?.Apilido ?? prev?.Apilido ?? string.Empty,
                Tipo = manterCabecalhoAnterior && prev != null ? prev.Tipo : "S",
                Veiculo = manterCabecalhoAnterior && prev != null ? prev.Veiculo : string.Empty,
                Responsavel = manterCabecalhoAnterior && prev != null ? prev.Responsavel : string.Empty
            };
            ExibirTransferencia(_transfAtual);
            if (manterCabecalhoAnterior) dgvMatOs.Focus();
            else numEntregue.Focus();
        }

        private void ExibirTransferencia(TransferenciaObra t)
        {
            _transfAtual = t;
            txtTrCodigo.Text = t.Codigo > 0 ? t.Codigo.ToString() : "(novo)";
            UiHelpers.SetOptionalDate(dtpTrData, t.Data ?? DateTime.Today);
            txtTrPedidoN.Text = t.PedidoNu?.ToString() ?? string.Empty;
            txtTrPropN.Text = t.PropN;
            txtTrObra.Text = t.Obra;
            txtTrMatNome.Text = t.NomeMaterial;
            txtTrCorNome.Text = t.NomeCor;
            numEntregue.Value = Math.Min(numEntregue.Maximum, Math.Max(0, t.QudeMatEntregue));
            numDevolvido.Value = Math.Min(numDevolvido.Maximum, Math.Max(0, t.QudeMatDevol));
            cmbTrTipo.SelectedItem = string.Equals(t.Tipo, "D", StringComparison.OrdinalIgnoreCase) ? "D" : "S";
            txtTrVeiculo.Text = t.Veiculo;
            txtTrResponsavel.Text = t.Responsavel;
        }

        private void BtnNovaTransf_Click(object sender, EventArgs e) => IniciarNovaTransferencia(_pedidoSel, false);
        private void BtnMesmaTransf_Click(object sender, EventArgs e) => IniciarNovaTransferencia(_pedidoSel, true);

        private void DgvMatOs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SelecionarMaterialDaOs();
        }

        private void DgvMatOs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SelecionarMaterialDaOs(); }
        }

        private void SelecionarMaterialDaOs()
        {
            if (_transfAtual == null || !(dgvMatOs.CurrentRow?.DataBoundItem is PedidoItem it)) return;
            int? codMat = it.CodProd;
            if (it.CodProd.HasValue && _prodsCache.TryGetValue(it.CodProd.Value, out var pr) && pr.CodFormulacao.HasValue && pr.CodFormulacao.Value > 0)
                codMat = pr.CodFormulacao.Value;

            _transfAtual.CodMaterial = codMat;
            _transfAtual.NomeMaterial = it.Material;
            _transfAtual.NomeCor = it.Cor;
            if (int.TryParse(it.CodCor, out int cc)) _transfAtual.CodCor = cc;

            txtTrMatNome.Text = _transfAtual.NomeMaterial;
            txtTrCorNome.Text = _transfAtual.NomeCor;
            numEntregue.Focus();
        }

        private void BtnOutrosMateriais_Click(object sender, EventArgs e)
        {
            if (_transfAtual == null) IniciarNovaTransferencia(_pedidoSel, false);
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    if (!p.CodFormulacao.HasValue || p.CodFormulacao.Value <= 0)
                    {
                        MessageBox.Show("Atenção: este material não possui Código de Formulação cadastrado; será gravado usando o Código do Produto.", "Material", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _transfAtual.CodMaterial = p.CodigoMat;
                    }
                    else
                    {
                        _transfAtual.CodMaterial = p.CodFormulacao.Value;
                    }
                    _transfAtual.NomeMaterial = p.Material;
                    _transfAtual.NomeCor = p.Cor;
                    txtTrMatNome.Text = p.Material;
                    txtTrCorNome.Text = p.Cor;
                }
            }
        }

        private void BtnMudarCor_Click(object sender, EventArgs e)
        {
            if (_transfAtual == null) return;
            using (var dlg = new FrmPesqCorDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.CorSelecionada != null)
                {
                    _transfAtual.CodCor = dlg.CorSelecionada.CodCor;
                    _transfAtual.NomeCor = dlg.CorSelecionada.Nome;
                    txtTrCorNome.Text = _transfAtual.NomeCor;
                }
            }
        }

        private void NumEntregue_Leave(object sender, EventArgs e)
        {
            if (numEntregue.Value > 0) cmbTrTipo.SelectedItem = "S";
        }

        private void NumDevolvido_Leave(object sender, EventArgs e)
        {
            if (numDevolvido.Value > 0) cmbTrTipo.SelectedItem = "D";
        }

        private async void BtnSalvarTransf_Click(object sender, EventArgs e)
        {
            if (_transfAtual == null) return;
            if (numEntregue.Value <= 0 && numDevolvido.Value <= 0)
            {
                MessageBox.Show("Informe a quantidade entregue (saída) ou devolvida.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!_transfAtual.CodMaterial.HasValue)
            {
                MessageBox.Show("Selecione o material da OS (duplo clique na lista) ou use 'Outros Materiais'.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _transfAtual.Data = UiHelpers.GetOptionalDate(dtpTrData) ?? DateTime.Today;
                _transfAtual.PedidoNu = int.TryParse(txtTrPedidoN.Text.Trim(), out int pn) ? pn : (int?)null;
                _transfAtual.PropN = txtTrPropN.Text.Trim();
                _transfAtual.Obra = txtTrObra.Text.Trim();
                _transfAtual.QudeMatEntregue = numEntregue.Value;
                _transfAtual.QudeMatDevol = numDevolvido.Value;
                _transfAtual.Tipo = cmbTrTipo.SelectedItem?.ToString() ?? (numDevolvido.Value > 0 ? "D" : "S");
                _transfAtual.Veiculo = txtTrVeiculo.Text.Trim();
                _transfAtual.Responsavel = txtTrResponsavel.Text.Trim();

                _transfAtual.Codigo = await _repo.SalvarAsync(_transfAtual);
                txtTrCodigo.Text = _transfAtual.Codigo.ToString();
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "TRANSFERENCIA_SALVA", $"Cód {_transfAtual.Codigo} | Ped {_transfAtual.PedidoNu} | {_transfAtual.NomeMaterial}");

                MessageBox.Show("Transferência salva com sucesso! Use 'Mesma Transferência' para lançar outro material no mesmo carregamento.", "Transferência", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarTransfsDoPedidoAsync();
                await PesquisarTransferenciasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar transferência: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnExcluirTransf_Click(object sender, EventArgs e)
        {
            if (_transfAtual == null || _transfAtual.Codigo <= 0) return;
            if (MessageBox.Show($"Excluir lançamento de transferência Cód. {_transfAtual.Codigo}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_transfAtual.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "TRANSFERENCIA_EXCLUIDA", $"Cód {_transfAtual.Codigo}");
                IniciarNovaTransferencia(_pedidoSel, false);
                await CarregarTransfsDoPedidoAsync();
                await PesquisarTransferenciasAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // --- Aba 3: Pesquisa de Transferências ---
        private async Task PesquisarTransferenciasAsync()
        {
            try
            {
                DateTime? dt = dtpPesqData.Checked ? dtpPesqData.Value.Date : (DateTime?)null;
                _pesqTransfs = await _repo.PesquisarAsync(
                    txtPesqPropN.Text, txtPesqPedN.Text, txtPesqObra.Text, txtPesqApilido.Text,
                    dt, chkPesqArquivo.Checked, 500);
                UiHelpers.BindSortableGrid(dgvPesqTransfs, _pesqTransfs);
                lblPesqTotal.Text = $"{_pesqTransfs.Count} lançamento(s) | Entregue: {_pesqTransfs.Sum(x => x.QudeMatEntregue):N2} kg | Devolvido: {_pesqTransfs.Sum(x => x.QudeMatDevol):N2} kg";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar transferências: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnPesqFiltrar_Click(object sender, EventArgs e) => await PesquisarTransferenciasAsync();
        private async void PesqFiltro_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarTransferenciasAsync(); } }

        private async void BtnPesqLimpar_Click(object sender, EventArgs e)
        {
            txtPesqPropN.Clear(); txtPesqPedN.Clear(); txtPesqObra.Clear(); txtPesqApilido.Clear();
            dtpPesqData.Checked = false; chkPesqArquivo.Checked = false;
            await PesquisarTransferenciasAsync();
        }

        private async void DgvPesqTransfs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPesqTransfs.CurrentRow?.DataBoundItem is TransferenciaObra t)
            {
                ExibirTransferencia(t);
                if (t.CodProposta.HasValue && t.CodProposta.Value > 0)
                {
                    _pedidoSel = await _pedRepo.ObterPorIdAsync(t.CodProposta.Value);
                    await CarregarDetalhesPedidoAsync(t.CodProposta.Value);
                }
                tabMain.SelectedTab = tabDocTransf;
            }
        }

        // --- Relatórios RDLC ---
        private async void BtnImpDocTransf_Click(object sender, EventArgs e)
        {
            var refTransf = _transfAtual ?? (dgvPesqTransfs.CurrentRow?.DataBoundItem as TransferenciaObra);
            if (refTransf == null || !refTransf.CodProposta.HasValue)
            {
                MessageBox.Show("Selecione ou salve uma transferência vinculada a um pedido para imprimir o documento.", "Documento de Transferência", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var ped = _pedidoSel ?? await _pedRepo.ObterPorIdAsync(refTransf.CodProposta.Value);
            var lancs = await _repo.ListarPorPedidoEDataAsync(refTransf.CodProposta.Value, refTransf.Data);
            if (lancs.Count == 0) lancs = new List<TransferenciaObra> { refTransf };
            RelatorioObrasHelper.AbrirDocumentoTransferencia(this, ped, lancs, refTransf.Data);
        }

        private void BtnImpBranco_Click(object sender, EventArgs e) => RelatorioObrasHelper.AbrirTransferenciaEmBranco(this);

        private async void BtnImpResumoObra_Click(object sender, EventArgs e)
        {
            if (_pedidoSel == null)
            {
                MessageBox.Show("Selecione um pedido na aba Relação de Pedidos.", "Resumo de Materiais", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool detalhado = MessageBox.Show("Deseja incluir a listagem detalhada de cada saída/devolução no relatório?", "Resumo de Materiais Transferidos", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            string tipo = rbTrSaida.Checked ? "S" : rbTrDevol.Checked ? "D" : "TODOS";
            var resumo = await _repo.ListarResumoPorPedidoAsync(_pedidoSel.Codigo, tipo);
            var det = await _repo.ListarPorPedidoAsync(_pedidoSel.Codigo, tipo);
            RelatorioObrasHelper.AbrirResumoTransferenciasObra(this, _pedidoSel, _itensPedidoSel, resumo, det, detalhado);
        }

        private async void BtnImpPedidosPrev_Click(object sender, EventArgs e)
        {
            if (_relacaoPedidos.Count == 0) return;
            var linhas = new List<PedidoPrevistoRow>();
            foreach (var p in _relacaoPedidos.Take(100))
            {
                var itens = await _pedRepo.ListarItensAsync(p.Codigo);
                if (itens.Count == 0)
                {
                    linhas.Add(new PedidoPrevistoRow
                    {
                        Posicao = p.PosiDep, TipoVenda = p.ConsFinal ? "V" : "O",
                        DataPedido = p.DataEmiPedido?.ToString("dd/MM/yyyy") ?? string.Empty,
                        PedidoN = p.PedidoN?.ToString() ?? string.Empty, PropN = p.PropN, Cliente = p.RazaoSocial, Obra = p.Obra
                    });
                }
                else
                {
                    foreach (var it in itens)
                    {
                        linhas.Add(new PedidoPrevistoRow
                        {
                            Posicao = p.PosiDep, TipoVenda = p.ConsFinal ? "V" : "O",
                            DataPedido = p.DataEmiPedido?.ToString("dd/MM/yyyy") ?? string.Empty,
                            PedidoN = p.PedidoN?.ToString() ?? string.Empty, PropN = p.PropN, Cliente = p.RazaoSocial, Obra = p.Obra,
                            Material = it.Material, Cor = it.Cor, Metros = it.Metros, TotalKilos = it.TotalKilos
                        });
                    }
                }
            }
            RelatorioObrasHelper.AbrirRelacaoPedidosPrevistos(this, ObterTituloPosicao(), linhas);
        }

        private void FrmTransferenciasObra_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); }
        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
