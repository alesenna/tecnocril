using System;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Config;
using TecnocrilERP.Data;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmConfigConexao : Form
    {
        private TextBox _txtServer;
        private NumericUpDown _numPort;
        private TextBox _txtDatabase;
        private TextBox _txtUser;
        private TextBox _txtPass;
        private ComboBox _cboSsl;
        private Label _lblStatus;

        public FrmConfigConexao()
        {
            Text = "Configuração de Conexão MySQL — Tecnocril ERP";
            Size = new Size(460, 390);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = AppTheme.PageBg;
            Font = AppTheme.FontBody;

            var card = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = AppTheme.CardBg };
            Controls.Add(card);

            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 230,
                ColumnCount = 2,
                RowCount = 4
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            for (int i = 0; i < 4; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            var cfg = AppSettings.Current;
            _txtServer = new TextBox { Text = cfg.Server };
            _numPort = new NumericUpDown { Minimum = 1, Maximum = 65535, Value = cfg.Port > 0 ? cfg.Port : 3306 };
            _txtDatabase = new TextBox { Text = cfg.Database };
            _cboSsl = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboSsl.Items.AddRange(new object[] { "Preferred", "None", "Required" });
            _cboSsl.SelectedItem = string.IsNullOrEmpty(cfg.SslMode) ? "Preferred" : cfg.SslMode;
            if (_cboSsl.SelectedIndex < 0) _cboSsl.SelectedIndex = 0;

            _txtUser = new TextBox { Text = cfg.Username };
            _txtPass = new TextBox { Text = cfg.Password, UseSystemPasswordChar = true };

            UiHelpers.AddField(tlp, 0, 0, "Servidor MySQL (Host / IP)", _txtServer);
            UiHelpers.AddField(tlp, 1, 0, "Porta", _numPort);
            UiHelpers.AddField(tlp, 0, 1, "Banco de Dados (Schema)", _txtDatabase);
            UiHelpers.AddField(tlp, 1, 1, "Modo SSL", _cboSsl);
            UiHelpers.AddField(tlp, 0, 2, "Usuário MySQL", _txtUser, 2);
            UiHelpers.AddField(tlp, 0, 3, "Senha MySQL", _txtPass, 2);

            _lblStatus = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                Text = "Informe os dados do MySQL 8.0 e clique em Testar Conexão."
            };

            var flp = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.RightToLeft
            };
            var btnCancelar = AppTheme.CreateSecondaryButton("Cancelar", 95, 34);
            btnCancelar.Click += (s, e) => Close();

            var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 100, 34);
            btnSalvar.Click += (s, e) =>
            {
                var nova = MontarConfig();
                nova.Save();
                UiHelpers.ShowInfo("Configuração salva em appsettings.json.");
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnTestar = AppTheme.CreateButton("Testar Conexão", AppTheme.Primary, 130, 34);
            btnTestar.Click += (s, e) =>
            {
                var teste = MontarConfig();
                if (DbConnectionFactory.TestConnection(teste, out string err))
                {
                    _lblStatus.ForeColor = AppTheme.Success;
                    _lblStatus.Text = "Conexão estabelecida com sucesso no MySQL!";
                }
                else
                {
                    _lblStatus.ForeColor = AppTheme.Danger;
                    _lblStatus.Text = "Falha: " + err;
                }
            };

            flp.Controls.AddRange(new Control[] { btnCancelar, btnSalvar, btnTestar });

            card.Controls.Add(flp);
            card.Controls.Add(_lblStatus);
            card.Controls.Add(tlp);
        }

        private AppSettings MontarConfig() => new AppSettings
        {
            Server = _txtServer.Text.Trim(),
            Port = (int)_numPort.Value,
            Database = _txtDatabase.Text.Trim(),
            Username = _txtUser.Text.Trim(),
            Password = _txtPass.Text,
            SslMode = _cboSsl.SelectedItem?.ToString() ?? "Preferred"
        };
    }
}
