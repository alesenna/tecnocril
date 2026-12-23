using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Forms.Comercial;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Obras
{
    public partial class FrmMedicoes : Form
    {
        private readonly MedicaoRepository _repo;
        private readonly PedidoRepository _pedRepo;
        private readonly ProdutoRepository _prodRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Medicao> _lista = new List<Medicao>();
        private int _indiceAtual = -1;
        private Medicao _atual;
        private List<Pedido> _obras = new List<Pedido>();
        private List<PedidoItem> _materiaisObra = new List<PedidoItem>();
        private List<MedicaoDetalhe> _detalhes = new List<MedicaoDetalhe>();
        private List<MedicaoResumo> _resumos = new List<MedicaoResumo>();
        private Dictionary<int, Produto> _produtosCache = new Dictionary<int, Produto>();
        private bool _emEdicao;

        public FrmMedicoes()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new MedicaoRepository(factory);
            _pedRepo = new PedidoRepository(factory);
            _prodRepo = new ProdutoRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            DefinirModoEdicao(false);
        }

        private async void FrmMedicoes_Load(object sender, EventArgs e)
        {
            await CarregarLookupsAsync();
            await PesquisarAsync();
            tabMain.SelectedTab = tabPesquisa;
        }

        private async Task CarregarLookupsAsync()
        {
            try
            {
                _obras = await _pedRepo.ListarOrdensServicoAsync(limit: 1000);
                cmbProposta.Items.Clear();
                cmbPesqProp.Items.Clear();
                cmbPesqProp.Items.Add(string.Empty);
                foreach (var o in _obras)
                {
                    string item = $"{o.PropN} | {o.RazaoSocial} ({o.Codigo})";
                    cmbProposta.Items.Add(item);
                    if (!string.IsNullOrWhiteSpace(o.PropN) && !cmbPesqProp.Items.Contains(o.PropN))
                        cmbPesqProp.Items.Add(o.PropN);
                }

                var prods = await _prodRepo.ListarAsync();
                _produtosCache = prods.ToDictionary(p => p.CodigoMat, p => p);
            }
            catch { }
        }

        private async Task PesquisarAsync(int? selId = null)
        {
            try
            {
                DateTime? de = dtpPesqDe.Checked ? dtpPesqDe.Value.Date : (DateTime?)null;
                DateTime? ate = dtpPesqAte.Checked ? dtpPesqAte.Value.Date : (DateTime?)null;

                _lista = await _repo.ListarAsync(
                    txtPesqMedNum.Text, cmbPesqProp.Text, txtPesqCliObra.Text,
                    de, ate, chkIncluirArquivo.Checked, 500);

                UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
                lblTotalPesquisa.Text = $"{_lista.Count} medição(ões)";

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
                MessageBox.Show($"Erro ao pesquisar medições: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CarregarIndiceAsync(int idx)
        {
            if (idx < 0 || idx >= _lista.Count) return;
            _indiceAtual = idx;
            var rec = await _repo.ObterPorIdAsync(_lista[idx].Codigo) ?? _lista[idx];
            await ExibirMedicaoAsync(rec);
        }

        private async Task ExibirMedicaoAsync(Medicao m)
        {
            _atual = m;
            UiHelpers.SetOptionalDate(dtpData, m.Data);
            txtMedNumero.Text = m.MedNumero.HasValue ? m.MedNumero.Value.ToString() : string.Empty;
            string tipo = string.IsNullOrWhiteSpace(m.FatParFinal) ? "P" : m.FatParFinal.Trim().ToUpperInvariant();
            cmbTipoFat.SelectedItem = cmbTipoFat.Items.Contains(tipo) ? tipo : "P";

            var obra = _obras.FirstOrDefault(x => x.Codigo == m.CodProposta);
            cmbProposta.Text = obra != null ? $"{obra.PropN} | {obra.RazaoSocial} ({obra.Codigo})" : m.NProp;
            txtCliente.Text = m.Cliente;
            txtObra.Text = m.Obra;
            txtVendedor.Text = m.Vendedor;

            txtResData.Text = m.Data.HasValue ? m.Data.Value.ToString("dd/MM/yyyy") : string.Empty;
            txtResMedNum.Text = txtMedNumero.Text;
            lblPosicaoFaturada.Text = string.IsNullOrWhiteSpace(m.Faturada) ? "NÃO FATURADA" : m.Faturada;
            lblPosicaoFaturada.ForeColor = lblPosicaoFaturada.Text.Equals("FATURADA", StringComparison.OrdinalIgnoreCase)
                ? System.Drawing.Color.DarkGreen : System.Drawing.Color.DarkRed;

            _materiaisObra = m.CodProposta > 0 ? await _pedRepo.ListarItensAsync(m.CodProposta) : new List<PedidoItem>();
            UiHelpers.BindSortableGrid(dgvMateriaisObra, _materiaisObra);
            AtualizarMaterialSelecionado();

            _detalhes = m.Codigo > 0 ? await _repo.ListarDetalhesAsync(m.Codigo) : new List<MedicaoDetalhe>();
            BindDetalhes();

            _resumos = m.Codigo > 0 ? await _repo.ListarResumosAsync(m.Codigo) : new List<MedicaoResumo>();
            BindResumos();
        }

        private void LimparCampos()
        {
            _atual = new Medicao { Data = DateTime.Today, FatParFinal = "P", Faturada = "NÃO FATURADA" };
            _materiaisObra = new List<PedidoItem>();
            _detalhes = new List<MedicaoDetalhe>();
            _resumos = new List<MedicaoResumo>();
            UiHelpers.SetOptionalDate(dtpData, DateTime.Today);
            txtMedNumero.Clear(); cmbTipoFat.SelectedItem = "P";
            cmbProposta.Text = string.Empty; txtCliente.Clear(); txtObra.Clear(); txtVendedor.Clear();
            txtMatSel.Clear(); txtCorSel.Clear(); txtLocalMedido.Clear();
            numComp.Value = 0; numAltura.Value = 0; numX.Value = 1; txtObsDet.Clear(); txtTotalM2Det.Text = "0,0000";
            txtResData.Clear(); txtResMedNum.Clear();
            lblPosicaoFaturada.Text = "NÃO FATURADA";
            UiHelpers.BindSortableGrid(dgvMateriaisObra, _materiaisObra);
            BindDetalhes();
            BindResumos();
        }

        private void BindDetalhes()
        {
            UiHelpers.BindSortableGrid(dgvDetalhes, _detalhes);
            dgvDetalhes.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn c in dgvDetalhes.Columns)
            {
                bool ed = c.DataPropertyName == "Comp" || c.DataPropertyName == "Altura" || c.DataPropertyName == "X" || c.DataPropertyName == "Obs" || c.DataPropertyName == "Local";
                c.ReadOnly = !_emEdicao || !ed;
            }
            lblTotalDetM2.Text = $"Total Medido: {_detalhes.Sum(x => x.TotalM2):N4} m²";
        }

        private void BindResumos()
        {
            UiHelpers.BindSortableGrid(dgvResumo, _resumos);
            dgvResumo.ReadOnly = !_emEdicao;
            foreach (DataGridViewColumn c in dgvResumo.Columns)
            {
                bool ed = c.DataPropertyName == "QuantM2" || c.DataPropertyName == "Uni" || c.DataPropertyName == "Descricao" || c.DataPropertyName == "Acumulado" || c.DataPropertyName == "Previsao";
                c.ReadOnly = !_emEdicao || !ed;
            }
        }

        private void DefinirModoEdicao(bool editando)
        {
            _emEdicao = editando;
            lblStatus.Text = editando ? (_atual?.Codigo > 0 ? "Alterando Medição" : "Nova Medição") : "Visualização";

            btnAnterior.Enabled = btnProximo.Enabled = btnAlterar.Enabled = btnNovo.Enabled = btnExcluir.Enabled = !editando;
            btnSalvar.Enabled = btnCancelar.Enabled = editando;

            dtpData.Enabled = editando;
            txtMedNumero.ReadOnly = !editando;
            cmbTipoFat.Enabled = editando;
            cmbProposta.Enabled = editando;

            txtLocalMedido.ReadOnly = !editando;
            numComp.Enabled = numAltura.Enabled = numX.Enabled = editando;
            txtObsDet.ReadOnly = !editando;
            btnLancarMedicao.Enabled = btnApagarMedicao.Enabled = editando;

            btnGerarResumo.Enabled = btnApagarResumo.Enabled = btnCadManualResumo.Enabled = btnPesqProdResumo.Enabled = btnApagarLinhaResumo.Enabled = editando;

            BindDetalhes();
            BindResumos();
        }

        // --- Navegação e CRUD ---
        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_indiceAtual > 0) await CarregarIndiceAsync(_indiceAtual - 1); }
        private async void BtnProximo_Click(object sender, EventArgs e) { if (_indiceAtual + 1 < _lista.Count) await CarregarIndiceAsync(_indiceAtual + 1); }
        private void BtnLocalizar_Click(object sender, EventArgs e) => tabMain.SelectedTab = tabPesquisa;

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tabMain.SelectedTab = tabLancamento;
            DefinirModoEdicao(true);
            cmbProposta.Focus();
        }

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione uma medição para alterar.", "Medição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tabMain.SelectedTab = tabLancamento;
            DefinirModoEdicao(true);
            txtMedNumero.Focus();
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;
            if (_atual.CodProposta <= 0)
            {
                MessageBox.Show("Selecione uma Proposta / Obra válida.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProposta.Focus();
                return;
            }

            btnSalvar.Enabled = false;
            try
            {
                dgvDetalhes.EndEdit();
                dgvResumo.EndEdit();

                _atual.Data = UiHelpers.GetOptionalDate(dtpData) ?? DateTime.Today;
                _atual.MedNumero = int.TryParse(txtMedNumero.Text.Trim(), out int mn) ? mn : (int?)null;
                _atual.FatParFinal = cmbTipoFat.SelectedItem?.ToString() ?? "P";
                // Preserva FATURADA se já foi faturada (corrige bug legado de sobrescrita)
                if (!string.Equals(_atual.Faturada, "FATURADA", StringComparison.OrdinalIgnoreCase))
                    _atual.Faturada = _atual.FatParFinal == "A" ? "A EXECUTAR" : "NÃO FATURADA";

                int id = await _repo.SalvarAsync(_atual, _detalhes, _resumos);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "MEDICAO_SALVA", $"Medição Nº {_atual.MedNumero} (Cód {id}) - Prop {_atual.NProp}");

                DefinirModoEdicao(false);
                lblStatus.Text = "Dados salvos";
                MessageBox.Show("Medição salva com sucesso!", "Medição", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarAsync(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar medição: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (_indiceAtual >= 0 && _indiceAtual < _lista.Count)
                await CarregarIndiceAsync(_indiceAtual);
            else
                LimparCampos();
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0) return;
            if (MessageBox.Show($"Confirma a exclusão da Medição Nº {_atual.MedNumero} (Prop. {_atual.NProp})?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                await _repo.ExcluirAsync(_atual.Codigo);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Obras", "MEDICAO_EXCLUIDA", $"Medição Nº {_atual.MedNumero} (Cód {_atual.Codigo})");
                MessageBox.Show("Medição excluída com sucesso.", "Medição", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await PesquisarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Exclusão Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        // --- Proposta / Materiais da Obra ---
        private async void CmbProposta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_emEdicao || cmbProposta.SelectedIndex < 0 || cmbProposta.SelectedIndex >= _obras.Count) return;
            var o = _obras[cmbProposta.SelectedIndex];
            _atual.CodProposta = o.Codigo;
            _atual.NProp = o.PropN;
            _atual.Cliente = o.RazaoSocial;
            _atual.Obra = o.Obra;
            _atual.Vendedor = o.Vendedor;

            txtCliente.Text = o.RazaoSocial;
            txtObra.Text = o.Obra;
            txtVendedor.Text = o.Vendedor;

            _materiaisObra = await _pedRepo.ListarItensAsync(o.Codigo);
            UiHelpers.BindSortableGrid(dgvMateriaisObra, _materiaisObra);
            AtualizarMaterialSelecionado();
        }

        private void DgvMateriaisObra_SelectionChanged(object sender, EventArgs e) => AtualizarMaterialSelecionado();

        private void AtualizarMaterialSelecionado()
        {
            if (dgvMateriaisObra.CurrentRow?.DataBoundItem is PedidoItem it)
            {
                txtMatSel.Text = it.Material;
                txtCorSel.Text = it.Cor;
            }
            else
            {
                txtMatSel.Clear();
                txtCorSel.Clear();
            }
            RecalcularPreviaDetalhe();
        }

        private void Dimensao_ValueChanged(object sender, EventArgs e) => RecalcularPreviaDetalhe();

        private void RecalcularPreviaDetalhe()
        {
            string faixa = "N";
            if (dgvMateriaisObra.CurrentRow?.DataBoundItem is PedidoItem it && it.CodProd.HasValue && _produtosCache.TryGetValue(it.CodProd.Value, out var pr))
                faixa = pr.Faixa ?? "N";
            bool ehFaixa = string.Equals(faixa.Trim(), "S", StringComparison.OrdinalIgnoreCase);
            decimal tot = ehFaixa ? (numAltura.Value * numX.Value) : (numComp.Value * numAltura.Value * numX.Value);
            txtTotalM2Det.Text = tot.ToString("N4");
        }

        private void BtnLancarMedicao_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            if (!(dgvMateriaisObra.CurrentRow?.DataBoundItem is PedidoItem mat))
            {
                MessageBox.Show("Selecione um material da proposta na grade à esquerda.", "Lançar Medição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLocalMedido.Text))
            {
                MessageBox.Show("Informe o Local Medido antes de lançar.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocalMedido.Focus();
                return;
            }

            string faixa = "N";
            if (mat.CodProd.HasValue && _produtosCache.TryGetValue(mat.CodProd.Value, out var pr))
                faixa = pr.Faixa ?? "N";

            var det = new MedicaoDetalhe
            {
                CodMed = _atual?.Codigo ?? 0,
                CodProp = _atual?.CodProposta ?? 0,
                CodProduto = mat.CodProd,
                NomeProduto = mat.Material,
                Faixa = faixa,
                Local = txtLocalMedido.Text.Trim(),
                Comp = numComp.Value,
                Altura = numAltura.Value,
                X = numX.Value <= 0 ? 1m : numX.Value,
                Obs = txtObsDet.Text.Trim()
            };
            det.Recalcular();
            _detalhes.Add(det);
            BindDetalhes();

            numComp.Value = 0; numAltura.Value = 0; numX.Value = 1; txtObsDet.Clear();
            numComp.Focus();
        }

        private void BtnApagarMedicao_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvDetalhes.CurrentRow?.DataBoundItem is MedicaoDetalhe d)) return;
            if (MessageBox.Show($"Excluir lançamento de '{d.Local}' ({d.TotalM2:N4} m²)?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _detalhes.Remove(d);
            BindDetalhes();
        }

        private void DgvDetalhes_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetalhes.Rows[e.RowIndex].DataBoundItem is MedicaoDetalhe d)
                d.Recalcular();
            lblTotalDetM2.Text = $"Total Medido: {_detalhes.Sum(x => x.TotalM2):N4} m²";
            dgvDetalhes.Refresh();
        }

        // --- Aba 2: Resumo Automático e Manual ---
        private async void BtnGerarResumo_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _atual == null) return;
            if (_detalhes.Count == 0)
            {
                MessageBox.Show("Não há lançamentos de área para gerar o resumo.", "Resumo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var previsoes = _atual.CodProposta > 0 ? await _repo.ObterPrevisoesPorProdutoAsync(_atual.CodProposta) : new Dictionary<int, decimal>();
                int? medNum = int.TryParse(txtMedNumero.Text.Trim(), out int mn) ? mn : (int?)null;
                var acumAnt = _atual.CodProposta > 0 ? await _repo.ObterAcumuladoAnteriorPorProdutoAsync(_atual.CodProposta, _atual.Codigo, medNum) : new Dictionary<int, decimal>();

                _resumos.Clear();
                foreach (var grp in _detalhes.GroupBy(d => d.CodProduto ?? 0))
                {
                    int codProd = grp.Key;
                    decimal qm2 = grp.Sum(x => x.TotalM2);
                    string desc = grp.First().NomeProduto;
                    if (string.IsNullOrWhiteSpace(desc) && _produtosCache.TryGetValue(codProd, out var pr))
                        desc = pr.Material;
                    decimal prev = previsoes.TryGetValue(codProd, out decimal pv) ? pv : 0m;
                    decimal ant = acumAnt.TryGetValue(codProd, out decimal aa) ? aa : 0m;

                    var res = new MedicaoResumo
                    {
                        CodMed = _atual.Codigo,
                        CodProd = codProd > 0 ? codProd : (int?)null,
                        QuantM2 = Math.Round(qm2, 4, MidpointRounding.AwayFromZero),
                        Uni = string.Equals(grp.First().Faixa, "S", StringComparison.OrdinalIgnoreCase) ? "M" : "m²",
                        Descricao = desc,
                        Acumulado = Math.Round(ant + qm2, 4, MidpointRounding.AwayFromZero),
                        Previsao = prev
                    };
                    res.RecalcularSaldo();
                    _resumos.Add(res);
                }
                BindResumos();
                MessageBox.Show($"Resumo gerado com {_resumos.Count} produto(s), já com previsão e acumulado calculados!", "Resumo Automático", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar resumo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnApagarResumo_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || _resumos.Count == 0) return;
            if (MessageBox.Show("Apagar todas as linhas do resumo atual?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _resumos.Clear();
            BindResumos();
        }

        private void BtnCadManualResumo_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            var novo = new MedicaoResumo { CodMed = _atual?.Codigo ?? 0, Uni = "m²", Descricao = "(Novo Item)" };
            _resumos.Add(novo);
            BindResumos();
        }

        private void BtnPesqProdResumo_Click(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            using (var dlg = new FrmPesqProdutoDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ProdutoSelecionado != null)
                {
                    var p = dlg.ProdutoSelecionado;
                    if (dgvResumo.CurrentRow?.DataBoundItem is MedicaoResumo r)
                    {
                        r.CodProd = p.CodigoMat;
                        r.Descricao = p.Material;
                    }
                    else
                    {
                        _resumos.Add(new MedicaoResumo { CodMed = _atual?.Codigo ?? 0, CodProd = p.CodigoMat, Descricao = p.Material, Uni = "m²" });
                    }
                    BindResumos();
                }
            }
        }

        private void BtnApagarLinhaResumo_Click(object sender, EventArgs e)
        {
            if (!_emEdicao || !(dgvResumo.CurrentRow?.DataBoundItem is MedicaoResumo r)) return;
            if (MessageBox.Show($"Excluir '{r.Descricao}' do resumo?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _resumos.Remove(r);
            BindResumos();
        }

        private void DgvResumo_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvResumo.Rows[e.RowIndex].DataBoundItem is MedicaoResumo r)
                r.RecalcularSaldo();
            dgvResumo.Refresh();
        }

        // --- Pesquisa ---
        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();

        private async void BtnTirarFiltro_Click(object sender, EventArgs e)
        {
            txtPesqMedNum.Clear();
            cmbPesqProp.Text = string.Empty;
            txtPesqCliObra.Clear();
            dtpPesqDe.Checked = false;
            dtpPesqAte.Checked = false;
            chkIncluirArquivo.Checked = false;
            await PesquisarAsync();
        }

        private async void Filtro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarAsync(); dgvPesquisa.Focus(); }
        }

        private async void AbrirDaPesquisaAsync()
        {
            if (dgvPesquisa.CurrentRow?.DataBoundItem is Medicao m)
            {
                int idx = _lista.FindIndex(x => x.Codigo == m.Codigo);
                if (idx >= 0) await CarregarIndiceAsync(idx);
                else await ExibirMedicaoAsync(await _repo.ObterPorIdAsync(m.Codigo) ?? m);
                tabMain.SelectedTab = tabLancamento;
            }
        }

        private void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) AbrirDaPesquisaAsync(); }
        private void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AbrirDaPesquisaAsync(); } }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            if (_atual == null || _atual.Codigo <= 0)
            {
                MessageBox.Show("Selecione ou salve uma medição para imprimir.", "Impressão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RelatorioObrasHelper.AbrirMedicao(this, _atual, _resumos, _detalhes);
        }

        private void FrmMedicoes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { if (!_emEdicao) Close(); }
            else if (e.KeyCode == Keys.F2 && btnNovo.Enabled) BtnNovo_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) BtnCancelar_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) BtnExcluir_Click(this, EventArgs.Empty);
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) BtnSalvar_Click(this, EventArgs.Empty);
        }

        private void FrmMedicoes_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_emEdicao)
            {
                MessageBox.Show("Salve ou cancele a edição antes de fechar.", "Medição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
    }
}
