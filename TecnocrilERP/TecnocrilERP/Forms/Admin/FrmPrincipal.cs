using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Config;
using TecnocrilERP.Forms.Cadastros;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmPrincipal : Form
    {
        private readonly Panel _pnlSidebar;
        private readonly FlowLayoutPanel _flpMenu;
        private readonly Panel _pnlContent;
        private readonly Label _lblHeaderTela;
        private readonly ToolStripStatusLabel _stsUsuario;
        private readonly ToolStripStatusLabel _stsNivel;
        private readonly ToolStripStatusLabel _stsDb;
        private readonly ToolStripStatusLabel _stsDataHora;
        private readonly Timer _timerRelogio;

        private Form _telaAtual;
        private Button _btnAtivo;

        public bool SolicitarTrocaUsuario { get; private set; }

        public FrmPrincipal()
        {
            Text = "Tecnocril ERP — Sistema Administrativo (Indústria e Comércio de Tintas)";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 680);
            BackColor = AppTheme.PageBg;
            Font = AppTheme.FontBody;

            // Sidebar esquerda
            _pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 246,
                BackColor = AppTheme.SidebarBg
            };

            var pnlBrand = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(17, 28, 48),
                Padding = new Padding(16, 14, 12, 10)
            };
            var lblBrand = new Label
            {
                Text = "TECNOCRIL",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(16, 14)
            };
            var lblVer = new Label
            {
                Text = "ERP .NET 4.8 + MySQL",
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.SidebarMuted,
                AutoSize = true,
                Location = new Point(18, 45)
            };
            pnlBrand.Controls.AddRange(new Control[] { lblBrand, lblVer });

            _flpMenu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 12)
            };

            var pnlSideBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 82,
                BackColor = Color.FromArgb(17, 28, 48),
                Padding = new Padding(12, 8, 12, 8)
            };
            var btnTrocar = AppTheme.CreateButton("Trocar Usuário", Color.FromArgb(51, 65, 85), 220, 30);
            btnTrocar.Dock = DockStyle.Top;
            btnTrocar.Click += (s, e) =>
            {
                AuditService.Registrar("Segurança", "Troca de usuário");
                SolicitarTrocaUsuario = true;
                Close();
            };
            var btnSair = AppTheme.CreateButton("Sair do Sistema", AppTheme.Danger, 220, 30);
            btnSair.Dock = DockStyle.Bottom;
            btnSair.Click += (s, e) => Close();
            pnlSideBottom.Controls.Add(btnTrocar);
            pnlSideBottom.Controls.Add(btnSair);

            _pnlSidebar.Controls.Add(_flpMenu);
            _pnlSidebar.Controls.Add(pnlBrand);
            _pnlSidebar.Controls.Add(pnlSideBottom);

            // Barra superior
            var pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(18, 10, 18, 10)
            };
            _lblHeaderTela = new Label
            {
                Text = "Painel Inicial",
                Font = AppTheme.FontSubtitle,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(18, 13)
            };
            var pnlTopBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = AppTheme.BorderColor };
            pnlTopBar.Controls.Add(_lblHeaderTela);
            pnlTopBar.Controls.Add(pnlTopBorder);

            // Área de conteúdo
            _pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.PageBg
            };

            // StatusBar
            var status = new StatusStrip { BackColor = Color.White };
            _stsUsuario = new ToolStripStatusLabel($"Usuário: {SessaoAtual.NomeUsuario}");
            _stsNivel = new ToolStripStatusLabel($"Nível: {SessaoAtual.NomeNivel}") { BorderSides = ToolStripStatusLabelBorderSides.Left };
            _stsDb = new ToolStripStatusLabel($"MySQL: {AppSettings.Current.Server}/{AppSettings.Current.Database}") { BorderSides = ToolStripStatusLabelBorderSides.Left };
            _stsDataHora = new ToolStripStatusLabel(DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm")) { Spring = true, TextAlign = ContentAlignment.MiddleRight };
            status.Items.AddRange(new ToolStripItem[] { _stsUsuario, _stsNivel, _stsDb, _stsDataHora });

            _timerRelogio = new Timer { Interval = 15000 };
            _timerRelogio.Tick += (s, e) => _stsDataHora.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm");
            _timerRelogio.Start();

            Controls.Add(_pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(_pnlSidebar);
            Controls.Add(status);

            MontarMenuLateral();
            Load += (s, e) => AbrirTela(() => new FrmDashboard(), "Painel Inicial", null);
        }

        private void MontarMenuLateral()
        {
            _flpMenu.Controls.Clear();

            AddMenuButton("  Painel Inicial", null, btn => AbrirTela(() => new FrmDashboard(), "Painel Inicial", btn));

            // ETAPA 2 - CADASTROS BASE
            AddSectionHeader("CADASTROS BASE");
            AddMenuButton("  Clientes", "CADASTRO", btn => AbrirTela(() => new FrmClientes(), "Cadastros / Clientes", btn));
            AddMenuButton("  Fornecedores", "CADASTRO", btn => AbrirTela(() => new FrmFornecedores(), "Cadastros / Fornecedores", btn));
            AddMenuButton("  Vendedores", "CADASTRO", btn => AbrirTela(() => new FrmVendedores(), "Cadastros / Vendedores", btn));
            AddMenuButton("  Produtos e Associados", "CADASTRO", btn => AbrirTela(() => new FrmProdutos(), "Cadastros / Produtos", btn));
            AddMenuButton("  Cores", "CADASTRO", btn => AbrirTela(() => new FrmCores(), "Cadastros / Cores", btn));
            AddMenuButton("  Condições de Pagamento", "CADASTRO", btn => AbrirTela(() => new FrmCondicoesPagamento(), "Cadastros / Condições de Pagamento", btn));
            AddMenuButton("  Funcionários", "CADASTRO", btn => AbrirTela(() => new FrmFuncionarios(), "Cadastros / Funcionários", btn));
            AddMenuButton("  Cargos e Setores", "CADASTRO", btn => AbrirTela(() => new FrmCargosSetores(), "Cadastros / Cargos e Setores", btn));
            AddMenuButton("  Guia de CEP", "CADASTRO", btn => AbrirTela(() => new FrmGuiaCep(), "Cadastros / Guia de CEP", btn));

            // ETAPA 1 - ADMINISTRAÇÃO & SEGURANÇA
            AddSectionHeader("ADMINISTRAÇÃO");
            AddMenuButton("  Usuários", "UTILITARIO", btn => AbrirTela(() => new FrmUsuarios(), "Administração / Usuários", btn));
            AddMenuButton("  Níveis de Acesso", "UTILITARIO", btn => AbrirTela(() => new FrmNiveis(), "Administração / Níveis de Acesso", btn));
            AddMenuButton("  Log de Auditoria", "UTILITARIO", btn => AbrirTela(() => new FrmAuditLog(), "Administração / Auditoria", btn));
            AddMenuButton("  Conexão MySQL", "UTILITARIO", btn =>
            {
                using (var f = new FrmConfigConexao())
                    if (f.ShowDialog(this) == DialogResult.OK)
                        _stsDb.Text = $"MySQL: {AppSettings.Current.Server}/{AppSettings.Current.Database}";
            });

            // PRÓXIMAS ETAPAS (Roadmap visível)
            AddSectionHeader("PRÓXIMAS ETAPAS");
            AddRoadmapButton("  Comercial (Propostas/OS/Pedidos)", "PROPOSTA", "Etapa 3");
            AddRoadmapButton("  Formulação & OF (Indústria)", "FORMULACAO", "Etapa 4");
            AddRoadmapButton("  Estoque, Transf. & Ferramentas", "ESTOQUE", "Etapa 4");
            AddRoadmapButton("  Obras, Medições & Fechamento", "CONSUMO", "Etapa 5");
            AddRoadmapButton("  Faturamento & Contas a Receber", "CRECEBER", "Etapa 6");
            AddRoadmapButton("  Compras, Pagar & Fluxo Caixa", "CPAGAR", "Etapa 6");
            AddRoadmapButton("  Horas & Folha de Pagamento", "FOLHA", "Etapa 7");
        }

        private void AddSectionHeader(string titulo)
        {
            var lbl = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = AppTheme.SidebarMuted,
                Width = 228,
                Height = 26,
                Padding = new Padding(16, 10, 0, 0)
            };
            _flpMenu.Controls.Add(lbl);
        }

        private void AddMenuButton(string texto, string moduloPermissao, Action<Button> onClick)
        {
            var btn = new Button
            {
                Text = texto,
                Width = 230,
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = AppTheme.SidebarBg,
                ForeColor = AppTheme.SidebarText,
                Font = AppTheme.FontBody,
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 1, 6, 1),
                Padding = new Padding(8, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            btn.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(moduloPermissao) && !SessaoAtual.PodeAcessar(moduloPermissao))
                {
                    UiHelpers.ShowWarning("Acesso restrito: somente para usuários autorizados neste módulo.");
                    return;
                }
                onClick(btn);
            };
            _flpMenu.Controls.Add(btn);
        }

        private void AddRoadmapButton(string texto, string moduloPermissao, string etapa)
        {
            var btn = new Button
            {
                Text = texto,
                Width = 230,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = AppTheme.SidebarBg,
                ForeColor = AppTheme.SidebarMuted,
                Font = AppTheme.FontSmall,
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 1, 6, 1),
                Padding = new Padding(8, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            btn.Click += (s, e) => UiHelpers.ShowInfo($"Módulo planejado para a {etapa} da migração.");
            _flpMenu.Controls.Add(btn);
        }

        private void AbrirTela(Func<Form> factory, string breadcrumb, Button botao)
        {
            try
            {
                if (_telaAtual != null)
                {
                    _telaAtual.Close();
                    _telaAtual.Dispose();
                    _telaAtual = null;
                }
                _pnlContent.Controls.Clear();

                if (_btnAtivo != null) _btnAtivo.BackColor = AppTheme.SidebarBg;
                _btnAtivo = botao;
                if (_btnAtivo != null) _btnAtivo.BackColor = AppTheme.SidebarActive;

                _lblHeaderTela.Text = breadcrumb;

                var frm = factory();
                frm.TopLevel = false;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Dock = DockStyle.Fill;
                _pnlContent.Controls.Add(frm);
                _telaAtual = frm;
                frm.Show();
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError($"Erro ao abrir '{breadcrumb}'.", ex);
            }
        }
    }
}
