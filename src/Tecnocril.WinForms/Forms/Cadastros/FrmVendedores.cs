using System;
using System.Globalization;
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
    public partial class FrmVendedores : Form
    {
        private readonly VendedorRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private Vendedor _selecionado;

        public FrmVendedores()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new VendedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpf(txtCpf, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            txtCep.Leave += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtEndereco.Text))
                    await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndereco, txtBairro, txtCidade, txtUf, txtNumero, silencioso: true);
            };
        }

        private async void FrmVendedores_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvVendedores, lista);
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvVendedores.Rows)
                        if (r.DataBoundItem is Vendedor v && v.CodVendedor == selId.Value)
                        {
                            r.Selected = true; dgvVendedores.CurrentCell = r.Cells[0]; Preencher(v); return;
                        }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar vendedores: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvVendedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVendedores.CurrentRow?.DataBoundItem is Vendedor v) Preencher(v);
        }

        private void Preencher(Vendedor v)
        {
            _selecionado = v;
            txtId.Text = v.CodVendedor > 0 ? v.CodVendedor.ToString() : "(novo)";
            txtNome.Text = v.NomeVendedor;
            txtSobrenome.Text = v.Sobrenome;
            txtSigla.Text = v.Sigla;
            txtCpf.Text = v.Cpf;
            txtRg.Text = v.CartIdent;
            txtComissao.Text = v.Comissao.ToString("0.00");
            chkAtivo.Checked = !string.Equals(v.Ativo, "NAO", StringComparison.OrdinalIgnoreCase);
            txtCep.Text = v.Cep;
            txtEndereco.Text = v.Endereco;
            txtNumero.Text = v.Numero;
            txtBairro.Text = v.Bairro;
            txtCidade.Text = v.Cidade;
            txtUf.Text = v.Estado;
            txtTelefone.Text = v.Tel;
            txtCelular.Text = v.Celular;
            txtEmail.Text = v.Email;
            txtObs.Text = UiHelpers.LimparRtf(v.Obs);
            UiHelpers.SetOptionalDate(dtpAdmissao, v.DataAdmissao);
            UiHelpers.SetOptionalDate(dtpDemissao, v.DataDemissao);
            btnExcluir.Enabled = v.CodVendedor > 0;
        }

        private void Limpar() { _selecionado = new Vendedor { Ativo = "SIM" }; Preencher(_selecionado); txtNome.Focus(); }
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private async void BtnBuscarCep_Click(object sender, EventArgs e) => await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndereco, txtBairro, txtCidade, txtUf, txtNumero);
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Informe o nome do vendedor.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!string.IsNullOrWhiteSpace(txtCpf.Text) && !DocumentoValidator.ValidarCpf(txtCpf.Text) &&
                MessageBox.Show("O CPF informado parece inválido. Salvar mesmo assim?", "Validação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            decimal.TryParse(txtComissao.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal comissao);

            var v = _selecionado ?? new Vendedor();
            v.NomeVendedor = txtNome.Text.Trim();
            v.Sobrenome = txtSobrenome.Text.Trim();
            v.Sigla = txtSigla.Text.Trim().ToUpperInvariant();
            v.Cpf = txtCpf.Text.Trim();
            v.CartIdent = txtRg.Text.Trim();
            v.Comissao = comissao;
            v.Ativo = chkAtivo.Checked ? "SIM" : "NAO";
            v.Cep = txtCep.Text.Trim();
            v.Endereco = txtEndereco.Text.Trim();
            v.Numero = txtNumero.Text.Trim();
            v.Bairro = txtBairro.Text.Trim();
            v.Cidade = txtCidade.Text.Trim();
            v.Estado = txtUf.Text.Trim().ToUpperInvariant();
            v.Tel = txtTelefone.Text.Trim();
            v.Celular = txtCelular.Text.Trim();
            v.Email = txtEmail.Text.Trim();
            v.Obs = txtObs.Text.Trim();
            v.DataAdmissao = UiHelpers.GetOptionalDate(dtpAdmissao);
            v.DataDemissao = UiHelpers.GetOptionalDate(dtpDemissao);

            btnSalvar.Enabled = false;
            try
            {
                if (v.CodVendedor == 0) v.CodVendedor = await _repo.InserirAsync(v);
                else await _repo.AtualizarAsync(v);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "VENDEDOR_SALVO", v.NomeCompleto);
                MessageBox.Show("Vendedor salvo com sucesso.", "Vendedores", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(v.CodVendedor);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar vendedor: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodVendedor == 0) return;
            if (MessageBox.Show($"Excluir vendedor '{_selecionado.NomeCompleto}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodVendedor);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "VENDEDOR_EXCLUIDO", _selecionado.NomeCompleto);
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
