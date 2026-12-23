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
    public partial class FrmOrdemServico : Form
    {
        private readonly PedidoRepository _repo;
        private readonly UsuarioRepository _userRepo;

        private List<Pedido> _lista = new List<Pedido>();
        private int _indiceAtual = -1;
        private Pedido _atual;
        private List<PedidoItem> _itensAtuais = new List<PedidoItem>();
        private ObraFornecimento _produtividadeAtual;
        private bool _emEdicao;

        public FrmOrdemServico()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new PedidoRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCgc, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            DefinirModoEdicao(false);
        }

        private async void FrmOrdemServico_Load(object sender, EventArgs e)
        {
            await PesquisarAsync();
            tabMain.SelectedTab = tabLocalizar;
        }

        private async Task PesquisarAsync(int? selecionarCodigo = null)
        {
            try
            {
                _lista = await _repo.ListarOrdensServicoAsync(
                    txtPesqPropN.Text, txtPesqObra.Text, txtPesqRazao.Text, txtPesqVendedor.Text,
                    chkIncluirArquivo.Checked, 500);

                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                lblTotalPesquisa.Text = $"{_lista.Count} ordem(ns) de serviço";

                if (selecionarCodigo.HasValue)
                {
                    int idx = _lista.FindIndex(x => x.Codigo == selecionarCodigo.Value);
                    if (idx >= 0) { await CarregarIndiceAsync(idx); return; }
                    var rec = await _repo.ObterPorIdAsync(selecionarCodigo.Value);
                    if (rec != null) { await ExibirOsAsync(rec); return; }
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
                MessageBox.Show($"Erro ao localizar ordens de serviço: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CarregarIndiceAsync(int idx)
        {
            if (idx < 0 || idx >= _lista.Count) return;
            _indiceAtual = idx;
            var rec = await _repo.ObterPorIdAsync(_lista[idx].Codigo) ?? _lista[idx];
            await ExibirOsAsync(rec);
        }

        private async Task ExibirOsAsync(Pedido os)
        {
            _atual = os;
            txtCodigo.Text = os.Codigo > 0 ? os.Codigo.ToString() : string.Empty;
            txtCliente.Text = os.RazaoSocial;
            txtCgc.Text = DocumentoValidator.FormatarCpfOuCnpj(os.Cgc);
            errorProvider.SetError(txtCgc, string.Empty);
            txtCep.Text = DocumentoValidator.FormatarCep(os.Cep);
            txtObra.Text = os.Obra;
            txtApilido.Text = os.Apilido;
            txtTipoPed.Text = os.TipoPed;
            txtPropN.Text = os.PropN;
            txtEmissor.Text = os.Emissor;
            UiHelpers.SetOptionalDate(dtpData, os.Data);
            UiHelpers.SetOptionalDate(dtpInicioObra, os.InicioObra);
            txtEngenheiro.Text = os.Engenheiro;
            txtTelEnge.Text = os.TelEnge;
            txtCelular.Text = os.Celular;
            txtVendedor.Text = os.Vendedor;
            string sit = string.Equals(os.Fechado, "AS", StringComparison.OrdinalIgnoreCase) ? "AS" : "AC";
            cmbFechado.SelectedItem = sit;
            txtPedidoN.Text = os.PedidoN.HasValue ? os.PedidoN.Value.ToString() : string.Empty;
            txtObsServico.Text = UiHelpers.LimparRtf(os.ObsServico);

            _itensAtuais = os.Codigo > 0 ? await _repo.ListarItensAsync(os.Codigo) : new List<PedidoItem>();
            BindItensGrid();

            _produtividadeAtual = os.Codigo > 0 ? await _repo.ObterFornecimentoPorOsAsync(os.Codigo) : null;
            AtualizarStatusProdutividade();
        }

        private void LimparCampos()
        {
            _atual = null;
            _itensAtuais = new List<PedidoItem>();
            _produtividadeAtual = null;
            txtCodigo.Clear(); txtCliente.Clear(); txtCgc.Clear(); txtCep.Clear(); txtObra.Clear();
            txtApilido.Clear(); txtTipoPed.Clear(); txtPropN.Clear(); txtEmissor.Clear();
            txtEngenheiro.Clear(); txtTelEnge.Clear(); txtCelular.Clear(); txtVendedor.Clear();
            txtPedidoN.Clear(); txtObsServico.Clear();
            UiHelpers.SetOptionalDate(dtpData, null);
            UiHelpers.SetOptionalDate(dtpInicioObra, null);
            BindItensGrid();
            AtualizarStatusProdutividade();
        }

        private void AtualizarStatusProdutividade()
        {
            if (_produtividadeAtual != null)
            {
                lblProdutividade.Text = $"Produtividade gerada (Cód. {_produtividadeAtual.Cod} / Fornec. {_produtividadeAtual.CodFornecimento})";
                lblProdutividade.ForeColor = System.Drawing.Color.DarkGreen;
                btnGerarProdutividade.Enabled = false;
            }
            else
            {
                lblProdutividade.Text = "Produtividade ainda não gerada para esta OS.";
                lblProdutividade.ForeColor = System.Drawing.Color.DarkOrange;
                btnGerarProdutividade.Enabled = _atual != null && _atual.Codigo > 0;
            }
        }

        private void BindItensGrid()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itensAtuais);
            dgvItens.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn col in dgvItens.Columns)
            {
                bool editavel = col.DataPropertyName == "Metros" || col.DataPropertyName == "Cartela" || col.DataPropertyName == "KgrM2" || col.DataPropertyName == "TotalKilos";
                col.ReadOnly = !_emEdicao || !editavel;
            }
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;

            btnAprovarProposta.Enabled = btnAlterar.Enabled = btnApagar.Enabled = !editando;
            btnPrimeiro.Enabled = btnAnterior.Enabled = btnProximo.Enabled = btnUltimo.Enabled = !editando;
            btnConfirma.Enabled = btnCancelar.Enabled = editando;

            txtCliente.ReadOnly = !editando;
            txtCgc.ReadOnly = !editando;
            txtCep.ReadOnly = !editando;
            btnBuscarCep.Enabled = editando;
            txtObra.ReadOnly = !editando;
            txtApilido.ReadOnly = !editando;
            txtTipoPed.ReadOnly = !editando;
            txtPropN.ReadOnly = !editando;
            txtEmissor.ReadOnly = !editando;
            dtpData.Enabled = editando;
            dtpInicioObra.Enabled = editando;
            txtEngenheiro.ReadOnly = !editando;
            txtTelEnge.ReadOnly = !editando;
            txtCelular.ReadOnly = !editando;
            txtVendedor.ReadOnly = !editando;
            cmbFechado.Enabled = editando;
            txtObsServico.ReadOnly = !editando;

            btnInserirItem.Enabled = btnPesqMaterial.Enabled = btnPesqCor.Enabled = btnApagarItem.Enabled = btnIncluirDependentes.Enabled = editando;
            dgvItens.ReadOnly = !editando;
            foreach (DataGridViewColumn col in dgvItens.Columns)
            {
                bool editavel = col.DataPropertyName == "Metros" || col.DataPropertyName == "Cartela" || col.DataPropertyName == "KgrM2" || col.DataPropertyName == "TotalKilos";
                col.ReadOnly = !editando || !editavel;
            }
        }

        // --- Aprovar Proposta -> Gerar OS ---
        private async void BtnAprovarProposta_Click(object sender, EventArgs e)
        {
            using (var dlg = new FrmAprovarPropostaDialog())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK || dlg.PropostaSelecionada == null)
                    return;

                try
                {
                    int novoCodOs = await _repo.AprovarPropostaAsync(
                        dlg.PropostaSelecionada.Codigo,
                        dlg.SituacaoAprovacao,
                        SessaoAtual.Login);

                    await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "PROPOSTA_APROVADA_OS",
                        $"Prop {dlg.PropostaSelecionada.PropN} -> OS Cód {novoCodOs} ({dlg.SituacaoAprovacao})");

                    MessageBox.Show($"Proposta Nº {dlg.PropostaSelecionada.PropN} aprovada ({dlg.SituacaoAprovacao})! Ordem de Serviço Nº {novoCodOs} criada.", "Proposta Aprovada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await PesquisarAsync(novoCodOs);
                    tabMain.SelectedTab = tabConfirmacao;
                    DefinirModoEdicao(true);
                    txtApilido.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao aprovar proposta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- Navegação e Edição ---
        private async void BtnPrimeiro_Click(object sender, EventArgs e) { if (_lista.Count > 0) await CarregarIndiceAsync(0); }
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indiceAtual > 0) await CarregarIndiceAsync(_indiceAtual - 1); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indiceAtual + 1 < _lista.Count) await CarregarIndiceAsync(_indiceAtual + 1); }
        private async void BtnUltimo_Click(object sender, EventArgs e) { if (_lista.Count > 0) await CarregarIndiceAsync(_lista.Count - 1); }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione uma Ordem de Serviço para alterar.", "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tabMain.SelectedTab = tabConfirmacao;
            DefinirModoEdicao(true);
            txtApilido.Focus();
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
                dgvItens.EndEdit();
                _atual.RazaoSocial = txtCliente.Text.Trim();
                _atual.Cgc = docDig.Length > 0 ? DocumentoValidator.FormatarCpfOuCnpj(docDig) : string.Empty;
                _atual.Cep = DocumentoValidator.FormatarCep(txtCep.Text);
                _atual.Obra = txtObra.Text.Trim();
                _atual.Apilido = txtApilido.Text.Trim();
                _atual.TipoPed = txtTipoPed.Text.Trim();
                _atual.PropN = txtPropN.Text.Trim();
                _atual.Emissor = txtEmissor.Text.Trim();
                _atual.Data = UiHelpers.GetOptionalDate(dtpData);
                _atual.InicioObra = UiHelpers.GetOptionalDate(dtpInicioObra);
                _atual.Engenheiro = txtEngenheiro.Text.Trim();
                _atual.TelEnge = txtTelEnge.Text.Trim();
                _atual.Celular = txtCelular.Text.Trim();
                _atual.Vendedor = txtVendedor.Text.Trim();
                _atual.Fechado = cmbFechado.SelectedItem?.ToString() ?? "AC";
                _atual.ObsServico = txtObsServico.Text;

                int id = await _repo.SalvarAsync(_atual, _itensAtuais, false);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "OS_SALVA", $"OS Cód {id} / Prop {_atual.PropN}");

                DefinirModoEdicao(false);
                await PesquisarAsync(id);

                // Regra fiel ao Delphi: se ainda não gerou produtividade, oferece gerar ao confirmar
                if (_produtividadeAtual == null)
                    await TentarGerarProdutividadeAsync(perguntar: true);
                else
                    MessageBox.Show("Ordem de Serviço salva com sucesso.", "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao confirmar Ordem de Serviço: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private async void BtnApagar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;

            if (MessageBox.Show($"ATENÇÃO! Deseja apagar a Ordem de Serviço Cód. {_atual.Codigo} (Prop. {_atual.PropN})?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                string bloqueio = await _repo.VerificarBloqueiosExclusaoOsAsync(_atual.Codigo, _atual.TipoPed);
                if (!string.IsNullOrEmpty(bloqueio))
                {
                    MessageBox.Show(bloqueio, "Bloqueio de Integridade", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                await _repo.ExcluirAsync(_atual.Codigo, false);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "OS_EXCLUIDA", $"OS Cód {_atual.Codigo} / Prop {_atual.PropN}");
                MessageBox.Show("Ordem de Serviço excluída com sucesso.", "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir Ordem de Serviço: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- CEP da Obra ---
        private async void BtnBuscarCep_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            await BuscarCepObraAsync(false);
        }

        private async void TxtCep_Leave(object sender, EventArgs e)
        {
            if (_emEdicao && string.IsNullOrWhiteSpace(txtObra.Text))
                await BuscarCepObraAsync(true);
        }

        private async Task BuscarCepObraAsync(bool silencioso)
        {
            var tmpEnd = new TextBox();
            var tmpBairro = new TextBox();
            var tmpCidade = new TextBox();
            var tmpUf = new TextBox();
            await UiHelpers.BuscarCepApiAsync(this, txtCep, tmpEnd, tmpBairro, tmpCidade, tmpUf, txtObra, silencioso);
            string montado = string.Join(" - ", new[] { tmpEnd.Text, tmpBairro.Text, tmpCidade.Text, tmpUf.Text }.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(montado))
                txtObra.Text = montado;
        }

        // --- Itens e Desdobramento de Produtos Dependentes (MATERIALJUNTO) ---
        private void BtnInserirItem_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    var item = new PedidoItem
                    {
                        CodProposta = _atual.Codigo,
                        CodProd = p.CodigoMat,
                        Material = p.Material,
                        Cor = p.Cor,
                        CodCor = p.CodCor,
                        Cartela = p.Cartela,
                        Preco = p.Preco,
                        KgrM2 = p.KgrM2,
                        Metros = 1m,
                        TotalKilos = p.KgrM2,
                        Unid = "m²",
                        UnidPedido = "KG"
                    };
                    _itensAtuais.Add(item);
                    BindItensGrid();
                }
            }
        }

        private void BtnPesqMaterial_Click(object sender, EventArgs e)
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
                    it.TotalKilos = Math.Round(it.Metros * it.KgrM2, 4, MidpointRounding.AwayFromZero);
                    BindItensGrid();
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

        private void BtnApagarItem_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PedidoItem it)) return;
            if (MessageBox.Show($"Deseja realmente apagar o produto '{it.Material}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _itensAtuais.Remove(it);
            BindItensGrid();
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
                    MessageBox.Show("Nenhum produto dependente (MATERIALJUNTO) cadastrado para os materiais desta OS.", "Produtos Dependentes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _itensAtuais.AddRange(novos);
                BindItensGrid();
                MessageBox.Show($"{novos.Count} produto(s) dependente(s) incluído(s) com cálculo automático de quilos (Metragem × Kg/m²).", "Produtos Dependentes", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string prop = dgvItens.Columns[e.ColumnIndex].DataPropertyName;
                if (prop == "Metros" || prop == "KgrM2")
                    it.TotalKilos = Math.Round(it.Metros * it.KgrM2, 4, MidpointRounding.AwayFromZero);
                dgvItens.Refresh();
            }
        }

        // --- Produtividade (obra_fornecimentos / CADOFORNE) ---
        private async void BtnGerarProdutividade_Click(object sender, EventArgs e)
            => await TentarGerarProdutividadeAsync(perguntar: true);

        private async Task TentarGerarProdutividadeAsync(bool perguntar)
        {
            if (_atual == null || _atual.Codigo <= 0) return;

            if (_produtividadeAtual != null)
            {
                MessageBox.Show("Já foi gerada a produtividade desta obra, não é possível gerar novamente.", "Produtividade", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (perguntar && MessageBox.Show("Deseja gerar o Controle de Produtividade (CADOFORNE) para esta obra?", "Gerar Produtividade", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (string.IsNullOrWhiteSpace(txtApilido.Text) || string.IsNullOrWhiteSpace(txtTipoPed.Text))
            {
                MessageBox.Show("É obrigatório informar o Apelido e o Código do Apelido antes de gerar a produtividade.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApilido.Focus();
                return;
            }

            try
            {
                _atual.Apilido = txtApilido.Text.Trim();
                _atual.TipoPed = txtTipoPed.Text.Trim();
                int codForn = await _repo.GerarProdutividadeAsync(_atual);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "OS_PRODUTIVIDADE_GERADA", $"OS {_atual.Codigo} -> Fornecimento {codForn}");
                _produtividadeAtual = await _repo.ObterFornecimentoPorOsAsync(_atual.Codigo);
                AtualizarStatusProdutividade();
                MessageBox.Show($"Controle de Produtividade gerado com sucesso (Cód. {codForn}).", "Produtividade", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar produtividade: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (dgvPesquisa.CurrentRow?.DataBoundItem is Pedido os)
            {
                int idx = _lista.FindIndex(x => x.Codigo == os.Codigo);
                if (idx >= 0) await CarregarIndiceAsync(idx);
                else await ExibirOsAsync(await _repo.ObterPorIdAsync(os.Codigo) ?? os);
                tabMain.SelectedTab = tabConfirmacao;
            }
        }

        private void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AbrirDaPesquisaAsync(); }
        private void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AbrirDaPesquisaAsync(); } }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione uma Ordem de Serviço para imprimir.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioComercialHelper.AbrirOrdemServico(this, _atual, _itensAtuais, rbM2.Checked);
        }

        private void FrmOrdemServico_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_emEdicao)
                    MessageBox.Show("Confirme ou cancele a edição antes de sair.", "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    Close();
            }
        }

        private void FrmOrdemServico_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Confirme ou cancele a edição antes de fechar.", "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
