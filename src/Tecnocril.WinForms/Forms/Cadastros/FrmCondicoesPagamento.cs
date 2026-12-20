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
    public partial class FrmCondicoesPagamento : Form
    {
        private readonly CondicaoPagamentoRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private CondicaoPagamento _selecionado;

        public FrmCondicoesPagamento()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new CondicaoPagamentoRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmCondicoesPagamento_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync(int? selId = null)
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                UiHelpers.BindSortableGrid(dgvDados, lista);
                if (selId.HasValue)
                {
                    foreach (DataGridViewRow r in dgvDados.Rows)
                    {
                        if (r.DataBoundItem is CondicaoPagamento c && c.CodCondPag == selId.Value)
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
                MessageBox.Show($"Erro ao carregar condições de pagamento: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.DataBoundItem is CondicaoPagamento c) Preencher(c);
        }

        private void Preencher(CondicaoPagamento c)
        {
            _selecionado = c;
            txtCodigo.Text = c.CodCondPag > 0 ? c.CodCondPag.ToString() : "(novo)";
            txtDescricao.Text = c.Descricao;
            numParcelas.Value = Math.Min(6, Math.Max(0, c.NParcelas));
            numDias1.Value = Math.Min(999, Math.Max(0, c.Dias1));
            numDias2.Value = Math.Min(999, Math.Max(0, c.Dias2));
            numDias3.Value = Math.Min(999, Math.Max(0, c.Dias3));
            numDias4.Value = Math.Min(999, Math.Max(0, c.Dias4));
            numDias5.Value = Math.Min(999, Math.Max(0, c.Dias5));
            numDias6.Value = Math.Min(999, Math.Max(0, c.Dias6));
            AtualizarCamposParcelas();
            btnExcluir.Enabled = c.CodCondPag > 0;
        }

        private void AtualizarCamposParcelas()
        {
            int n = (int)numParcelas.Value;
            numDias1.Enabled = n >= 1;
            numDias2.Enabled = n >= 2;
            numDias3.Enabled = n >= 3;
            numDias4.Enabled = n >= 4;
            numDias5.Enabled = n >= 5;
            numDias6.Enabled = n >= 6;
        }

        private void NumParcelas_ValueChanged(object sender, EventArgs e) => AtualizarCamposParcelas();

        private void Limpar()
        {
            _selecionado = new CondicaoPagamento { NParcelas = 1 };
            Preencher(_selecionado);
            txtDescricao.Focus();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnNovo_Click(object sender, EventArgs e) => Limpar();

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show("Informe a descrição da condição de pagamento.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescricao.Focus();
                return;
            }

            var c = _selecionado ?? new CondicaoPagamento();
            c.Descricao = txtDescricao.Text.Trim();
            c.NParcelas = (int)numParcelas.Value;
            c.Dias1 = c.NParcelas >= 1 ? (int)numDias1.Value : 0;
            c.Dias2 = c.NParcelas >= 2 ? (int)numDias2.Value : 0;
            c.Dias3 = c.NParcelas >= 3 ? (int)numDias3.Value : 0;
            c.Dias4 = c.NParcelas >= 4 ? (int)numDias4.Value : 0;
            c.Dias5 = c.NParcelas >= 5 ? (int)numDias5.Value : 0;
            c.Dias6 = c.NParcelas >= 6 ? (int)numDias6.Value : 0;

            btnSalvar.Enabled = false;
            try
            {
                if (c.CodCondPag == 0) c.CodCondPag = await _repo.InserirAsync(c);
                else await _repo.AtualizarAsync(c);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CONDPAG_SALVA", $"{c.CodCondPag} - {c.Descricao}");
                MessageBox.Show("Condição de pagamento salva com sucesso.", "Condições de Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarAsync(c.CodCondPag);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar condição de pagamento: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSalvar.Enabled = true;
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (_selecionado == null || _selecionado.CodCondPag == 0) return;
            if (MessageBox.Show($"Excluir condição '{_selecionado.Descricao}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _repo.ExcluirAsync(_selecionado.CodCondPag);
                await _userRepo.GravarLogAsync(SessaoAtual.Login, "Cadastros", "CONDPAG_EXCLUIDA", _selecionado.Descricao);
                await CarregarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
