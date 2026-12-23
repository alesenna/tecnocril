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
    public partial class FrmFerramentas : Form
    {
        private readonly FerramentaRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private List<Ferramenta> _lista = new List<Ferramenta>();
        private Ferramenta _atual;
        private int _indice = -1;
        private bool _emEdicao;

        public FrmFerramentas()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FerramentaRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmFerramentas_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarAsync();
        }

        private async Task PesquisarAsync()
        {
            _lista = await _repo.ListarFerramentasAsync(txtPesqDesc.Text, txtPesqMarca.Text);
            UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
            if (dgvPesquisa.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                ShowCol(nameof(Ferramenta.CodFerramenta), "Cód.", 55);
                ShowCol(nameof(Ferramenta.Estoque), "Estoque", 80, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(nameof(Ferramenta.Descricao), "Descrição", 260);
                ShowCol(nameof(Ferramenta.Marca), "Marca", 140);
                ShowCol(nameof(Ferramenta.Modelo), "Modelo", 140);
                ShowCol(nameof(Ferramenta.Obra), "Obra", 50);
                ShowCol(nameof(Ferramenta.DataCompra), "Dt. Compra", 88, "dd/MM/yyyy");
                ShowCol(nameof(Ferramenta.DataEstragou), "Últ. Perda", 88, "dd/MM/yyyy");
                ShowCol(nameof(Ferramenta.Valor), "Valor", 85, "N2", DataGridViewContentAlignment.MiddleRight);
            }
        }

        private void ShowCol(string name, string header, int weight, string fmt = null, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            if (!dgvPesquisa.Columns.Contains(name)) return;
            var c = dgvPesquisa.Columns[name];
            c.Visible = true;
            c.HeaderText = header;
            c.FillWeight = weight;
            c.DefaultCellStyle.Alignment = align;
            if (!string.IsNullOrEmpty(fmt)) c.DefaultCellStyle.Format = fmt;
        }

        private void Exibir(Ferramenta f)
        {
            _atual = f;
            if (f == null)
            {
                txtCodigo.Clear(); txtDescricao.Clear(); txtMarca.Clear(); txtModelo.Clear();
                txtValor.Text = "0,00"; txtEstoque.Text = "0,00"; cboObra.SelectedIndex = 0;
                chkDataCompra.Checked = false; chkDataPerda.Checked = false; txtObs.Clear();
                return;
            }
            txtCodigo.Text = f.CodFerramenta > 0 ? f.CodFerramenta.ToString() : "(Nova)";
            txtDescricao.Text = f.Descricao ?? string.Empty;
            txtMarca.Text = f.Marca ?? string.Empty;
            txtModelo.Text = f.Modelo ?? string.Empty;
            txtValor.Text = f.Valor.ToString("N2");
            txtEstoque.Text = f.Estoque.ToString("N2");
            cboObra.SelectedIndex = string.Equals(f.Obra, "S", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            chkDataCompra.Checked = f.DataCompra.HasValue;
            dtpDataCompra.Value = f.DataCompra ?? DateTime.Today;
            chkDataPerda.Checked = f.DataEstragou.HasValue;
            dtpDataPerda.Value = f.DataEstragou ?? DateTime.Today;
            txtObs.Text = f.Obs ?? string.Empty;
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            txtDescricao.ReadOnly = !edicao;
            txtMarca.ReadOnly = !edicao;
            txtModelo.ReadOnly = !edicao;
            txtValor.ReadOnly = !edicao;
            txtEstoque.ReadOnly = !edicao;
            cboObra.Enabled = edicao;
            chkDataCompra.Enabled = edicao;
            dtpDataCompra.Enabled = edicao && chkDataCompra.Checked;
            chkDataPerda.Enabled = edicao;
            dtpDataPerda.Enabled = edicao && chkDataPerda.Checked;
            txtObs.ReadOnly = !edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            btnAnterior.Enabled = !edicao;
            btnProximo.Enabled = !edicao;
            lblStatus.Text = edicao ? "Editando ferramenta..." : "Modo Consulta";
        }

        private void AbrirSelecionado()
        {
            var f = dgvPesquisa.CurrentRow?.DataBoundItem as Ferramenta;
            if (f == null) return;
            _indice = _lista.FindIndex(x => x.CodFerramenta == f.CodFerramenta);
            Exibir(f);
            tabMain.SelectedTab = tabDados;
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            Exibir(new Ferramenta { Obra = "N", DataCompra = DateTime.Today });
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtDescricao.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) AbrirSelecionado();
            if (_atual == null || _atual.CodFerramenta <= 0) { MessageBox.Show("Selecione uma ferramenta para alterar.", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtDescricao.Focus();
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                bool nova = _atual == null || _atual.CodFerramenta <= 0;
                var f = _atual ?? new Ferramenta();
                f.Descricao = txtDescricao.Text.Trim();
                f.Marca = txtMarca.Text.Trim();
                f.Modelo = txtModelo.Text.Trim();
                f.Estoque = ParseDec(txtEstoque.Text);
                f.Valor = ParseDec(txtValor.Text);
                f.Obra = cboObra.SelectedIndex == 1 ? "S" : "N";
                f.DataCompra = chkDataCompra.Checked ? (DateTime?)dtpDataCompra.Value.Date : null;
                f.DataEstragou = chkDataPerda.Checked ? (DateTime?)dtpDataPerda.Value.Date : null;
                f.Obs = txtObs.Text;

                int id = await _repo.SalvarFerramentaAsync(f);
                f.CodFerramenta = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, nova ? "INSERT" : "UPDATE", "fer_ferramentas", id.ToString(), $"{(nova ? "Cadastrou" : "Alterou")} ferramenta {f.Descricao}");
                DefinirModoEdicao(false);
                Exibir(f);
                await PesquisarAsync();
                MessageBox.Show("Ferramenta salva com sucesso!", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_indice >= 0 && _indice < _lista.Count) Exibir(_lista[_indice]);
            else Exibir(null);
            lblStatus.Text = "Alteração cancelada.";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) AbrirSelecionado();
            if (_atual == null || _atual.CodFerramenta <= 0) return;
            if (MessageBox.Show($"Deseja excluir a ferramenta '{_atual.Descricao}'?", "Excluir Ferramenta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = _atual.CodFerramenta;
                await _repo.ExcluirFerramentaAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "fer_ferramentas", id.ToString(), $"Excluiu ferramenta {_atual.Descricao}");
                Exibir(null);
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Exclusão Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnLocalizar_Click(object sender, EventArgs e) { tabMain.SelectedTab = tabPesquisa; txtPesqDesc.Focus(); }
        private void BtnAnterior_Click(object sender, EventArgs e) { if (_indice > 0) { _indice--; Exibir(_lista[_indice]); } }
        private void BtnProximo_Click(object sender, EventArgs e) { if (_indice >= 0 && _indice < _lista.Count - 1) { _indice++; Exibir(_lista[_indice]); } }
        private void BtnSair_Click(object sender, EventArgs e) => Close();
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AbrirSelecionado(); }
        private void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; AbrirSelecionado(); } }

        private void FrmFerramentas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape) { if (_emEdicao) BtnCancelar_Click(this, EventArgs.Empty); else Close(); }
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
