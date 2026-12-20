using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmUsuarios : BaseCrudForm
    {
        private readonly SegurancaRepository _repo = new SegurancaRepository();
        private List<UsuarioSistema> _dados = new List<UsuarioSistema>();

        public FrmUsuarios() : base("Cadastro de Usuários", "Gerenciamento de credenciais (hash seguro PBKDF2) e perfis de acesso") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodAcesso", HeaderText = "Código", FillWeight = 15 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Usuario", HeaderText = "Usuário", FillWeight = 40 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nivel", HeaderText = "Nível de Acesso", FillWeight = 35 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodNivel", HeaderText = "Cód. Nível", FillWeight = 15 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.ListarUsuarios(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar usuários.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmUsuarioEdit(null, _repo.ListarNiveis()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Administração", "Usuário criado", dlg.Result.Usuario);
                    CarregarDados();
                }
            }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as UsuarioSistema;
            if (sel == null) return;
            using (var dlg = new FrmUsuarioEdit(sel, _repo.ListarNiveis()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Administração", "Usuário atualizado", dlg.Result.Usuario);
                    CarregarDados();
                }
            }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as UsuarioSistema;
            if (sel == null) return;
            if (sel.CodAcesso == SessaoAtual.Usuario?.CodAcesso)
            {
                UiHelpers.ShowWarning("Não é possível excluir o usuário atualmente logado.");
                return;
            }
            if (!UiHelpers.Confirm($"Deseja excluir o usuário '{sel.Usuario}'?")) return;
            try
            {
                _repo.ExcluirUsuario(sel.CodAcesso);
                AuditService.Registrar("Administração", "Usuário excluído", sel.Usuario);
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir usuário.", ex); }
        }

        private class FrmUsuarioEdit : Form
        {
            private readonly SegurancaRepository _repo = new SegurancaRepository();
            private readonly UsuarioSistema _orig;
            private readonly TextBox _txtUsuario = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtSenha = new TextBox { MaxLength = 50, UseSystemPasswordChar = true };
            private readonly ComboBox _cboNivel = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            public UsuarioSistema Result { get; private set; }

            public FrmUsuarioEdit(UsuarioSistema orig, List<NivelAcesso> niveis)
            {
                _orig = orig;
                Text = orig == null ? "Novo Usuário" : $"Editar Usuário — {orig.Usuario}";
                Size = new Size(420, 290);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Top, Height = 175, ColumnCount = 1, RowCount = 3 };
                for (int i = 0; i < 3; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

                _cboNivel.DataSource = niveis;
                _cboNivel.DisplayMember = "Descricao";
                _cboNivel.ValueMember = "CodNivel";

                UiHelpers.AddField(tlp, 0, 0, "Login do Usuário *", _txtUsuario);
                UiHelpers.AddField(tlp, 0, 1, orig == null ? "Senha *" : "Nova Senha (deixe em branco para manter)", _txtSenha);
                UiHelpers.AddField(tlp, 0, 2, "Nível de Acesso *", _cboNivel);

                if (orig != null)
                {
                    _txtUsuario.Text = orig.Usuario;
                    if (orig.CodNivel.HasValue)
                    {
                        var found = niveis.FirstOrDefault(n => n.CodNivel == orig.CodNivel.Value);
                        if (found != null) _cboNivel.SelectedItem = found;
                    }
                }

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
                var btnCancelar = AppTheme.CreateSecondaryButton("Cancelar", 95, 34);
                btnCancelar.Click += (s, e) => Close();
                var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 100, 34);
                btnSalvar.Click += (s, e) => Salvar();
                flp.Controls.AddRange(new Control[] { btnCancelar, btnSalvar });

                pnl.Controls.Add(flp);
                pnl.Controls.Add(tlp);
                Controls.Add(pnl);
            }

            private void Salvar()
            {
                if (string.IsNullOrWhiteSpace(_txtUsuario.Text))
                {
                    UiHelpers.ShowWarning("Informe o nome do usuário.");
                    return;
                }
                if (_orig == null && string.IsNullOrEmpty(_txtSenha.Text))
                {
                    UiHelpers.ShowWarning("Informe uma senha para o novo usuário.");
                    return;
                }
                var nivel = _cboNivel.SelectedItem as NivelAcesso;
                if (nivel == null)
                {
                    UiHelpers.ShowWarning("Selecione um nível de acesso.");
                    return;
                }

                try
                {
                    var u = new UsuarioSistema
                    {
                        CodAcesso = _orig?.CodAcesso ?? 0,
                        Usuario = _txtUsuario.Text.Trim(),
                        CodNivel = nivel.CodNivel,
                        Nivel = nivel.Descricao
                    };

                    if (_orig == null)
                    {
                        u.Senha = PasswordHasher.Hash(_txtSenha.Text);
                        u.CodAcesso = _repo.InserirUsuario(u);
                    }
                    else
                    {
                        bool mudouSenha = !string.IsNullOrEmpty(_txtSenha.Text);
                        if (mudouSenha) u.Senha = PasswordHasher.Hash(_txtSenha.Text);
                        _repo.AtualizarUsuario(u, mudouSenha);
                    }

                    Result = u;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar usuário.", ex); }
            }
        }
    }
}
