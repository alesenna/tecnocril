using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Tecnocril.WinForms.Forms.Relatorios
{
    /// <summary>
    /// Visualizador reutilizável para relatórios ReportViewer (RDLC) embutidos (padrão Boa Vista).
    /// </summary>
    public sealed class FrmReportViewer : Form
    {
        private readonly ReportViewer _viewer;

        public FrmReportViewer(
            string titulo,
            string embeddedResourceName,
            string dataSetName,
            object dataSource,
            IEnumerable<ReportParameter> parameters = null)
        {
            Text = titulo;
            Width = 1020;
            Height = 700;
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;

            _viewer = new ReportViewer
            {
                Dock = DockStyle.Fill,
                ProcessingMode = ProcessingMode.Local
            };

            _viewer.LocalReport.ReportEmbeddedResource = embeddedResourceName;
            _viewer.LocalReport.DataSources.Clear();
            _viewer.LocalReport.DataSources.Add(new ReportDataSource(dataSetName, dataSource));

            if (parameters != null)
                _viewer.LocalReport.SetParameters(parameters);

            Controls.Add(_viewer);
            Load += (s, e) =>
            {
                try
                {
                    _viewer.RefreshReport();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao renderizar relatório: {ex.Message}", "ReportViewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }
    }
}
