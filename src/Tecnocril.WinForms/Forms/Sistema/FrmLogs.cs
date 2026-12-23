using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Sistema
{
    public partial class FrmLogs : Form
    {
        private readonly LogSistemaRepository _repo;

        public FrmLogs()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            _repo = new LogSistemaRepository(new DbConnectionFactory());
        }

        private async void FrmLogs_Load(object sender, EventArgs e)
        {
            dtpDe.Value = DateTime.Today.AddDays(-30);
            dtpAte.Value = DateTime.Today;
            await CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            try
            {
                var lista = await _repo.ListarAsync(
                    UiHelpers.GetOptionalDate(dtpDe),
                    UiHelpers.GetOptionalDate(dtpAte),
                    txtFiltro.Text);
                UiHelpers.BindSortableGrid(dgvLogs, lista);
                lblTotal.Text = $"{lista.Count:N0} registro(s)";
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao consultar logs: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await CarregarAsync();
        private void BtnFechar_Click(object sender, EventArgs e) => Close();
    }
}
