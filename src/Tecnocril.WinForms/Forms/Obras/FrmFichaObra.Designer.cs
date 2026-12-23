using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmFichaObra
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblObraSel;
        private Button btnImprimirFicha, btnFechar;
        private TabControl tabMain;
        private TabPage tabPesquisar, tabDetalhes, tabDuplicatas;

        // Aba 1
        private TextBox txtPesqPropN, txtPesqRazao, txtPesqObra;
        private CheckBox chkIncluirArquivo;
        private Button btnPesquisar;
        private Label lblTotalObras;
        private DataGridView dgvObras;

        // Aba 2
        private DataGridView dgvMedicoes, dgvResumoMed, dgvFaturasDetalhes;
        private TextBox txtMedData, txtMedNum;

        // Aba 3
        private DataGridView dgvFaturasDup, dgvDuplicatas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(24, 38, 63) };
            pnlTop.Controls.Add(new Label { Text = "FICHA DE OBRA (CONSULTA CONSOLIDADA)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 10) });
            this.btnImprimirFicha = new Button { Text = "Imprimir Ficha", Location = new Point(844, 8), Size = new Size(120, 28), BackColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnImprimirFicha.Click += new System.EventHandler(this.BtnImprimirFicha_Click);
            this.btnFechar = new Button { Text = "Fechar [ESC]", Location = new Point(972, 8), Size = new Size(96, 28), BackColor = Color.White, FlatStyle = FlatStyle.Flat };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);
            pnlTop.Controls.AddRange(new Control[] { this.btnImprimirFicha, this.btnFechar });

            var pnlSub = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.FromArgb(240, 244, 248) };
            this.lblObraSel = new Label { Text = "Selecione uma obra na aba Pesquisar Obra.", AutoSize = true, Location = new Point(14, 5), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };
            pnlSub.Controls.Add(this.lblObraSel);

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabPesquisar = new TabPage("Pesquisar Obra");
            this.tabDetalhes = new TabPage("Detalhes da Obra");
            this.tabDuplicatas = new TabPage("Detalhes de Pagamentos das Duplicatas");

            // === ABA 1: PESQUISAR OBRA ===
            this.txtPesqPropN = new TextBox { Location = new Point(12, 28), Size = new Size(140, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropN.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtPesqRazao = new TextBox { Location = new Point(160, 28), Size = new Size(300, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqRazao.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.txtPesqObra = new TextBox { Location = new Point(468, 28), Size = new Size(290, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObra.KeyDown += new KeyEventHandler(this.Filtro_KeyDown);
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(766, 26), Size = new Size(94, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            this.chkIncluirArquivo = new CheckBox { Text = "Incluir Arquivo Histórico", AutoSize = true, Location = new Point(872, 30) };
            this.lblTotalObras = new Label { Text = "", AutoSize = true, Location = new Point(12, 58), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvObras = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 80), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 460)
            };
            this.dgvObras.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Nº Proposta", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Nº Pedido", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NfNumero", HeaderText = "NF Nº", FillWeight = 8F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 28F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 22F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 12F }
            });
            this.dgvObras.SelectionChanged += new System.EventHandler(this.DgvObras_SelectionChanged);
            this.dgvObras.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvObras_CellDoubleClick);
            this.dgvObras.KeyDown += new KeyEventHandler(this.DgvObras_KeyDown);

            this.tabPesquisar.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nº da Proposta:", AutoSize = true, Location = new Point(12, 12) }, this.txtPesqPropN,
                new Label { Text = "Razão Social:", AutoSize = true, Location = new Point(160, 12) }, this.txtPesqRazao,
                new Label { Text = "Endereço da Obra:", AutoSize = true, Location = new Point(468, 12) }, this.txtPesqObra,
                this.btnPesquisar, this.chkIncluirArquivo, this.lblTotalObras, this.dgvObras
            });

            // === ABA 2: DETALHES DA OBRA ===
            this.dgvMedicoes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 28), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 134)
            };
            this.dgvMedicoes.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 13F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "MedNumero", HeaderText = "Medição Nº", FillWeight = 13F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NProp", HeaderText = "Proposta Nº", FillWeight = 15F },
                new DataGridViewTextBoxColumn { DataPropertyName = "FatParFinal", HeaderText = "Tipo", FillWeight = 8F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Faturada", HeaderText = "Posição", FillWeight = 18F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vendedor", HeaderText = "Vendedor", FillWeight = 33F }
            });
            this.dgvMedicoes.SelectionChanged += new System.EventHandler(this.DgvMedicoes_SelectionChanged);

            this.txtMedData = new TextBox { Location = new Point(366, 170), Size = new Size(92, 22), ReadOnly = true };
            this.txtMedNum = new TextBox { Location = new Point(544, 170), Size = new Size(76, 22), ReadOnly = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon };

            this.dgvResumoMed = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 198), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 146)
            };
            this.dgvResumoMed.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "QuantM2", HeaderText = "Quant m²", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Uni", HeaderText = "Uni", FillWeight = 7F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Descrição", FillWeight = 45F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Acumulado", HeaderText = "Acumulado", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Previsao", HeaderText = "Previsão", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Saldo", HeaderText = "Saldo", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } }
            });

            this.dgvFaturasDetalhes = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 372), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 168)
            };
            AdicionarColunasFaturas(this.dgvFaturasDetalhes);

            this.tabDetalhes.Controls.AddRange(new Control[]
            {
                new Label { Text = "Medições da Obra:", AutoSize = true, Location = new Point(12, 8), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon },
                this.dgvMedicoes,
                new Label { Text = "Resumo da Medição Selecionada:", AutoSize = true, Location = new Point(12, 173), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon },
                new Label { Text = "Data:", AutoSize = true, Location = new Point(328, 174) }, this.txtMedData,
                new Label { Text = "Medição Nº:", AutoSize = true, Location = new Point(468, 174) }, this.txtMedNum,
                this.dgvResumoMed,
                new Label { Text = "Faturas Emitidas:", AutoSize = true, Location = new Point(12, 352), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon },
                this.dgvFaturasDetalhes
            });

            // === ABA 3: DUPLICATAS ===
            this.dgvFaturasDup = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 30), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 212)
            };
            AdicionarColunasFaturas(this.dgvFaturasDup);
            this.dgvFaturasDup.SelectionChanged += new System.EventHandler(this.DgvFaturasDup_SelectionChanged);

            this.dgvDuplicatas = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 274), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(1054, 266)
            };
            this.dgvDuplicatas.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "DupNumero", HeaderText = "Duplicata Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataEmissaoPed", HeaderText = "Emissão", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Vencimento", HeaderText = "Vencimento", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Valor", HeaderText = "Valor", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataPgto", HeaderText = "Data Pgto", FillWeight = 10F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Posicao", HeaderText = "Pos.", FillWeight = 6F },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalPago", HeaderText = "Total Pago", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "FaltaPagar", HeaderText = "Falta Pagar", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obs", HeaderText = "Obs", FillWeight = 23F }
            });

            this.tabDuplicatas.Controls.AddRange(new Control[]
            {
                new Label { Text = "Faturas Emitidas (selecione para ver duplicatas):", AutoSize = true, Location = new Point(12, 10), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Maroon },
                this.dgvFaturasDup,
                new Label { Text = "Duplicatas Emitidas:", AutoSize = true, Location = new Point(12, 254), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) },
                this.dgvDuplicatas
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabPesquisar, this.tabDetalhes, this.tabDuplicatas });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1086, 646);
            this.Controls.AddRange(new Control[] { this.tabMain, pnlSub, pnlTop });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmFichaObra";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Ficha de Obra — Tecnocril";
            this.Load += new System.EventHandler(this.FrmFichaObra_Load);
            this.KeyDown += new KeyEventHandler(this.FrmFichaObra_KeyDown);
        }

        private static void AdicionarColunasFaturas(DataGridView dgv)
        {
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "MedicaoN", HeaderText = "Med. Nº", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "CodFatN", HeaderText = "Fatura Nº", FillWeight = 12F },
                new DataGridViewTextBoxColumn { DataPropertyName = "DataFaturamento", HeaderText = "Data Fatura", FillWeight = 11F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalBruto", HeaderText = "Valor Bruto", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalAcres", HeaderText = "Acréscimos", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalDesc", HeaderText = "Descontos", FillWeight = 11F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalLiquido", HeaderText = "Valor Líquido", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoFat", HeaderText = "Razão Social Fatura", FillWeight = 23F }
            });
        }
    }
}
