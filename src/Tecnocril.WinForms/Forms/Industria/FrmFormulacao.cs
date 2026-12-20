using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Industria
{
    public partial class FrmFormulacao : Form
    {
        private readonly FormulacaoRepository _repo;
        private readonly MateriaPrimaRepository _mpRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Formulacao> _lista = new List<Formulacao>();
        private List<Formulacao> _listaAv = new List<Formulacao>();
        private List<MateriaPrima> _materias = new List<MateriaPrima>();
        private Formulacao _atual;
        private List<FormulacaoItem> _itens = new List<FormulacaoItem>();
        private int _indice = -1;
        private bool _emEdicao;
        private bool _somenteCor;

        public FrmFormulacao()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FormulacaoRepository(factory);
            _mpRepo = new MateriaPrimaRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            // Regra do legado (FormActivate): apenas NIVEL 1 (ou Admin) acessa formulações de Produto ('P'); demais apenas Cor ('C')
            string perfil = (SessaoAtual.PerfilDescricao ?? string.Empty).Trim().ToUpperInvariant();
            int? codNivel = SessaoAtual.Usuario?.CodNivel;
            bool ehNivel1 = codNivel == 1 || perfil.Contains("NIVEL 1") || perfil.Contains("NÍVEL 1") || perfil.Contains("ADMIN") || perfil.Contains("MASTER");
            _somenteCor = !ehNivel1;
            if (_somenteCor)
            {
                lblTitulo.Text = "FORMULAÇÃO DE CORES (ACESSO RESTRITO — SOMENTE CORES)";
                txtPesqTipo.Text = "C";
                txtPesqTipo.ReadOnly = true;
            }

            DefinirModoEdicao(false);
        }

        private async void FrmFormulacao_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarMateriasPrimasAsync();
            await PesquisarAsync();
        }

        private async Task CarregarMateriasPrimasAsync()
        {
            _materias = await _mpRepo.ListarAsync(limit: 2000);
            cboMateriaPrima.DisplayMember = nameof(MateriaPrima.Descricao);
            cboMateriaPrima.ValueMember = nameof(MateriaPrima.CodMateriaPrima);
            cboMateriaPrima.DataSource = _materias;
        }

        private async Task PesquisarAsync()
        {
            try
            {
                _lista = await _repo.ListarAsync(txtPesqProd.Text, txtPesqTraco.Text, txtPesqAmostra.Text, txtPesqTipo.Text, _somenteCor);
                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                ConfigurarGridLista(dgvPesquisa);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar formulações: {ex.Message}", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ConfigurarGridLista(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgv.Columns) c.Visible = false;
            ShowCol(dgv, nameof(Formulacao.CodFormulacao), "Cód.", 55);
            ShowCol(dgv, nameof(Formulacao.Elaborada), "Elaborada Por", 120);
            ShowCol(dgv, nameof(Formulacao.DescricaoProduto), "Produto / Cor", 270);
            ShowCol(dgv, nameof(Formulacao.Traco), "Traço", 85, "N4", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgv, nameof(Formulacao.Amostra), "Amostra", 65);
            ShowCol(dgv, nameof(Formulacao.ValorCustoProd), "Custo / Kg", 95, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgv, nameof(Formulacao.ProdOuCor), "Tipo", 55);
        }

        private async Task AbrirFormulacaoAsync(Formulacao f)
        {
            if (f == null) return;
            _atual = f;
            _indice = _lista.FindIndex(x => x.CodFormulacao == f.CodFormulacao);
            _itens = await _repo.ListarItensAsync(f.CodFormulacao);
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirAtual()
        {
            if (_atual == null)
            {
                txtCodigo.Clear(); txtElaborada.Clear(); cboAmostra.SelectedIndex = 0;
                txtTraco.Text = "100,0000"; txtDescricao.Clear();
                cboTipo.SelectedIndex = _somenteCor ? 1 : 0;
                txtCustoKg.Text = "0,00"; txtObs.Clear();
                _itens = new List<FormulacaoItem>();
            }
            else
            {
                txtCodigo.Text = _atual.CodFormulacao > 0 ? _atual.CodFormulacao.ToString() : "(Novo)";
                txtElaborada.Text = _atual.Elaborada ?? string.Empty;
                cboAmostra.SelectedIndex = string.Equals(_atual.Amostra, "S", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                txtTraco.Text = _atual.Traco.ToString("N4");
                txtDescricao.Text = _atual.DescricaoProduto ?? string.Empty;
                cboTipo.SelectedIndex = string.Equals(_atual.ProdOuCor, "C", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                txtCustoKg.Text = _atual.ValorCustoProd.ToString("N2");
                txtObs.Text = _atual.Obs ?? string.Empty;
            }
            AtualizarGridItens();
        }

        private void AtualizarGridItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
            ShowCol(dgvItens, nameof(FormulacaoItem.NomeMateriaP), "Matéria-Prima", 280);
            ShowCol(dgvItens, nameof(FormulacaoItem.Unidade), "Unid.", 55);
            ShowCol(dgvItens, nameof(FormulacaoItem.Quantidade), "Quantidade", 100, "N4", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(FormulacaoItem.PrecoCustoUnit), "Preço Custo (R$)", 105, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(FormulacaoItem.CustoTotalItem), "Custo Total (R$)", 110, "N2", DataGridViewContentAlignment.MiddleRight);
            RecalcularCustoKg();
        }

        private void RecalcularCustoKg()
        {
            decimal traco = ParseDec(txtTraco.Text);
            if (traco <= 0) { txtCustoKg.Text = "0,00"; return; }
            decimal soma = _itens.Sum(x => x.CustoTotalItem);
            decimal custoKg = Math.Round(soma / traco, 2, MidpointRounding.AwayFromZero);
            txtCustoKg.Text = custoKg.ToString("N2");
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            txtElaborada.ReadOnly = !edicao;
            cboAmostra.Enabled = edicao;
            txtTraco.ReadOnly = !edicao;
            txtDescricao.ReadOnly = !edicao;
            cboTipo.Enabled = edicao && !_somenteCor;
            txtObs.ReadOnly = !edicao;

            cboMateriaPrima.Enabled = edicao;
            txtQdeMp.ReadOnly = !edicao;
            btnAddMp.Enabled = edicao;
            btnRemMp.Enabled = edicao;
            btnCalcCusto.Enabled = edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            btnPrimeiro.Enabled = !edicao;
            btnAnterior.Enabled = !edicao;
            btnProximo.Enabled = !edicao;
            btnUltimo.Enabled = !edicao;
            lblStatus.Text = edicao ? "Editando formulação..." : "Modo Consulta";
        }

        private void TxtTraco_Leave(object sender, EventArgs e) { if (_emEdicao) RecalcularCustoKg(); }
        private void BtnCalcCusto_Click(object sender, EventArgs e)
        {
            if (ParseDec(txtTraco.Text) <= 0)
            {
                MessageBox.Show("Informe um Traço maior que zero para calcular o custo por Kg.", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTraco.Focus();
                return;
            }
            RecalcularCustoKg();
        }

        private void BtnAddMp_Click(object sender, EventArgs e)
        {
            var mp = cboMateriaPrima.SelectedItem as MateriaPrima;
            if (mp == null) { MessageBox.Show("Selecione uma matéria-prima.", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            decimal qde = ParseDec(txtQdeMp.Text);
            if (qde <= 0) { MessageBox.Show("Informe a quantidade maior que zero.", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtQdeMp.Focus(); return; }
            if (_itens.Any(x => x.CodMateriaPrima == mp.CodMateriaPrima))
            {
                if (MessageBox.Show($"'{mp.Descricao}' já existe na formulação. Deseja somar a quantidade ao item existente?", "Item Duplicado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var ex = _itens.First(x => x.CodMateriaPrima == mp.CodMateriaPrima);
                    ex.Quantidade += qde;
                    AtualizarGridItens();
                    txtQdeMp.Clear();
                    return;
                }
                return;
            }

            _itens.Add(new FormulacaoItem
            {
                CodMateriaPrima = mp.CodMateriaPrima,
                NomeMateriaP = mp.Descricao,
                Unidade = mp.Unidade,
                Quantidade = qde,
                PrecoCustoUnit = mp.ValorTotalProduto
            });
            AtualizarGridItens();
            txtQdeMp.Clear();
            cboMateriaPrima.Focus();
        }

        private void BtnRemMp_Click(object sender, EventArgs e)
        {
            var it = dgvItens.CurrentRow?.DataBoundItem as FormulacaoItem;
            if (it == null) return;
            _itens.Remove(it);
            AtualizarGridItens();
        }

        private async void BtnCadMp_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmMateriasPrimas()) frm.ShowDialog(this);
            await CarregarMateriasPrimasAsync();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new Formulacao { Elaborada = SessaoAtual.Login, Amostra = "N", Traco = 100m, ProdOuCor = _somenteCor ? "C" : "P" };
            _itens = new List<FormulacaoItem>();
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            txtDescricao.Focus();
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa)
            {
                var sel = dgvPesquisa.CurrentRow?.DataBoundItem as Formulacao;
                if (sel != null) await AbrirFormulacaoAsync(sel);
            }
            if (_atual == null || _atual.CodFormulacao <= 0) { MessageBox.Show("Selecione uma formulação para alterar.", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                bool novo = _atual == null || _atual.CodFormulacao <= 0;
                var f = _atual ?? new Formulacao();
                f.Elaborada = txtElaborada.Text.Trim();
                f.Amostra = cboAmostra.SelectedIndex == 1 ? "S" : "N";
                f.Traco = ParseDec(txtTraco.Text);
                f.DescricaoProduto = txtDescricao.Text.Trim();
                f.ProdOuCor = (_somenteCor || cboTipo.SelectedIndex == 1) ? "C" : "P";
                f.Obs = txtObs.Text;

                int id = await _repo.SalvarAsync(f, _itens);
                f.CodFormulacao = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INSERT" : "UPDATE", "prod_formulacoes", id.ToString(),
                    $"{(novo ? "Cadastrou" : "Alterou")} formulação '{f.DescricaoProduto}' (Traço {f.Traco:N4}, Custo/Kg R$ {f.ValorCustoProd:N2})");

                DefinirModoEdicao(false);
                _atual = f;
                _itens = await _repo.ListarItensAsync(id);
                ExibirAtual();
                await PesquisarAsync();
                MessageBox.Show("Formulação salva com sucesso!", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_atual != null && _atual.CodFormulacao > 0)
            {
                _itens = await _repo.ListarItensAsync(_atual.CodFormulacao);
                ExibirAtual();
            }
            else ExibirAtual();
            lblStatus.Text = "Alteração cancelada.";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa)
            {
                var sel = dgvPesquisa.CurrentRow?.DataBoundItem as Formulacao;
                if (sel != null) await AbrirFormulacaoAsync(sel);
            }
            if (_atual == null || _atual.CodFormulacao <= 0) return;
            if (MessageBox.Show($"Deseja realmente excluir a formulação '{_atual.DescricaoProduto}'?", "Excluir Formulação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                int id = _atual.CodFormulacao;
                string desc = _atual.DescricaoProduto;
                await _repo.ExcluirAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "prod_formulacoes", id.ToString(), $"Excluiu formulação '{desc}'");
                _atual = null;
                ExibirAtual();
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
                MessageBox.Show("Formulação excluída com sucesso.", "Formulação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Exclusão Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLocalizar_Click(object sender, EventArgs e) { tabMain.SelectedTab = tabPesquisa; txtPesqProd.Focus(); }
        private async void BtnPrimeiro_Click(object sender, EventArgs e) { if (_lista.Count > 0) await AbrirFormulacaoAsync(_lista[0]); }
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indice > 0) await AbrirFormulacaoAsync(_lista[_indice - 1]); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indice >= 0 && _indice < _lista.Count - 1) await AbrirFormulacaoAsync(_lista[_indice + 1]); }
        private async void BtnUltimo_Click(object sender, EventArgs e) { if (_lista.Count > 0) await AbrirFormulacaoAsync(_lista[_lista.Count - 1]); }
        private void BtnSair_Click(object sender, EventArgs e) => Close();

        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirFormulacaoAsync(dgvPesquisa.CurrentRow?.DataBoundItem as Formulacao); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirFormulacaoAsync(dgvPesquisa.CurrentRow?.DataBoundItem as Formulacao); } }

        // Pesquisa Avançada (case-insensitive seguro)
        private async void BtnAvBuscar_Click(object sender, EventArgs e)
        {
            _listaAv = await _repo.ListarAsync(filtroProduto: txtAvTermo.Text, somenteCor: _somenteCor, limit: 2000);
            lstAvResultados.Items.Clear();
            foreach (var f in _listaAv) lstAvResultados.Items.Add($"[{f.CodFormulacao}] {f.DescricaoProduto}");
            UiHelpers.BindSortableGrid(dgvAvancada, _listaAv);
            ConfigurarGridLista(dgvAvancada);
        }

        private void TxtAvTermo_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; BtnAvBuscar_Click(this, EventArgs.Empty); } }

        private async void LstAvResultados_DoubleClick(object sender, EventArgs e)
        {
            if (lstAvResultados.SelectedIndex < 0) return;
            string txt = lstAvResultados.SelectedItem?.ToString() ?? string.Empty;
            int fim = txt.IndexOf(']');
            if (txt.StartsWith("[") && fim > 1 && int.TryParse(txt.Substring(1, fim - 1), out int cod))
            {
                var found = _listaAv.FirstOrDefault(x => x.CodFormulacao == cod);
                if (found != null) await AbrirFormulacaoAsync(found);
            }
        }

        private async void DgvAvancada_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirFormulacaoAsync(dgvAvancada.CurrentRow?.DataBoundItem as Formulacao); }

        private void FrmFormulacao_KeyDown(object sender, KeyEventArgs e)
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
