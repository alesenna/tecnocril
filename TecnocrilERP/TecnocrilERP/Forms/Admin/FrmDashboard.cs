using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmDashboard : Form
    {
        private readonly SegurancaRepository _repo = new SegurancaRepository();
        private readonly FlowLayoutPanel _flpCards;
        private readonly Label _lblStatus;

        public FrmDashboard()
        {
            Text = "Painel Inicial";
            BackColor = AppTheme.PageBg;
            Font = AppTheme.FontBody;

            var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), AutoScroll = true };
            Controls.Add(root);

            var lblTitulo = new Label
            {
                Text = $"Bem-vindo, {SessaoAtual.NomeUsuario}",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Dock = DockStyle.Top
            };
            var lblSub = new Label
            {
                Text = $"Perfil de Acesso: {SessaoAtual.NomeNivel}  |  Base MySQL unificada (BANCOS + Arquivo Morto)",
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextMuted,
                AutoSize = true,
                Padding = new Padding(0, 4, 0, 18),
                Dock = DockStyle.Top
            };

            _flpCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 12)
            };

            _lblStatus = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                Text = "Carregando indicadores do banco MySQL..."
            };

            var btnRecarregar = AppTheme.CreateSecondaryButton("Atualizar Indicadores", 160, 34);
            btnRecarregar.Click += (s, e) => CarregarResumo();
            var pnlBtn = new Panel { Dock = DockStyle.Top, Height = 44 };
            pnlBtn.Controls.Add(btnRecarregar);

            root.Controls.Add(pnlBtn);
            root.Controls.Add(_lblStatus);
            root.Controls.Add(_flpCards);
            root.Controls.Add(lblSub);
            root.Controls.Add(lblTitulo);

            Load += (s, e) => CarregarResumo();
        }

        private void CarregarResumo()
        {
            _flpCards.Controls.Clear();
            try
            {
                Dictionary<string, long> dados = _repo.ObterResumoDashboard();
                AddCard("Clientes", dados["Clientes"], AppTheme.Primary);
                AddCard("Fornecedores", dados["Fornecedores"], Color.FromArgb(14, 116, 144));
                AddCard("Produtos", dados["Produtos"], AppTheme.Success);
                AddCard("Cores", dados["Cores"], Color.FromArgb(147, 51, 234));
                AddCard("Funcionários", dados["Funcionarios"], Color.FromArgb(234, 88, 12));
                AddCard("Propostas (Unif.)", dados["Propostas"], Color.FromArgb(37, 99, 235));
                AddCard("Pedidos / OS (Unif.)", dados["PedidosOS"], Color.FromArgb(5, 150, 105));
                AddCard("Contas a Receber", dados["ContasReceber"], Color.FromArgb(2, 132, 199));
                AddCard("Contas a Pagar", dados["ContasPagar"], AppTheme.Danger);
                AddCard("Apontamentos Horas", dados["ControleHoras"], AppTheme.Neutral);

                _lblStatus.ForeColor = AppTheme.TextMuted;
                _lblStatus.Text = $"Indicadores atualizados em {DateTime.Now:dd/MM/yyyy HH:mm:ss}.";
            }
            catch (Exception ex)
            {
                _lblStatus.ForeColor = AppTheme.Danger;
                _lblStatus.Text = "Erro ao consultar banco MySQL: " + ex.Message;
            }
        }

        private void AddCard(string titulo, long valor, Color corBarra)
        {
            var card = new Panel
            {
                Width = 210,
                Height = 104,
                BackColor = AppTheme.CardBg,
                Margin = new Padding(0, 0, 14, 14)
            };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = corBarra };
            var lblTit = new Label
            {
                Text = titulo,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                Location = new Point(16, 16),
                AutoSize = true
            };
            var lblVal = new Label
            {
                Text = valor.ToString("N0"),
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(14, 42),
                AutoSize = true
            };
            card.Controls.AddRange(new Control[] { lblVal, lblTit, bar });
            _flpCards.Controls.Add(card);
        }
    }
}
