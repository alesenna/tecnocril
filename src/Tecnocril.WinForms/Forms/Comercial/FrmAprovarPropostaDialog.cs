using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Comercial
{
    public partial class FrmAprovarPropostaDialog : Form
    {
        private readonly PropostaRepository _repo;

        public Proposta PropostaSelecionada { get; private set; }
        public string SituacaoAprovacao { get; private set; } = "AC";

        public FrmAprovarPropostaDialog()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            _repo = new PropostaRepository(new DbConnectionFactory());
        }

        private async void FrmAprovarPropostaDialog_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync()
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPropN.Text, txtObra.Text, txtRazao.Text, null, null, "TODAS", false, 300);
                UiHelpers.BindSortableGrid(dgvPropostas, lista);
                if (lista.Count == 0)
                    UiHelpers.BindSortableGrid(dgvItens, Array.Empty<PropostaItem>());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao listar propostas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvPropostas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPropostas.CurrentRow?.DataBoundItem is Proposta p)
            {
                try
                {
                    var itens = await _repo.ListarItensAsync(p.Codigo);
                    UiHelpers.BindSortableGrid(dgvItens, itens);
                }
                catch { }
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();

        private async void Filtro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CarregarAsync();
            }
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (!(dgvPropostas.CurrentRow?.DataBoundItem is Proposta p))
            {
                MessageBox.Show("Selecione uma proposta para aprovar.", "Aprovar Proposta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dr = MessageBox.Show(
                $"Aprovar a Proposta Nº {p.PropN} ({p.RazaoSocial})?\n\nEsta proposta será aprovada COM Papel/NF (AC)?\n\n[Sim] = Aprovada Com NF (AC)\n[Não] = Aprovada Sem NF (AS)\n[Cancelar] = Voltar",
                "Aprovação de Proposta",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Cancel) return;

            PropostaSelecionada = p;
            SituacaoAprovacao = dr == DialogResult.Yes ? "AC" : "AS";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancelar_Click(object sender, EventArgs e) => Close();
    }
}
