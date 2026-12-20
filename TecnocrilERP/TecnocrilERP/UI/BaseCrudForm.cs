using System;
using System.Drawing;
using System.Windows.Forms;

namespace TecnocrilERP.UI
{
    public class BaseCrudForm : Form
    {
        protected Label LblTitulo;
        protected Label LblSubtitulo;
        protected Label LblContador;
        protected TextBox TxtPesquisa;
        protected Button BtnPesquisar;
        protected Button BtnNovo;
        protected Button BtnEditar;
        protected Button BtnExcluir;
        protected Button BtnAtualizar;
        protected FlowLayoutPanel PnlFiltrosExtras;
        protected DataGridView Grid;

        public BaseCrudForm() : this("Cadastro", string.Empty) { }

        public BaseCrudForm(string titulo, string subtitulo, string placeholderPesquisa = "Pesquisar...")
        {
            Text = titulo;
            BackColor = AppTheme.PageBg;
            Font = AppTheme.FontBody;
            KeyPreview = true;

            var pnlRoot = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(pnlRoot);

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.Transparent };
            LblTitulo = new Label
            {
                Text = titulo,
                Font = AppTheme.FontTitle,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            LblSubtitulo = new Label
            {
                Text = subtitulo,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                AutoSize = true,
                Location = new Point(2, 28)
            };
            LblContador = new Label
            {
                Text = "0 registros",
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.Primary,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(600, 12)
            };
            pnlHeader.Controls.AddRange(new Control[] { LblTitulo, LblSubtitulo, LblContador });
            pnlHeader.Resize += (s, e) => LblContador.Left = Math.Max(200, pnlHeader.Width - LblContador.Width - 4);

            // Toolbar Card
            var pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(10, 10, 10, 10)
            };

            var flpLeft = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 520,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            TxtPesquisa = new TextBox
            {
                Width = 280,
                Height = 32,
                Font = AppTheme.FontBody,
                Margin = new Padding(0, 4, 6, 0)
            };
            TxtPesquisa.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    CarregarDados();
                }
            };

            BtnPesquisar = AppTheme.CreateButton("Pesquisar", AppTheme.Primary, 95, 32);
            BtnPesquisar.Click += (s, e) => CarregarDados();

            PnlFiltrosExtras = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(6, 4, 0, 0)
            };

            flpLeft.Controls.AddRange(new Control[] { TxtPesquisa, BtnPesquisar, PnlFiltrosExtras });

            var flpRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            BtnAtualizar = AppTheme.CreateSecondaryButton("Atualizar", 88, 32);
            BtnAtualizar.Click += (s, e) => CarregarDados();

            BtnExcluir = AppTheme.CreateButton("Excluir", AppTheme.Danger, 88, 32);
            BtnExcluir.Click += (s, e) => OnExcluir();

            BtnEditar = AppTheme.CreateButton("Editar", AppTheme.Warning, 88, 32);
            BtnEditar.Click += (s, e) => OnEditar();

            BtnNovo = AppTheme.CreateButton("+ Novo", AppTheme.Success, 95, 32);
            BtnNovo.Click += (s, e) => OnNovo();

            flpRight.Controls.AddRange(new Control[] { BtnAtualizar, BtnExcluir, BtnEditar, BtnNovo });
            pnlToolbar.Controls.Add(flpLeft);
            pnlToolbar.Controls.Add(flpRight);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };

            // Grid
            Grid = new DataGridView { Dock = DockStyle.Fill };
            UiHelpers.StyleGrid(Grid);
            Grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OnEditar();
            };

            pnlRoot.Controls.Add(Grid);
            pnlRoot.Controls.Add(spacer);
            pnlRoot.Controls.Add(pnlToolbar);
            pnlRoot.Controls.Add(pnlHeader);

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F2 && BtnNovo.Visible && BtnNovo.Enabled) OnNovo();
                else if (e.KeyCode == Keys.F3 && BtnEditar.Visible && BtnEditar.Enabled) OnEditar();
                else if (e.KeyCode == Keys.F4 && BtnExcluir.Visible && BtnExcluir.Enabled) OnExcluir();
                else if (e.KeyCode == Keys.F5) CarregarDados();
            };

            Load += (s, e) =>
            {
                ConfigurarColunas();
                CarregarDados();
            };
        }

        protected void AtualizarContador(int total)
        {
            LblContador.Text = total == 1 ? "1 registro" : $"{total:N0} registros";
            if (LblContador.Parent != null)
                LblContador.Left = Math.Max(200, LblContador.Parent.Width - LblContador.Width - 4);
        }

        protected virtual void ConfigurarColunas() { }
        protected virtual void CarregarDados() { }
        protected virtual void OnNovo() { }
        protected virtual void OnEditar() { }
        protected virtual void OnExcluir() { }
    }
}
