using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;
using TecnocrilERP.Services;
using TecnocrilERP.UI;

namespace TecnocrilERP.Forms.Cadastros
{
    public class FrmFuncionarios : BaseCrudForm
    {
        private readonly FuncionarioRepository _repo = new FuncionarioRepository();
        private readonly CheckBox _chkAtivos;
        private List<Funcionario> _dados = new List<Funcionario>();

        public FrmFuncionarios() : base("Cadastro de Funcionários", "Dados pessoais, contrato/folha, dependentes, especialidades e ocorrências")
        {
            _chkAtivos = new CheckBox { Text = "Somente Ativos", AutoSize = true, Checked = false, Margin = new Padding(6, 4, 0, 0) };
            _chkAtivos.CheckedChanged += (s, e) => CarregarDados();
            PnlFiltrosExtras.Controls.Add(_chkAtivos);
        }

        protected override void ConfigurarColunas()
        {
            Grid.AutoGenerateColumns = false;
            Grid.Columns.Clear();
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodFunc", HeaderText = "Cód.", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Chapa", HeaderText = "Chapa", FillWeight = 8 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", FillWeight = 30 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Funcao", HeaderText = "Cargo / Função", FillWeight = 18 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Setor", HeaderText = "Setor", FillWeight = 14 });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SalHora", HeaderText = "Sal./Hora", FillWeight = 10, DefaultCellStyle = { Format = "N2" } });
            Grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ativo", HeaderText = "Situação", FillWeight = 12 });
        }

        protected override void CarregarDados()
        {
            try
            {
                _dados = _repo.Listar(TxtPesquisa.Text, _chkAtivos.Checked);
                UiHelpers.BindSortableGrid(Grid, _dados);
                AtualizarContador(_dados.Count);
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao listar funcionários.", ex); }
        }

        protected override void OnNovo()
        {
            using (var dlg = new FrmFuncionarioEdit(null, _repo.ListarFuncoes(), _repo.ListarSetores()))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Funcionário criado", dlg.Result.Nome);
                    CarregarDados();
                }
        }

        protected override void OnEditar()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Funcionario;
            if (sel == null) return;
            using (var dlg = new FrmFuncionarioEdit(sel, _repo.ListarFuncoes(), _repo.ListarSetores()))
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    AuditService.Registrar("Cadastros", "Funcionário atualizado", dlg.Result.Nome);
                    CarregarDados();
                }
        }

        protected override void OnExcluir()
        {
            var sel = Grid.CurrentRow?.DataBoundItem as Funcionario;
            if (sel == null) return;
            if (!UiHelpers.Confirm($"Confirma excluir o funcionário '{sel.Nome}' (Cód. {sel.CodFunc})?")) return;
            try
            {
                _repo.Excluir(sel.CodFunc);
                AuditService.Registrar("Cadastros", "Funcionário excluído", sel.Nome);
                CarregarDados();
            }
            catch (Exception ex) { UiHelpers.ShowError("Erro ao excluir funcionário.", ex); }
        }

        private class FrmFuncionarioEdit : Form
        {
            private readonly FuncionarioRepository _repo = new FuncionarioRepository();
            private readonly ErrorProvider _ep = new ErrorProvider();
            private Funcionario _atual;

            // Pessoais & Endereco
            private readonly TextBox _txtNome = new TextBox { MaxLength = 80 };
            private readonly TextBox _txtChapa = new TextBox { MaxLength = 5 };
            private readonly TextBox _txtCpf = new TextBox { MaxLength = 14 };
            private readonly TextBox _txtRg = new TextBox { MaxLength = 15 };
            private readonly TextBox _txtOrgao = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtUfEm = new TextBox { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            private readonly DateTimePicker _dtpNasc = UiHelpers.CreateOptionalDatePicker();
            private readonly TextBox _txtCep = new TextBox { MaxLength = 9 };
            private readonly TextBox _txtEnd = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtNum = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtComp = new TextBox { MaxLength = 15 };
            private readonly TextBox _txtBairro = new TextBox { MaxLength = 50 };
            private readonly TextBox _txtCidade = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtUf = new TextBox { MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            private readonly TextBox _txtTel = new TextBox { MaxLength = 15 };
            private readonly TextBox _txtCel = new TextBox { MaxLength = 15 };
            private readonly TextBox _txtEmail = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtFilhoDe = new TextBox { MaxLength = 200 };
            private readonly TextBox _txtNac = new TextBox { MaxLength = 200 };
            private readonly TextBox _txtEsc = new TextBox { MaxLength = 200 };

            // Profissional / Folha
            private readonly ComboBox _cboFuncao = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
            private readonly ComboBox _cboSetor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
            private readonly TextBox _txtTipoFunc = new TextBox { MaxLength = 30 };
            private readonly TextBox _txtAtivo = new TextBox { MaxLength = 20, Text = "ATIVO" };
            private readonly DateTimePicker _dtpAdm = UiHelpers.CreateOptionalDatePicker(DateTime.Today);
            private readonly DateTimePicker _dtpDem = UiHelpers.CreateOptionalDatePicker();
            private readonly NumericUpDown _numSalHora = new NumericUpDown { DecimalPlaces = 2, Maximum = 99999 };
            private readonly NumericUpDown _numSalFam = new NumericUpDown { DecimalPlaces = 0, Maximum = 20 };
            private readonly TextBox _txtCtps = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtSerieCtps = new TextBox { MaxLength = 10 };
            private readonly TextBox _txtPis = new TextBox { MaxLength = 15 };
            private readonly CheckBox _chkVt = new CheckBox { Text = "Optante Vale-Transporte" };
            private readonly CheckBox _chkSind = new CheckBox { Text = "Filiado ao Sindicato" };
            private readonly NumericUpDown _numValSind = new NumericUpDown { DecimalPlaces = 2, Maximum = 99999 };
            private readonly TextBox _txtConta1 = new TextBox { MaxLength = 200 };
            private readonly TextBox _txtConta2 = new TextBox { MaxLength = 200 };
            private readonly TextBox _txtObs = new TextBox { MaxLength = 240 };

            // Abas secundarias
            private readonly DataGridView _gridDep = new DataGridView { Dock = DockStyle.Fill };
            private readonly DataGridView _gridEsp = new DataGridView { Dock = DockStyle.Fill };
            private readonly DataGridView _gridOco = new DataGridView { Dock = DockStyle.Fill };

            public Funcionario Result { get; private set; }

            public FrmFuncionarioEdit(Funcionario orig, List<FuncaoCargo> funcoes, List<SetorEmpresa> setores)
            {
                _atual = orig;
                Text = orig == null ? "Novo Funcionário" : $"Editar Funcionário #{orig.CodFunc} — {orig.Nome}";
                Size = new Size(900, 620);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = AppTheme.CardBg;

                foreach (var f in funcoes) _cboFuncao.Items.Add(f.Descricao);
                foreach (var s in setores) _cboSetor.Items.Add(s.Descricao);

                var tabs = new TabControl { Dock = DockStyle.Fill, Font = AppTheme.FontBody };
                tabs.TabPages.Add(CriarAbaPessoal());
                tabs.TabPages.Add(CriarAbaProfissional());
                tabs.TabPages.Add(CriarAbaDependentes());
                tabs.TabPages.Add(CriarAbaEspecialidades());
                tabs.TabPages.Add(CriarAbaOcorrencias());

                if (orig != null)
                {
                    PreencherCampos(orig);
                    CarregarSubTabelas();
                }

                var flp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(12, 6, 12, 6), FlowDirection = FlowDirection.RightToLeft };
                var btnCanc = AppTheme.CreateSecondaryButton("Fechar", 95, 34);
                btnCanc.Click += (s, e) => Close();
                var btnSalv = AppTheme.CreateButton("Salvar", AppTheme.Success, 110, 34);
                btnSalv.Click += (s, e) => Salvar(fechar: true);
                flp.Controls.AddRange(new Control[] { btnCanc, btnSalv });

                Controls.Add(tabs);
                Controls.Add(flp);
            }

            private TabPage CriarAbaPessoal()
            {
                var tab = new TabPage("Dados Pessoais & Endereço") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 8 };
                for (int c = 0; c < 4; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                for (int r = 0; r < 8; r++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

                _ep.ContainerControl = this;
                UiHelpers.AplicarMascaraCpf(_txtCpf, _ep);
                UiHelpers.AplicarMascaraCep(_txtCep);
                _txtCep.Leave += async (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(_txtEnd.Text))
                        await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtEnd, _txtBairro, _txtCidade, _txtUf, _txtNum, silenciosoSeVazio: true);
                };

                var pnlCep = new Panel { Dock = DockStyle.Top, Height = 26 };
                var btnCep = AppTheme.CreateButton("Buscar", AppTheme.Primary, 64, 24);
                btnCep.Dock = DockStyle.Right;
                btnCep.Click += async (s, e) => await UiHelpers.BuscarCepApiAsync(this, _txtCep, _txtEnd, _txtBairro, _txtCidade, _txtUf, _txtNum);
                _txtCep.Dock = DockStyle.Fill;
                pnlCep.Controls.Add(_txtCep);
                pnlCep.Controls.Add(btnCep);

                UiHelpers.AddField(tlp, 0, 0, "Nome Completo *", _txtNome, 3);
                UiHelpers.AddField(tlp, 3, 0, "Chapa", _txtChapa);
                UiHelpers.AddField(tlp, 0, 1, "CPF", _txtCpf);
                UiHelpers.AddField(tlp, 1, 1, "RG", _txtRg);
                UiHelpers.AddField(tlp, 2, 1, "Órgão Emissor", _txtOrgao);
                UiHelpers.AddField(tlp, 3, 1, "Data Nascimento", _dtpNasc);
                UiHelpers.AddField(tlp, 0, 2, "CEP (API Correios)", pnlCep);
                UiHelpers.AddField(tlp, 1, 2, "Endereço Residencial", _txtEnd, 2);
                UiHelpers.AddField(tlp, 3, 2, "Número", _txtNum);
                UiHelpers.AddField(tlp, 0, 3, "Complemento", _txtComp);
                UiHelpers.AddField(tlp, 1, 3, "Bairro", _txtBairro);
                UiHelpers.AddField(tlp, 2, 3, "Cidade", _txtCidade);
                UiHelpers.AddField(tlp, 3, 3, "UF", _txtUf);
                UiHelpers.AddField(tlp, 0, 4, "Telefone", _txtTel);
                UiHelpers.AddField(tlp, 1, 4, "Celular", _txtCel);
                UiHelpers.AddField(tlp, 2, 4, "E-mail", _txtEmail, 2);
                UiHelpers.AddField(tlp, 0, 5, "Filiação (Filho de)", _txtFilhoDe, 2);
                UiHelpers.AddField(tlp, 2, 5, "Nacionalidade", _txtNac);
                UiHelpers.AddField(tlp, 3, 5, "UF Emissor RG", _txtUfEm);
                UiHelpers.AddField(tlp, 0, 6, "Grau de Escolaridade", _txtEsc, 4);

                tab.Controls.Add(tlp);
                return tab;
            }

            private TabPage CriarAbaProfissional()
            {
                var tab = new TabPage("Profissional & Folha") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 8 };
                for (int c = 0; c < 4; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                for (int r = 0; r < 8; r++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

                UiHelpers.AddField(tlp, 0, 0, "Cargo / Função", _cboFuncao, 2);
                UiHelpers.AddField(tlp, 2, 0, "Setor", _cboSetor);
                UiHelpers.AddField(tlp, 3, 0, "Situação (Ativo/Inativo)", _txtAtivo);
                UiHelpers.AddField(tlp, 0, 1, "Data Admissão", _dtpAdm);
                UiHelpers.AddField(tlp, 1, 1, "Data Demissão", _dtpDem);
                UiHelpers.AddField(tlp, 2, 1, "Salário / Hora (R$)", _numSalHora);
                UiHelpers.AddField(tlp, 3, 1, "Filhos Sal. Família", _numSalFam);
                UiHelpers.AddField(tlp, 0, 2, "CTPS", _txtCtps);
                UiHelpers.AddField(tlp, 1, 2, "Série CTPS", _txtSerieCtps);
                UiHelpers.AddField(tlp, 2, 2, "PIS", _txtPis);
                UiHelpers.AddField(tlp, 3, 2, "Tipo Funcionário", _txtTipoFunc);
                UiHelpers.AddField(tlp, 0, 3, "Vale-Transporte", _chkVt);
                UiHelpers.AddField(tlp, 1, 3, "Sindicato", _chkSind);
                UiHelpers.AddField(tlp, 2, 3, "Valor Sindicato (R$)", _numValSind, 2);
                UiHelpers.AddField(tlp, 0, 4, "Conta Bancária 01", _txtConta1, 2);
                UiHelpers.AddField(tlp, 2, 4, "Conta Bancária 02", _txtConta2, 2);
                UiHelpers.AddField(tlp, 0, 5, "Observações Gerais", _txtObs, 4);

                tab.Controls.Add(tlp);
                return tab;
            }

            private TabPage CriarAbaDependentes()
            {
                var tab = new TabPage("Dependentes") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var flp = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
                var txtNome = new TextBox { Width = 260 };
                var dtpNasc = UiHelpers.CreateOptionalDatePicker();
                dtpNasc.Width = 115;
                var cboSexo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
                cboSexo.Items.AddRange(new object[] { "Masculino", "Feminino" });
                cboSexo.SelectedIndex = 0;

                var btnAdd = AppTheme.CreateButton("+ Incluir", AppTheme.Primary, 88, 30);
                btnAdd.Click += (s, e) =>
                {
                    if (!GarantirSalvo()) return;
                    if (string.IsNullOrWhiteSpace(txtNome.Text)) return;
                    _repo.AdicionarDependente(new FuncionarioDependente
                    {
                        CodFunc = _atual.CodFunc,
                        Nome = txtNome.Text.Trim(),
                        DataNasc = UiHelpers.GetOptionalDate(dtpNasc),
                        Sexo = cboSexo.SelectedItem?.ToString() ?? ""
                    });
                    txtNome.Clear();
                    CarregarSubTabelas();
                };
                var btnRem = AppTheme.CreateButton("Remover", AppTheme.Danger, 85, 30);
                btnRem.Click += (s, e) =>
                {
                    if (!(_gridDep.CurrentRow?.DataBoundItem is FuncionarioDependente d)) return;
                    _repo.RemoverDependente(d.CodDependente);
                    CarregarSubTabelas();
                };

                flp.Controls.AddRange(new Control[] { new Label { Text = "Nome:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) }, txtNome, dtpNasc, cboSexo, btnAdd, btnRem });
                UiHelpers.StyleGrid(_gridDep);
                _gridDep.AutoGenerateColumns = false;
                _gridDep.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome do Dependente", FillWeight = 55 });
                _gridDep.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DataNasc", HeaderText = "Nascimento", FillWeight = 22, DefaultCellStyle = { Format = "dd/MM/yyyy" } });
                _gridDep.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Sexo", HeaderText = "Sexo", FillWeight = 23 });
                tab.Controls.Add(_gridDep);
                tab.Controls.Add(flp);
                return tab;
            }

            private TabPage CriarAbaEspecialidades()
            {
                var tab = new TabPage("Especialidades") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var flp = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
                var txtDesc = new TextBox { Width = 420 };
                var btnAdd = AppTheme.CreateButton("+ Incluir", AppTheme.Primary, 88, 30);
                btnAdd.Click += (s, e) =>
                {
                    if (!GarantirSalvo()) return;
                    if (string.IsNullOrWhiteSpace(txtDesc.Text)) return;
                    _repo.AdicionarEspecialidade(_atual.CodFunc, txtDesc.Text.Trim());
                    txtDesc.Clear();
                    CarregarSubTabelas();
                };
                var btnRem = AppTheme.CreateButton("Remover", AppTheme.Danger, 85, 30);
                btnRem.Click += (s, e) =>
                {
                    if (!(_gridEsp.CurrentRow?.DataBoundItem is FuncionarioEspecialidade esp)) return;
                    _repo.RemoverEspecialidade(esp.Codigo);
                    CarregarSubTabelas();
                };
                flp.Controls.AddRange(new Control[] { new Label { Text = "Especialidade:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) }, txtDesc, btnAdd, btnRem });
                UiHelpers.StyleGrid(_gridEsp);
                _gridEsp.AutoGenerateColumns = false;
                _gridEsp.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 15 });
                _gridEsp.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Especialidade", FillWeight = 85 });
                tab.Controls.Add(_gridEsp);
                tab.Controls.Add(flp);
                return tab;
            }

            private TabPage CriarAbaOcorrencias()
            {
                var tab = new TabPage("Ocorrências") { Padding = new Padding(12), BackColor = AppTheme.CardBg };
                var flp = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
                var dtp = UiHelpers.CreateOptionalDatePicker(DateTime.Today);
                dtp.Width = 115;
                var txtTipo = new TextBox { Width = 130, Text = "ADVERTENCIA" };
                var txtDesc = new TextBox { Width = 280 };
                var btnAdd = AppTheme.CreateButton("+ Incluir", AppTheme.Primary, 88, 30);
                btnAdd.Click += (s, e) =>
                {
                    if (!GarantirSalvo()) return;
                    if (string.IsNullOrWhiteSpace(txtDesc.Text)) return;
                    _repo.AdicionarOcorrencia(new FuncionarioOcorrencia
                    {
                        CodFunc = _atual.CodFunc,
                        Data = UiHelpers.GetOptionalDate(dtp) ?? DateTime.Today,
                        Tipo = txtTipo.Text.Trim(),
                        Descricao = txtDesc.Text.Trim()
                    });
                    txtDesc.Clear();
                    CarregarSubTabelas();
                };
                var btnRem = AppTheme.CreateButton("Remover", AppTheme.Danger, 85, 30);
                btnRem.Click += (s, e) =>
                {
                    if (!(_gridOco.CurrentRow?.DataBoundItem is FuncionarioOcorrencia oc)) return;
                    _repo.RemoverOcorrencia(oc.Codigo);
                    CarregarSubTabelas();
                };
                flp.Controls.AddRange(new Control[] { dtp, txtTipo, txtDesc, btnAdd, btnRem });
                UiHelpers.StyleGrid(_gridOco);
                _gridOco.AutoGenerateColumns = false;
                _gridOco.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 18, DefaultCellStyle = { Format = "dd/MM/yyyy" } });
                _gridOco.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo", FillWeight = 22 });
                _gridOco.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 60 });
                tab.Controls.Add(_gridOco);
                tab.Controls.Add(flp);
                return tab;
            }

            private void PreencherCampos(Funcionario f)
            {
                _txtNome.Text = f.Nome;
                _txtChapa.Text = f.Chapa;
                _txtCpf.Text = f.Cpf;
                _txtRg.Text = f.Rg;
                _txtOrgao.Text = f.OrgaoEmissor;
                _txtUfEm.Text = f.UfEmissor;
                UiHelpers.SetOptionalDate(_dtpNasc, f.DataNascimento);
                _txtCep.Text = f.Cep;
                _txtEnd.Text = f.EndResid;
                _txtNum.Text = f.Numero;
                _txtComp.Text = f.Comp;
                _txtBairro.Text = f.Bairro;
                _txtCidade.Text = f.Cidade;
                _txtUf.Text = f.Uf;
                _txtTel.Text = f.Tel;
                _txtCel.Text = f.Celular;
                _txtEmail.Text = f.Email;
                _txtFilhoDe.Text = f.FilhoDe;
                _txtNac.Text = f.Nacionalidade;
                _txtEsc.Text = f.GrauEscolaridade;

                _cboFuncao.Text = f.Funcao;
                _cboSetor.Text = f.Setor;
                _txtTipoFunc.Text = f.TipoFunc;
                _txtAtivo.Text = f.Ativo;
                UiHelpers.SetOptionalDate(_dtpAdm, f.DataAdmissao);
                UiHelpers.SetOptionalDate(_dtpDem, f.DataDemissao);
                _numSalHora.Value = Math.Min(_numSalHora.Maximum, Math.Max(0, f.SalHora));
                _numSalFam.Value = Math.Min(_numSalFam.Maximum, Math.Max(0, f.SalFamilia));
                _txtCtps.Text = f.NumCtps;
                _txtSerieCtps.Text = f.SerieCtps;
                _txtPis.Text = f.NumPis;
                _chkVt.Checked = string.Equals(f.ValeTransporte, "S", StringComparison.OrdinalIgnoreCase);
                _chkSind.Checked = string.Equals(f.FiliadoSindicato, "S", StringComparison.OrdinalIgnoreCase);
                _numValSind.Value = Math.Min(_numValSind.Maximum, Math.Max(0, f.ValorSindicato));
                _txtConta1.Text = f.Conta01;
                _txtConta2.Text = f.Conta02;
                _txtObs.Text = f.ObsFunc;
            }

            private void CarregarSubTabelas()
            {
                if (_atual == null || _atual.CodFunc <= 0) return;
                UiHelpers.BindSortableGrid(_gridDep, _repo.ListarDependentes(_atual.CodFunc));
                UiHelpers.BindSortableGrid(_gridEsp, _repo.ListarEspecialidades(_atual.CodFunc));
                UiHelpers.BindSortableGrid(_gridOco, _repo.ListarOcorrencias(_atual.CodFunc));
            }

            private bool GarantirSalvo()
            {
                if (_atual != null && _atual.CodFunc > 0) return true;
                return Salvar(fechar: false);
            }

            private bool Salvar(bool fechar)
            {
                if (string.IsNullOrWhiteSpace(_txtNome.Text))
                {
                    UiHelpers.ShowWarning("Informe o nome do funcionário.");
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(_txtCpf.Text) && !DocumentoValidator.ValidarCpf(_txtCpf.Text) &&
                    !UiHelpers.Confirm("O CPF informado parece inválido. Deseja salvar mesmo assim?"))
                    return false;

                try
                {
                    var f = new Funcionario
                    {
                        CodFunc = _atual?.CodFunc ?? 0,
                        Nome = _txtNome.Text.Trim(),
                        Chapa = _txtChapa.Text.Trim(),
                        Cpf = _txtCpf.Text.Trim(),
                        Rg = _txtRg.Text.Trim(),
                        OrgaoEmissor = _txtOrgao.Text.Trim(),
                        UfEmissor = _txtUfEm.Text.Trim(),
                        DataNascimento = UiHelpers.GetOptionalDate(_dtpNasc),
                        Cep = _txtCep.Text.Trim(),
                        EndResid = _txtEnd.Text.Trim(),
                        Numero = _txtNum.Text.Trim(),
                        Comp = _txtComp.Text.Trim(),
                        Bairro = _txtBairro.Text.Trim(),
                        Cidade = _txtCidade.Text.Trim(),
                        Uf = _txtUf.Text.Trim().ToUpperInvariant(),
                        Tel = _txtTel.Text.Trim(),
                        Celular = _txtCel.Text.Trim(),
                        Email = _txtEmail.Text.Trim(),
                        FilhoDe = _txtFilhoDe.Text.Trim(),
                        Nacionalidade = _txtNac.Text.Trim(),
                        GrauEscolaridade = _txtEsc.Text.Trim(),
                        Funcao = _cboFuncao.Text.Trim(),
                        Setor = _cboSetor.Text.Trim(),
                        TipoFunc = _txtTipoFunc.Text.Trim(),
                        Ativo = _txtAtivo.Text.Trim(),
                        DataAdmissao = UiHelpers.GetOptionalDate(_dtpAdm),
                        DataDemissao = UiHelpers.GetOptionalDate(_dtpDem),
                        SalHora = _numSalHora.Value,
                        SalFamilia = (int)_numSalFam.Value,
                        NumCtps = _txtCtps.Text.Trim(),
                        SerieCtps = _txtSerieCtps.Text.Trim(),
                        NumPis = _txtPis.Text.Trim(),
                        ValeTransporte = _chkVt.Checked ? "S" : "N",
                        FiliadoSindicato = _chkSind.Checked ? "S" : "N",
                        ValorSindicato = _numValSind.Value,
                        Conta01 = _txtConta1.Text.Trim(),
                        Conta02 = _txtConta2.Text.Trim(),
                        ObsFunc = _txtObs.Text.Trim()
                    };
                    f.CodFunc = _repo.Salvar(f);
                    _atual = f;
                    Result = f;
                    if (fechar)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    UiHelpers.ShowError("Erro ao salvar funcionário.", ex);
                    return false;
                }
            }
        }
    }
}
