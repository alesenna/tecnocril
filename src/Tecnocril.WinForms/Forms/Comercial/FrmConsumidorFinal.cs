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
    public partial class FrmConsumidorFinal : Form
    {
        private readonly PedidoRepository _repo;
        private readonly SequenciadorRepository _seqRepo;
        private readonly VendedorRepository _vendRepo;
        private readonly CondicaoPagamentoRepository _condRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Pedido> _lista = new List<Pedido>();
        private int _indiceAtual = -1;
        private Pedido _atual;
        private List<PedidoItem> _itensAtuais = new List<PedidoItem>();
        private List<DuplicataReceber> _duplicatasAtuais = new List<DuplicataReceber>();
        private List<Vendedor> _vendedores = new List<Vendedor>();
        private List<CondicaoPagamento> _condicoes = new List<CondicaoPagamento>();
        private bool _emEdicao;

        public FrmConsumidorFinal()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new PedidoRepository(factory);
            _seqRepo = new SequenciadorRepository(factory);
            _vendRepo = new VendedorRepository(factory);
            _condRepo = new CondicaoPagamentoRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCgc, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            DefinirModoEdicao(false);
        }

        private async void FrmConsumidorFinal_Load(object sender, EventArgs e)
        {
            await CarregarCombosAsync();
            await PesquisarAsync();
            tabMain.SelectedTab = tabLocalizar;
        }

        private async Task CarregarCombosAsync()
        {
            try
            {
                _vendedores = await _vendRepo.ListarAsync();
                cmbVendedor.Items.Clear();
                foreach (var v in _vendedores) cmbVendedor.Items.Add(v.NomeCompleto);

                _condicoes = await _condRepo.ListarAsync();
                cmbCondPgto.Items.Clear();
                foreach (var c in _condicoes) cmbCondPgto.Items.Add(c.Descricao);
            }
            catch { }
        }

        private async Task PesquisarAsync(int? selecionarCodigo = null)
        {
            try
            {
                _lista = await _repo.ListarConsumidorFinalAsync(
                    txtPesqPedidoN.Text, txtPesqObra.Text, txtPesqRazao.Text, txtPesqVendedor.Text,
                    chkIncluirArquivo.Checked, 500);

                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                lblTotalPesquisa.Text = $"{_lista.Count} venda(s) consumidor final";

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
                MessageBox.Show($"Erro ao localizar vendas Consumidor Final: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtCodigo.Text = p.Codigo > 0 ? p.Codigo.ToString() : "(novo)";
            txtPedidoN.Text = p.PedidoN.HasValue ? p.PedidoN.Value.ToString() : string.Empty;
            UiHelpers.SetOptionalDate(dtpDataEmissao, p.DataEmiPedido);
            UiHelpers.SetOptionalDate(dtpDataSaida, p.DataSaidaPed);
            txtObra.Text = p.Obra;
            string cond = string.Equals(p.Condicao, "S", StringComparison.OrdinalIgnoreCase) ? "S" : "C";
            cmbCondicao.SelectedItem = cond;
            txtOrdemCompra.Text = p.NOrdemComp;
            cmbVendedor.Text = p.Vendedor;
            txtCodVendedor.Text = p.CodVendedor.HasValue ? p.CodVendedor.Value.ToString() : string.Empty;
            txtTranspor.Text = p.Transpor;
            txtPlaca.Text = p.PlacaTranspN;

            // Cliente
            txtRazaoSocial.Text = p.RazaoSocial;
            txtCgc.Text = DocumentoValidator.FormatarCpfOuCnpj(p.Cgc);
            errorProvider.SetError(txtCgc, string.Empty);
            txtCodCliente.Text = p.CodCliente.HasValue ? p.CodCliente.Value.ToString() : string.Empty;
            txtInsc.Text = p.Insc;
            txtEmissor.Text = p.Emissor;
            txtCep.Text = DocumentoValidator.FormatarCep(p.Cep);
            txtEndereco.Text = p.Endereco;
            txtTelefone.Text = p.Telefone;
            txtContato.Text = p.Contato;
            txtOutros.Text = p.Outros;

            // Pagamento / Obs
            numValorDinheiro.Value = Math.Min(numValorDinheiro.Maximum, Math.Max(0, p.ValorDinheiro));
            txtTroco.Text = p.Troco.ToString("N2");
            cmbCondPgto.Text = p.DescCond;
            txtObsPedido.Text = UiHelpers.LimparRtf(p.ObsPedido);

            // Itens
            _itensAtuais = p.Codigo > 0 ? await _repo.ListarItensAsync(p.Codigo) : new List<PedidoItem>();
            foreach (var it in _itensAtuais) it.RecalcularConsumidorFinal();
            BindItensGrid();
            AtualizarTotais();

            // Duplicatas
            await CarregarDuplicatasAsync(p.Codigo);
        }

        private async Task CarregarDuplicatasAsync(int codPedido)
        {
            _duplicatasAtuais = codPedido > 0 ? await _repo.ListarDuplicatasPorPedidoAsync(codPedido) : new List<DuplicataReceber>();
            UiHelpers.BindSortableGrid(dgvDuplicatas, _duplicatasAtuais);
            foreach (DataGridViewColumn col in dgvDuplicatas.Columns)
            {
                bool editavel = col.DataPropertyName == "DupNumero"
                             || col.DataPropertyName == "Vencimento"
                             || col.DataPropertyName == "Valor"
                             || col.DataPropertyName == "Local"
                             || col.DataPropertyName == "DataPgto"
                             || col.DataPropertyName == "Posicao"
                             || col.DataPropertyName == "Obs";
                col.ReadOnly = !editavel;
            }
        }

        private void LimparCampos()
        {
            _atual = new Pedido { ConsFinal = true, PosiDep = "P", Condicao = "C", DataEmiPedido = DateTime.Today, DataSaidaPed = DateTime.Today, Emissor = SessaoAtual.Login };
            _itensAtuais = new List<PedidoItem>();
            _duplicatasAtuais = new List<DuplicataReceber>();
            txtCodigo.Text = "(novo)"; txtPedidoN.Clear(); txtObra.Clear(); txtOrdemCompra.Clear();
            cmbCondicao.SelectedItem = "C"; cmbVendedor.Text = string.Empty; txtCodVendedor.Clear();
            txtTranspor.Clear(); txtPlaca.Clear();
            txtRazaoSocial.Clear(); txtCgc.Clear(); txtCodCliente.Clear(); txtInsc.Clear();
            txtEmissor.Text = SessaoAtual.Login; txtCep.Clear(); txtEndereco.Clear();
            txtTelefone.Clear(); txtContato.Clear(); txtOutros.Clear();
            numValorDinheiro.Value = 0; txtTroco.Text = "0,00";
            cmbCondPgto.Text = string.Empty; txtObsPedido.Clear();
            txtTotalBruto.Text = "0,00"; txtTotalLiquido.Text = "0,00"; txtValorIcms.Text = "R$ 0,00";
            UiHelpers.SetOptionalDate(dtpDataEmissao, DateTime.Today);
            UiHelpers.SetOptionalDate(dtpDataSaida, DateTime.Today);
            BindItensGrid();
            UiHelpers.BindSortableGrid(dgvDuplicatas, _duplicatasAtuais);
        }

        private void BindItensGrid()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itensAtuais);
            dgvItens.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn col in dgvItens.Columns)
            {
                bool editavel = col.DataPropertyName == "Unid"
                             || col.DataPropertyName == "TotalKilos"
                             || col.DataPropertyName == "Preco";
                col.ReadOnly = !_emEdicao || !editavel;
            }
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;

            btnPrimeiro.Enabled = btnAnterior.Enabled = btnProximo.Enabled = btnUltimo.Enabled = !editando;
            btnAlterar.Enabled = btnNovo.Enabled = btnApagar.Enabled = !editando;
            btnSalvar.Enabled = btnCancelar.Enabled = editando;

            txtPedidoN.ReadOnly = !editando;
            btnGerarNumPed.Enabled = editando;
            dtpDataEmissao.Enabled = editando;
            dtpDataSaida.Enabled = editando;
            txtObra.ReadOnly = !editando;
            cmbCondicao.Enabled = editando;
            txtOrdemCompra.ReadOnly = !editando;
            cmbVendedor.Enabled = editando;
            txtTranspor.ReadOnly = !editando;
            txtPlaca.ReadOnly = !editando;

            btnBuscarCliente.Enabled = editando;
            txtRazaoSocial.ReadOnly = !editando;
            txtCgc.ReadOnly = !editando;
            txtInsc.ReadOnly = !editando;
            txtEmissor.ReadOnly = !editando;
            txtCep.ReadOnly = !editando;
            btnBuscarCep.Enabled = editando;
            txtEndereco.ReadOnly = !editando;
            txtTelefone.ReadOnly = !editando;
            txtContato.ReadOnly = !editando;
            txtOutros.ReadOnly = !editando;

            btnAddProduto.Enabled = btnMudarProduto.Enabled = btnPesqCor.Enabled = btnApagarProduto.Enabled = btnCalcular.Enabled = editando;
            dgvItens.ReadOnly = !editando;
            foreach (DataGridViewColumn col in dgvItens.Columns)
            {
                bool editavel = col.DataPropertyName == "Unid" || col.DataPropertyName == "TotalKilos" || col.DataPropertyName == "Preco";
                col.ReadOnly = !editando || !editavel;
            }

            numValorDinheiro.Enabled = editando;
            btnCalcTroco.Enabled = editando;
            cmbCondPgto.Enabled = editando;
            txtObsPedido.ReadOnly = !editando;
        }

        // --- Navegação e CRUD ---
        private async void BtnPrimeiro_Click(object sender, EventArgs e) { if (_lista.Count > 0) await CarregarIndiceAsync(0); }
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indiceAtual > 0) await CarregarIndiceAsync(_indiceAtual - 1); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indiceAtual + 1 < _lista.Count) await CarregarIndiceAsync(_indiceAtual + 1); }
        private async void BtnUltimo_Click(object sender, EventArgs e) { if (_lista.Count > 0) await CarregarIndiceAsync(_lista.Count - 1); }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tabMain.SelectedTab = tabConfirmacao;
            tabDet.SelectedTab = tabDadosCliente;
            DefinirModoEdicao(true);
            txtPedidoN.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione um pedido de Consumidor Final para alterar.", "Consumidor Final", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tabMain.SelectedTab = tabConfirmacao;
            DefinirModoEdicao(true);
            txtPedidoN.Focus();
        }

        private async void BtnGerarNumPed_Click(object sender, EventArgs e)
        {
            if (!_emEdicao)
            {
                MessageBox.Show("Clique em Novo ou Alterar antes de gerar o número do pedido.", "Consumidor Final", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool semNf = string.Equals(cmbCondicao.SelectedItem?.ToString(), "S", StringComparison.OrdinalIgnoreCase);
                string chave = semNf ? "codpedidosn" : "codpedido";
                long novoNum = await _seqRepo.ProximoValorAsync(chave, "tabcodigos.DB", semNf ? "Pedido Sem NF" : "Pedido Com NF");
                txtPedidoN.Text = novoNum.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar número do pedido: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;

            string docDig = DocumentoValidator.SomenteDigitos(txtCgc.Text);
            if (docDig.Length > 0 && !DocumentoValidator.ValidarCpfOuCnpj(docDig))
            {
                MessageBox.Show("O CPF/CNPJ informado é inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabDet.SelectedTab = tabDadosCliente;
                txtCgc.Focus();
                return;
            }

            btnSalvar.Enabled = false;
            try
            {
                dgvItens.EndEdit();
                AtualizarTotais();

                _atual.ConsFinal = true;
                _atual.PosiDep = "P";
                _atual.PedidoN = int.TryParse(txtPedidoN.Text.Trim(), out int pedN) ? pedN : (int?)null;
                _atual.DataEmiPedido = UiHelpers.GetOptionalDate(dtpDataEmissao) ?? DateTime.Today;
                _atual.Data = _atual.DataEmiPedido;
                _atual.DataSaidaPed = UiHelpers.GetOptionalDate(dtpDataSaida);
                _atual.Obra = txtObra.Text.Trim();
                _atual.Condicao = cmbCondicao.SelectedItem?.ToString() ?? "C";
                _atual.NOrdemComp = txtOrdemCompra.Text.Trim();
                _atual.Vendedor = cmbVendedor.Text.Trim();
                _atual.CodVendedor = int.TryParse(txtCodVendedor.Text, out int cv) ? cv : (int?)null;
                _atual.Transpor = txtTranspor.Text.Trim();
                _atual.PlacaTranspN = txtPlaca.Text.Trim().ToUpperInvariant();

                _atual.RazaoSocial = txtRazaoSocial.Text.Trim();
                _atual.Cgc = docDig.Length > 0 ? DocumentoValidator.FormatarCpfOuCnpj(docDig) : string.Empty;
                _atual.CodCliente = int.TryParse(txtCodCliente.Text, out int cc) ? cc : (int?)null;
                _atual.Insc = txtInsc.Text.Trim();
                _atual.Emissor = txtEmissor.Text.Trim();
                _atual.Cep = DocumentoValidator.FormatarCep(txtCep.Text);
                _atual.Endereco = txtEndereco.Text.Trim();
                _atual.Telefone = txtTelefone.Text.Trim();
                _atual.Contato = txtContato.Text.Trim();
                _atual.Outros = txtOutros.Text.Trim();

                _atual.ValorDinheiro = numValorDinheiro.Value;
                _atual.Troco = decimal.TryParse(txtTroco.Text, out decimal tr) ? tr : 0m;
                _atual.DescCond = cmbCondPgto.Text.Trim();
                var condSel = _condicoes.FirstOrDefault(x => string.Equals(x.Descricao, _atual.DescCond, StringComparison.OrdinalIgnoreCase));
                _atual.CondPgto = condSel != null ? (decimal)condSel.CodCondPag : _atual.CondPgto;
                _atual.ObsPedido = txtObsPedido.Text;

                int id = await _repo.SalvarAsync(_atual, _itensAtuais, false);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "CONS_FINAL_SALVO", $"Ped {_atual.PedidoN} (Cód {id}) - {_atual.RazaoSocial}");

                DefinirModoEdicao(false);
                MessageBox.Show("Pedido Consumidor Final salvo com sucesso.", "Consumidor Final", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar venda Consumidor Final: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_emEdicao) btnSalvar.Enabled = true;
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

        private async void BtnApagar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            if (MessageBox.Show($"Deseja realmente apagar o Pedido Consumidor Final Nº {_atual.PedidoN} ({_atual.RazaoSocial})?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                bool apagarDups = _duplicatasAtuais.Count > 0 &&
                    MessageBox.Show("Este pedido possui duplicatas vinculadas. Deseja apagar também as duplicatas?", "Duplicatas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

                await _repo.ExcluirAsync(_atual.Codigo, apagarDups);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "CONS_FINAL_EXCLUIDO", $"Ped {_atual.PedidoN} (Cód {_atual.Codigo})");
                MessageBox.Show("Pedido excluído com sucesso.", "Consumidor Final", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir pedido: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Cliente, Vendedor e CEP ---
        private void CmbVendedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            var v = _vendedores.FirstOrDefault(x => string.Equals(x.NomeCompleto, cmbVendedor.Text, StringComparison.OrdinalIgnoreCase));
            txtCodVendedor.Text = v != null ? v.CodVendedor.ToString() : string.Empty;
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            using (var dlg = new FrmPesqClienteDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ClienteSelecionado != null)
                {
                    var c = dlg.ClienteSelecionado;
                    txtCodCliente.Text = c.Codigo.ToString();
                    txtRazaoSocial.Text = c.RazaoSocial;
                    txtCgc.Text = DocumentoValidator.FormatarCpfOuCnpj(c.Cgc);
                    txtInsc.Text = c.Insc;
                    txtCep.Text = DocumentoValidator.FormatarCep(c.Cep);
                    txtEndereco.Text = string.Join(" - ", new[] { c.Endereco, c.Bairro, c.Cidade, c.Estado }.Where(x => !string.IsNullOrWhiteSpace(x)));
                    txtTelefone.Text = c.Telefone;
                    txtContato.Text = c.Contato;
                }
            }
        }

        private async void BtnBuscarCep_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            await BuscarCepClienteAsync(false);
        }

        private async void TxtCep_Leave(object sender, EventArgs e)
        {
            if (_emEdicao && string.IsNullOrWhiteSpace(txtEndereco.Text))
                await BuscarCepClienteAsync(true);
        }

        private async Task BuscarCepClienteAsync(bool silencioso)
        {
            var tmpEnd = new TextBox(); var tmpBairro = new TextBox(); var tmpCidade = new TextBox(); var tmpUf = new TextBox();
            await UiHelpers.BuscarCepApiAsync(this, txtCep, tmpEnd, tmpBairro, tmpCidade, tmpUf, txtEndereco, silencioso);
            string montado = string.Join(" - ", new[] { tmpEnd.Text, tmpBairro.Text, tmpCidade.Text, tmpUf.Text }.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(montado))
                txtEndereco.Text = montado;
        }

        // --- Produtos / Cálculos ---
        private void BtnAddProduto_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    var item = new PedidoItem
                    {
                        CodProposta = _atual?.Codigo ?? 0,
                        CodProd = p.CodigoMat,
                        Material = p.Material,
                        Cor = p.Cor,
                        CodCor = p.CodCor,
                        Preco = p.Preco,
                        KgrM2 = p.KgrM2,
                        TotalKilos = 1m,
                        Unid = "UN"
                    };
                    item.RecalcularConsumidorFinal();
                    _itensAtuais.Add(item);
                    BindItensGrid();
                    AtualizarTotais();
                }
            }
        }

        private void BtnMudarProduto_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PedidoItem it)) return;
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    it.CodProd = p.CodigoMat;
                    it.Material = p.Material;
                    it.Cor = p.Cor;
                    it.Preco = p.Preco;
                    it.KgrM2 = p.KgrM2;
                    it.RecalcularConsumidorFinal();
                    BindItensGrid();
                    AtualizarTotais();
                }
            }
        }

        private void BtnPesqCor_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PedidoItem it)) return;
            using (var dlg = new FrmPesqCorDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.CorSelecionada != null)
                {
                    it.CodCor = !string.IsNullOrWhiteSpace(dlg.CorSelecionada.CodTec) ? dlg.CorSelecionada.CodTec : dlg.CorSelecionada.CodCor.ToString();
                    it.Cor = dlg.CorSelecionada.Nome;
                    BindItensGrid();
                }
            }
        }

        private void BtnApagarProduto_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PedidoItem it)) return;
            _itensAtuais.Remove(it);
            BindItensGrid();
            AtualizarTotais();
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            dgvItens.EndEdit();
            AtualizarTotais();
            dgvItens.Refresh();
        }

        private void DgvItens_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            AtualizarTotais();
            dgvItens.Refresh();
        }

        private void AtualizarTotais()
        {
            decimal bruto = 0m, liq = 0m;
            foreach (var it in _itensAtuais)
            {
                it.RecalcularConsumidorFinal();
                bruto += it.TotalProd;
                liq += it.ValorLiqPro;
            }
            txtTotalBruto.Text = bruto.ToString("N2");
            txtTotalLiquido.Text = liq.ToString("N2");
            if (_atual != null)
            {
                _atual.ValorBruto = bruto;
                _atual.ValorLiquido = liq;
            }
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

        private void BtnCalcTroco_Click(object sender, EventArgs e)
        {
            bool semNf = string.Equals(cmbCondicao.SelectedItem?.ToString(), "S", StringComparison.OrdinalIgnoreCase);
            decimal total = semNf
                ? (decimal.TryParse(txtTotalBruto.Text, out decimal b) ? b : 0m)
                : (decimal.TryParse(txtTotalLiquido.Text, out decimal l) ? l : 0m);
            decimal troco = numValorDinheiro.Value - total;
            txtTroco.Text = troco.ToString("N2");
        }

        // --- Duplicatas ---
        private async void BtnGerarDuplicatas_Click(object sender, EventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Salve o pedido antes de gerar as duplicatas.", "Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_atual == null || _atual.Codigo <= 0) return;

            if (_duplicatasAtuais.Count > 0)
            {
                if (MessageBox.Show("Já existem duplicatas geradas para este pedido. Deseja apagar as anteriores e gerar novamente?", "Duplicatas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                await _repo.ExcluirDuplicatasPorPedidoAsync(_atual.Codigo);
            }

            var cond = _condicoes.FirstOrDefault(x => string.Equals(x.Descricao, _atual.DescCond, StringComparison.OrdinalIgnoreCase))
                    ?? _condicoes.FirstOrDefault(x => _atual.CondPgto.HasValue && x.CodCondPag == (int)_atual.CondPgto.Value);

            try
            {
                int qtd = await _repo.GerarDuplicatasConsumidorFinalAsync(_atual, cond);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "CONS_FINAL_DUPLICATAS", $"Ped {_atual.PedidoN} ({_atual.RazaoSocial}) -> {qtd} duplicata(s)");
                await CarregarDuplicatasAsync(_atual.Codigo);
                MessageBox.Show($"{qtd} duplicata(s) gerada(s) com sucesso em Contas a Receber!", "Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gerar Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnSalvarDuplicatas_Click(object sender, EventArgs e)
        {
            if (_duplicatasAtuais.Count == 0) return;
            try
            {
                dgvDuplicatas.EndEdit();
                foreach (var d in _duplicatasAtuais)
                    await _repo.AtualizarDuplicataAsync(d);
                MessageBox.Show("Alterações nas duplicatas salvas com sucesso.", "Duplicatas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar duplicatas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnApagarDuplicatas_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0 || _duplicatasAtuais.Count == 0) return;
            if (MessageBox.Show("Deseja apagar todas as duplicatas deste pedido?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirDuplicatasPorPedidoAsync(_atual.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "CONS_FINAL_DUPLICATAS_APAGADAS", $"Ped {_atual.PedidoN} (Cód {_atual.Codigo})");
                await CarregarDuplicatasAsync(_atual.Codigo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao apagar duplicatas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void BtnImprimirPedido_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione ou salve um Pedido Consumidor Final para imprimir.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioComercialHelper.AbrirPedidoConsumidorFinal(this, _atual, _itensAtuais, txtIcmsPct.Text, txtValorIcms.Text);
        }

        private void BtnImprimirDuplicata_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione um pedido.", "Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_duplicatasAtuais.Count == 0)
            {
                MessageBox.Show("Você ainda não gerou as duplicatas para este pedido.", "Duplicata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioComercialHelper.AbrirDuplicatasConsumidorFinal(
                this,
                _atual,
                _duplicatasAtuais,
                chkVencLivre.Checked,
                txtVencimentoLivre.Text,
                txtPracaPgto.Text,
                chkImpLocalDup.Checked,
                chkImpObsDup.Checked);
        }

        private void BtnImprimirRecibo_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione um pedido para imprimir o recibo.", "Recibo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioComercialHelper.AbrirReciboConsumidorFinal(this, _atual, _itensAtuais);
        }

        private void FrmConsumidorFinal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_emEdicao)
                    MessageBox.Show("Salve ou cancele a edição antes de sair.", "Consumidor Final", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    Close();
            }
            else if (e.KeyCode == Keys.F5 && btnAlterar.Enabled) BtnAlterar_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F6 && btnNovo.Enabled) BtnNovo_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F7 && btnApagar.Enabled) BtnApagar_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F8 && btnSalvar.Enabled) BtnSalvar_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F9 && btnCancelar.Enabled) BtnCancelar_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F10 && btnAddProduto.Enabled) BtnAddProduto_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F11 && btnCalcular.Enabled) BtnCalcular_Click(this, EventArgs.Empty);
        }

        private void FrmConsumidorFinal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Cancele ou Salve a edição deste registro antes de fechar.", "Consumidor Final", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
