using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Cadastros
{
    public class FrmCargosSetores : Form
    {
        private readonly FuncionarioRepository _repo = new FuncionarioRepository();
        private readonly DataGridView _gridFuncoes = new DataGridView { Dock = DockStyle.Fill };
        private readonly DataGridView _gridSetores = new DataGridView { Dock = DockStyle.Fill };

        public FrmCargosSetores()
        {
            Text = "Cargos / Funções e Setores";
            BackColor = AppTheme.PageBg;
            Font = AppTheme.FontBody;

            var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(root);

            var lblTit = new Label { Text = "Cargos / Funções e Setores", Font = AppTheme.FontTitle, ForeColor = AppTheme.TextPrimary, Dock = DockStyle.Top, Height = 36 };
            var tabs = new TabControl { Dock = DockStyle.Fill, Font = AppTheme.FontBody };

            // Aba Funcoes
            var tabFunc = new TabPage("Cargos / Funções (rh_funcoes)") { Padding = new Padding(10), BackColor = AppTheme.CardBg };
            var flpF = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnNF = AppTheme.CreateButton("+ Novo Cargo", AppTheme.Success, 120, 32);
            var btnEF = AppTheme.CreateButton("Editar", AppTheme.Warning, 85, 32);
            var btnXF = AppTheme.CreateButton("Excluir", AppTheme.Danger, 85, 32);
            btnNF.Click += (s, e) => EditarFuncao(null);
            btnEF.Click += (s, e) => { if (_gridFuncoes.CurrentRow?.DataBoundItem is FuncaoCargo fc) EditarFuncao(fc); };
            btnXF.Click += (s, e) => ExcluirFuncao();
            flpF.Controls.AddRange(new Control[] { btnNF, btnEF, btnXF });

            UiHelpers.StyleGrid(_gridFuncoes);
            _gridFuncoes.AutoGenerateColumns = false;
            _gridFuncoes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodFuncao", HeaderText = "Cód.", FillWeight = 10 });
            _gridFuncoes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodigoFuncao", HeaderText = "Sigla", FillWeight = 14 });
            _gridFuncoes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Cargo / Função", FillWeight = 42 });
            _gridFuncoes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ValorHora", HeaderText = "Valor/Hora (R$)", FillWeight = 16, DefaultCellStyle = { Format = "N2" } });
            _gridFuncoes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Observações", FillWeight = 28 });
            _gridFuncoes.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && _gridFuncoes.CurrentRow?.DataBoundItem is FuncaoCargo fc) EditarFuncao(fc); };
            tabFunc.Controls.Add(_gridFuncoes);
            tabFunc.Controls.Add(flpF);

            // Aba Setores
            var tabSet = new TabPage("Setores (rh_setores)") { Padding = new Padding(10), BackColor = AppTheme.CardBg };
            var flpS = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnNS = AppTheme.CreateButton("+ Novo Setor", AppTheme.Success, 120, 32);
            var btnES = AppTheme.CreateButton("Editar", AppTheme.Warning, 85, 32);
            var btnXS = AppTheme.CreateButton("Excluir", AppTheme.Danger, 85, 32);
            btnNS.Click += (s, e) => EditarSetor(null);
            btnES.Click += (s, e) => { if (_gridSetores.CurrentRow?.DataBoundItem is SetorEmpresa se) EditarSetor(se); };
            btnXS.Click += (s, e) => ExcluirSetor();
            flpS.Controls.AddRange(new Control[] { btnNS, btnES, btnXS });

            UiHelpers.StyleGrid(_gridSetores);
            _gridSetores.AutoGenerateColumns = false;
            _gridSetores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodSetor", HeaderText = "Cód.", FillWeight = 12 });
            _gridSetores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodigoSetor", HeaderText = "Sigla", FillWeight = 16 });
            _gridSetores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição do Setor", FillWeight = 42 });
            _gridSetores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Observações", FillWeight = 30 });
            _gridSetores.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && _gridSetores.CurrentRow?.DataBoundItem is SetorEmpresa se) EditarSetor(se); };
            tabSet.Controls.Add(_gridSetores);
            tabSet.Controls.Add(flpS);

            tabs.TabPages.Add(tabFunc);
            tabs.TabPages.Add(tabSet);
            root.Controls.Add(tabs);
            root.Controls.Add(lblTit);

            Load += (s, e) => CarregarTudo();
        }

        private void CarregarTudo()
        {
            try
            {
                UiHelpers.BindSortableGrid(_gridFuncoes, _repo.ListarFuncoes());
                UiHelpers.BindSortableGrid(_gridSetores, _repo.ListarSetores());
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao carregar cargos e setores.", ex); }
        }

        private void EditarFuncao(FuncaoCargo orig)
        {
            using (var dlg = new Form
            {
                Text = orig == null ? "Novo Cargo / Função" : "Editar Cargo / Função",
                Size = new Size(440, 310),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = AppTheme.CardBg
            })
            {
                var txtSigla = new TextBox { MaxLength = 10, Text = orig?.CodigoFuncao ?? "" };
                var txtDesc = new TextBox { MaxLength = 50, Text = orig?.Descricao ?? "" };
                var numVh = new NumericUpDown { DecimalPlaces = 2, Maximum = 99999, Value = orig != null ? Math.Max(0, orig.ValorHora) : 0 };
                var txtObs = new TextBox { Multiline = true, Height = 60, Text = orig?.Obs ?? "" };

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                UiHelpers.AddField(tlp, 0, 0, "Código / Sigla", txtSigla);
                UiHelpers.AddField(tlp, 1, 0, "Valor/Hora Base (R$)", numVh);
                UiHelpers.AddField(tlp, 0, 1, "Descrição do Cargo *", txtDesc, 2);
                UiHelpers.AddField(tlp, 0, 2, "Observações", txtObs, 2);

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft };
                var btnCanc = AppTheme.CreateSecondaryButton("Cancelar", 90, 32);
                btnCanc.Click += (s, e) => dlg.Close();
                var btnSalv = AppTheme.CreateButton("Salvar", AppTheme.Success, 95, 32);
                btnSalv.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtDesc.Text)) { UiHelpers.ShowWarning("Informe a descrição."); return; }
                    try
                    {
                        _repo.SalvarFuncao(new FuncaoCargo
                        {
                            CodFuncao = orig?.CodFuncao ?? 0,
                            CodigoFuncao = txtSigla.Text.Trim(),
                            Descricao = txtDesc.Text.Trim(),
                            ValorHora = numVh.Value,
                            Obs = txtObs.Text.Trim()
                        });
                        AuditService.Registrar("Cadastros", "Cargo salvo", txtDesc.Text.Trim());
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar cargo.", ex); }
                };
                flp.Controls.AddRange(new Control[] { btnCanc, btnSalv });
                pnl.Controls.Add(tlp);
                pnl.Controls.Add(flp);
                dlg.Controls.Add(pnl);

                if (dlg.ShowDialog(this) == DialogResult.OK) CarregarTudo();
            }
        }

        private void ExcluirFuncao()
        {
            if (!(_gridFuncoes.CurrentRow?.DataBoundItem is FuncaoCargo fc)) return;
            if (!UiHelpers.Confirm($"Excluir o cargo '{fc.Descricao}'?")) return;
            try
            {
                _repo.ExcluirFuncao(fc.CodFuncao);
                AuditService.Registrar("Cadastros", "Cargo excluído", fc.Descricao);
                CarregarTudo();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir cargo.", ex); }
        }

        private void EditarSetor(SetorEmpresa orig)
        {
            using (var dlg = new Form
            {
                Text = orig == null ? "Novo Setor" : "Editar Setor",
                Size = new Size(440, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = AppTheme.CardBg
            })
            {
                var txtSigla = new TextBox { MaxLength = 10, Text = orig?.CodigoSetor ?? "" };
                var txtDesc = new TextBox { MaxLength = 50, Text = orig?.Descricao ?? "" };
                var txtObs = new TextBox { Multiline = true, Height = 60, Text = orig?.Obs ?? "" };

                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14) };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));

                UiHelpers.AddField(tlp, 0, 0, "Sigla", txtSigla);
                UiHelpers.AddField(tlp, 1, 0, "Descrição do Setor *", txtDesc);
                UiHelpers.AddField(tlp, 0, 1, "Observações", txtObs, 2);

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft };
                var btnCanc = AppTheme.CreateSecondaryButton("Cancelar", 90, 32);
                btnCanc.Click += (s, e) => dlg.Close();
                var btnSalv = AppTheme.CreateButton("Salvar", AppTheme.Success, 95, 32);
                btnSalv.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtDesc.Text)) { UiHelpers.ShowWarning("Informe a descrição."); return; }
                    try
                    {
                        _repo.SalvarSetor(new SetorEmpresa
                        {
                            CodSetor = orig?.CodSetor ?? 0,
                            CodigoSetor = txtSigla.Text.Trim(),
                            Descricao = txtDesc.Text.Trim(),
                            Obs = txtObs.Text.Trim()
                        });
                        AuditService.Registrar("Cadastros", "Setor salvo", txtDesc.Text.Trim());
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex) { UiHelpers.ShowError("Erro ao salvar setor.", ex); }
                };
                flp.Controls.AddRange(new Control[] { btnCanc, btnSalv });
                pnl.Controls.Add(tlp);
                pnl.Controls.Add(flp);
                dlg.Controls.Add(pnl);

                if (dlg.ShowDialog(this) == DialogResult.OK) CarregarTudo();
            }
        }

        private void ExcluirSetor()
        {
            if (!(_gridSetores.CurrentRow?.DataBoundItem is SetorEmpresa se)) return;
            if (!UiHelpers.Confirm($"Excluir o setor '{se.Descricao}'?")) return;
            try
            {
                _repo.ExcluirSetor(se.CodSetor);
                AuditService.Registrar("Cadastros", "Setor excluído", se.Descricao);
                CarregarTudo();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir setor.", ex); }
        }
    }
}
