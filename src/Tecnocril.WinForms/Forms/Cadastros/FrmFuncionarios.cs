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
    public partial class FrmFuncionarios : Form
    {
        private readonly FuncionarioRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private Funcionario _selecionado;

        public FrmFuncionarios()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FuncionarioRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            UiHelpers.AplicarMascaraCpf(txtCpf, errorProvider);
            UiHelpers.AplicarMascaraCep(txtCep);
        }

        private async void FrmFuncionarios_Load(object sender, EventArgs e)
        {
            await CarregarCombosAsync();
            await CarregarAsync();
        }

        private async Task CarregarCombosAsync()
        {
            try
            {
                var funcoes = await _repo.ListarFuncoesAsync();
                cmbFuncao.Items.Clear();
                foreach (var f in funcoes)
                    if (!string.IsNullOrWhiteSpace(f.Descricao)) cmbFuncao.Items.Add(f.Descricao);

                var setores = await _repo.ListarSetoresAsync();
                cmbSetor.Items.Clear();
                foreach (var s in setores)
                    if (!string.IsNullOrWhiteSpace(s.Descricao)) cmbSetor.Items.Add(s.Descricao);
            }
            catch { }
        }

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text, chkSomenteAtivos.Checked, 500);
                UiHelpers.BindSortableGrid(dgvDados, lista);
                lblTotal.Text = $"{lista.Count} funcionário(s)";
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                    {
                        if (r.DataBoundItem is Funcionario f && f.CodFunc == selId.Value)
                        {
                            r.Selected = true;
                            dgvDados.CurrentCell = r.Cells[0];
                            await PreencherAsync(f);
                            return;
                        }
                    }
                }
                if (lista.Count > 0) await PreencherAsync(lista[0]); else Limpar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar funcionários: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is Funcionario f)
                await PreencherAsync(f);
        }

        private async Task PreencherAsync(Funcionario f)
        {
            _selecionado = f;
            txtCodigo.Text = f.CodFunc > 0 ? f.CodFunc.ToString() : "(novo)";
            txtChapa.Text = f.Chapa;
            txtNome.Text = f.Nome;
            txtCpf.Text = DocumentoValidator.FormatarCpf(f.Cpf);
            errorProvider.SetError(txtCpf, string.Empty);
            txtRg.Text = f.Rg;
            txtOrgao.Text = f.OrgaoEmissor;
            UiHelpers.SetOptionalDate(dtpEmissao, f.DataEmissao);
            txtUfEmissor.Text = f.UfEmissor;
            UiHelpers.SetOptionalDate(dtpNascimento, f.DataNascimento);
            txtTel.Text = f.Tel;
            txtCelular.Text = f.Celular;
            txtEmail.Text = f.Email;
            txtCep.Text = DocumentoValidator.FormatarCep(f.Cep);
            txtTipoLog.Text = f.TipoLogradouro;
            txtEndResid.Text = f.EndResid;
            txtNumero.Text = f.Numero;
            txtComp.Text = f.Comp;
            txtBairro.Text = f.Bairro;
            txtCidade.Text = f.Cidade;
            txtUf.Text = f.Uf;
            txtFilhoDe.Text = f.FilhoDe;
            txtNacionalidade.Text = f.Nacionalidade;
            txtEscolaridade.Text = f.GrauEscolaridade;

            // Profissional
            UiHelpers.SetOptionalDate(dtpAdmissao, f.DataAdmissao);
            UiHelpers.SetOptionalDate(dtpDemissao, f.DataDemissao);
            cmbFuncao.Text = f.Funcao;
            cmbSetor.Text = f.Setor;
            txtAtividade.Text = f.Atividade;
            txtTipoFunc.Text = f.TipoFunc;
            cmbAtivo.Text = string.IsNullOrWhiteSpace(f.Ativo) ? "ATIVO" : f.Ativo;
            txtStatus.Text = f.Status;
            txtPosicao.Text = f.Posicao;
            txtCtps.Text = f.NumCtps;
            txtSerieCtps.Text = f.SerieCtps;
            txtPis.Text = f.NumPis;
            txtHoras.Text = f.HorasTrabalhadas;
            numSalHora.Value = Math.Min(numSalHora.Maximum, Math.Max(0, f.SalHora));
            numSalFamilia.Value = Math.Min(numSalFamilia.Maximum, Math.Max(0, f.SalFamilia));
            chkComissionado.Checked = string.Equals(f.Comissionado, "SIM", StringComparison.OrdinalIgnoreCase) || string.Equals(f.Comissionado, "S", StringComparison.OrdinalIgnoreCase);
            numComissao.Value = Math.Min(numComissao.Maximum, Math.Max(0, f.Comissao));
            chkValeTransporte.Checked = string.Equals(f.ValeTransporte, "S", StringComparison.OrdinalIgnoreCase) || string.Equals(f.ValeTransporte, "SIM", StringComparison.OrdinalIgnoreCase);
            chkSindicato.Checked = string.Equals(f.FiliadoSindicato, "S", StringComparison.OrdinalIgnoreCase) || string.Equals(f.FiliadoSindicato, "SIM", StringComparison.OrdinalIgnoreCase);
            numValorSindicato.Value = Math.Min(numValorSindicato.Maximum, Math.Max(0, f.ValorSindicato));
            txtConta01.Text = f.Conta01;
            txtConta02.Text = f.Conta02;
            txtObs.Text = f.ObsFunc;

            btnExcluir.Enabled = f.CodFunc > 0;
            bool salvo = f.CodFunc > 0;
            btnAddDep.Enabled = btnRemDep.Enabled = salvo;
            btnAddEsp.Enabled = btnRemEsp.Enabled = salvo;
            btnAddOcor.Enabled = btnRemOcor.Enabled = salvo;

            await CarregarSubTabelasAsync(f.CodFunc);
        }

        private async Task CarregarSubTabelasAsync(int codFunc)
        {
            if (codFunc <= 0)
            {
                UiHelpers.BindSortableGrid(dgvDependentes, Array.Empty<FuncionarioDependente>());
                UiHelpers.BindSortableGrid(dgvEspecialidades, Array.Empty<FuncionarioEspecialidade>());
                UiHelpers.BindSortableGrid(dgvOcorrencias, Array.Empty<FuncionarioOcorrencia>());
                return;
            }

            try
            {
                UiHelpers.BindSortableGrid(dgvDependentes, await _repo.ListarDependentesAsync(codFunc));
                UiHelpers.BindSortableGrid(dgvEspecialidades, await _repo.ListarEspecialidadesAsync(codFunc));
                UiHelpers.BindSortableGrid(dgvOcorrencias, await _repo.ListarOcorrenciasAsync(codFunc));
            }
            catch { }
        }

        private void Limpar()
        {
            _selecionado = new Funcionario { Ativo = "ATIVO" };
            _ = PreencherAsync(_selecionado);
            tabDados.SelectedIndex = 0;
            txtNome.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private async void ChkSomenteAtivos_CheckedChanged(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnBuscarCep_Click(object sender, EventArgs e)
            => await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndResid, txtBairro, txtCidade, txtUf, txtNumero, false);

        private async void TxtCep_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEndResid.Text))
                await UiHelpers.BuscarCepApiAsync(this, txtCep, txtEndResid, txtBairro, txtCidade, txtUf, txtNumero, true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do funcionário.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabDados.SelectedIndex = 0;
                txtNome.Focus();
                return;
            }

            string cpfDig = DocumentoValidator.SomenteDigitos(txtCpf.Text);
            if (cpfDig.Length > 0 && !DocumentoValidator.ValidarCpf(cpfDig))
            {
                MessageBox.Show("O CPF informado é inválido.", "Validação de CPF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabDados.SelectedIndex = 0;
                txtCpf.Focus();
                return;
            }

            var f = _selecionado ?? new Funcionario();
            f.Chapa = txtChapa.Text.Trim();
            f.Nome = txtNome.Text.Trim();
            f.Cpf = cpfDig.Length > 0 ? DocumentoValidator.FormatarCpf(cpfDig) : string.Empty;
            f.Rg = txtRg.Text.Trim();
            f.OrgaoEmissor = txtOrgao.Text.Trim();
            f.DataEmissao = UiHelpers.GetOptionalDate(dtpEmissao);
            f.UfEmissor = txtUfEmissor.Text.Trim().ToUpperInvariant();
            f.DataNascimento = UiHelpers.GetOptionalDate(dtpNascimento);
            f.Tel = txtTel.Text.Trim();
            f.Celular = txtCelular.Text.Trim();
            f.Email = txtEmail.Text.Trim();
            f.Cep = DocumentoValidator.FormatarCep(txtCep.Text);
            f.TipoLogradouro = txtTipoLog.Text.Trim();
            f.EndResid = txtEndResid.Text.Trim();
            f.Numero = txtNumero.Text.Trim();
            f.Comp = txtComp.Text.Trim();
            f.Bairro = txtBairro.Text.Trim();
            f.Cidade = txtCidade.Text.Trim();
            f.Uf = txtUf.Text.Trim().ToUpperInvariant();
            f.FilhoDe = txtFilhoDe.Text.Trim();
            f.Nacionalidade = txtNacionalidade.Text.Trim();
            f.GrauEscolaridade = txtEscolaridade.Text.Trim();

            f.DataAdmissao = UiHelpers.GetOptionalDate(dtpAdmissao);
            f.DataDemissao = UiHelpers.GetOptionalDate(dtpDemissao);
            f.Funcao = cmbFuncao.Text.Trim();
            f.Setor = cmbSetor.Text.Trim();
            f.Atividade = txtAtividade.Text.Trim();
            f.TipoFunc = txtTipoFunc.Text.Trim();
            f.Ativo = string.IsNullOrWhiteSpace(cmbAtivo.Text) ? "ATIVO" : cmbAtivo.Text.Trim();
            f.Status = txtStatus.Text.Trim();
            f.Posicao = txtPosicao.Text.Trim();
            f.NumCtps = txtCtps.Text.Trim();
            f.SerieCtps = txtSerieCtps.Text.Trim();
            f.NumPis = txtPis.Text.Trim();
            f.HorasTrabalhadas = txtHoras.Text.Trim();
            f.SalHora = numSalHora.Value;
            f.SalFamilia = (int)numSalFamilia.Value;
            f.Comissionado = chkComissionado.Checked ? "SIM" : "NAO";
            f.Comissao = numComissao.Value;
            f.ValeTransporte = chkValeTransporte.Checked ? "S" : "N";
            f.FiliadoSindicato = chkSindicato.Checked ? "S" : "N";
            f.ValorSindicato = numValorSindicato.Value;
            f.Conta01 = txtConta01.Text.Trim();
            f.Conta02 = txtConta02.Text.Trim();
            f.ObsFunc = txtObs.Text.Trim();

            btnSalvar.Enabled = false;
            try
            {
                if (f.CodFunc == 0) f.CodFunc = await _repo.InserirAsync(f);
                else await _repo.AtualizarAsync(f);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "RH", "FUNCIONARIO_SALVO", $"{f.CodFunc} - {f.Nome}");
                MessageBox.Show("Funcionário salvo com sucesso.", "Funcionários", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(f.CodFunc);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar funcionário: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSalvar.Enabled = true;
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodFunc == 0) return;
            if (MessageBox.Show($"Excluir funcionário '{_selecionado.Nome}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodFunc);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "RH", "FUNCIONARIO_EXCLUIDO", _selecionado.Nome);
                await CarregarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Dependentes ---
        private async void BtnAddDep_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodFunc <= 0) return;
            if (string.IsNullOrWhiteSpace(txtDepNome.Text)) { MessageBox.Show("Informe o nome do dependente.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                await _repo.AdicionarDependenteAsync(new FuncionarioDependente
                {
                    CodFunc = _selecionado.CodFunc,
                    Nome = txtDepNome.Text.Trim(),
                    DataNasc = UiHelpers.GetOptionalDate(dtpDepNasc),
                    Sexo = cmbDepSexo.Text
                });
                txtDepNome.Clear();
                await CarregarSubTabelasAsync(_selecionado.CodFunc);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao adicionar dependente: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnRemDep_Click(object sender, EventArgs e)
        {
            if (dgvDependentes.CurrentRow?.DataBoundItem is FuncionarioDependente d)
            {
                await _repo.RemoverDependenteAsync(d.CodDependente);
                await CarregarSubTabelasAsync(_selecionado.CodFunc);
            }
        }

        // --- Especialidades ---
        private async void BtnAddEsp_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodFunc <= 0) return;
            if (string.IsNullOrWhiteSpace(txtEspDesc.Text)) { MessageBox.Show("Informe a especialidade.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                await _repo.AdicionarEspecialidadeAsync(_selecionado.CodFunc, txtEspDesc.Text.Trim());
                txtEspDesc.Clear();
                await CarregarSubTabelasAsync(_selecionado.CodFunc);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao adicionar especialidade: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnRemEsp_Click(object sender, EventArgs e)
        {
            if (dgvEspecialidades.CurrentRow?.DataBoundItem is FuncionarioEspecialidade esp)
            {
                await _repo.RemoverEspecialidadeAsync(esp.Codigo);
                await CarregarSubTabelasAsync(_selecionado.CodFunc);
            }
        }

        // --- Ocorrencias ---
        private async void BtnAddOcor_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodFunc <= 0) return;
            if (string.IsNullOrWhiteSpace(txtOcorDesc.Text)) { MessageBox.Show("Informe a descrição da ocorrência.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                await _repo.AdicionarOcorrenciaAsync(new FuncionarioOcorrencia
                {
                    CodFunc = _selecionado.CodFunc,
                    Data = dtpOcorData.Value.Date,
                    Tipo = txtOcorTipo.Text.Trim(),
                    Descricao = txtOcorDesc.Text.Trim()
                });
                txtOcorTipo.Clear();
                txtOcorDesc.Clear();
                await CarregarSubTabelasAsync(_selecionado.CodFunc);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao adicionar ocorrência: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnRemOcor_Click(object sender, EventArgs e)
        {
            if (dgvOcorrencias.CurrentRow?.DataBoundItem is FuncionarioOcorrencia o)
            {
                await _repo.RemoverOcorrenciaAsync(o.Codigo);
                await CarregarSubTabelasAsync(_selecionado.CodFunc);
            }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
