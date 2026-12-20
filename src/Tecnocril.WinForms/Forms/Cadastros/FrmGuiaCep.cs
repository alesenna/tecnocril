using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.External;
using Tecnocril.Services.Security;
using Tecnocril.Services.Validation;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmGuiaCep : Form
    {
        private readonly CepRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private CepItem _selecionado;

        public FrmGuiaCep()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new CepRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            UiHelpers.AplicarMascaraCep(txtCep);
        }

        private async void FrmGuiaCep_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text, 300);
                UiHelpers.BindSortableGrid(dgvDados, lista);
                lblContador.Text = $"{lista.Count} registro(s) exibido(s) (máx. 300)";
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                    {
                        if (r.DataBoundItem is CepItem c && c.Id == selId.Value)
                        {
                            r.Selected = true;
                            dgvDados.CurrentCell = r.Cells[0];
                            Preencher(c);
                            return;
                        }
                    }
                }
                if (lista.Count > 0) Preencher(lista[0]); else Limpar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar CEPs: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is CepItem c) Preencher(c);
        }

        private void Preencher(CepItem c)
        {
            _selecionado = c;
            txtId.Text = c.Id > 0 ? c.Id.ToString() : "(novo)";
            txtCep.Text = DocumentoValidator.FormatarCep(c.Cep);
            txtTipoLog.Text = c.TipoLog;
            txtLogradouro.Text = c.Logradouro;
            txtBairro.Text = c.Bairro;
            txtCidade.Text = c.Cidade;
            txtUf.Text = c.Uf;
            btnExcluir.Enabled = c.Id > 0;
        }

        private void Limpar()
        {
            _selecionado = new CepItem();
            Preencher(_selecionado);
            txtCep.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnConsultarApi_Click(object sender, EventArgs e)
        {
            string dig = DocumentoValidator.SomenteDigitos(txtCep.Text);
            if (dig.Length != 8)
            {
                MessageBox.Show("Informe um CEP com 8 dígitos para consultar nos Correios (API).", "Consulta de CEP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCep.Focus();
                return;
            }

            Cursor prev = Cursor;
            Cursor = Cursors.WaitCursor;
            btnConsultarApi.Enabled = false;
            try
            {
                var res = await new ViaCepService().BuscarEnderecoAsync(dig);
                if (!res.Encontrado)
                {
                    MessageBox.Show(res.MensagemErro ?? "CEP não encontrado na API dos Correios.", "Consulta de CEP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                txtCep.Text = res.Cep;
                SepararTipoLogradouro(res.Logradouro, out string tipo, out string logr);
                txtTipoLog.Text = tipo;
                txtLogradouro.Text = logr;
                txtBairro.Text = res.Bairro;
                txtCidade.Text = res.Localidade;
                txtUf.Text = res.Uf;
                MessageBox.Show($"CEP localizado via {res.Fonte}. Clique em 'Salvar' para gravar/atualizar na base local.", "Consulta de CEP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar API de CEP: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConsultarApi.Enabled = true;
                Cursor = prev;
            }
        }

        private static void SepararTipoLogradouro(string completo, out string tipo, out string logradouro)
        {
            tipo = string.Empty;
            logradouro = (completo ?? string.Empty).Trim();
            int idx = logradouro.IndexOf(' ');
            if (idx > 0 && idx <= 12)
            {
                tipo = logradouro.Substring(0, idx).Trim();
                logradouro = logradouro.Substring(idx + 1).Trim();
            }
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            string dig = DocumentoValidator.SomenteDigitos(txtCep.Text);
            if (dig.Length != 8)
            {
                MessageBox.Show("Informe um CEP válido com 8 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCep.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("Informe a cidade.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Focus();
                return;
            }

            var c = _selecionado ?? new CepItem();
            c.Cep = dig;
            c.TipoLog = txtTipoLog.Text.Trim();
            c.Logradouro = txtLogradouro.Text.Trim();
            c.Bairro = txtBairro.Text.Trim();
            c.Cidade = txtCidade.Text.Trim();
            c.Uf = txtUf.Text.Trim().ToUpperInvariant();

            btnSalvar.Enabled = false;
            try
            {
                if (c.Id == 0) c.Id = await _repo.InserirAsync(c);
                else await _repo.AtualizarAsync(c);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CEP_SALVO", $"{c.Cep} - {c.Logradouro}");
                MessageBox.Show("CEP salvo com sucesso.", "Guia de CEP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(c.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar CEP: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSalvar.Enabled = true;
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.Id == 0) return;
            if (MessageBox.Show($"Excluir o CEP '{_selecionado.Cep}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.Id);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CEP_EXCLUIDO", _selecionado.Cep);
                await CarregarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir CEP: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
