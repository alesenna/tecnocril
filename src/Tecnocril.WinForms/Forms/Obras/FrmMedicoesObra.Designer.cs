using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmMedicoesObra
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabMain;
        private TabPage tabPesquisar, tabDetalhes, tabTotalizador;

        // Aba 1
        private TextBox txtPesqPropN, txtPesqRazao, txtPesqObra;
        private CheckBox chkIncluirArquivo;
        private Button btnPesquisar;
        private DataGridView dgvObras, dgvMedicoesAba1;

        // Aba 2
        private DataGridView dgvMedicoesAba2, dgvResumo, dgvPrevisoes, dgvDetalhes;
        private Button btnAlterarAcum, btnAcumAnteriorAuto, btnSalvarResumo, btnAcumular, btnCalcularAcum, btnTransferirPrevisao, btnTotalizarAba2, btnImprimirMedicao;
        private TextBox txtAcumAux;
        private Label lblPropPrevisao, lblTotalAba2;
        private RadioButton rbDetProd, rbDetLocal, rbDetProdLocal, rbDetTodos;

        // Aba 3
        private DataGridView dgvMedicoesAba3, dgvLocais, dgvTotalizador;
        private Button btnGerarTotalizador, btnTotalizarAba3;
        private RadioButton rbTotGeral, rbTotLocal, rbTotProd, rbTotProdLocal;
        private Label lblTotalAba3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(24, 38, 63) };
            pnlTop.Controls.Add(new Label { Text = "MEDIÇÕES DE OBRAS — CONSULTA, ACUMULADO E TOTALIZADOR", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 8) });

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabPesquisar = new TabPage("Pesquisar Obra");
            this.tabDetalhes = new TabPage("Detalhes da Medição");
            this.tabTotalizador = new TabPage("Totalizador de Medições");

            // === ABA 1: PESQUISAR OBRA ===
            this.txtPesqPropN = new TextBox { Location = new Point(12, 28), Size = new Size(140, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropN.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(160, 28), Size = new Size(300, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(468, 28), Size = new Size(300, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.FiltroPesq_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(776, 26), Size = new Size(96, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.chkIncluirArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(884, 30) };

            this.dgvObras = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 74), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 248)
            };
            this.dgvObras.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Proposta", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Nº Pedido", FillWeight = 10F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 30F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 14F }
            });
            this.dgvObras.SelectionChanged += new System.EventHandler(this.DgvObras_SelectionChanged);
            this.dgvObras.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvObras_CellDoubleClick);
            this.dgvObras.KeyDown += new KeyEventHandler(this.DgvObras_KeyDown);

            this.dgvMedicoesAba1 = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 346), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 218)
            };
            this.dgvMedicoesAba1.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 11F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "FatParFinal", HeaderText = "Tipo", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "MedNumero", HeaderText = "Medição Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cliente", HeaderText = "Cliente", FillWeight = 26F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NProp", HeaderText = "Proposta Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Faturada", HeaderText = "Posição", FillWeight = 13F }
            });

            this.tabPesquisar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº da Proposta:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPropN,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(160, 12) }, this.txtPesqRazao,
                new Label { Text = "Endereço da Obra:", AutoSize = true, Location = new Point(468, 12) }, this.txtPesqObra,
                this.btnPesquisar, this.chkIncluirArquivo,
                new Label { Text = "ESCOLHA O PEDIDO / OBRA (duplo clique para abrir detalhes):", AutoSize = true, Location = new Point(12, 56), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvObras,
                new Label { Text = "MEDIÇÕES DO PEDIDO ACIMA SELECIONADO:", AutoSize = true, Location = new Point(12, 328), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.Maroon },
                this.dgvMedicoesAba1
            });

            // === ABA 2: DETALHES DA MEDIÇÃO ===
            this.dgvMedicoesAba2 = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 28), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(276, 224)
            };
            this.dgvMedicoesAba2.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 38F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "MedNumero", HeaderText = "Med. Nº", FillWeight = 36F },
                new DataGridViewTextBoxColumn { DataPropertyName = "FatParFinal", HeaderText = "Tipo", FillWeight = 26F }
            });
            this.dgvMedicoesAba2.SelectionChanged += new System.EventHandler(this.DgvMedicoesAba2_SelectionChanged);

            this.btnAlterarAcum = new Button { Text = "Alterar Acum.", Location = new Point(300, 28), Size = new Size(96, 26) };
            this.btnAlterarAcum.Click += new System.EventHandler(this.BtnAlterarAcum_Click);
            this.btnAcumAnteriorAuto = new Button { Text = "Acumulado Anterior", Location = new Point(402, 28), Size = new Size(126, 26) };
            this.btnAcumAnteriorAuto.Click += new System.EventHandler(this.BtnAcumAnteriorAuto_Click);
            this.btnSalvarResumo = new Button { Text = "Salvar", Location = new Point(534, 28), Size = new Size(68, 26), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnSalvarResumo.Click += new System.EventHandler(this.BtnSalvarResumo_Click);
            this.txtAcumAux = new TextBox { Location = new Point(610, 30), Size = new Size(84, 22) };
            this.btnAcumular = new Button { Text = "Acumular", Location = new Point(700, 28), Size = new Size(74, 26) };
            this.btnAcumular.Click += new System.EventHandler(this.BtnAcumular_Click);
            this.btnCalcularAcum = new Button { Text = "Calcular", Location = new Point(780, 28), Size = new Size(70, 26) };
            this.btnCalcularAcum.Click += new System.EventHandler(this.BtnCalcularAcum_Click);
            this.btnImprimirMedicao = new Button { Text = "Imprimir Boletim", Location = new Point(944, 28), Size = new Size(122, 26), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnImprimirMedicao.Click += new System.EventHandler(this.BtnImprimirMedicao_Click);

            this.dgvResumo = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(300, 60), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(766, 192)
            };
            this.dgvResumo.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "QuantM2", HeaderText = "Quant m²", FillWeight = 13F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Uni", HeaderText = "Uni", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 41F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Acumulado", HeaderText = "Acumulado", FillWeight = 13F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Previsao", HeaderText = "Previsão", FillWeight = 13F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Saldo", HeaderText = "Saldo", FillWeight = 13F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvResumo.CellEndEdit += new DataGridViewCellEventHandler(this.DgvResumo_CellEndEdit);

            this.btnTransferirPrevisao = new Button { Text = "Transferir Previsão", Location = new Point(12, 262), Size = new Size(140, 26) };
            this.btnTransferirPrevisao.Click += new System.EventHandler(this.BtnTransferirPrevisao_Click);
            this.lblPropPrevisao = new Label { Text = "Previsões da Proposta", AutoSize = true, Location = new Point(12, 294), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.dgvPrevisoes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 314), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(276, 250)
            };
            this.dgvPrevisoes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Metros", HeaderText = "Metros", FillWeight = 24F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", FillWeight = 48F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Cor", HeaderText = "Cor", FillWeight = 28F }
            });

            this.dgvDetalhes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(300, 282), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(766, 232)
            };
            this.dgvDetalhes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalM2", HeaderText = "Total m²", FillWeight = 11F, DefaultCellStyle = { Format = "N3" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeProduto", HeaderText = "Material", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Local", HeaderText = "Local", FillWeight = 20F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Obs", FillWeight = 21F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Comp", HeaderText = "Comp", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Altura", HeaderText = "Alt", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "X", HeaderText = "X", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } }
            });

            this.rbDetTodos = new RadioButton { Text = "Tirar Filtro", Checked = true, AutoSize = true, Location = new Point(300, 526) };
            this.rbDetTodos.CheckedChanged += new System.EventHandler(this.FiltroAba2_CheckedChanged);
            this.rbDetProd = new RadioButton { Text = "Produto", AutoSize = true, Location = new Point(386, 526) };
            this.rbDetProd.CheckedChanged += new System.EventHandler(this.FiltroAba2_CheckedChanged);
            this.rbDetLocal = new RadioButton { Text = "Local", AutoSize = true, Location = new Point(460, 526) };
            this.rbDetLocal.CheckedChanged += new System.EventHandler(this.FiltroAba2_CheckedChanged);
            this.rbDetProdLocal = new RadioButton { Text = "Produto/Local", AutoSize = true, Location = new Point(522, 526) };
            this.rbDetProdLocal.CheckedChanged += new System.EventHandler(this.FiltroAba2_CheckedChanged);
            this.btnTotalizarAba2 = new Button { Text = "Totalizar Selecionado", Location = new Point(632, 522), Size = new Size(146, 28) };
            this.btnTotalizarAba2.Click += new System.EventHandler(this.BtnTotalizarAba2_Click);
            this.lblTotalAba2 = new Label { Text = "0,0000 m²", AutoSize = true, Location = new Point(880, 526), Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.Maroon };

            this.tabDetalhes.Controls.AddRange(new Control[]
            {
                new Label { Text = "Escolha a Medição:", AutoSize = true, Location = new Point(12, 10), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvMedicoesAba2,
                new Label { Text = "Resumo da Medição Selecionada:", AutoSize = true, Location = new Point(300, 10), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.Maroon },
                this.btnAlterarAcum, this.btnAcumAnteriorAuto, this.btnSalvarResumo, this.txtAcumAux, this.btnAcumular, this.btnCalcularAcum, this.btnImprimirMedicao,
                this.dgvResumo, this.btnTransferirPrevisao, this.lblPropPrevisao, this.dgvPrevisoes,
                new Label { Text = "Memória de Cálculo da Medição:", AutoSize = true, Location = new Point(300, 264), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvDetalhes, this.rbDetTodos, this.rbDetProd, this.rbDetLocal, this.rbDetProdLocal, this.btnTotalizarAba2,
                new Label { Text = "Total m²:", AutoSize = true, Location = new Point(804, 529), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }, this.lblTotalAba2
            });

            // === ABA 3: TOTALIZADOR DE MEDIÇÕES ===
            this.dgvMedicoesAba3 = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 28), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(230, 174)
            };
            this.dgvMedicoesAba3.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 50F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "MedNumero", HeaderText = "Medição Nº", FillWeight = 50F }
            });

            this.btnGerarTotalizador = new Button { Text = "Gerar Totalizador de Medições", Location = new Point(256, 28), Size = new Size(220, 34), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarTotalizador.Click += new System.EventHandler(this.BtnGerarTotalizador_Click);
            this.btnTotalizarAba3 = new Button { Text = "Totalizar Medições", Location = new Point(256, 68), Size = new Size(220, 30) };
            this.btnTotalizarAba3.Click += new System.EventHandler(this.BtnTotalizarAba3_Click);
            this.rbTotGeral = new RadioButton { Text = "Totalizar Geral", Checked = true, AutoSize = true, Location = new Point(256, 108) };
            this.rbTotGeral.CheckedChanged += new System.EventHandler(this.FiltroAba3_CheckedChanged);
            this.rbTotLocal = new RadioButton { Text = "Totalizar Local", AutoSize = true, Location = new Point(256, 132) };
            this.rbTotLocal.CheckedChanged += new System.EventHandler(this.FiltroAba3_CheckedChanged);
            this.rbTotProd = new RadioButton { Text = "Tot. Produto", AutoSize = true, Location = new Point(256, 156) };
            this.rbTotProd.CheckedChanged += new System.EventHandler(this.FiltroAba3_CheckedChanged);
            this.rbTotProdLocal = new RadioButton { Text = "Tot. Produto / Local", AutoSize = true, Location = new Point(256, 180) };
            this.rbTotProdLocal.CheckedChanged += new System.EventHandler(this.FiltroAba3_CheckedChanged);

            this.dgvLocais = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(492, 28), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(574, 174)
            };
            this.dgvLocais.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Local", HeaderText = "Locais Medidos na Obra", FillWeight = 100F });

            this.dgvTotalizador = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 214), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 304)
            };
            this.dgvTotalizador.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Comp", HeaderText = "Comp", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Altura", HeaderText = "Altura", FillWeight = 8F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "X", HeaderText = "X", FillWeight = 6F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalM2", HeaderText = "Total m²", FillWeight = 11F, DefaultCellStyle = { Format = "N3" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NomeProduto", HeaderText = "Material", FillWeight = 23F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Local", HeaderText = "Local", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Obs", FillWeight = 22F }
            });
            this.lblTotalAba3 = new Label { Text = "0,0000 m²", AutoSize = true, Location = new Point(880, 528), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.Maroon };

            this.tabTotalizador.Controls.AddRange(new Control[]
            {
                new Label { Text = "Medições da Obra:", AutoSize = true, Location = new Point(12, 10), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvMedicoesAba3, this.btnGerarTotalizador, this.btnTotalizarAba3,
                this.rbTotGeral, this.rbTotLocal, this.rbTotProd, this.rbTotProdLocal,
                new Label { Text = "LOCAIS MEDIDOS:", AutoSize = true, Location = new Point(492, 10), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvLocais, this.dgvTotalizador,
                new Label { Text = "Total Consolidado m²:", AutoSize = true, Location = new Point(718, 532), Font = new Font("Segoe UI", 10F, FontStyle.Bold) },
                this.lblTotalAba3
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisar, this.tabDetalhes, this.tabTotalizador });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1086, 640);
            this.Controls.AddRange(new Control[] { this.tabMain, pnlTop });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmMedicoesObra";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Medições de Obras — Tecnocril";
            this.Load += new System.EventHandler(this.FrmMedicoesObra_Load);
            this.KeyDown += new KeyEventHandler(this.FrmMedicoesObra_KeyDown);
        }
    }
}
