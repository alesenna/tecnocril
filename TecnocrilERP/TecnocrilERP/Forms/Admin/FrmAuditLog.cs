using System;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Repositories;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmAuditLog : BaseCrudForm
    {
        private readonly SegurancaRepository _repo = new SegurancaRepository();
        private readonly DateTimePicker _dtpDe;
        private readonly DateTimePicker _dtpAte;

        public FrmAuditLog() : base("Log de Auditoria", "Histórico de acessos e operações do sistema (substitui Set.dll)")
        {
            BtnNovo.Visible = false;
            BtnEditar.Visible = false;
            BtnExcluir.Visible = false;

            _dtpDe = UiHelpers.CreateOptionalDatePicker(DateTime.Today.AddDays(-30));
            _dtpDe.Width = 115;
            _dtpAte = UiHelpers.CreateOptionalDatePicker(DateTime.Today);
            _dtpAte.Width = 115;

            PnlFiltrosExtras.Controls.Add(new Label { Text = "De:", AutoSize = true, Margin = new Padding(4, 6, 2, 0) });
            PnlFiltrosExtras.Controls.Add(_dtpDe);
            PnlFiltrosExtras.Controls.Add(new Label { Text = "Até:", AutoSize = true, Margin = new Padding(4, 6, 2, 0) });
            PnlFiltrosExtras.Controls.Add(_dtpAte);
        }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DataHora", HeaderText = "Data / Hora", FillWeight = 18, DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm:ss" } });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Usuario", HeaderText = "Usuário", FillWeight = 16 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Modulo", HeaderText = "Módulo", FillWeight = 16 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Acao", HeaderText = "Ação", FillWeight = 22 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Detalhes", HeaderText = "Detalhes", FillWeight = 20 });
        }

        protected override void CarregarDados()
        {
            try
            {
                var lista = _repo.ListarAudit(UiHelpers.GetOptionalDate(_dtpDe), UiHelpers.GetOptionalDate(_dtpAte), TxtPesquisa.Text, null);
                UiHelpers.BindSortableGrid(Grid, lista);
                AtualizarContador(lista.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao carregar log de auditoria.", ex); }
        }
    }
}
