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
            : this(titulo, embeddedResourceName, new[] { new ReportDataSource(dataSetName, dataSource) }, parameters)
        {
        }

        public FrmReportViewer(
            string titulo,
            string embeddedResourceName,
            IEnumerable<ReportDataSource> dataSources,
            IEnumerable<ReportParameter> parameters = null)
        {
            Text = titulo;
            Width = 1080;
            Height = 760;
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;

            _viewer = new ReportViewer
            {
                Dock = DockStyle.Fill,
                ProcessingMode = ProcessingMode.Local
            };

            _viewer.LocalReport.ReportEmbeddedResource = embeddedResourceName;
            _viewer.LocalReport.DataSources.Clear();
            if (dataSources != null)
            {
                foreach (var ds in dataSources)
                    _viewer.LocalReport.DataSources.Add(ds);
            }

            if (parameters != null)
                _viewer.LocalReport.SetParameters(parameters);

            Controls.Add(_viewer);
            Load += (s, e) =>
            {
                try
                {
                    _viewer.SetDisplayMode(DisplayMode.PrintLayout);
                    _viewer.ZoomMode = ZoomMode.PageWidth;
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
