using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Admin
{
    public class FrmNiveis : BaseCrudForm
    {
        private readonly SegurancaRepository _repo = new SegurancaRepository();
        private List<NivelAcesso> _dados = new List<NivelAcesso>();

        public FrmNiveis() : base("Níveis de Acesso", "Definição de permissões por módulo (sys_niveis)") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodNivel", HeaderText = "Cód.", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 22 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Cadastro", HeaderText = "Cad.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Proposta", HeaderText = "Prop.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Formulacao", HeaderText = "Form.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estoque", HeaderText = "Est.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Consumo", HeaderText = "Cons.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Produtividade", HeaderText = "Prod.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "CReceber", HeaderText = "C.Rec", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "CPagar", HeaderText = "C.Pag", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Financeiro", HeaderText = "Fin.", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Folha", HeaderText = "Folha", FillWeight = 7 });
            Grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Utilitario", HeaderText = "Util.", FillWeight = 7 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.ListarNiveis(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao carregar níveis.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmNivelEdit(null))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Administração", "Nível criado", dlg.Result.Descricao);
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as NivelAcesso;
            if (sel == null) return;
            using (var dlg = new FrmNivelEdit(sel))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Administração", "Nível atualizado", dlg.Result.Descricao);
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as NivelAcesso;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Deseja excluir o nível '{sel.Descricao}'?")) return;
            try
            {
                _repo.ExcluirNivel(sel.CodNivel);
                AuditService.Registrar("Administração", "Nível excluído", sel.Descricao);
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir nível (verifique se há usuários vinculados).", ex); }
        }

        private class FrmNivelEdit : Form
        {
            private readonly SegurancaRepository _repo = new SegurancaRepository();
            private readonly NivelAcesso _orig;
            private readonly TextBox _txtDesc = new TextBox { MaxLength = 20 };
            private readonly CheckBox _chkCad = new CheckBox { Text = "Cadastros Base" };
            private readonly CheckBox _chkProp = new CheckBox { Text = "Comercial / Propostas / OS / Pedidos" };
            private readonly CheckBox _chkForm = new CheckBox { Text = "Formulação e Ordem de Fabricação" };
            private readonly CheckBox _chkEst = new CheckBox { Text = "Estoque, Transferências e Ferramentas" };
            private readonly CheckBox _chkCons = new CheckBox { Text = "Consumo e Medições de Obra" };
            private readonly CheckBox _chkProd = new CheckBox { Text = "Fechamento / Produtividade de Obra" };
            private readonly CheckBox _chkCRec = new CheckBox { Text = "Faturamento e Contas a Receber" };
            private readonly CheckBox _chkCPag = new CheckBox { Text = "Compras, Comissões e Contas a Pagar" };
            private readonly CheckBox _chkFin = new CheckBox { Text = "Financeiro / Fluxo de Caixa" };
            private readonly CheckBox _chkFolha = new CheckBox { Text = "RH, Controle de Horas e Folha" };
            private readonly CheckBox _chkUtil = new CheckBox { Text = "Utilitários e Administração" };
            public NivelAcesso Result { get; private set; }

            public FrmNivelEdit(NivelAcesso orig)
            {
                _orig = orig;
                Text = orig == null ? "Novo Nível de Acesso" : $"Editar Nível — {orig.Descricao}";
                Size = new Size(470, 460);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18) };
                var tlpTop = new TableLayoutPanel { Dock = DockStyle.Top, Height = 58, ColumnCount = 1, RowCount = 1 };
                UiHelpers.AddField(tlpTop, 0, 0, "Descrição do Nível (máx. 20 caracteres) *", _txtDesc);

                var grp = new GroupBox { Text = "Módulos Autorizados", Dock = DockStyle.Fill, Padding = new Padding(12), Font = AppTheme.FontBodyBold };
                var flpChks = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
                foreach (var c in new[] { _chkCad, _chkProp, _chkForm, _chkEst, _chkCons, _chkProd, _chkCRec, _chkCPag, _chkFin, _chkFolha, _chkUtil })
                {
                    c.AutoSize = true;
                    c.Font = AppTheme.FontBody;
                    flpChks.Controls.Add(c);
                }
                grp.Controls.Add(flpChks);

                if (orig != null)
                {
                    _txtDesc.Text = orig.Descricao;
                    _chkCad.Checked = orig.Cadastro;
                    _chkProp.Checked = orig.Proposta;
                    _chkForm.Checked = orig.Formulacao;
                    _chkEst.Checked = orig.Estoque;
                    _chkCons.Checked = orig.Consumo;
                    _chkProd.Checked = orig.Produtividade;
                    _chkCRec.Checked = orig.CReceber;
                    _chkCPag.Checked = orig.CPagar;
                    _chkFin.Checked = orig.Financeiro;
                    _chkFolha.Checked = orig.Folha;
                    _chkUtil.Checked = orig.Utilitario;
                }

                var flpBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
                var btnCancelar = AppTheme.CreateSecondaryButton("Cancelar", 95, 34);
                btnCancelar.Click += (s, e) => Close();
                var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 100, 34);
                btnSalvar.Click += (s, e) => Salvar();
                var btnTodos = AppTheme.CreateSecondaryButton("Marcar Todos", 110, 34);
                btnTodos.Click += (s, e) =>
                {
                    foreach (var c in new[] { _chkCad, _chkProp, _chkForm, _chkEst, _chkCons, _chkProd, _chkCRec, _chkCPag, _chkFin, _chkFolha, _chkUtil })
                        c.Checked = true;
                };
                flpBtn.Controls.AddRange(new Control[] { btnCancelar, btnSalvar, btnTodos });

                pnl.Controls.Add(grp);
                pnl.Controls.Add(tlpTop);
                pnl.Controls.Add(flpBtn);
                Controls.Add(pnl);
            }

            private void Salvar()
            {
                if (string.IsNullOrWhiteSpace(_txtDesc.Text))
                {
                    UiHelpers.ShowWarning("Informe a descrição do nível.");
                    return;
                }
                try
                {
                    var n = new NivelAcesso
                    {
                        CodNivel = _orig?.CodNivel ?? 0,
                        Descricao = _txtDesc.Text.Trim(),
                        Cadastro = _chkCad.Checked,
                        Proposta = _chkProp.Checked,
                        Formulacao = _chkForm.Checked,
                        Estoque = _chkEst.Checked,
                        Consumo = _chkCons.Checked,
                        Produtividade = _chkProd.Checked,
                        CReceber = _chkCRec.Checked,
                        CPagar = _chkCPag.Checked,
                        Financeiro = _chkFin.Checked,
                        Folha = _chkFolha.Checked,
                        Utilitario = _chkUtil.Checked
                    };
                    n.CodNivel = _repo.SalvarNivel(n);
                    Result = n;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar nível.", ex); }
            }
        }
    }
}
