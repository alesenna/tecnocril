using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Cadastros
{
    partial class FrmFuncionarios
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;
        private TextBox txtPesquisa;
        private CheckBox chkSomenteAtivos;
        private Button btnPesquisar;
        private Label lblTotal;
        private DataGridView dgvDados;
        private TabControl tabDados;
        private TabPage tabPessoal, tabProfissional, tabDependentes, tabEspecialidades, tabOcorrencias;

        // Tab 1 - Pessoal / Endereco
        private TextBox txtCodigo, txtChapa, txtNome, txtCpf, txtRg, txtOrgao, txtUfEmissor;
        private DateTimePicker dtpEmissao, dtpNascimento;
        private TextBox txtTel, txtCelular, txtEmail;
        private TextBox txtCep, txtTipoLog, txtEndResid, txtNumero, txtComp, txtBairro, txtCidade, txtUf;
        private Button btnBuscarCep;
        private TextBox txtFilhoDe, txtNacionalidade, txtEscolaridade;

        // Tab 2 - Profissional / Folha
        private DateTimePicker dtpAdmissao, dtpDemissao;
        private ComboBox cmbFuncao, cmbSetor, cmbAtivo;
        private TextBox txtAtividade, txtTipoFunc, txtStatus, txtPosicao, txtCtps, txtSerieCtps, txtPis, txtHoras, txtConta01, txtConta02, txtObs;
        private NumericUpDown numSalHora, numSalFamilia, numComissao, numValorSindicato;
        private CheckBox chkComissionado, chkValeTransporte, chkSindicato;

        // Tab 3 - Dependentes
        private TextBox txtDepNome;
        private DateTimePicker dtpDepNasc;
        private ComboBox cmbDepSexo;
        private Button btnAddDep, btnRemDep;
        private DataGridView dgvDependentes;

        // Tab 4 - Especialidades
        private TextBox txtEspDesc;
        private Button btnAddEsp, btnRemEsp;
        private DataGridView dgvEspecialidades;

        // Tab 5 - Ocorrencias
        private DateTimePicker dtpOcorData;
        private TextBox txtOcorTipo, txtOcorDesc;
        private Button btnAddOcor, btnRemOcor;
        private DataGridView dgvOcorrencias;

        private Button btnNovo, btnSalvar, btnExcluir, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider = new ErrorProvider(this.components);

            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(218, 22) };
            this.chkSomenteAtivos = new CheckBox { Text = "Somente Ativos", AutoSize = true, Checked = true, Location = new Point(236, 14) };
            this.chkSomenteAtivos.CheckedChanged += new System.EventHandler(this.ChkSomenteAtivos_CheckedChanged);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(342, 10), Size = new Size(88, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.lblTotal = new Label { Text = "", AutoSize = true, Location = new Point(12, 38), ForeColor = Color.DimGray };

            this.dgvDados = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 56), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(418, 534)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodFunc", HeaderText = "Cód.", FillWeight = 13F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", FillWeight = 47F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Funcao", HeaderText = "Cargo", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Ativo", HeaderText = "Situação", FillWeight = 16F }
            });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.tabDados = new TabControl { Location = new Point(442, 12), Size = new Size(696, 532) };
            this.tabPessoal = new TabPage("Dados Pessoais / Endereço");
            this.tabProfissional = new TabPage("Profissional / Folha");
            this.tabDependentes = new TabPage("Dependentes");
            this.tabEspecialidades = new TabPage("Especialidades");
            this.tabOcorrencias = new TabPage("Ocorrências");

            // --- TAB 1: PESSOAL ---
            this.txtCodigo = new TextBox { Location = new Point(12, 28), Size = new Size(72, 22), ReadOnly = true };
            this.txtChapa = new TextBox { Location = new Point(92, 28), Size = new Size(90, 22), MaxLength = 20 };
            this.txtNome = new TextBox { Location = new Point(190, 28), Size = new Size(482, 22), MaxLength = 100 };

            this.txtCpf = new TextBox { Location = new Point(12, 72), Size = new Size(140, 22), MaxLength = 14 };
            this.txtRg = new TextBox { Location = new Point(160, 72), Size = new Size(130, 22), MaxLength = 20 };
            this.txtOrgao = new TextBox { Location = new Point(298, 72), Size = new Size(88, 22), MaxLength = 15 };
            this.dtpEmissao = new DateTimePicker { Location = new Point(394, 72), Size = new Size(116, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtUfEmissor = new TextBox { Location = new Point(518, 72), Size = new Size(38, 22), MaxLength = 2, CharacterCasing = CharacterCasing.Upper };
            this.dtpNascimento = new DateTimePicker { Location = new Point(564, 72), Size = new Size(108, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };

            this.txtTel = new TextBox { Location = new Point(12, 116), Size = new Size(156, 22), MaxLength = 20 };
            this.txtCelular = new TextBox { Location = new Point(176, 116), Size = new Size(156, 22), MaxLength = 20 };
            this.txtEmail = new TextBox { Location = new Point(340, 116), Size = new Size(332, 22), MaxLength = 100 };

            this.txtCep = new TextBox { Location = new Point(12, 162), Size = new Size(102, 22), MaxLength = 9 };
            this.txtCep.Leave += new System.EventHandler(this.TxtCep_Leave);
            this.btnBuscarCep = new Button { Text = "Buscar CEP", Location = new Point(120, 160), Size = new Size(92, 26) };
            this.btnBuscarCep.Click += new System.EventHandler(this.BtnBuscarCep_Click);
            this.txtTipoLog = new TextBox { Location = new Point(220, 162), Size = new Size(80, 22), MaxLength = 20 };
            this.txtEndResid = new TextBox { Location = new Point(308, 162), Size = new Size(288, 22), MaxLength = 100 };
            this.txtNumero = new TextBox { Location = new Point(604, 162), Size = new Size(68, 22), MaxLength = 15 };

            this.txtComp = new TextBox { Location = new Point(12, 206), Size = new Size(160, 22), MaxLength = 40 };
            this.txtBairro = new TextBox { Location = new Point(180, 206), Size = new Size(200, 22), MaxLength = 60 };
            this.txtCidade = new TextBox { Location = new Point(388, 206), Size = new Size(224, 22), MaxLength = 60 };
            this.txtUf = new TextBox { Location = new Point(620, 206), Size = new Size(52, 22), MaxLength = 2, CharacterCasing = CharacterCasing.Upper };

            this.txtFilhoDe = new TextBox { Location = new Point(12, 254), Size = new Size(660, 22), MaxLength = 120 };
            this.txtNacionalidade = new TextBox { Location = new Point(12, 298), Size = new Size(260, 22), MaxLength = 40 };
            this.txtEscolaridade = new TextBox { Location = new Point(280, 298), Size = new Size(392, 22), MaxLength = 50 };

            this.tabPessoal.Controls.AddRange(new Control[]
            {
                new Label { Text = "Cód.:", AutoSize = true, Location = new Point(12, 12) }, this.txtCodigo,
                new Label { Text = "Chapa:", AutoSize = true, Location = new Point(92, 12) }, this.txtChapa,
                new Label { Text = "Nome Completo *:", AutoSize = true, Location = new Point(190, 12) }, this.txtNome,
                new Label { Text = "CPF:", AutoSize = true, Location = new Point(12, 56) }, this.txtCpf,
                new Label { Text = "RG:", AutoSize = true, Location = new Point(160, 56) }, this.txtRg,
                new Label { Text = "Órgão:", AutoSize = true, Location = new Point(298, 56) }, this.txtOrgao,
                new Label { Text = "Emissão RG:", AutoSize = true, Location = new Point(394, 56) }, this.dtpEmissao,
                new Label { Text = "UF:", AutoSize = true, Location = new Point(518, 56) }, this.txtUfEmissor,
                new Label { Text = "Nascimento:", AutoSize = true, Location = new Point(564, 56) }, this.dtpNascimento,
                new Label { Text = "Telefone:", AutoSize = true, Location = new Point(12, 100) }, this.txtTel,
                new Label { Text = "Celular:", AutoSize = true, Location = new Point(176, 100) }, this.txtCelular,
                new Label { Text = "E-mail:", AutoSize = true, Location = new Point(340, 100) }, this.txtEmail,
                new Label { Text = "CEP:", AutoSize = true, Location = new Point(12, 146) }, this.txtCep, this.btnBuscarCep,
                new Label { Text = "Tipo:", AutoSize = true, Location = new Point(220, 146) }, this.txtTipoLog,
                new Label { Text = "Endereço:", AutoSize = true, Location = new Point(308, 146) }, this.txtEndResid,
                new Label { Text = "Nº:", AutoSize = true, Location = new Point(604, 146) }, this.txtNumero,
                new Label { Text = "Complemento:", AutoSize = true, Location = new Point(12, 190) }, this.txtComp,
                new Label { Text = "Bairro:", AutoSize = true, Location = new Point(180, 190) }, this.txtBairro,
                new Label { Text = "Cidade:", AutoSize = true, Location = new Point(388, 190) }, this.txtCidade,
                new Label { Text = "UF:", AutoSize = true, Location = new Point(620, 190) }, this.txtUf,
                new Label { Text = "Filiação (Filho de):", AutoSize = true, Location = new Point(12, 238) }, this.txtFilhoDe,
                new Label { Text = "Nacionalidade:", AutoSize = true, Location = new Point(12, 282) }, this.txtNacionalidade,
                new Label { Text = "Grau de Escolaridade:", AutoSize = true, Location = new Point(280, 282) }, this.txtEscolaridade
            });

            // --- TAB 2: PROFISSIONAL ---
            this.dtpAdmissao = new DateTimePicker { Location = new Point(12, 28), Size = new Size(124, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.dtpDemissao = new DateTimePicker { Location = new Point(144, 28), Size = new Size(124, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.cmbAtivo = new ComboBox { Location = new Point(276, 28), Size = new Size(120, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.cmbAtivo.Items.AddRange(new object[] { "ATIVO", "INATIVO", "DEMITIDO", "AFASTADO" });
            this.txtStatus = new TextBox { Location = new Point(404, 28), Size = new Size(126, 22), MaxLength = 30 };
            this.txtPosicao = new TextBox { Location = new Point(538, 28), Size = new Size(134, 22), MaxLength = 30 };

            this.cmbFuncao = new ComboBox { Location = new Point(12, 74), Size = new Size(220, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.cmbSetor = new ComboBox { Location = new Point(240, 74), Size = new Size(200, 22), DropDownStyle = ComboBoxStyle.DropDown };
            this.txtAtividade = new TextBox { Location = new Point(448, 74), Size = new Size(224, 22), MaxLength = 60 };

            this.txtTipoFunc = new TextBox { Location = new Point(12, 120), Size = new Size(130, 22), MaxLength = 25 };
            this.txtCtps = new TextBox { Location = new Point(150, 120), Size = new Size(120, 22), MaxLength = 20 };
            this.txtSerieCtps = new TextBox { Location = new Point(278, 120), Size = new Size(80, 22), MaxLength = 15 };
            this.txtPis = new TextBox { Location = new Point(366, 120), Size = new Size(156, 22), MaxLength = 25 };
            this.txtHoras = new TextBox { Location = new Point(530, 120), Size = new Size(142, 22), MaxLength = 20 };

            this.numSalHora = new NumericUpDown { Location = new Point(12, 166), Size = new Size(120, 22), DecimalPlaces = 2, Maximum = 999999 };
            this.numSalFamilia = new NumericUpDown { Location = new Point(140, 166), Size = new Size(88, 22), DecimalPlaces = 0, Maximum = 99 };
            this.chkComissionado = new CheckBox { Text = "Comissionado", AutoSize = true, Location = new Point(240, 168) };
            this.numComissao = new NumericUpDown { Location = new Point(348, 166), Size = new Size(92, 22), DecimalPlaces = 2, Maximum = 100 };
            this.chkValeTransporte = new CheckBox { Text = "Vale Transporte", AutoSize = true, Location = new Point(452, 168) };
            this.chkSindicato = new CheckBox { Text = "Sindicato", AutoSize = true, Location = new Point(572, 168) };

            this.numValorSindicato = new NumericUpDown { Location = new Point(12, 212), Size = new Size(120, 22), DecimalPlaces = 2, Maximum = 99999 };
            this.txtConta01 = new TextBox { Location = new Point(140, 212), Size = new Size(256, 22), MaxLength = 50 };
            this.txtConta02 = new TextBox { Location = new Point(404, 212), Size = new Size(268, 22), MaxLength = 50 };
            this.txtObs = new TextBox { Location = new Point(12, 260), Size = new Size(660, 226), Multiline = true, ScrollBars = ScrollBars.Vertical };

            this.tabProfissional.Controls.AddRange(new Control[]
            {
                new Label { Text = "Admissão:", AutoSize = true, Location = new Point(12, 12) }, this.dtpAdmissao,
                new Label { Text = "Demissão:", AutoSize = true, Location = new Point(144, 12) }, this.dtpDemissao,
                new Label { Text = "Situação:", AutoSize = true, Location = new Point(276, 12) }, this.cmbAtivo,
                new Label { Text = "Status:", AutoSize = true, Location = new Point(404, 12) }, this.txtStatus,
                new Label { Text = "Posição:", AutoSize = true, Location = new Point(538, 12) }, this.txtPosicao,
                new Label { Text = "Cargo / Função:", AutoSize = true, Location = new Point(12, 58) }, this.cmbFuncao,
                new Label { Text = "Setor:", AutoSize = true, Location = new Point(240, 58) }, this.cmbSetor,
                new Label { Text = "Atividade:", AutoSize = true, Location = new Point(448, 58) }, this.txtAtividade,
                new Label { Text = "Tipo Func.:", AutoSize = true, Location = new Point(12, 104) }, this.txtTipoFunc,
                new Label { Text = "Nº CTPS:", AutoSize = true, Location = new Point(150, 104) }, this.txtCtps,
                new Label { Text = "Série:", AutoSize = true, Location = new Point(278, 104) }, this.txtSerieCtps,
                new Label { Text = "PIS/PASEP:", AutoSize = true, Location = new Point(366, 104) }, this.txtPis,
                new Label { Text = "Horas Trab.:", AutoSize = true, Location = new Point(530, 104) }, this.txtHoras,
                new Label { Text = "Salário Hora:", AutoSize = true, Location = new Point(12, 150) }, this.numSalHora,
                new Label { Text = "Qtd. Sal. Fam.:", AutoSize = true, Location = new Point(140, 150) }, this.numSalFamilia,
                this.chkComissionado,
                new Label { Text = "% Com.:", AutoSize = true, Location = new Point(348, 150) }, this.numComissao,
                this.chkValeTransporte, this.chkSindicato,
                new Label { Text = "Vlr. Sindicato:", AutoSize = true, Location = new Point(12, 196) }, this.numValorSindicato,
                new Label { Text = "Conta Bancária 01:", AutoSize = true, Location = new Point(140, 196) }, this.txtConta01,
                new Label { Text = "Conta Bancária 02:", AutoSize = true, Location = new Point(404, 196) }, this.txtConta02,
                new Label { Text = "Observações:", AutoSize = true, Location = new Point(12, 244) }, this.txtObs
            });

            // --- TAB 3: DEPENDENTES ---
            this.txtDepNome = new TextBox { Location = new Point(12, 28), Size = new Size(276, 22), MaxLength = 80 };
            this.dtpDepNasc = new DateTimePicker { Location = new Point(296, 28), Size = new Size(116, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.cmbDepSexo = new ComboBox { Location = new Point(420, 28), Size = new Size(72, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbDepSexo.Items.AddRange(new object[] { "M", "F" });
            this.cmbDepSexo.SelectedIndex = 0;
            this.btnAddDep = new Button { Text = "Adicionar", Location = new Point(500, 26), Size = new Size(84, 26) };
            this.btnAddDep.Click += new System.EventHandler(this.BtnAddDep_Click);
            this.btnRemDep = new Button { Text = "Remover", Location = new Point(590, 26), Size = new Size(82, 26) };
            this.btnRemDep.Click += new System.EventHandler(this.BtnRemDep_Click);
            this.dgvDependentes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 64), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(660, 424)
            };
            this.dgvDependentes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome do Dependente", FillWeight = 62F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataNasc", HeaderText = "Nascimento", FillWeight = 22F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Sexo", HeaderText = "Sexo", FillWeight = 16F }
            });
            this.tabDependentes.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nome:", AutoSize = true, Location = new Point(12, 12) }, this.txtDepNome,
                new Label { Text = "Nascimento:", AutoSize = true, Location = new Point(296, 12) }, this.dtpDepNasc,
                new Label { Text = "Sexo:", AutoSize = true, Location = new Point(420, 12) }, this.cmbDepSexo,
                this.btnAddDep, this.btnRemDep, this.dgvDependentes
            });

            // --- TAB 4: ESPECIALIDADES ---
            this.txtEspDesc = new TextBox { Location = new Point(12, 28), Size = new Size(480, 22), MaxLength = 100 };
            this.btnAddEsp = new Button { Text = "Adicionar", Location = new Point(500, 26), Size = new Size(84, 26) };
            this.btnAddEsp.Click += new System.EventHandler(this.BtnAddEsp_Click);
            this.btnRemEsp = new Button { Text = "Remover", Location = new Point(590, 26), Size = new Size(82, 26) };
            this.btnRemEsp.Click += new System.EventHandler(this.BtnRemEsp_Click);
            this.dgvEspecialidades = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 64), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(660, 424)
            };
            this.dgvEspecialidades.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Cód.", FillWeight = 15F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Especialidade", FillWeight = 85F }
            });
            this.tabEspecialidades.Controls.AddRange(new Control[]
            {
                new Label { Text = "Descrição da Especialidade:", AutoSize = true, Location = new Point(12, 12) }, this.txtEspDesc,
                this.btnAddEsp, this.btnRemEsp, this.dgvEspecialidades
            });

            // --- TAB 5: OCORRENCIAS ---
            this.dtpOcorData = new DateTimePicker { Location = new Point(12, 28), Size = new Size(106, 22), Format = DateTimePickerFormat.Short };
            this.txtOcorTipo = new TextBox { Location = new Point(126, 28), Size = new Size(124, 22), MaxLength = 40 };
            this.txtOcorDesc = new TextBox { Location = new Point(258, 28), Size = new Size(234, 22), MaxLength = 200 };
            this.btnAddOcor = new Button { Text = "Adicionar", Location = new Point(500, 26), Size = new Size(84, 26) };
            this.btnAddOcor.Click += new System.EventHandler(this.BtnAddOcor_Click);
            this.btnRemOcor = new Button { Text = "Remover", Location = new Point(590, 26), Size = new Size(82, 26) };
            this.btnRemOcor.Click += new System.EventHandler(this.BtnRemOcor_Click);
            this.dgvOcorrencias = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 64), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(660, 424)
            };
            this.dgvOcorrencias.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 18F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 58F }
            });
            this.tabOcorrencias.Controls.AddRange(new Control[]
            {
                new Label { Text = "Data:", AutoSize = true, Location = new Point(12, 12) }, this.dtpOcorData,
                new Label { Text = "Tipo:", AutoSize = true, Location = new Point(126, 12) }, this.txtOcorTipo,
                new Label { Text = "Descrição:", AutoSize = true, Location = new Point(258, 12) }, this.txtOcorDesc,
                this.btnAddOcor, this.btnRemOcor, this.dgvOcorrencias
            });

            this.tabDados.TabPages.AddRange(new TabPage[] { this.tabPessoal, this.tabProfissional, this.tabDependentes, this.tabEspecialidades, this.tabOcorrencias });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(442, 556), Size = new Size(96, 34) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(546, 556), Size = new Size(96, 34) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(650, 556), Size = new Size(96, 34) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(1042, 556), Size = new Size(96, 34) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1150, 604);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.chkSomenteAtivos, this.btnPesquisar, this.lblTotal, this.dgvDados, this.tabDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmFuncionarios";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cadastro de Funcionários — Tecnocril";
            this.Load += new System.EventHandler(this.FrmFuncionarios_Load);
        }
    }
}
