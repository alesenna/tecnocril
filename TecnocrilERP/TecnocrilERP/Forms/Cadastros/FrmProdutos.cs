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
    public class FrmProdutos : BaseCrudForm
    {
        private readonly ProdutoRepository _repo = new ProdutoRepository();
        private List<Produto> _dados = new List<Produto>();

        public FrmProdutos() : base("Cadastro de Produtos", "Catálogo de tintas, revestimentos e produtos associados (cad_produtos + cad_produto_associados)") { }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodigoMat", HeaderText = "Cód.", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material / Produto", FillWeight = 34 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 16 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço (R$)", FillWeight = 12, DefaultCellStyle = { Format = "N2" } });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kg/m²", FillWeight = 10, DefaultCellStyle = { Format = "N4" } });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiaHomem", HeaderText = "Dia/Homem", FillWeight = 10, DefaultCellStyle = { Format = "N2" } });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ativo", HeaderText = "Ativo", FillWeight = 8 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar produtos.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmProdutoEdit(null, _dados))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Produto criado", $"{dlg.Result.CodigoMat} - {dlg.Result.Material}");
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Produto;
            if (sel == null) return;
            using (var dlg = new FrmProdutoEdit(sel, _dados))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Produto atualizado", $"{dlg.Result.CodigoMat} - {dlg.Result.Material}");
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Produto;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir o produto '{sel.Material}' (Cód. {sel.CodigoMat})?")) return;
            try
            {
                _repo.Excluir(sel.CodigoMat);
                AuditService.Registrar("Cadastros", "Produto excluído", $"{sel.CodigoMat} - {sel.Material}");
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir produto.", ex); }
        }

        private class FrmProdutoEdit : Form
        {
            private readonly ProdutoRepository _repo = new ProdutoRepository();
            private Produto _atual;
            private readonly List<Produto> _todosProdutos;

            private readonly TextBox _txtMaterial = new TextBox { MaxLength = 100 };
            private readonly TextBox _txtCodCor = new TextBox { MaxLength = 20 };
            private readonly TextBox _txtCor = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtCartela = new TextBox { MaxLength = 15 };
            private readonly NumericUpDown _numPreco = new NumericUpDown { DecimalPlaces = 2, Maximum = 9999999, Minimum = 0 };
            private readonly NumericUpDown _numKgrM2 = new NumericUpDown { DecimalPlaces = 4, Maximum = 999999, Minimum = 0 };
            private readonly NumericUpDown _numMetros = new NumericUpDown { DecimalPlaces = 4, Maximum = 999999, Minimum = 0 };
            private readonly NumericUpDown _numDiaHomem = new NumericUpDown { DecimalPlaces = 4, Maximum = 999999, Minimum = 0 };
            private readonly TextBox _txtBolTec = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtFaixa = new TextBox { MaxLength = 1 };
            private readonly NumericUpDown _numCodForm = new NumericUpDown { DecimalPlaces = 0, Maximum = 999999, Minimum = 0 };
            private readonly ComboBox _cboAtivo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            private readonly DataGridView _gridAssoc = new DataGridView { Dock = DockStyle.Fill };
            private readonly ComboBox _cboMatAssoc = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };
            private readonly NumericUpDown _numAssocKg = new NumericUpDown { DecimalPlaces = 4, Maximum = 99999, Minimum = 0, Width = 95 };

            public Produto Result { get; private set; }

            public FrmProdutoEdit(Produto orig, List<Produto> todosProdutos)
            {
                _atual = orig;
                _todosProdutos = todosProdutos;
                Text = orig == null ? "Novo Produto" : $"Editar Produto #{orig.CodigoMat} — {orig.Material}";
                Size = new Size(760, 520);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                _cboAtivo.Items.AddRange(new object[] { "SIM", "NAO" });
                _cboAtivo.SelectedIndex = 0;

                var tabs = new TabControl { Dock = DockStyle.Fill, Font = AppTheme.FontBody };

                // Aba 1: Dados do Produto
                var tabDados = new TabPage("Dados do Produto") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5 };
                for (int c = 0; c < 4; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                for (int r = 0; r < 5; r++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

                UiHelpers.AddField(tlp, 0, 0, "Descrição do Material / Produto *", _txtMaterial, 3);
                UiHelpers.AddField(tlp, 3, 0, "Ativo", _cboAtivo);
                UiHelpers.AddField(tlp, 0, 1, "Cód. Cor", _txtCodCor);
                UiHelpers.AddField(tlp, 1, 1, "Cor", _txtCor, 2);
                UiHelpers.AddField(tlp, 3, 1, "Cartela", _txtCartela);
                UiHelpers.AddField(tlp, 0, 2, "Preço Unitário (R$)", _numPreco);
                UiHelpers.AddField(tlp, 1, 2, "Rendimento (Kg/m²)", _numKgrM2);
                UiHelpers.AddField(tlp, 2, 2, "Metragem Base (m²)", _numMetros);
                UiHelpers.AddField(tlp, 3, 2, "Dia / Homem", _numDiaHomem);
                UiHelpers.AddField(tlp, 0, 3, "Boletim Técnico", _txtBolTec, 2);
                UiHelpers.AddField(tlp, 2, 3, "Faixa", _txtFaixa);
                UiHelpers.AddField(tlp, 3, 3, "Cód. Formulação", _numCodForm);
                tabDados.Controls.Add(tlp);

                // Aba 2: Produtos Associados (MATERIALJUNTO)
                var tabAssoc = new TabPage("Produtos Associados (Complementares)") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var pnlAdd = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, WrapContents = false };
                _cboMatAssoc.DataSource = new List<Produto>(todosProdutos);
                var btnAddAssoc = AppTheme.CreateButton("+ Vincular", AppTheme.Primary, 95, 30);
                btnAddAssoc.Click += (s, e) => AdicionarAssociado();
                var btnRemAssoc = AppTheme.CreateButton("Remover", AppTheme.Danger, 85, 30);
                btnRemAssoc.Click += (s, e) => RemoverAssociado();

                pnlAdd.Controls.Add(new Label { Text = "Material:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
                pnlAdd.Controls.Add(_cboMatAssoc);
                pnlAdd.Controls.Add(new Label { Text = "Kg/m²:", AutoSize = true, Margin = new Padding(8, 6, 4, 0) });
                pnlAdd.Controls.Add(_numAssocKg);
                pnlAdd.Controls.Add(btnAddAssoc);
                pnlAdd.Controls.Add(btnRemAssoc);

                UiHelpers.StyleGrid(_gridAssoc);
                _gridAssoc.AutoGenerateColumns = false;
                _gridAssoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 12 });
                _gridAssoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodMaterial", HeaderText = "Cód. Mat.", FillWeight = 14 });
                _gridAssoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NomeMaterialAssociado", HeaderText = "Produto Associado", FillWeight = 54 });
                _gridAssoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KgrM2", HeaderText = "Kg/m²", FillWeight = 20, DefaultCellStyle = { Format = "N4" } });

                tabAssoc.Controls.Add(_gridAssoc);
                tabAssoc.Controls.Add(pnlAdd);

                tabs.TabPages.Add(tabDados);
                tabs.TabPages.Add(tabAssoc);

                if (orig != null)
                {
                    _txtMaterial.Text = orig.Material;
                    _txtCodCor.Text = orig.CodCor;
                    _txtCor.Text = orig.Cor;
                    _txtCartela.Text = orig.Cartela;
                    _numPreco.Value = Math.Min(_numPreco.Maximum, Math.Max(0, orig.Preco));
                    _numKgrM2.Value = Math.Min(_numKgrM2.Maximum, Math.Max(0, orig.KgrM2));
                    _numMetros.Value = Math.Min(_numMetros.Maximum, Math.Max(0, orig.Metros));
                    _numDiaHomem.Value = Math.Min(_numDiaHomem.Maximum, Math.Max(0, orig.DiaHomem));
                    _txtBolTec.Text = orig.BolTecnico;
                    _txtFaixa.Text = orig.Faixa;
                    _numCodForm.Value = orig.CodFormulacao.HasValue ? Math.Max(0, orig.CodFormulacao.Value) : 0;
                    _cboAtivo.SelectedItem = string.Equals(orig.Ativo, "NAO", StringComparison.OrdinalIgnoreCase) ? "NAO" : "SIM";
                    CarregarAssociados();
                }

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(12, 6, 12, 6), FlowDirection = FlowDirection.RightToLeft };
                var btnCancelar = AppTheme.CreateSecondaryButton("Fechar", 95, 34);
                btnCancelar.Click += (s, e) => Close();
                var btnSalvar = AppTheme.CreateButton("Salvar", AppTheme.Success, 110, 34);
                btnSalvar.Click += (s, e) => Salvar(fechar: true);
                flp.Controls.AddRange(new Control[] { btnCancelar, btnSalvar });

                Controls.Add(tabs);
                Controls.Add(flp);
            }

            private void CarregarAssociados()
            {
                if (_atual == null || _atual.CodigoMat <= 0) return;
                UiHelpers.BindSortableGrid(_gridAssoc, _repo.ListarAssociados(_atual.CodigoMat));
            }

            private void AdicionarAssociado()
            {
                if (_atual == null || _atual.CodigoMat <= 0)
                {
                    if (!Salvar(fechar: false)) return;
                }
                var mat = _cboMatAssoc.SelectedItem as Produto;
                if (mat == null) return;
                try
                {
                    _repo.AdicionarAssociado(_atual.CodigoMat, mat.CodigoMat, _numAssocKg.Value);
                    CarregarAssociados();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao vincular produto associado.", ex); }
            }

            private void RemoverAssociado()
            {
                var sel = _gridAssoc.CurrentRow?.DataBoundItem as ProdutoAssociado;
                if (sel == null) return;
                try
                {
                    _repo.RemoverAssociado(sel.Codigo);
                    CarregarAssociados();
                }
                catch (Exception ex) { UiHelpers.ShowError("Erro ao remover associação.", ex); }
            }

            private bool Salvar(bool fechar)
            {
                if (string.IsNullOrWhiteSpace(_txtMaterial.Text))
                {
                    UiHelpers.ShowWarning("Informe a descrição do material/produto.");
                    return false;
                }
                try
                {
                    var p = new Produto
                    {
                        CodigoMat = _atual?.CodigoMat ?? 0,
                        Material = _txtMaterial.Text.Trim(),
                        CodCor = _txtCodCor.Text.Trim(),
                        Cor = _txtCor.Text.Trim(),
                        Cartela = _txtCartela.Text.Trim(),
                        Preco = _numPreco.Value,
                        KgrM2 = _numKgrM2.Value,
                        Metros = _numMetros.Value,
                        DiaHomem = _numDiaHomem.Value,
                        BolTecnico = _txtBolTec.Text.Trim(),
                        Faixa = _txtFaixa.Text.Trim(),
                        CodFormulacao = _numCodForm.Value > 0 ? (int)_numCodForm.Value : (int?)null,
                        Ativo = _cboAtivo.SelectedItem?.ToString() ?? "SIM"
                    };
                    p.CodigoMat = _repo.Salvar(p);
                    _atual = p;
                    Result = p;
                    if (fechar)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    UiHelpers.ShowError("Erro ao salvar produto.", ex);
                    return false;
                }
            }
        }
    }
}
