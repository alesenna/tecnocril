using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    public partial class FrmPerdaFerramenta : Form
    {
        private readonly FerramentaRepository _repo;
        private readonly FuncionarioRepository _funcRepo;
        private readonly UsuarioRepository _userRepo;

        private List<FerramentaPerda> _lista = new List<FerramentaPerda>();
        private List<Ferramenta> _ferramentas = new List<Ferramenta>();
        private FerramentaPerda _atual;
        private List<FerramentaPerdaItem> _itens = new List<FerramentaPerdaItem>();
        private bool _emEdicao;

        public FrmPerdaFerramenta()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FerramentaRepository(factory);
            _funcRepo = new FuncionarioRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmPerdaFerramenta_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            var funcs = new List<Funcionario> { new Funcionario { CodFunc = 0, Nome = "(Nenhum)" } };
            funcs.AddRange(await _funcRepo.ListarAsync("", false, 2000));
            cboFunc.DisplayMember = nameof(Funcionario.Nome);
            cboFunc.ValueMember = nameof(Funcionario.CodFunc);
            cboFunc.DataSource = funcs;

            _ferramentas = await _repo.ListarFerramentasAsync();
            cboFerramenta.DisplayMember = nameof(Ferramenta.Descricao);
            cboFerramenta.ValueMember = nameof(Ferramenta.CodFerramenta);
            cboFerramenta.DataSource = _ferramentas;

            await PesquisarAsync();
        }

        private async Task PesquisarAsync()
        {
            _lista = await _repo.ListarPerdasAsync(txtPesqFunc.Text, txtPesqObra.Text);
            UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
            if (dgvPesquisa.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                ShowCol(dgvPesquisa, nameof(FerramentaPerda.CodFerraFunc), "Cód.", 65);
                ShowCol(dgvPesquisa, nameof(FerramentaPerda.DataPerda), "Data da Perda", 95, "dd/MM/yyyy");
                ShowCol(dgvPesquisa, nameof(FerramentaPerda.NomeFunc), "Funcionário", 240);
                ShowCol(dgvPesquisa, nameof(FerramentaPerda.EndObra), "Obra / Motivo", 300);
            }
        }

        private async Task AbrirSelecionadoAsync()
        {
            var sel = dgvPesquisa.CurrentRow?.DataBoundItem as FerramentaPerda;
            if (sel == null) return;
            _atual = sel;
            _itens = await _repo.ListarItensPerdaAsync(sel.CodFerraFunc);
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirAtual()
        {
            if (_atual == null)
            {
                txtCodigo.Clear(); cboFunc.SelectedValue = 0; txtNomeFunc.Clear();
                dtpDataPerda.Value = DateTime.Today; txtEndObra.Clear(); txtObs.Clear();
                _itens = new List<FerramentaPerdaItem>();
            }
            else
            {
                txtCodigo.Text = _atual.CodFerraFunc > 0 ? _atual.CodFerraFunc.ToString() : "(Nova)";
                cboFunc.SelectedValue = _atual.CodFunc ?? 0;
                txtNomeFunc.Text = _atual.NomeFunc ?? string.Empty;
                dtpDataPerda.Value = _atual.DataPerda ?? DateTime.Today;
                txtEndObra.Text = _atual.EndObra ?? string.Empty;
                txtObs.Text = _atual.Obs ?? string.Empty;
            }
            AtualizarGridItens();
        }

        private void AtualizarGridItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
            ShowCol(dgvItens, nameof(FerramentaPerdaItem.Atualizado), "Atu.", 48);
            ShowCol(dgvItens, nameof(FerramentaPerdaItem.Qde), "QDE", 80, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(FerramentaPerdaItem.Descricao), "Ferramenta", 250);
            ShowCol(dgvItens, nameof(FerramentaPerdaItem.Modelo), "Modelo", 140);
            ShowCol(dgvItens, nameof(FerramentaPerdaItem.DataPerda), "Data Perda", 90, "dd/MM/yyyy");
            ShowCol(dgvItens, nameof(FerramentaPerdaItem.Obs), "Motivo / Obs.", 180);
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            cboFunc.Enabled = edicao;
            txtNomeFunc.ReadOnly = !edicao;
            dtpDataPerda.Enabled = edicao;
            txtEndObra.ReadOnly = !edicao;
            txtObs.ReadOnly = !edicao;

            cboFerramenta.Enabled = edicao;
            txtQde.ReadOnly = !edicao;
            txtObsItem.ReadOnly = !edicao;
            btnAddItem.Enabled = edicao;
            btnRemItem.Enabled = edicao;
            chkBaixarEstoque.Enabled = edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            lblStatus.Text = edicao ? "Editando perda (estoque só altera ao Salvar)..." : "Modo Consulta";
        }

        private void CboFunc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            var fn = cboFunc.SelectedItem as Funcionario;
            if (fn != null && fn.CodFunc > 0) txtNomeFunc.Text = fn.Nome;
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            var f = cboFerramenta.SelectedItem as Ferramenta;
            if (f == null) return;
            decimal qde = ParseDec(txtQde.Text);
            if (qde <= 0) { MessageBox.Show("Informe a quantidade perdida maior que zero.", "Perda de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtQde.Focus(); return; }

            _itens.Add(new FerramentaPerdaItem
            {
                CodFerramenta = f.CodFerramenta,
                Descricao = f.Descricao,
                Modelo = f.Modelo,
                DataPerda = dtpDataPerda.Value.Date,
                Qde = qde,
                Obs = txtObsItem.Text.Trim(),
                Atualizado = "N"
            });
            AtualizarGridItens();
            txtQde.Clear();
            txtObsItem.Clear();
            cboFerramenta.Focus();
        }

        private void BtnRemItem_Click(object sender, EventArgs e)
        {
            var it = dgvItens.CurrentRow?.DataBoundItem as FerramentaPerdaItem;
            if (it == null) return;
            _itens.Remove(it);
            AtualizarGridItens();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new FerramentaPerda { DataPerda = DateTime.Today };
            _itens = new List<FerramentaPerdaItem>();
            ExibirAtual();
            tabMain.SelectedTab = tabDados; // Bug corrigido do legado: muda para aba antes de focar!
            DefinirModoEdicao(true);
            cboFunc.Focus();
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.CodFerraFunc <= 0) { MessageBox.Show("Selecione uma perda para alterar.", "Perda de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (_itens.Count == 0) { MessageBox.Show("Inclua pelo menos uma ferramenta perdida.", "Perda de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var fn = cboFunc.SelectedItem as Funcionario;
                bool nova = _atual == null || _atual.CodFerraFunc <= 0;
                var cab = _atual ?? new FerramentaPerda();
                cab.CodFunc = (fn != null && fn.CodFunc > 0) ? (int?)fn.CodFunc : null;
                cab.NomeFunc = string.IsNullOrWhiteSpace(txtNomeFunc.Text) ? (fn != null && fn.CodFunc > 0 ? fn.Nome : string.Empty) : txtNomeFunc.Text.Trim();
                cab.DataPerda = dtpDataPerda.Value.Date;
                cab.EndObra = txtEndObra.Text.Trim();
                cab.Obs = txtObs.Text;

                int id = await _repo.SalvarPerdaAsync(cab, _itens, chkBaixarEstoque.Checked);
                cab.CodFerraFunc = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, nova ? "INSERT" : "UPDATE", "fer_perdas", id.ToString(),
                    $"Registrou perda de ferramentas #{id} ({_itens.Count} itens)");

                _atual = cab;
                _itens = await _repo.ListarItensPerdaAsync(id);
                DefinirModoEdicao(false);
                ExibirAtual();
                await PesquisarAsync();
                MessageBox.Show("Perda de ferramentas registrada com sucesso!", "Perda de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar perda: {ex.Message}", "Perda de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_atual != null && _atual.CodFerraFunc > 0) _itens = await _repo.ListarItensPerdaAsync(_atual.CodFerraFunc);
            ExibirAtual();
            lblStatus.Text = "Alteração cancelada (estoque preservado).";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.CodFerraFunc <= 0) return;
            if (MessageBox.Show($"Deseja realmente excluir o registro de perda #{_atual.CodFerraFunc} e restaurar eventual saldo baixado?", "Excluir Perda", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = _atual.CodFerraFunc;
                await _repo.ExcluirPerdaAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "fer_perdas", id.ToString(), $"Excluiu registro de perda #{id}");
                _atual = null;
                ExibirAtual();
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Perda de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnLocalizar_Click(object sender, EventArgs e) { tabMain.SelectedTab = tabPesquisa; txtPesqFunc.Focus(); }
        private void BtnSair_Click(object sender, EventArgs e) => Close();
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirSelecionadoAsync(); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirSelecionadoAsync(); } }

        private void FrmPerdaFerramenta_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape) { if (_emEdicao) BtnCancelar_Click(this, EventArgs.Empty); else Close(); }
        }

        private static void ShowCol(DataGridView dgv, string name, string header, int weight, string fmt = null, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            if (!dgv.Columns.Contains(name)) return;
            var c = dgv.Columns[name];
            c.Visible = true;
            c.HeaderText = header;
            c.FillWeight = weight;
            c.DefaultCellStyle.Alignment = align;
            if (!string.IsNullOrEmpty(fmt)) c.DefaultCellStyle.Format = fmt;
        }

        private static decimal ParseDec(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            if (decimal.TryParse(s.Trim(), NumberStyles.Any, new CultureInfo("pt-BR"), out decimal v)) return v;
            if (decimal.TryParse(s.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return 0m;
        }
    }
}
