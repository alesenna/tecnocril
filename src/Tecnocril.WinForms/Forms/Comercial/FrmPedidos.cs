using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.Services.Validation;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Comercial
{
    public partial class FrmPedidos : Form
    {
        private readonly PedidoRepository _repo;
        private readonly SequenciadorRepository _seqRepo;
        private readonly CondicaoPagamentoRepository _condRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Pedido> _lista = new List<Pedido>();
        private int _indiceAtual = -1;
        private Pedido _atual;
        private List<PedidoItem> _itensAtuais = new List<PedidoItem>();
        private List<CondicaoPagamento> _condicoes = new List<CondicaoPagamento>();
        private bool _emEdicao;

        public FrmPedidos()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new PedidoRepository(factory);
            _seqRepo = new SequenciadorRepository(factory);
            _condRepo = new CondicaoPagamentoRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCgc, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            DefinirModoEdicao(false);
        }

        private async void FrmPedidos_Load(object sender, EventArgs e)
        {
            await CarregarCondicoesAsync();
            await PesquisarAsync();
            tabMain.SelectedTab = tabLocalizar;
        }

        private async Task CarregarCondicoesAsync()
        {
            try
            {
                _condicoes = await _condRepo.ListarAsync();
                cmbCondPgto.Items.Clear();
                foreach (var c in _condicoes)
                    cmbCondPgto.Items.Add(c.Descricao);
            }
            catch { }
        }

        private async Task PesquisarAsync(int? selecionarCodigo = null)
        {
            try
            {
                _lista = await _repo.ListarPedidosAsync(
                    txtPesqPropN.Text, txtPesqObra.Text, txtPesqRazao.Text, txtPesqPedidoN.Text,
                    chkIncluirArquivo.Checked, 500);

                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                lblTotalPesquisa.Text = $"{_lista.Count} pedido(s)";

                if (selecionarCodigo.HasValue)
                {
                    int idx = _lista.FindIndex(x => x.Codigo == selecionarCodigo.Value);
                    if (idx >= 0) { await CarregarIndiceAsync(idx); return; }
                }

                if (_lista.Count > 0)
                    await CarregarIndiceAsync(0);
                else
                {
                    _indiceAtual = -1;
                    _atual = null;
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao localizar pedidos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CarregarIndiceAsync(int idx)
        {
            if (idx < 0 || idx >= _lista.Count) return;
            _indiceAtual = idx;
            var rec = await _repo.ObterPorIdAsync(_lista[idx].Codigo) ?? _lista[idx];
            await ExibirPedidoAsync(rec);
        }

        private async Task ExibirPedidoAsync(Pedido p)
        {
            _atual = p;
            txtCliente.Text = p.RazaoSocial;
            txtCgc.Text = DocumentoValidator.FormatarCpfOuCnpj(p.Cgc);
            errorProvider.SetError(txtCgc, string.Empty);
            txtPedidoN.Text = p.PedidoN.HasValue ? p.PedidoN.Value.ToString() : string.Empty;
            UiHelpers.SetOptionalDate(dtpDataEmissao, p.DataEmiPedido);
            txtCep.Text = DocumentoValidator.FormatarCep(p.Cep);
            txtObra.Text = p.Obra;
            txtFechado.Text = p.Fechado;
            txtPropN.Text = p.PropN;
            txtVendedor.Text = p.Vendedor;
            txtTranspor.Text = p.Transpor;
            txtPlaca.Text = p.PlacaTranspN;
            UiHelpers.SetOptionalDate(dtpDataSaida, p.DataSaidaPed);
            cmbCondPgto.Text = p.DescCond;
            txtObsPedido.Text = UiHelpers.LimparRtf(p.ObsPedido);

            _itensAtuais = p.Codigo > 0 ? await _repo.ListarItensAsync(p.Codigo) : new List<PedidoItem>();
            foreach (var it in _itensAtuais) it.RecalcularPedidoKgr();
            BindItensGrid();

            txtTotalBruto.Text = p.ValorBrutoKgr.ToString("N2");
            txtTotalLiquido.Text = p.ValorLiquidoKgr.ToString("N2");
            CalcularIcms();
        }

        private void LimparCampos()
        {
            _atual = null;
            _itensAtuais = new List<PedidoItem>();
            txtCliente.Clear(); txtCgc.Clear(); txtPedidoN.Clear(); txtCep.Clear(); txtObra.Clear();
            txtFechado.Clear(); txtPropN.Clear(); txtVendedor.Clear(); txtTranspor.Clear(); txtPlaca.Clear();
            cmbCondPgto.Text = string.Empty; txtObsPedido.Clear();
            txtTotalBruto.Text = "0,00"; txtTotalLiquido.Text = "0,00"; txtValorIcms.Text = "R$ 0,00";
            UiHelpers.SetOptionalDate(dtpDataEmissao, null);
            UiHelpers.SetOptionalDate(dtpDataSaida, null);
            BindItensGrid();
        }

        private void BindItensGrid()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itensAtuais);
            dgvItens.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn col in dgvItens.Columns)
            {
                bool editavel = col.DataPropertyName == "UnidPedido"
                             || col.DataPropertyName == "TotalKilos"
                             || col.DataPropertyName == "Material"
                             || col.DataPropertyName == "Cor"
                             || col.DataPropertyName == "KgrM2"
                             || col.DataPropertyName == "ValorUniKilo";
                col.ReadOnly = !_emEdicao || !editavel;
            }
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;

            btnAlterar.Enabled = btnAnterior.Enabled = btnProximo.Enabled = !editando;
            btnConfirma.Enabled = btnCancelar.Enabled = editando;

            txtPedidoN.ReadOnly = !editando;
            btnGerarNumPed.Enabled = editando;
            dtpDataEmissao.Enabled = editando;
            txtCep.ReadOnly = !editando;
            btnBuscarCep.Enabled = editando;
            txtCgc.ReadOnly = !editando;
            txtTranspor.ReadOnly = !editando;
            txtPlaca.ReadOnly = !editando;
            dtpDataSaida.Enabled = editando;
            cmbCondPgto.Enabled = editando;
            txtObsPedido.ReadOnly = !editando;
            btnCalcKgr.Enabled = btnGerarTotais.Enabled = btnIncluirDependentes.Enabled = editando;

            dgvItens.ReadOnly = !editando;
            foreach (DataGridViewColumn col in dgvItens.Columns)
            {
                bool editavel = col.DataPropertyName == "UnidPedido"
                             || col.DataPropertyName == "TotalKilos"
                             || col.DataPropertyName == "Material"
                             || col.DataPropertyName == "Cor"
                             || col.DataPropertyName == "KgrM2"
                             || col.DataPropertyName == "ValorUniKilo";
                col.ReadOnly = !_emEdicao || !editavel;
            }
        }

        // --- Navegação e Edição ---
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indiceAtual > 0) await CarregarIndiceAsync(_indiceAtual - 1); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indiceAtual + 1 < _lista.Count) await CarregarIndiceAsync(_indiceAtual + 1); }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione um pedido na aba Localizar para alterar.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tabMain.SelectedTab = tabConfirmacao;
            DefinirModoEdicao(true);
            if (!dtpDataEmissao.Checked) UiHelpers.SetOptionalDate(dtpDataEmissao, DateTime.Today);
            txtPedidoN.Focus();
        }

        private async void BtnGerarNumPed_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null)
            {
                MessageBox.Show("Você precisa clicar em Alterar antes de gerar o número do pedido.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool semNf = string.Equals((_atual.Fechado ?? string.Empty).Trim(), "AS", StringComparison.OrdinalIgnoreCase);
                string chave = semNf ? "codpedidosn" : "codpedido";
                long novoNum = await _seqRepo.ProximoValorAsync(chave, "tabcodigos.DB", semNf ? "Pedido Sem NF" : "Pedido Com NF");
                txtPedidoN.Text = novoNum.ToString();
                if (!dtpDataEmissao.Checked) UiHelpers.SetOptionalDate(dtpDataEmissao, DateTime.Today);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar número do pedido: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCalcKgr_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            dgvItens.EndEdit();
            foreach (var it in _itensAtuais)
            {
                if (it.Metros > 0 && it.KgrM2 > 0)
                    it.TotalKilos = Math.Round(it.Metros * it.KgrM2, 4, MidpointRounding.AwayFromZero);
                it.RecalcularPedidoKgr();
            }
            dgvItens.Refresh();
            GerarTotais();
        }

        private void BtnGerarTotais_Click(object sender, EventArgs e) => GerarTotais();

        private void GerarTotais()
        {
            dgvItens.EndEdit();
            decimal bruto = 0m, liq = 0m;
            foreach (var it in _itensAtuais)
            {
                it.RecalcularPedidoKgr();
                bruto += it.TotalProd;
                liq += it.ValorLiqPro;
            }
            txtTotalBruto.Text = bruto.ToString("N2");
            txtTotalLiquido.Text = liq.ToString("N2");
            if (_atual != null)
            {
                _atual.ValorBrutoKgr = bruto;
                _atual.ValorLiquidoKgr = liq;
                _atual.ValorLiquido = liq;
            }
            dgvItens.Refresh();
            CalcularIcms();
        }

        private void BtnCalcIcms_Click(object sender, EventArgs e) => CalcularIcms();

        private void CalcularIcms()
        {
            string pctStr = (txtIcmsPct.Text ?? "18").Replace("%", "").Trim();
            if (!decimal.TryParse(pctStr, out decimal pct)) pct = 18m;
            decimal liq = decimal.TryParse(txtTotalLiquido.Text, out decimal l) ? l : 0m;
            decimal vIcms = Math.Round(liq * (pct / 100m), 2, MidpointRounding.AwayFromZero);
            txtValorIcms.Text = $"R$ {vIcms:N2}";
        }

        private async void BtnIncluirDependentes_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;
            try
            {
                dgvItens.EndEdit();
                var novos = await _repo.MontarProdutosDependentesAsync(_itensAtuais);
                if (novos.Count == 0)
                {
                    MessageBox.Show("Nenhum produto dependente (MATERIALJUNTO) cadastrado para os itens deste pedido.", "Produtos Dependentes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                foreach (var n in novos) n.RecalcularPedidoKgr();
                _itensAtuais.AddRange(novos);
                BindItensGrid();
                GerarTotais();
                MessageBox.Show($"{novos.Count} produto(s) dependente(s) incluído(s).", "Produtos Dependentes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao incluir dependentes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvItens_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvItens.Rows[e.RowIndex].DataBoundItem is PedidoItem it)
            {
                it.RecalcularPedidoKgr();
                GerarTotais();
            }
        }

        private async void BtnConfirma_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;

            string docDig = DocumentoValidator.SomenteDigitos(txtCgc.Text);
            if (docDig.Length > 0 && !DocumentoValidator.ValidarCpfOuCnpj(docDig))
            {
                MessageBox.Show("O CPF/CNPJ informado é inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCgc.Focus();
                return;
            }

            btnConfirma.Enabled = false;
            try
            {
                GerarTotais();
                _atual.PedidoN = int.TryParse(txtPedidoN.Text.Trim(), out int pedN) ? pedN : (int?)null;
                _atual.DataEmiPedido = UiHelpers.GetOptionalDate(dtpDataEmissao);
                _atual.DataSaidaPed = UiHelpers.GetOptionalDate(dtpDataSaida);
                _atual.Cep = DocumentoValidator.FormatarCep(txtCep.Text);
                _atual.Cgc = docDig.Length > 0 ? DocumentoValidator.FormatarCpfOuCnpj(docDig) : string.Empty;
                _atual.Transpor = txtTranspor.Text.Trim();
                _atual.PlacaTranspN = txtPlaca.Text.Trim().ToUpperInvariant();
                _atual.DescCond = cmbCondPgto.Text.Trim();
                var condSel = _condicoes.FirstOrDefault(x => string.Equals(x.Descricao, _atual.DescCond, StringComparison.OrdinalIgnoreCase));
                _atual.CondPgto = condSel != null ? (decimal)condSel.CodCondPag : _atual.CondPgto;
                _atual.ObsPedido = txtObsPedido.Text;

                int id = await _repo.SalvarAsync(_atual, _itensAtuais, inicializarKilosRestESyncFornecimento: true);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "PEDIDO_CONFIRMADO", $"Ped {_atual.PedidoN} / Prop {_atual.PropN} (Cód {id})");

                DefinirModoEdicao(false);
                MessageBox.Show("Pedido confirmado com sucesso! Saldos de transferência e vínculo de produtividade atualizados.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao confirmar pedido: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_emEdicao) btnConfirma.Enabled = true;
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_indiceAtual >= 0 && _indiceAtual < _lista.Count)
                await CarregarIndiceAsync(_indiceAtual);
            else
                LimparCampos();
        }

        // --- CEP ---
        private async void BtnBuscarCep_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            var tmpEnd = new TextBox(); var tmpBairro = new TextBox(); var tmpCidade = new TextBox(); var tmpUf = new TextBox();
            await UiHelpers.BuscarCepApiAsync(this, txtCep, tmpEnd, tmpBairro, tmpCidade, tmpUf, txtTranspor, false);
            string montado = string.Join(" - ", new[] { tmpEnd.Text, tmpBairro.Text, tmpCidade.Text, tmpUf.Text }.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(montado))
                txtObra.Text = montado;
        }

        // --- Pesquisa ---
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();

        private async void FiltroPesq_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await PesquisarAsync();
                dgvPesquisa.Focus();
            }
        }

        private async void AbrirDaPesquisaAsync()
        {
            if (dgvPesquisa.CurrentRow?.DataBoundItem is Pedido p)
            {
                int idx = _lista.FindIndex(x => x.Codigo == p.Codigo);
                if (idx >= 0) await CarregarIndiceAsync(idx);
                else await ExibirPedidoAsync(await _repo.ObterPorIdAsync(p.Codigo) ?? p);
                tabMain.SelectedTab = tabConfirmacao;
            }
        }

        private void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AbrirDaPesquisaAsync(); }
        private void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AbrirDaPesquisaAsync(); } }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione um Pedido para imprimir.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioComercialHelper.AbrirPedidoEmissao(
                this,
                _atual,
                _itensAtuais,
                rbPedConsumoProprio.Checked,
                rbVendaMercantil.Checked,
                txtIcmsPct.Text,
                txtValorIcms.Text);
        }

        private void FrmPedidos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_emEdicao)
                    MessageBox.Show("Confirme ou cancele a edição antes de sair.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    Close();
            }
        }

        private void FrmPedidos_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Confirme ou cancele a edição antes de fechar.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
