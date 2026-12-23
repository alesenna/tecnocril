using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Comercial
{
    public partial class FrmPesqProdutoDialog : Form
    {
        private readonly ProdutoRepository _repo;

        public Produto ProdutoSelecionado { get; private set; }

        public FrmPesqProdutoDialog()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            _repo = new ProdutoRepository(new DbConnectionFactory());
        }

        private async void FrmPesqProdutoDialog_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync()
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text);
                if (chkSomenteAtivos.Checked)
                    lista = lista.Where(p => string.Equals((p.Ativo ?? "SIM").Trim(), "SIM", StringComparison.OrdinalIgnoreCase)).ToList();
                UiHelpers.BindSortableGrid(dgvDados, lista);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar produtos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private async void ChkSomenteAtivos_CheckedChanged(object sender, EventArgs e) => await CarregarAsync();

        private async void TxtPesquisa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CarregarAsync();
                dgvDados.Focus();
            }
        }

        private void Confirmar()
        {
            if (dgvDados.CurrentRow?.DataBoundItem is Produto p)
            {
                ProdutoSelecionado = p;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnSelecionar_Click(object sender, EventArgs e) => Confirmar();
        private void DgvDados_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) Confirmar(); }
        private void DgvDados_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Confirmar(); } }
        private void BtnCancelar_Click(object sender, EventArgs e) => Close();
    }
}
