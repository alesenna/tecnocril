using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    public partial class FrmCargosSetores : Form
    {
        private readonly FuncionarioRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private FuncaoCargo _funcaoSel;
        private SetorEmpresa _setorSel;

        public FrmCargosSetores()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FuncionarioRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmCargosSetores_Load(object sender, EventArgs e)
        {
            await CarregarFuncoesAsync();
            await CarregarSetoresAsync();
        }

        private async Task CarregarFuncoesAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarFuncoesAsync();
                UiHelpers.BindSortableGrid(dgvFuncoes, lista);
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvFuncoes.Rows)
                    {
                        if (r.DataBoundItem is FuncaoCargo f && f.CodFuncao == selId.Value)
                        {
                            r.Selected = true;
                            dgvFuncoes.CurrentCell = r.Cells[0];
                            PreencherFuncao(f);
                            return;
                        }
                    }
                }
                if (lista.Count > 0) PreencherFuncao(lista[0]); else LimparFuncao();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar cargos/funções: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvFuncoes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFuncoes.CurrentRow?.DataBoundItem is FuncaoCargo f) PreencherFuncao(f);
        }

        private void PreencherFuncao(FuncaoCargo f)
        {
            _funcaoSel = f;
            txtFuncId.Text = f.CodFuncao > 0 ? f.CodFuncao.ToString() : "(novo)";
            txtFuncCod.Text = f.CodigoFuncao;
            txtFuncDesc.Text = f.Descricao;
            numFuncValorHora.Value = Math.Min(numFuncValorHora.Maximum, Math.Max(0, f.ValorHora));
            txtFuncObs.Text = f.Obs;
            btnExcluirFunc.Enabled = f.CodFuncao > 0;
        }

        private void LimparFuncao()
        {
            _funcaoSel = new FuncaoCargo();
            PreencherFuncao(_funcaoSel);
            txtFuncDesc.Focus();
        }

        private void BtnNovaFunc_Click(object sender, EventArgs e) => LimparFuncao();

        private async void BtnSalvarFunc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFuncDesc.Text))
            {
                MessageBox.Show("Informe a descrição da função/cargo.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFuncDesc.Focus();
                return;
            }

            var f = _funcaoSel ?? new FuncaoCargo();
            f.CodigoFuncao = txtFuncCod.Text.Trim();
            f.Descricao = txtFuncDesc.Text.Trim();
            f.ValorHora = numFuncValorHora.Value;
            f.Obs = txtFuncObs.Text.Trim();

            btnSalvarFunc.Enabled = false;
            try
            {
                int id = await _repo.SalvarFuncaoAsync(f);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "RH", "FUNCAO_SALVA", $"{id} - {f.Descricao}");
                MessageBox.Show("Cargo/Função salvo com sucesso.", "Cargos e Setores", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarFuncoesAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar cargo/função: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSalvarFunc.Enabled = true;
            }
        }

        private async void BtnExcluirFunc_Click(object sender, EventArgs e)
        {
            if (_funcaoSel == null || _funcaoSel.CodFuncao == 0) return;
            if (MessageBox.Show($"Excluir função '{_funcaoSel.Descricao}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirFuncaoAsync(_funcaoSel.CodFuncao);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "RH", "FUNCAO_EXCLUIDA", _funcaoSel.Descricao);
                await CarregarFuncoesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Setores ---
        private async Task CarregarSetoresAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarSetoresAsync();
                UiHelpers.BindSortableGrid(dgvSetores, lista);
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvSetores.Rows)
                    {
                        if (r.DataBoundItem is SetorEmpresa s && s.CodSetor == selId.Value)
                        {
                            r.Selected = true;
                            dgvSetores.CurrentCell = r.Cells[0];
                            PreencherSetor(s);
                            return;
                        }
                    }
                }
                if (lista.Count > 0) PreencherSetor(lista[0]); else LimparSetor();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar setores: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSetores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSetores.CurrentRow?.DataBoundItem is SetorEmpresa s) PreencherSetor(s);
        }

        private void PreencherSetor(SetorEmpresa s)
        {
            _setorSel = s;
            txtSetorId.Text = s.CodSetor > 0 ? s.CodSetor.ToString() : "(novo)";
            txtSetorCod.Text = s.CodigoSetor;
            txtSetorDesc.Text = s.Descricao;
            txtSetorObs.Text = s.Obs;
            btnExcluirSetor.Enabled = s.CodSetor > 0;
        }

        private void LimparSetor()
        {
            _setorSel = new SetorEmpresa();
            PreencherSetor(_setorSel);
            txtSetorDesc.Focus();
        }

        private void BtnNovoSetor_Click(object sender, EventArgs e) => LimparSetor();

        private async void BtnSalvarSetor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSetorDesc.Text))
            {
                MessageBox.Show("Informe a descrição do setor.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSetorDesc.Focus();
                return;
            }

            var s = _setorSel ?? new SetorEmpresa();
            s.CodigoSetor = txtSetorCod.Text.Trim();
            s.Descricao = txtSetorDesc.Text.Trim();
            s.Obs = txtSetorObs.Text.Trim();

            btnSalvarSetor.Enabled = false;
            try
            {
                int id = await _repo.SalvarSetorAsync(s);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "RH", "SETOR_SALVO", $"{id} - {s.Descricao}");
                MessageBox.Show("Setor salvo com sucesso.", "Cargos e Setores", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarSetoresAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar setor: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSalvarSetor.Enabled = true;
            }
        }

        private async void BtnExcluirSetor_Click(object sender, EventArgs e)
        {
            if (_setorSel == null || _setorSel.CodSetor == 0) return;
            if (MessageBox.Show($"Excluir setor '{_setorSel.Descricao}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirSetorAsync(_setorSel.CodSetor);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "RH", "SETOR_EXCLUIDO", _setorSel.Descricao);
                await CarregarSetoresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
