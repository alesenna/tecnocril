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
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteRepository _repo;
        private readonly VendedorRepository _vendRepo;
        private readonly UsuarioRepository _userRepo;
        private List<Vendedor> _vendedores = new List<Vendedor>();
        private Cliente _selecionado;

        public FrmClientes()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new ClienteRepository(factory);
            _vendRepo = new VendedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            UiHelpers.AplicarMascaraCpfCnpj(txtCgc, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
            txtCep.Leave += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtEndereco.Text))
                    await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndereco, txtBairro, txtCidade, txtUf, txtNumero, silencioso: true);
            };
        }

        private async void FrmClientes_Load(object sender, EventArgs e)
        {
            var vends = new List<Vendedor> { new Vendedor { CodVendedor = 0, NomeVendedor = "(Nenhum)" } };
            vends.AddRange(await _vendRepo.ListarAsync());
            _vendedores = vends;
            cboVendedor.DataSource = _vendedores;
            cboVendedor.DisplayMember = "NomeCompleto";
            cboVendedor.ValueMember = "CodVendedor";
            await CarregarAsync();
        }

        private async Task CarregarAsync(int? selecionarId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvClientes, lista);
                lblTotal.Text = $"{lista.Count:N0} registro(s)";

                if (selecionarId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvClientes.Rows)
                        if (r.DataBoundItem is Cliente c && c.Codigo == selecionarId.Value)
                        {
                            r.Selected = true;
                            dgvClientes.CurrentCell = r.Cells[0];
                            Preencher(c);
                            return;
                        }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is Cliente c) Preencher(c);
        }

        private void Preencher(Cliente c)
        {
            _selecionado = c;
            txtCodigo.Text = c.Codigo > 0 ? c.Codigo.ToString() : "(novo)";
            txtRazaoSocial.Text = c.RazaoSocial;
            txtNomeFantasia.Text = c.NomeFantasia;
            txtCgc.Text = c.Cgc;
            txtInsc.Text = c.Insc;
            txtCep.Text = c.Cep;
            txtEndereco.Text = c.Endereco;
            txtNumero.Text = c.Numero;
            txtComplemento.Text = c.Complemento;
            txtBairro.Text = c.Bairro;
            txtCidade.Text = c.Cidade;
            txtUf.Text = c.Estado;
            txtTelefone.Text = c.Telefone;
            txtFax.Text = c.Fax;
            txtContato.Text = c.Contato;
            txtEmail.Text = c.Email;
            txtObs.Text = c.Obs;
            UiHelpers.SetOptionalDate(dtpCadastro, c.DataCadastro ?? DateTime.Today);
            var fv = c.CodVendedor.HasValue ? _vendedores.FirstOrDefault(v => v.CodVendedor == c.CodVendedor.Value) : _vendedores.FirstOrDefault();
            if (fv != null) cboVendedor.SelectedItem = fv;
            btnExcluir.Enabled = c.Codigo > 0;
        }

        private void Limpar()
        {
            _selecionado = new Cliente { DataCadastro = DateTime.Today };
            Preencher(_selecionado);
            txtRazaoSocial.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void TxtPesquisa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnPesquisar_Click(sender, EventArgs.Empty); }
        }

        private async void BtnBuscarCep_Click(object sender, EventArgs e)
            => await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndereco, txtBairro, txtCidade, txtUf, txtNumero);

        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text))
            {
                MessageBox.Show("Informe a Razão Social do cliente.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRazaoSocial.Focus();
                return;
            }
            if (!DocumentoValidator.ValidarCpfOuCnpj(txtCgc.Text) &&
                MessageBox.Show("O CPF/CNPJ informado parece inválido. Deseja salvar mesmo assim?", "Validação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var vend = cboVendedor.SelectedItem as Vendedor;
            var c = _selecionado ?? new Cliente();
            c.RazaoSocial = txtRazaoSocial.Text.Trim();
            c.NomeFantasia = txtNomeFantasia.Text.Trim();
            c.Cgc = txtCgc.Text.Trim();
            c.Insc = txtInsc.Text.Trim();
            c.Cep = txtCep.Text.Trim();
            c.Endereco = txtEndereco.Text.Trim();
            c.Numero = txtNumero.Text.Trim();
            c.Complemento = txtComplemento.Text.Trim();
            c.Bairro = txtBairro.Text.Trim();
            c.Cidade = txtCidade.Text.Trim();
            c.Estado = txtUf.Text.Trim().ToUpperInvariant();
            c.Telefone = txtTelefone.Text.Trim();
            c.Fax = txtFax.Text.Trim();
            c.Contato = txtContato.Text.Trim();
            c.Email = txtEmail.Text.Trim();
            c.Obs = txtObs.Text.Trim();
            c.DataCadastro = UiHelpers.GetOptionalDate(dtpCadastro) ?? DateTime.Today;
            c.CodVendedor = (vend != null && vend.CodVendedor > 0) ? vend.CodVendedor : (int?)null;
            c.Vendedor = (vend != null && vend.CodVendedor > 0) ? vend.NomeCompleto : string.Empty;

            btnSalvar.Enabled = false;
            try
            {
                if (c.Codigo == 0)
                {
                    c.Codigo = await _repo.InserirAsync(c);
                    await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CLIENTE_CRIADO", $"{c.Codigo} - {c.RazaoSocial}");
                }
                else
                {
                    await _repo.AtualizarAsync(c);
                    await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CLIENTE_ALTERADO", $"{c.Codigo} - {c.RazaoSocial}");
                }
                MessageBox.Show("Cliente salvo com sucesso.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(c.Codigo);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar cliente: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSalvar.Enabled = true; }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.Codigo == 0) return;
            if (MessageBox.Show($"Confirma excluir o cliente '{_selecionado.RazaoSocial}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CLIENTE_EXCLUIDO", $"{_selecionado.Codigo} - {_selecionado.RazaoSocial}");
                await CarregarAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir cliente: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
