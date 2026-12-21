using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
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
    public partial class FrmPropostas : Form
    {
        private readonly PropostaRepository _repo;
        private readonly SequenciadorRepository _seqRepo;
        private readonly VendedorRepository _vendRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Proposta> _lista = new List<Proposta>();
        private int _indiceAtual = -1;
        private Proposta _atual;
        private List<PropostaItem> _itensAtuais = new List<PropostaItem>();
        private List<PropostaFoto> _fotosAtuais = new List<PropostaFoto>();
        private List<PropostaObsPadrao> _obsPadraoLista = new List<PropostaObsPadrao>();
        private int _obsPadraoIdx = -1;
        private List<Vendedor> _vendedores = new List<Vendedor>();

        private bool _emEdicao;
        private bool _novoRegistro;
        private bool _obsEmEdicao;

        public FrmPropostas()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new PropostaRepository(factory);
            _seqRepo = new SequenciadorRepository(factory);
            _vendRepo = new VendedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCgc, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            DefinirModoEdicao(false);
        }

        private async void FrmPropostas_Load(object sender, EventArgs e)
        {
            await CarregarVendedoresAsync();
            await CarregarObsPadraoAsync();
            await PesquisarPropostasAsync();
            tabMain.SelectedTab = tabPesquisa;
        }

        private async Task CarregarVendedoresAsync()
        {
            try
            {
                _vendedores = await _vendRepo.ListarAsync();
                cmbVendedor.Items.Clear();
                foreach (var v in _vendedores)
                    cmbVendedor.Items.Add(v.NomeCompleto);
            }
            catch { }
        }

        private async Task PesquisarPropostasAsync(int? selecionarCodigo = null)
        {
            try
            {
                string status = rbFiltroAprovadas.Checked ? "APROVADAS"
                    : rbFiltroNaoAprovadas.Checked ? "NAO_APROVADAS" : "TODAS";
                DateTime? de = dtpFiltroDe.Checked ? dtpFiltroDe.Value.Date : (DateTime?)null;
                DateTime? ate = dtpFiltroAte.Checked ? dtpFiltroAte.Value.Date : (DateTime?)null;

                _lista = await _repo.ListarAsync(
                    txtPesqPropN.Text, txtPesqObra.Text, txtPesqRazao.Text,
                    de, ate, status, chkIncluirArquivo.Checked, 500);

                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                lblTotalPesquisa.Text = $"Total de Propostas: {_lista.Count}";

                if (selecionarCodigo.HasValue)
                {
                    int idx = _lista.FindIndex(x => x.Codigo == selecionarCodigo.Value);
                    if (idx >= 0) { await CarregarRegistroPorIndiceAsync(idx); return; }
                }

                if (_lista.Count > 0)
                    await CarregarRegistroPorIndiceAsync(0);
                else
                {
                    _indiceAtual = -1;
                    _atual = null;
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar propostas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CarregarRegistroPorIndiceAsync(int idx)
        {
            if (idx < 0 || idx >= _lista.Count) return;
            _indiceAtual = idx;
            var p = await _repo.ObterPorIdAsync(_lista[idx].Codigo) ?? _lista[idx];
            await ExibirPropostaAsync(p);
        }

        private async Task ExibirPropostaAsync(Proposta p)
        {
            _atual = p;
            txtCodigo.Text = p.Codigo > 0 ? p.Codigo.ToString() : "(novo)";
            txtPropN.Text = p.PropN;
            UiHelpers.SetOptionalDate(dtpData, p.Data);
            cmbVendedor.Text = p.Vendedor;
            txtCodVendedor.Text = p.CodVendedor.HasValue ? p.CodVendedor.Value.ToString() : string.Empty;
            txtObra.Text = p.Obra;

            // Cliente
            txtRazaoSocial.Text = p.RazaoSocial;
            txtTratamento.Text = string.IsNullOrWhiteSpace(p.Tratamento) ? "À" : p.Tratamento;
            txtCgc.Text = DocumentoValidator.FormatarCpfOuCnpj(p.Cgc);
            errorProvider.SetError(txtCgc, string.Empty);
            txtCodCliente.Text = p.CodCliente.HasValue ? p.CodCliente.Value.ToString() : string.Empty;
            txtInsc.Text = p.Insc;
            numSalOficial.Value = Math.Min(numSalOficial.Maximum, Math.Max(0, p.SalOficial));
            txtCep.Text = DocumentoValidator.FormatarCep(p.Cep);
            txtEndereco.Text = p.Endereco;
            txtTelefone.Text = p.Telefone;
            txtContato.Text = p.Contato;
            txtOutros.Text = p.Outros;

            // Obs Proposta
            string sit = string.IsNullOrWhiteSpace(p.Fechado) ? "NA" : p.Fechado.Trim().ToUpperInvariant();
            cmbFechado.SelectedItem = cmbFechado.Items.Contains(sit) ? sit : "NA";
            txtOutrosPed.Text = UiHelpers.LimparRtf(p.OutrosPed);

            // Obs Fixas
            txtObsFixaPropN.Text = p.PropN;
            txtObsProp1.Text = UiHelpers.LimparRtf(p.ObsProp1);
            txtObsProp2.Text = UiHelpers.LimparRtf(p.ObsProp2);
            txtObsProp3.Text = UiHelpers.LimparRtf(p.ObsProp3);
            txtObsProp5.Text = UiHelpers.LimparRtf(p.ObsProp5);
            txtObsProp6.Text = UiHelpers.LimparRtf(p.ObsProp6);
            txtObsProp7.Text = UiHelpers.LimparRtf(p.ObsProp7);

            // Email
            txtEmail.Text = p.Email;
            txtCopiaEmail.Text = p.CopiaEmail;
            txtEmailTitulo.Text = p.Titulo;
            txtEmailAnexos.Text = p.Anexos;
            txtEmailTexto.Text = UiHelpers.LimparRtf(p.Texto);

            // Itens e Fotos
            _itensAtuais = p.Codigo > 0 ? await _repo.ListarItensAsync(p.Codigo) : new List<PropostaItem>();
            BindItensGrid();
            AtualizarTotalBruto();

            _fotosAtuais = p.Codigo > 0 ? await _repo.ListarFotosAsync(p.Codigo) : new List<PropostaFoto>();
            UiHelpers.BindSortableGrid(dgvFotos, _fotosAtuais);
            ExibirFotoSelecionada();
        }

        private void LimparCampos()
        {
            _atual = new Proposta { Data = DateTime.Today, Fechado = "NA", Tratamento = "À" };
            _itensAtuais = new List<PropostaItem>();
            _fotosAtuais = new List<PropostaFoto>();
            txtCodigo.Text = string.Empty;
            txtPropN.Text = string.Empty;
            UiHelpers.SetOptionalDate(dtpData, DateTime.Today);
            cmbVendedor.Text = string.Empty;
            txtCodVendedor.Text = string.Empty;
            txtObra.Text = string.Empty;
            txtRazaoSocial.Text = string.Empty;
            txtTratamento.Text = "À";
            txtCgc.Text = string.Empty;
            txtCodCliente.Text = string.Empty;
            txtInsc.Text = string.Empty;
            numSalOficial.Value = 0;
            txtCep.Text = string.Empty;
            txtEndereco.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtContato.Text = string.Empty;
            txtOutros.Text = string.Empty;
            cmbFechado.SelectedItem = "NA";
            txtOutrosPed.Text = string.Empty;
            txtObsFixaPropN.Text = string.Empty;
            txtObsProp1.Text = txtObsProp2.Text = txtObsProp3.Text = txtObsProp5.Text = txtObsProp6.Text = txtObsProp7.Text = string.Empty;
            txtEmail.Text = txtCopiaEmail.Text = txtEmailTitulo.Text = txtEmailAnexos.Text = txtEmailTexto.Text = string.Empty;
            BindItensGrid();
            txtTotalBruto.Text = "0,00";
            UiHelpers.BindSortableGrid(dgvFotos, _fotosAtuais);
            picFoto.Image = null;
        }

        private void BindItensGrid()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itensAtuais);
            dgvItens.ReadOnly = !_emEdicao;
            if (dgvItens.Columns.Count > 0)
            {
                foreach (DataGridViewColumn col in dgvItens.Columns)
                {
                    bool editavel = col.DataPropertyName == "Unid" || col.DataPropertyName == "Metros" || col.DataPropertyName == "Preco";
                    col.ReadOnly = !_emEdicao || !editavel;
                }
            }
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;

            btnPrimeiro.Enabled = btnAnterior.Enabled = btnProximo.Enabled = btnUltimo.Enabled = !editando;
            btnNovo.Enabled = btnAlterar.Enabled = btnApagar.Enabled = !editando;
            btnSalvar.Enabled = btnCancelar.Enabled = editando;

            txtPropN.ReadOnly = !editando;
            dtpData.Enabled = editando;
            cmbVendedor.Enabled = editando;
            txtObra.ReadOnly = !editando;

            btnBuscarCliente.Enabled = editando;
            txtRazaoSocial.ReadOnly = !editando;
            txtTratamento.ReadOnly = !editando;
            txtCgc.ReadOnly = !editando;
            txtInsc.ReadOnly = !editando;
            numSalOficial.Enabled = editando;
            txtCep.ReadOnly = !editando;
            btnBuscarCep.Enabled = editando;
            txtEndereco.ReadOnly = !editando;
            txtTelefone.ReadOnly = !editando;
            txtContato.ReadOnly = !editando;
            txtOutros.ReadOnly = !editando;

            btnAddProduto.Enabled = btnMudarProduto.Enabled = btnPesqCor.Enabled = btnApagarProduto.Enabled = btnCalcular.Enabled = editando;
            dgvItens.ReadOnly = !editando;
            if (dgvItens.Columns.Count > 0)
            {
                foreach (DataGridViewColumn col in dgvItens.Columns)
                {
                    bool editavel = col.DataPropertyName == "Unid" || col.DataPropertyName == "Metros" || col.DataPropertyName == "Preco";
                    col.ReadOnly = !editando || !editavel;
                }
            }

            cmbFechado.Enabled = editando;
            txtOutrosPed.ReadOnly = !editando;

            btnTransfObs124.Enabled = btnTransfObs567.Enabled = editando;
            txtObsProp1.ReadOnly = txtObsProp2.ReadOnly = txtObsProp3.ReadOnly = !editando;
            txtObsProp5.ReadOnly = txtObsProp6.ReadOnly = txtObsProp7.ReadOnly = !editando;

            txtEmail.ReadOnly = txtCopiaEmail.ReadOnly = txtEmailTitulo.ReadOnly = txtEmailAnexos.ReadOnly = txtEmailTexto.ReadOnly = !editando;
        }

        private void AtualizarTotalBruto()
        {
            decimal total = 0m;
            foreach (var it in _itensAtuais)
            {
                it.Recalcular();
                total += it.TotalProd;
            }
            txtTotalBruto.Text = total.ToString("N2");
            if (_atual != null) _atual.ValorBruto = total;
        }

        // --- Navegação e CRUD ---
        private async void BtnPrimeiro_Click(object sender, EventArgs e) { if (_lista.Count > 0) await CarregarRegistroPorIndiceAsync(0); }
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indiceAtual > 0) await CarregarRegistroPorIndiceAsync(_indiceAtual - 1); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indiceAtual + 1 < _lista.Count) await CarregarRegistroPorIndiceAsync(_indiceAtual + 1); }
        private async void BtnUltimo_Click(object sender, EventArgs e) { if (_lista.Count > 0) await CarregarRegistroPorIndiceAsync(_lista.Count - 1); }

        private async void BtnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                long seqAtual = await _seqRepo.ObterValorAtualAsync("codnproposta");
                long sugestao = seqAtual + 1;
                string ano = DateTime.Today.ToString("yyyy");
                string numeroSugerido = $"{sugestao}/{ano}";

                LimparCampos();
                _novoRegistro = true;
                _atual = new Proposta
                {
                    Data = DateTime.Today,
                    Fechado = "NA",
                    Tratamento = "À",
                    Emissor = SessaoAtual.Login
                };

                tabMain.SelectedTab = tabCadastro;
                tabCadastroDet.SelectedTab = tabDadosCliente;
                DefinirModoEdicao(true);

                var dr = MessageBox.Show(
                    $"Número sugerido da Proposta: {numeroSugerido}\n\nDeseja utilizar este número?",
                    "Nova Proposta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    long confirmado = await _seqRepo.ProximoValorAsync("codnproposta", "tabcodigos.DB", "Número sequencial de Proposta");
                    txtPropN.Text = $"{confirmado}/{ano}";
                    txtObsFixaPropN.Text = txtPropN.Text;
                    txtObra.Focus();
                }
                else
                {
                    txtPropN.Text = string.Empty;
                    txtPropN.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao iniciar nova proposta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione uma proposta para alterar.", "Proposta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _novoRegistro = false;
            tabMain.SelectedTab = tabCadastro;
            DefinirModoEdicao(true);
            txtObra.Focus();
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;

            if (string.IsNullOrWhiteSpace(txtPropN.Text))
            {
                MessageBox.Show("O campo Nº da Proposta é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPropN.Focus();
                return;
            }

            string docDig = DocumentoValidator.SomenteDigitos(txtCgc.Text);
            if (docDig.Length > 0 && !DocumentoValidator.ValidarCpfOuCnpj(docDig))
            {
                MessageBox.Show("O CPF/CNPJ informado é inválido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabCadastroDet.SelectedTab = tabDadosCliente;
                txtCgc.Focus();
                return;
            }

            btnSalvar.Enabled = false;
            try
            {
                string propN = txtPropN.Text.Trim();
                if (_novoRegistro && await _repo.ExistePropNAsync(propN, _atual.Codigo))
                {
                    MessageBox.Show($"O Nº de Proposta '{propN}' já existe. Informe outro número.", "Duplicidade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPropN.Focus();
                    return;
                }

                dgvItens.EndEdit();
                AtualizarTotalBruto();

                _atual.PropN = propN;
                _atual.Data = UiHelpers.GetOptionalDate(dtpData) ?? DateTime.Today;
                _atual.Vendedor = cmbVendedor.Text.Trim();
                _atual.CodVendedor = int.TryParse(txtCodVendedor.Text, out int cv) ? cv : (int?)null;
                _atual.Obra = txtObra.Text.Trim();
                _atual.RazaoSocial = txtRazaoSocial.Text.Trim();
                _atual.Tratamento = txtTratamento.Text.Trim();
                _atual.Cgc = docDig.Length > 0 ? DocumentoValidator.FormatarCpfOuCnpj(docDig) : string.Empty;
                _atual.CodCliente = int.TryParse(txtCodCliente.Text, out int cc) ? cc : (int?)null;
                _atual.Insc = txtInsc.Text.Trim();
                _atual.SalOficial = numSalOficial.Value;
                _atual.Cep = DocumentoValidator.FormatarCep(txtCep.Text);
                _atual.Endereco = txtEndereco.Text.Trim();
                _atual.Telefone = txtTelefone.Text.Trim();
                _atual.Contato = txtContato.Text.Trim();
                _atual.Outros = txtOutros.Text.Trim();
                _atual.Fechado = cmbFechado.SelectedItem?.ToString() ?? "NA";
                _atual.OutrosPed = txtOutrosPed.Text;
                _atual.ObsProp1 = txtObsProp1.Text;
                _atual.ObsProp2 = txtObsProp2.Text;
                _atual.ObsProp3 = txtObsProp3.Text;
                _atual.ObsProp5 = txtObsProp5.Text;
                _atual.ObsProp6 = txtObsProp6.Text;
                _atual.ObsProp7 = txtObsProp7.Text;
                _atual.Email = txtEmail.Text.Trim();
                _atual.CopiaEmail = txtCopiaEmail.Text.Trim();
                _atual.Titulo = txtEmailTitulo.Text.Trim();
                _atual.Anexos = txtEmailAnexos.Text.Trim();
                _atual.Texto = txtEmailTexto.Text;
                if (string.IsNullOrWhiteSpace(_atual.Emissor))
                    _atual.Emissor = SessaoAtual.Login;

                int id = await _repo.SalvarAsync(_atual, _itensAtuais);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "PROPOSTA_SALVA", $"Prop {propN} (Cód {id}) - {_atual.RazaoSocial}");

                _novoRegistro = false;
                DefinirModoEdicao(false);
                MessageBox.Show("Proposta salva com sucesso.", "Proposta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarPropostasAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar proposta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_emEdicao) btnSalvar.Enabled = true;
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            _novoRegistro = false;
            DefinirModoEdicao(false);
            if (_indiceAtual >= 0 && _indiceAtual < _lista.Count)
                await CarregarRegistroPorIndiceAsync(_indiceAtual);
            else
                LimparCampos();
        }

        private async void BtnApagar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;

            if (MessageBox.Show($"ATENÇÃO! Deseja apagar a Proposta Nº {_atual.PropN} ({_atual.RazaoSocial})?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                if (await _repo.ExisteOrdemServicoAsync(_atual.PropN))
                {
                    MessageBox.Show("Esta Proposta já possui Ordem de Serviço gerada! Apague a Ordem de Serviço antes de excluir esta proposta.", "Bloqueio de Integridade", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                await _repo.ExcluirAsync(_atual.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Comercial", "PROPOSTA_EXCLUIDA", $"Prop {_atual.PropN} (Cód {_atual.Codigo})");
                MessageBox.Show("Proposta excluída com sucesso.", "Proposta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarPropostasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir proposta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Cliente, Vendedor, CEP e Sequenciador ---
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
                    if (!string.IsNullOrWhiteSpace(c.Email)) txtEmail.Text = c.Email;
                    if (!string.IsNullOrWhiteSpace(c.Vendedor))
                    {
                        cmbVendedor.Text = c.Vendedor;
                        txtCodVendedor.Text = c.CodVendedor.HasValue ? c.CodVendedor.Value.ToString() : string.Empty;
                    }
                }
            }
        }

        private async void BtnBuscarCep_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            await BuscarCepParaEnderecoUnicoAsync(false);
        }

        private async void TxtCep_Leave(object sender, EventArgs e)
        {
            if (_emEdicao && string.IsNullOrWhiteSpace(txtEndereco.Text))
                await BuscarCepParaEnderecoUnicoAsync(true);
        }

        private async Task BuscarCepParaEnderecoUnicoAsync(bool silencioso)
        {
            var tmpEnd = new TextBox();
            var tmpBairro = new TextBox();
            var tmpCidade = new TextBox();
            var tmpUf = new TextBox();
            await UiHelpers.BuscarCepApiAsync(this, txtCep, tmpEnd, tmpBairro, tmpCidade, tmpUf, txtEndereco, silencioso);
            string montado = string.Join(" - ", new[] { tmpEnd.Text, tmpBairro.Text, tmpCidade.Text, tmpUf.Text }.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(montado))
                txtEndereco.Text = montado;
        }

        private async void BtnAtualizarSeqProp_Click(object sender, EventArgs e)
        {
            try
            {
                long atual = await _seqRepo.ObterValorAtualAsync("codnproposta");
                using (var dlg = new Form { Text = "Atualizar Sequencial de Proposta", Size = new Size(340, 150), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false })
                {
                    var lbl = new Label { Text = "Último número gerado (codnproposta):", AutoSize = true, Location = new Point(14, 16) };
                    var num = new NumericUpDown { Location = new Point(14, 38), Size = new Size(294, 22), Maximum = 9999999, Value = Math.Max(0, atual) };
                    var ok = new Button { Text = "Salvar", DialogResult = DialogResult.OK, Location = new Point(142, 74), Size = new Size(80, 28) };
                    var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(228, 74), Size = new Size(80, 28) };
                    dlg.Controls.AddRange(new Control[] { lbl, num, ok, cancel });
                    dlg.AcceptButton = ok;
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        await _seqRepo.AtualizarValorAsync("codnproposta", (long)num.Value);
                        MessageBox.Show($"Sequenciador atualizado para {(long)num.Value}.", "Sequenciador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar sequenciador: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Produtos / Itens ---
        private void BtnAddProduto_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    var item = new PropostaItem
                    {
                        CodProposta = _atual?.Codigo ?? 0,
                        CodProd = p.CodigoMat,
                        Material = p.Material,
                        Cor = p.Cor,
                        CodCor = p.CodCor,
                        Cartela = p.Cartela,
                        Preco = p.Preco,
                        KgrM2 = p.KgrM2,
                        Metros = 1m,
                        Unid = "m²"
                    };
                    item.Recalcular();
                    _itensAtuais.Add(item);
                    BindItensGrid();
                    AtualizarTotalBruto();
                    if (dgvItens.Rows.Count > 0)
                        dgvItens.CurrentCell = dgvItens.Rows[dgvItens.Rows.Count - 1].Cells[1];
                }
            }
        }

        private void BtnMudarProduto_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PropostaItem it)) return;
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    it.CodProd = p.CodigoMat;
                    it.Material = p.Material;
                    it.Cor = p.Cor;
                    it.CodCor = p.CodCor;
                    it.Preco = p.Preco;
                    it.KgrM2 = p.KgrM2;
                    it.Recalcular();
                    BindItensGrid();
                    AtualizarTotalBruto();
                }
            }
        }

        private void BtnPesqCor_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PropostaItem it)) return;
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
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is PropostaItem it)) return;
            _itensAtuais.Remove(it);
            BindItensGrid();
            AtualizarTotalBruto();
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            dgvItens.EndEdit();
            AtualizarTotalBruto();
            dgvItens.Refresh();
        }

        private void DgvItens_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            AtualizarTotalBruto();
            dgvItens.Refresh();
        }

        // --- Fotos Técnicas ---
        private void DgvFotos_SelectionChanged(object sender, EventArgs e) => ExibirFotoSelecionada();

        private void ExibirFotoSelecionada()
        {
            picFoto.Image?.Dispose();
            picFoto.Image = null;
            if (dgvFotos.CurrentRow?.DataBoundItem is PropostaFoto f)
            {
                txtFotoObs.Text = f.Obs;
                byte[] bytes = f.ImagemOle != null && f.ImagemOle.Length > 0 ? f.ImagemOle : f.Imagem;
                if (bytes != null && bytes.Length > 0)
                {
                    try
                    {
                        using (var ms = new MemoryStream(bytes))
                            picFoto.Image = Image.FromStream(ms);
                    }
                    catch { }
                }
            }
            else
            {
                txtFotoObs.Text = string.Empty;
            }
        }

        private async void BtnIncluirFoto_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Salve a proposta antes de anexar fotos técnicas.", "Fotos Técnicas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var ofd = new OpenFileDialog { Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    byte[] bytes = File.ReadAllBytes(ofd.FileName);
                    var foto = new PropostaFoto
                    {
                        CodProposta = _atual.Codigo,
                        ImagemOle = bytes,
                        Obs = Path.GetFileNameWithoutExtension(ofd.FileName)
                    };
                    foto.Codigo = await _repo.SalvarFotoAsync(foto);
                    _fotosAtuais = await _repo.ListarFotosAsync(_atual.Codigo);
                    UiHelpers.BindSortableGrid(dgvFotos, _fotosAtuais);
                    ExibirFotoSelecionada();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao incluir foto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void BtnSalvarFoto_Click(object sender, EventArgs e)
        {
            if (!(dgvFotos.CurrentRow?.DataBoundItem is PropostaFoto f)) return;
            try
            {
                f.Obs = txtFotoObs.Text.Trim();
                await _repo.SalvarFotoAsync(f);
                dgvFotos.Refresh();
                MessageBox.Show("Legenda da foto salva.", "Fotos Técnicas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar foto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnExcluirFoto_Click(object sender, EventArgs e)
        {
            if (!(dgvFotos.CurrentRow?.DataBoundItem is PropostaFoto f)) return;
            if (MessageBox.Show("Deseja excluir esta foto da proposta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirFotoAsync(f.Codigo);
                _fotosAtuais = await _repo.ListarFotosAsync(_atual.Codigo);
                UiHelpers.BindSortableGrid(dgvFotos, _fotosAtuais);
                ExibirFotoSelecionada();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir foto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Obs Fixas & Configuração Obs Padrão ---
        private async Task CarregarObsPadraoAsync(int? selecionarCodigo = null)
        {
            try
            {
                _obsPadraoLista = await _repo.ListarObsPadraoAsync();
                if (_obsPadraoLista.Count == 0)
                {
                    _obsPadraoIdx = -1;
                    ExibirObsPadrao(new PropostaObsPadrao());
                    return;
                }
                int idx = selecionarCodigo.HasValue ? _obsPadraoLista.FindIndex(x => x.Codigo == selecionarCodigo.Value) : 0;
                _obsPadraoIdx = idx >= 0 ? idx : 0;
                ExibirObsPadrao(_obsPadraoLista[_obsPadraoIdx]);
            }
            catch { }
        }

        private void ExibirObsPadrao(PropostaObsPadrao o)
        {
            lblObsNumero.Text = o.Codigo > 0 ? $"Obs. Padrão Nº {o.Codigo} ({_obsPadraoIdx + 1}/{_obsPadraoLista.Count})" : "Obs. Padrão (novo)";
            txtCfgItem1.Text = UiHelpers.LimparRtf(o.Item1);
            txtCfgItem2.Text = UiHelpers.LimparRtf(o.Item2);
            txtCfgItem4.Text = UiHelpers.LimparRtf(o.Item4);
            txtCfgItem5.Text = UiHelpers.LimparRtf(o.Item5);
            txtCfgItem6.Text = UiHelpers.LimparRtf(o.Item6);
            txtCfgItem7.Text = UiHelpers.LimparRtf(o.Item7);
            DefinirEdicaoObsPadrao(false);
        }

        private void DefinirEdicaoObsPadrao(bool editando)
        {
            _obsEmEdicao = editando;
            txtCfgItem1.ReadOnly = txtCfgItem2.ReadOnly = txtCfgItem4.ReadOnly = !editando;
            txtCfgItem5.ReadOnly = txtCfgItem6.ReadOnly = txtCfgItem7.ReadOnly = !editando;
            btnObsSalvar.Enabled = btnObsCancelar.Enabled = editando;
            btnObsAnterior.Enabled = btnObsProximo.Enabled = btnObsNova.Enabled = btnObsAlterar.Enabled = btnObsExcluir.Enabled = !editando;
        }

        private void BtnObsAnterior_Click(object sender, EventArgs e)
        {
            if (_obsPadraoIdx > 0) ExibirObsPadrao(_obsPadraoLista[--_obsPadraoIdx]);
        }

        private void BtnObsProximo_Click(object sender, EventArgs e)
        {
            if (_obsPadraoIdx + 1 < _obsPadraoLista.Count) ExibirObsPadrao(_obsPadraoLista[++_obsPadraoIdx]);
        }

        private void BtnObsNova_Click(object sender, EventArgs e)
        {
            var nova = new PropostaObsPadrao();
            if (_obsPadraoLista.Count > 0 &&
                MessageBox.Show("Deseja transferir os dados da Obs Principal para a nova Obs Padrão?", "Nova Obs Padrão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var p = _obsPadraoLista[0];
                nova.Item1 = p.Item1; nova.Item2 = p.Item2; nova.Item4 = p.Item4;
                nova.Item5 = p.Item5; nova.Item6 = p.Item6; nova.Item7 = p.Item7;
            }
            _obsPadraoIdx = -1;
            ExibirObsPadrao(nova);
            DefinirEdicaoObsPadrao(true);
        }

        private void BtnObsAlterar_Click(object sender, EventArgs e)
        {
            if (_obsPadraoIdx < 0 || _obsPadraoIdx >= _obsPadraoLista.Count) return;
            if (_obsPadraoIdx == 0 && MessageBox.Show("Esta é a Observação Padrão Principal. Confirma a alteração?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            DefinirEdicaoObsPadrao(true);
        }

        private async void BtnObsSalvar_Click(object sender, EventArgs e)
        {
            if (!_obsEmEdicao) return;
            try
            {
                var obj = (_obsPadraoIdx >= 0 && _obsPadraoIdx < _obsPadraoLista.Count)
                    ? _obsPadraoLista[_obsPadraoIdx]
                    : new PropostaObsPadrao();
                obj.Item1 = txtCfgItem1.Text;
                obj.Item2 = txtCfgItem2.Text;
                obj.Item4 = txtCfgItem4.Text;
                obj.Item5 = txtCfgItem5.Text;
                obj.Item6 = txtCfgItem6.Text;
                obj.Item7 = txtCfgItem7.Text;
                int id = await _repo.SalvarObsPadraoAsync(obj);
                await CarregarObsPadraoAsync(id);
                MessageBox.Show("Observação padrão salva com sucesso.", "Obs. Padrão", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar observação padrão: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnObsCancelar_Click(object sender, EventArgs e)
        {
            if (_obsPadraoIdx >= 0 && _obsPadraoIdx < _obsPadraoLista.Count)
                ExibirObsPadrao(_obsPadraoLista[_obsPadraoIdx]);
            else if (_obsPadraoLista.Count > 0)
            {
                _obsPadraoIdx = 0;
                ExibirObsPadrao(_obsPadraoLista[0]);
            }
        }

        private async void BtnObsExcluir_Click(object sender, EventArgs e)
        {
            if (_obsPadraoIdx < 0 || _obsPadraoIdx >= _obsPadraoLista.Count) return;
            if (_obsPadraoIdx == 0)
            {
                MessageBox.Show("A Observação Padrão Principal não pode ser apagada.", "Proteção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Excluir esta Observação Padrão?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await _repo.ExcluirObsPadraoAsync(_obsPadraoLista[_obsPadraoIdx].Codigo);
            await CarregarObsPadraoAsync();
        }

        private void BtnTransfObs124_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            txtObsProp1.Text = txtCfgItem1.Text;
            txtObsProp2.Text = txtCfgItem2.Text;
            txtObsProp3.Text = txtCfgItem4.Text;
            MessageBox.Show("Observações 01, 02 e 04 transferidas da Obs Padrão atual.", "Obs. Fixas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnTransfObs567_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            txtObsProp5.Text = txtCfgItem5.Text;
            txtObsProp6.Text = txtCfgItem6.Text;
            txtObsProp7.Text = txtCfgItem7.Text;
            MessageBox.Show("Observações 05, 06 e 07 transferidas da Obs Padrão atual.", "Obs. Fixas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- Pesquisa ---
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarPropostasAsync();

        private async void BtnLimparFiltro_Click(object sender, EventArgs e)
        {
            txtPesqPropN.Clear();
            txtPesqObra.Clear();
            txtPesqRazao.Clear();
            dtpFiltroDe.Checked = false;
            dtpFiltroAte.Checked = false;
            rbFiltroTodas.Checked = true;
            chkIncluirArquivo.Checked = false;
            await PesquisarPropostasAsync();
        }

        private async void FiltroPesq_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await PesquisarPropostasAsync();
                dgvPesquisa.Focus();
            }
        }

        private async void AbrirSelecionadaDaPesquisaAsync()
        {
            if (dgvPesquisa.CurrentRow?.DataBoundItem is Proposta p)
            {
                int idx = _lista.FindIndex(x => x.Codigo == p.Codigo);
                if (idx >= 0) await CarregarRegistroPorIndiceAsync(idx);
                else await ExibirPropostaAsync(await _repo.ObterPorIdAsync(p.Codigo) ?? p);
                tabMain.SelectedTab = tabCadastro;
            }
        }

        private void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AbrirSelecionadaDaPesquisaAsync(); }
        private void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AbrirSelecionadaDaPesquisaAsync(); } }

        // --- Teclas de atalho legadas (F5..F11 / ESC) ---
        private void FrmPropostas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_emEdicao)
                    MessageBox.Show("Salve ou cancele a edição antes de sair.", "Proposta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void FrmPropostas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Cancele ou Salve a edição deste registro antes de fechar.", "Proposta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione ou salve uma proposta antes de imprimir.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbPag1.Checked)
            {
                string condAlt = chkFormNovo.Checked ? txtCfgItem4.Text : null;
                RelatorioComercialHelper.AbrirPropostaPagina1(this, _atual, _itensAtuais, txtTratamento.Text, chkSairPercMatMo.Checked, condAlt);
            }
            else if (rbPag2.Checked)
            {
                RelatorioComercialHelper.AbrirPropostaPagina2(this, _atual, _itensAtuais, chkSairProd2Via.Checked);
            }
            else
            {
                RelatorioComercialHelper.AbrirPropostaPagina3(this, _atual);
            }
        }

        private void BtnImprimirFotos_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione uma proposta para imprimir o Adendo de Fotos.", "Fotos Técnicas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_fotosAtuais.Count == 0)
            {
                MessageBox.Show("Esta proposta não possui fotos anexadas.", "Fotos Técnicas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RelatorioComercialHelper.AbrirPropostaFotos(this, _atual, _fotosAtuais);
        }

        private void BtnRelatorioLista_Click(object sender, EventArgs e)
        {
            if (_lista.Count == 0)
            {
                MessageBox.Show("Nenhuma proposta na listagem atual para imprimir.", "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string status = rbFiltroAprovadas.Checked ? "Aprovadas" : rbFiltroNaoAprovadas.Checked ? "Não Aprovadas" : "Todas";
            string filtro = $"Situação: {status} | Exibidos: {_lista.Count} registro(s) | Emissão: {DateTime.Now:dd/MM/yyyy HH:mm}";
            RelatorioComercialHelper.AbrirPropostaListagem(this, _lista, filtro);
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
