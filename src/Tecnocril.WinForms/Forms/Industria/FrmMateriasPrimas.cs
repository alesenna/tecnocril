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

namespace Tecnocril.WinForms.Forms.Industria
{
    public partial class FrmMateriasPrimas : Form
    {
        private readonly MateriaPrimaRepository _repo;
        private readonly FornecedorRepository _fornRepo;
        private readonly UsuarioRepository _userRepo;
        private List<MateriaPrima> _lista = new List<MateriaPrima>();
        private List<Fornecedor> _fornecedores = new List<Fornecedor>();
        private MateriaPrima _atual;
        private int _indice = -1;
        private bool _emEdicao;

        public FrmMateriasPrimas()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new MateriaPrimaRepository(factory);
            _fornRepo = new FornecedorRepository(factory);
            _userRepo = new UsuarioRepository(factory);
            DefinirModoEdicao(false);
        }

        private async void FrmMateriasPrimas_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarFornecedoresAsync();
            await PesquisarAsync();
        }

        private async Task CarregarFornecedoresAsync()
        {
            _fornecedores = await _fornRepo.ListarAsync("", 2000);
            var itens = new List<Fornecedor> { new Fornecedor { Codigo = 0, RazaoSocial = "(Nenhum)" } };
            itens.AddRange(_fornecedores);
            cboFornecedor.DisplayMember = nameof(Fornecedor.RazaoSocial);
            cboFornecedor.ValueMember = nameof(Fornecedor.Codigo);
            cboFornecedor.DataSource = itens;
        }

        private async Task PesquisarAsync()
        {
            try
            {
                _lista = await _repo.ListarAsync(txtPesqDesc.Text, txtPesqForn.Text);
                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                if (dgvPesquisa.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                    ShowCol(nameof(MateriaPrima.CodMateriaPrima), "Cód.", 55);
                    ShowCol(nameof(MateriaPrima.Descricao), "Descrição", 260);
                    ShowCol(nameof(MateriaPrima.NomeFornecedor), "Fornecedor", 210);
                    ShowCol(nameof(MateriaPrima.Unidade), "Unid.", 55);
                    ShowCol(nameof(MateriaPrima.Estoque), "Estoque", 85, "N4", DataGridViewContentAlignment.MiddleRight);
                    ShowCol(nameof(MateriaPrima.Preco), "Preço Brut.", 90, "N2", DataGridViewContentAlignment.MiddleRight);
                    ShowCol(nameof(MateriaPrima.ValorTotalProduto), "Preço Líq.", 90, "N2", DataGridViewContentAlignment.MiddleRight);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar matérias-primas: {ex.Message}", "Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void ExibirRegistro(MateriaPrima mp)
        {
            _atual = mp;
            if (mp == null)
            {
                txtCodigo.Clear(); txtDescricao.Clear(); txtCodFornecedor.Clear();
                cboFornecedor.SelectedValue = 0;
                txtUnidade.Clear(); txtEstoque.Text = "0,0000"; txtEstoqueMinimo.Text = "0,0000";
                txtCondPgto.Clear(); txtPreco.Text = "0,00"; txtIpiPct.Text = "0,00";
                txtValorIpi.Text = "0,00"; txtIcmsPct.Text = "0,00"; txtValorIcms.Text = "0,00";
                txtValorFrete.Text = "0,00"; txtValorTotal.Text = "0,00"; txtLaudoTecnico.Clear();
                return;
            }
            txtCodigo.Text = mp.CodMateriaPrima > 0 ? mp.CodMateriaPrima.ToString() : "(Novo)";
            txtDescricao.Text = mp.Descricao ?? string.Empty;
            cboFornecedor.SelectedValue = mp.CodFornecedor ?? 0;
            txtCodFornecedor.Text = mp.CodFornecedor?.ToString() ?? string.Empty;
            txtUnidade.Text = mp.Unidade ?? string.Empty;
            txtEstoque.Text = mp.Estoque.ToString("N4");
            txtEstoqueMinimo.Text = mp.EstoqueMinimo.ToString("N4");
            txtCondPgto.Text = mp.CondPgto ?? string.Empty;
            txtPreco.Text = mp.Preco.ToString("N2");
            txtIpiPct.Text = mp.Ipi.ToString("N2");
            txtValorIpi.Text = mp.ValorIpi.ToString("N2");
            txtIcmsPct.Text = mp.Icms.ToString("N2");
            txtValorIcms.Text = mp.ValorIcms.ToString("N2");
            txtValorFrete.Text = mp.ValorFrete.ToString("N2");
            txtValorTotal.Text = mp.ValorTotalProduto.ToString("N2");
            txtLaudoTecnico.Text = mp.LaudoTecnico ?? string.Empty;
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            txtDescricao.ReadOnly = !edicao;
            cboFornecedor.Enabled = edicao;
            txtUnidade.ReadOnly = !edicao;
            txtEstoque.ReadOnly = !edicao;
            txtEstoqueMinimo.ReadOnly = !edicao;
            txtCondPgto.ReadOnly = !edicao;
            txtPreco.ReadOnly = !edicao;
            txtIpiPct.ReadOnly = !edicao;
            btnCalcIpi.Enabled = edicao;
            txtValorIpi.ReadOnly = !edicao;
            txtIcmsPct.ReadOnly = !edicao;
            btnCalcIcms.Enabled = edicao;
            txtValorIcms.ReadOnly = !edicao;
            txtValorFrete.ReadOnly = !edicao;
            txtLaudoTecnico.ReadOnly = !edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            btnAnterior.Enabled = !edicao;
            btnProximo.Enabled = !edicao;
            lblStatus.Text = edicao ? (_atual?.CodMateriaPrima > 0 ? "Editando matéria-prima..." : "Nova matéria-prima...") : "Modo Consulta";
        }

        private void RecalcularCustosUi(bool recalcularPercentuais)
        {
            decimal preco = ParseDec(txtPreco.Text);
            decimal ipiPct = ParseDec(txtIpiPct.Text);
            decimal icmsPct = ParseDec(txtIcmsPct.Text);
            decimal valIpi = recalcularPercentuais ? Math.Round((preco * ipiPct) / 100m, 2, MidpointRounding.AwayFromZero) : ParseDec(txtValorIpi.Text);
            decimal valIcms = recalcularPercentuais ? Math.Round((preco * icmsPct) / 100m, 2, MidpointRounding.AwayFromZero) : ParseDec(txtValorIcms.Text);
            decimal frete = ParseDec(txtValorFrete.Text);
            decimal total = Math.Round(preco + valIpi + frete - valIcms, 2, MidpointRounding.AwayFromZero);

            txtValorIpi.Text = valIpi.ToString("N2");
            txtValorIcms.Text = valIcms.ToString("N2");
            txtValorTotal.Text = total.ToString("N2");
        }

        private void Custo_Leave(object sender, EventArgs e) { if (_emEdicao) RecalcularCustosUi(true); }
        private void CustoManual_Leave(object sender, EventArgs e) { if (_emEdicao) RecalcularCustosUi(false); }
        private void BtnCalcCustos_Click(object sender, EventArgs e) { if (_emEdicao) RecalcularCustosUi(true); }

        private void CboFornecedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            var f = cboFornecedor.SelectedItem as Fornecedor;
            txtCodFornecedor.Text = (f != null && f.Codigo > 0) ? f.Codigo.ToString() : string.Empty;
        }

        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();

        private void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            AbrirSelecionado();
        }

        private void DgvPesquisa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.Handled = true; AbrirSelecionado(); }
        }

        private void AbrirSelecionado()
        {
            var mp = dgvPesquisa.CurrentRow?.DataBoundItem as MateriaPrima;
            if (mp == null) return;
            _indice = _lista.FindIndex(x => x.CodMateriaPrima == mp.CodMateriaPrima);
            ExibirRegistro(mp);
            tabMain.SelectedTab = tabDados;
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            ExibirRegistro(new MateriaPrima { Unidade = "KG" });
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtDescricao.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.CodMateriaPrima <= 0)
            {
                if (tabMain.SelectedTab == tabPesquisa) AbrirSelecionado();
                if (_atual == null || _atual.CodMateriaPrima <= 0)
                {
                    MessageBox.Show("Selecione uma matéria-prima para alterar.", "Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtDescricao.Focus();
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show("Informe a descrição da matéria-prima.", "Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescricao.Focus();
                return;
            }

            try
            {
                var forn = cboFornecedor.SelectedItem as Fornecedor;
                bool novo = _atual == null || _atual.CodMateriaPrima <= 0;
                var mp = _atual ?? new MateriaPrima();
                mp.Descricao = txtDescricao.Text.Trim();
                mp.CodFornecedor = (forn != null && forn.Codigo > 0) ? (int?)forn.Codigo : null;
                mp.NomeFornecedor = (forn != null && forn.Codigo > 0) ? forn.RazaoSocial : string.Empty;
                mp.Unidade = txtUnidade.Text.Trim();
                mp.Estoque = ParseDec(txtEstoque.Text);
                mp.EstoqueMinimo = ParseDec(txtEstoqueMinimo.Text);
                mp.CondPgto = txtCondPgto.Text.Trim();
                mp.Preco = ParseDec(txtPreco.Text);
                mp.Ipi = ParseDec(txtIpiPct.Text);
                mp.Icms = ParseDec(txtIcmsPct.Text);
                mp.ValorFrete = ParseDec(txtValorFrete.Text);
                mp.LaudoTecnico = txtLaudoTecnico.Text;
                mp.RecalcularCustos();

                int id = await _repo.SalvarAsync(mp);
                mp.CodMateriaPrima = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INSERT" : "UPDATE", "prod_materias_primas", id.ToString(),
                    $"{(novo ? "Cadastrou" : "Alterou")} matéria-prima {mp.Descricao}");

                DefinirModoEdicao(false);
                ExibirRegistro(mp);
                await PesquisarAsync();
                MessageBox.Show("Matéria-prima salva com sucesso!", "Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar matéria-prima: {ex.Message}", "Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_indice >= 0 && _indice < _lista.Count) ExibirRegistro(_lista[_indice]);
            else ExibirRegistro(null);
            lblStatus.Text = "Operação cancelada.";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) AbrirSelecionado();
            if (_atual == null || _atual.CodMateriaPrima <= 0) return;

            if (MessageBox.Show($"Deseja realmente excluir a matéria-prima '{_atual.Descricao}'?", "Excluir Matéria-Prima", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int id = _atual.CodMateriaPrima;
                string desc = _atual.Descricao;
                await _repo.ExcluirAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "prod_materias_primas", id.ToString(), $"Excluiu matéria-prima {desc}");
                ExibirRegistro(null);
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
                MessageBox.Show("Matéria-prima excluída com sucesso.", "Matéria-Prima", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Exclusão Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLocalizar_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPesquisa;
            txtPesqDesc.Focus();
        }

        private void BtnAnterior_Click(object sender, EventArgs e)
        {
            if (_indice > 0) { _indice--; ExibirRegistro(_lista[_indice]); }
        }

        private void BtnProximo_Click(object sender, EventArgs e)
        {
            if (_indice < _lista.Count - 1) { _indice++; ExibirRegistro(_lista[_indice]); }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();

        private void FrmMateriasPrimas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_emEdicao) BtnCancelar_Click(this, EventArgs.Empty);
                else Close();
            }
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
