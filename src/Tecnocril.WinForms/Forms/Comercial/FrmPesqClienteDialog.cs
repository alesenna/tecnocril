using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Comercial
{
    public partial class FrmPesqClienteDialog : Form
    {
        private readonly ClienteRepository _repo;

        public Cliente ClienteSelecionado { get; private set; }

        public FrmPesqClienteDialog()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            _repo = new ClienteRepository(new DbConnectionFactory());
        }

        private async void FrmPesqClienteDialog_Load(object sender, EventArgs e) => await CarregarAsync();

        private async Task CarregarAsync()
        {
            try
            {
                var lista = await _repo.ListarAsync(txtPesquisa.Text, 300);
                UiHelpers.BindSortableGrid(dgvDados, lista);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar clientes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();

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
            if (dgvDados.CurrentRow?.DataBoundItem is Cliente c)
            {
                ClienteSelecionado = c;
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
