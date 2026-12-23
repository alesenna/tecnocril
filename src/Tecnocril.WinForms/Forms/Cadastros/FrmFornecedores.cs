using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.Services.Validation;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmFornecedores : Form
    {
        private readonly FornecedorRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private Fornecedor _selecionado;

        public FrmFornecedores()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new FornecedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCgc, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            txtCep.Leave += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtEndereco.Text))
                    await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndereco, txtBairro, txtCidade, txtUf, txtNumero, silencioso: true);
            };
        }

        private async void FrmFornecedores_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvDados, lista);
                lblTotal.Text = $"{lista.Count:N0} registro(s)";
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                        if (r.DataBoundItem is Fornecedor f && f.Codigo == selId.Value)
                        {
                            r.Selected = true; dgvDados.CurrentCell = r.Cells[0]; Preencher(f); return;
                        }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar fornecedores: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is Fornecedor f) Preencher(f);
        }

        private void Preencher(Fornecedor f)
        {
            _selecionado = f;
            txtCodigo.Text = f.Codigo > 0 ? f.Codigo.ToString() : "(novo)";
            txtRazaoSocial.Text = f.RazaoSocial;
            txtNomeFantasia.Text = f.NomeFantasia;
            txtCgc.Text = f.Cgc;
            txtInsc.Text = f.Insc;
            txtCep.Text = f.Cep;
            txtEndereco.Text = f.Endereco;
            txtNumero.Text = f.Numero;
            txtComplemento.Text = f.Complemento;
            txtBairro.Text = f.Bairro;
            txtCidade.Text = f.Cidade;
            txtUf.Text = f.Estado;
            txtTelefone.Text = f.Telefone;
            txtFax.Text = f.Fax;
            txtContato.Text = f.Contato;
            txtEmail.Text = f.Email;
            txtObs.Text = f.Obs;
            UiHelpers.SetOptionalDate(dtpCadastro, f.DataCadastro ?? DateTime.Today);
            btnExcluir.Enabled = f.Codigo > 0;
        }

        private void Limpar() { _selecionado = new Fornecedor { DataCadastro = DateTime.Today }; Preencher(_selecionado); txtRazaoSocial.Focus(); }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void TxtPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnPesquisar_Click(sender, EventArgs.Empty); } }
        private async void BtnBuscarCep_Click(object sender, EventArgs e) => await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndereco, txtBairro, txtCidade, txtUf, txtNumero);
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text)) { MessageBox.Show("Informe a Razão Social.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!DocumentoValidator.ValidarCpfOuCnpj(txtCgc.Text) &&
                MessageBox.Show("O CPF/CNPJ informado parece inválido. Salvar mesmo assim?", "Validação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var f = _selecionado ?? new Fornecedor();
            f.RazaoSocial = txtRazaoSocial.Text.Trim();
            f.NomeFantasia = txtNomeFantasia.Text.Trim();
            f.Cgc = txtCgc.Text.Trim();
            f.Insc = txtInsc.Text.Trim();
            f.Cep = txtCep.Text.Trim();
            f.Endereco = txtEndereco.Text.Trim();
            f.Numero = txtNumero.Text.Trim();
            f.Complemento = txtComplemento.Text.Trim();
            f.Bairro = txtBairro.Text.Trim();
            f.Cidade = txtCidade.Text.Trim();
            f.Estado = txtUf.Text.Trim().ToUpperInvariant();
            f.Telefone = txtTelefone.Text.Trim();
            f.Fax = txtFax.Text.Trim();
            f.Contato = txtContato.Text.Trim();
            f.Email = txtEmail.Text.Trim();
            f.Obs = txtObs.Text.Trim();
            f.DataCadastro = UiHelpers.GetOptionalDate(dtpCadastro) ?? DateTime.Today;

            btnSalvar.Enabled = false;
            try
            {
                if (f.Codigo == 0) f.Codigo = await _repo.InserirAsync(f);
                else await _repo.AtualizarAsync(f);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "FORNECEDOR_SALVO", $"{f.Codigo} - {f.RazaoSocial}");
                MessageBox.Show("Fornecedor salvo com sucesso.", "Fornecedores", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(f.Codigo);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar fornecedor: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.Codigo == 0) return;
            if (MessageBox.Show($"Excluir fornecedor '{_selecionado.RazaoSocial}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "FORNECEDOR_EXCLUIDO", _selecionado.RazaoSocial);
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
