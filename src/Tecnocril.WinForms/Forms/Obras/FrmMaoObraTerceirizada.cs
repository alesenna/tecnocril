using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmMaoObraTerceirizada : Form
    {
        private readonly EmpreiteiroRepository _repo;
        private readonly PedidoRepository _pedRepo;
        private readonly UsuarioRepository _userRepo;

        private List<EmpreiteiroLevantamento> _lista = new List<EmpreiteiroLevantamento>();
        private int _indiceAtual = -1;
        private EmpreiteiroLevantamento _atual;
        private List<EmpreiteiroItem> _itens = new List<EmpreiteiroItem>();
        private bool _emEdicao;

        public FrmMaoObraTerceirizada()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new EmpreiteiroRepository(factory);
            _pedRepo = new PedidoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmMaoObraTerceirizada_Load(object sender, EventArgs e)
        {
            await PesquisarMaoObraAsync();
            await PesquisarObrasAsync();
            tabMain.SelectedTab = tabPesqMaoObra;
        }

        private async Task PesquisarMaoObraAsync(int? selId = null)
        {
            try
            {
                _lista = await _repo.ListarAsync(txtPesqEmpresa.Text, txtPesqObraMO.Text, txtPesqPropMO.Text, 500);
                UiHelpers.BindSortableGrid(dgvPesqMaoObra, _lista);
                lblTotalMO.Text = $"{_lista.Count} levantamento(s)";

                if (selId.HasValue)
                {
                    int idx = _lista.FindIndex(x => x.Codigo == selId.Value);
                    if (idx >= 0) { await CarregarIndiceAsync(idx); return; }
                }

                if (_lista.Count > 0) await CarregarIndiceAsync(0);
                else { _indiceAtual = -1; _atual = null; LimparCampos(); }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar levantamentos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task PesquisarObrasAsync()
        {
            try
            {
                var obras = await _pedRepo.ListarOrdensServicoAsync(txtObraProp.Text, txtObraEnd.Text, txtObraCli.Text, "", false, 500);
                UiHelpers.BindSortableGrid(dgvObras, obras);
            }
            catch { }
        }

        private async Task CarregarIndiceAsync(int idx)
        {
            if (idx < 0 || idx >= _lista.Count) return;
            _indiceAtual = idx;
            await ExibirAsync(_lista[idx]);
        }

        private async Task ExibirAsync(EmpreiteiroLevantamento h)
        {
            _atual = h;
            txtCodigo.Text = h.Codigo > 0 ? h.Codigo.ToString() : "(novo)";
            txtEmpresa.Text = h.Empresa;
            UiHelpers.SetOptionalDate(dtpData, h.Data);
            txtCodProp.Text = h.CodProp.HasValue ? h.CodProp.Value.ToString() : string.Empty;
            txtObra.Text = h.Obra;
            txtPropostaN.Text = h.PropostaN;
            txtPedidoN.Text = h.PedidoN;
            txtCliente.Text = h.RazaoSocial;

            _itens = h.Codigo > 0 ? await _repo.ListarItensAsync(h.Codigo) : new List<EmpreiteiroItem>();
            BindItens();
            AtualizarTotalGeral();
        }

        private void LimparCampos()
        {
            _atual = new EmpreiteiroLevantamento { Data = DateTime.Today };
            _itens = new List<EmpreiteiroItem>();
            txtCodigo.Text = "(novo)"; txtEmpresa.Clear(); UiHelpers.SetOptionalDate(dtpData, DateTime.Today);
            txtCodProp.Clear(); txtObra.Clear(); txtPropostaN.Clear(); txtPedidoN.Clear(); txtCliente.Clear();
            txtTotalGeral.Text = "0,00";
            BindItens();
        }

        private void BindItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            dgvItens.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn c in dgvItens.Columns)
            {
                bool ed = c.DataPropertyName == "Qude" || c.DataPropertyName == "Unid" || c.DataPropertyName == "Descricao" || c.DataPropertyName == "PrecoUnit";
                c.ReadOnly = !_emEdicao || !ed;
            }
        }

        private void AtualizarTotalGeral()
        {
            decimal tot = 0m;
            foreach (var it in _itens) { it.Recalcular(); tot += it.ValorTot; }
            txtTotalGeral.Text = tot.ToString("N2");
            if (_atual != null) _atual.ValorTotalGeral = tot;
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;
            lblStatus.Text = editando ? (_atual?.Codigo > 0 ? "Alterando Dados" : "Novo Lançamento") : "Visualização";

            btnAlterar.Enabled = btnNovo.Enabled = btnExcluir.Enabled = btnAnterior.Enabled = btnProximo.Enabled = !editando;
            btnSalvar.Enabled = btnCancelar.Enabled = editando;

            txtEmpresa.ReadOnly = !editando;
            dtpData.Enabled = editando;
            txtObra.ReadOnly = !editando;
            txtPropostaN.ReadOnly = !editando;
            txtPedidoN.ReadOnly = !editando;
            txtCliente.ReadOnly = !editando;
            btnCadMetragem.Enabled = btnExcluirMetragem.Enabled = btnGerarTotal.Enabled = editando;
            BindItens();
        }

        // --- Navegação e CRUD ---
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indiceAtual > 0) await CarregarIndiceAsync(_indiceAtual - 1); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indiceAtual + 1 < _lista.Count) await CarregarIndiceAsync(_indiceAtual + 1); }
        private void BtnLocalizar_Click(object sender, EventArgs e) => tabMain.SelectedTab = tabPesqMaoObra;

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtEmpresa.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione um lançamento para alterar.", "Mão de Obra Terceirizada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtEmpresa.Focus();
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;
            if (string.IsNullOrWhiteSpace(txtEmpresa.Text))
            {
                MessageBox.Show("Informe a Empresa Contratada / Empreiteiro.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmpresa.Focus();
                return;
            }

            btnSalvar.Enabled = false;
            try
            {
                dgvItens.EndEdit();
                AtualizarTotalGeral();

                _atual.Empresa = txtEmpresa.Text.Trim();
                _atual.Data = UiHelpers.GetOptionalDate(dtpData) ?? DateTime.Today;
                _atual.CodProp = int.TryParse(txtCodProp.Text.Trim(), out int cp) ? cp : (int?)null;
                _atual.Obra = txtObra.Text.Trim();
                _atual.PropostaN = txtPropostaN.Text.Trim();
                _atual.PedidoN = txtPedidoN.Text.Trim();
                _atual.RazaoSocial = txtCliente.Text.Trim();

                int id = await _repo.SalvarAsync(_atual, _itens);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "EMPREITEIRO_SALVO", $"Cód {id} - {_atual.Empresa} ({_atual.Obra})");

                DefinirModoEdicao(false);
                lblStatus.Text = "Dados salvos";
                MessageBox.Show("Levantamento de Mão de Obra Terceirizada salvo com sucesso!", "Mão de Obra Terceirizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarMaoObraAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar levantamento: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_emEdicao) btnSalvar.Enabled = true;
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            lblStatus.Text = "Edição cancelada";
            if (_indiceAtual >= 0 && _indiceAtual < _lista.Count) await CarregarIndiceAsync(_indiceAtual);
            else LimparCampos();
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            if (MessageBox.Show($"Confirma a exclusão do lançamento Cód. {_atual.Codigo} ({_atual.Empresa})?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                await _repo.ExcluirAsync(_atual.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "EMPREITEIRO_EXCLUIDO", $"Cód {_atual.Codigo} - {_atual.Empresa}");
                MessageBox.Show("Lançamento excluído com sucesso.", "Mão de Obra Terceirizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarMaoObraAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Itens / Metragem ---
        private void BtnCadMetragem_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            _itens.Add(new EmpreiteiroItem { CodLevant = _atual?.Codigo ?? 0, CodProp = _atual?.CodProp, Unid = "m²", Qude = 1m });
            BindItens();
            if (dgvItens.Rows.Count > 0)
                dgvItens.CurrentCell = dgvItens.Rows[dgvItens.Rows.Count - 1].Cells[0];
        }

        private void BtnExcluirMetragem_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvItens.CurrentRow?.DataBoundItem is EmpreiteiroItem it)) return;
            if (MessageBox.Show($"Excluir serviço '{it.Descricao}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _itens.Remove(it);
            BindItens();
            AtualizarTotalGeral();
        }

        private void BtnGerarTotal_Click(object sender, EventArgs e)
        {
            dgvItens.EndEdit();
            AtualizarTotalGeral();
            dgvItens.Refresh();
        }

        private void DgvItens_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            AtualizarTotalGeral();
            dgvItens.Refresh();
        }

        // --- Importar Obra (corrigido: protege contra sobrescrita acidental!) ---
        private void ImportarObraSelecionada()
        {
            if (!(dgvObras.CurrentRow?.DataBoundItem is Pedido o)) return;
            if (!_emEdicao)
            {
                if (MessageBox.Show($"Iniciar um NOVO lançamento de Mão de Obra Terceirizada para a Obra '{o.Obra}' (Prop. {o.PropN})?", "Importar Obra", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                LimparCampos();
                DefinirModoEdicao(true);
            }
            txtCodProp.Text = o.Codigo.ToString();
            txtPropostaN.Text = o.PropN;
            txtPedidoN.Text = o.PedidoN?.ToString() ?? string.Empty;
            txtObra.Text = o.Obra;
            txtCliente.Text = o.RazaoSocial;
            tabMain.SelectedTab = tabDados;
            txtEmpresa.Focus();
        }

        private async void BtnPesqObras_Click(object sender, EventArgs e) => await PesquisarObrasAsync();
        private async void FiltroObra_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarObrasAsync(); dgvObras.Focus(); } }
        private void DgvObras_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) ImportarObraSelecionada(); }
        private void DgvObras_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ImportarObraSelecionada(); } }

        // --- Pesquisa Mão de Obra ---
        private async void BtnPesqMO_Click(object sender, EventArgs e) => await PesquisarMaoObraAsync();
        private async void FiltroMO_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarMaoObraAsync(); dgvPesqMaoObra.Focus(); } }

        private async void AbrirDaPesquisaMOAsync()
        {
            if (dgvPesqMaoObra.CurrentRow?.DataBoundItem is EmpreiteiroLevantamento h)
            {
                int idx = _lista.FindIndex(x => x.Codigo == h.Codigo);
                if (idx >= 0) await CarregarIndiceAsync(idx);
                else await ExibirAsync(h);
                tabMain.SelectedTab = tabDados;
            }
        }

        private void DgvPesqMaoObra_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AbrirDaPesquisaMOAsync(); }
        private void DgvPesqMaoObra_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AbrirDaPesquisaMOAsync(); } }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Salve ou selecione um levantamento para imprimir o acerto.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioObrasHelper.AbrirAcertoMaoObraTerceirizada(this, _atual, _itens);
        }

        private void FrmMaoObraTerceirizada_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { if (!_emEdicao) Close(); }
            else if (e.KeyCode == Keys.F2 && btnNovo.Enabled) BtnNovo_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) BtnCancelar_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) BtnExcluir_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) BtnSalvar_Click(this, EventArgs.Empty);
        }

        private void FrmMaoObraTerceirizada_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Salve ou cancele a edição antes de fechar.", "Mão de Obra Terceirizada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
