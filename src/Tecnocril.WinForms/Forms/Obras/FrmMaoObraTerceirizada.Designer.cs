using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Obras
{
    partial class FrmMaoObraTerceirizada
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblStatus;
        private Button btnAlterar, btnNovo, btnCancelar, btnExcluir, btnSalvar, btnLocalizar, btnAnterior, btnProximo, btnSair;
        private TabControl tabMain;
        private TabPage tabDados, tabPesqObra, tabPesqMaoObra;

        // Tab 1
        private TextBox txtCodigo, txtEmpresa, txtCodProp, txtObra, txtPropostaN, txtPedidoN, txtCliente, txtTotalGeral;
        private DateTimePicker dtpData;
        private DataGridView dgvItens;
        private Button btnCadMetragem, btnExcluirMetragem, btnGerarTotal, btnImprimir;

        // Tab 2 (Pesquisar Obra)
        private TextBox txtObraProp, txtObraCli, txtObraEnd;
        private Button btnPesqObras;
        private DataGridView dgvObras;

        // Tab 3 (Pesquisar Mão de Obra)
        private TextBox txtPesqEmpresa, txtPesqObraMO, txtPesqPropMO;
        private Button btnPesqMO;
        private Label lblTotalMO;
        private DataGridView dgvPesqMaoObra;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(24, 38, 63) };
            pnlTop.Controls.Add(new Label { Text = "MÃO DE OBRA TERCEIRIZADA (EMPREITEIROS)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 8) });
            this.lblStatus = new Label { Text = "Visualização", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.Gold, AutoSize = true, Location = new Point(840, 11) };
            pnlTop.Controls.Add(this.lblStatus);

            var pnlBar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(240, 244, 248) };
            this.btnAlterar = new Button { Text = "Alterar", Location = new Point(10, 8), Size = new Size(76, 32) };
            this.btnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            this.btnNovo = new Button { Text = "Novo [F2]", Location = new Point(92, 8), Size = new Size(84, 32) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnCancelar = new Button { Text = "Cancelar [F3]", Location = new Point(182, 8), Size = new Size(94, 32) };
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            this.btnExcluir = new Button { Text = "Excluir [F4]", Location = new Point(282, 8), Size = new Size(86, 32) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnSalvar = new Button { Text = "Salvar [F5]", Location = new Point(374, 8), Size = new Size(88, 32), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnLocalizar = new Button { Text = "Localizar", Location = new Point(474, 8), Size = new Size(80, 32) };
            this.btnLocalizar.Click += new System.EventHandler(this.BtnLocalizar_Click);
            this.btnAnterior = new Button { Text = "< Anterior", Location = new Point(564, 8), Size = new Size(82, 32) };
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            this.btnProximo = new Button { Text = "Próximo >", Location = new Point(652, 8), Size = new Size(82, 32) };
            this.btnProximo.Click += new System.EventHandler(this.BtnProximo_Click);
            this.btnSair = new Button { Text = "Sair [ESC]", Location = new Point(914, 8), Size = new Size(88, 32) };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);
            pnlBar.Controls.AddRange(new Control[] { this.btnAlterar, this.btnNovo, this.btnCancelar, this.btnExcluir, this.btnSalvar, this.btnLocalizar, this.btnAnterior, this.btnProximo, this.btnSair });

            this.tabMain = new TabControl { Dock = DockStyle.Fill };
            this.tabDados = new TabPage("Dados da Entrada");
            this.tabPesqObra = new TabPage("Pesquisar Obra");
            this.tabPesqMaoObra = new TabPage("Pesquisar Mão de Obra");

            // === ABA 1: DADOS DA ENTRADA ===
            this.txtCodigo = new TextBox { Location = new Point(14, 30), Size = new Size(76, 22), ReadOnly = true };
            this.txtEmpresa = new TextBox { Location = new Point(98, 30), Size = new Size(570, 22), MaxLength = 100 };
            this.dtpData = new DateTimePicker { Location = new Point(676, 30), Size = new Size(124, 22), Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            this.txtCodProp = new TextBox { Location = new Point(808, 30), Size = new Size(84, 22), ReadOnly = true };
            this.txtTotalGeral = new TextBox { Location = new Point(900, 30), Size = new Size(100, 22), ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            this.txtObra = new TextBox { Location = new Point(14, 76), Size = new Size(440, 22), MaxLength = 100 };
            this.txtPropostaN = new TextBox { Location = new Point(462, 76), Size = new Size(120, 22), MaxLength = 20 };
            this.txtPedidoN = new TextBox { Location = new Point(590, 76), Size = new Size(100, 22), MaxLength = 20 };
            this.txtCliente = new TextBox { Location = new Point(698, 76), Size = new Size(302, 22), MaxLength = 100 };

            this.dgvItens = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 126), MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(804, 344)
            };
            this.dgvItens.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Qude", HeaderText = "Qtde", FillWeight = 12F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Unid", HeaderText = "Unid", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Descricao", HeaderText = "Produto / Serviço", FillWeight = 47F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PrecoUnit", HeaderText = "Valor Unit.", FillWeight = 16F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorTot", HeaderText = "Valor Total", FillWeight = 16F, ReadOnly = true, DefaultCellStyle = { Format = "N2" } }
            });
            this.dgvItens.CellEndEdit += new DataGridViewCellEventHandler(this.DgvItens_CellEndEdit);

            this.btnCadMetragem = new Button { Text = "Cadastrar Metragem", Location = new Point(832, 126), Size = new Size(168, 34) };
            this.btnCadMetragem.Click += new System.EventHandler(this.BtnCadMetragem_Click);
            this.btnExcluirMetragem = new Button { Text = "Excluir Metragem", Location = new Point(832, 168), Size = new Size(168, 34) };
            this.btnExcluirMetragem.Click += new System.EventHandler(this.BtnExcluirMetragem_Click);
            this.btnGerarTotal = new Button { Text = "Gerar Total", Location = new Point(832, 210), Size = new Size(168, 34), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            this.btnGerarTotal.Click += new System.EventHandler(this.BtnGerarTotal_Click);
            this.btnImprimir = new Button { Text = "Imprimir Acerto", Location = new Point(832, 266), Size = new Size(168, 40), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.btnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);

            this.tabDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Código:", AutoSize = true, Location = new Point(14, 14) }, this.txtCodigo,
                new Label { Text = "Empresa Contratada *:", AutoSize = true, Location = new Point(98, 14) }, this.txtEmpresa,
                new Label { Text = "Data:", AutoSize = true, Location = new Point(676, 14) }, this.dtpData,
                new Label { Text = "Cód. Prop.:", AutoSize = true, Location = new Point(808, 14) }, this.txtCodProp,
                new Label { Text = "Total Geral:", AutoSize = true, Location = new Point(900, 14) }, this.txtTotalGeral,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(14, 60) }, this.txtObra,
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(462, 60) }, this.txtPropostaN,
                new Label { Text = "Pedido Nº:", AutoSize = true, Location = new Point(590, 60) }, this.txtPedidoN,
                new Label { Text = "Cliente:", AutoSize = true, Location = new Point(698, 60) }, this.txtCliente,
                new Label { Text = "SERVIÇOS / PRODUTOS EXECUTADOS:", AutoSize = true, Location = new Point(14, 108), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) },
                this.dgvItens, this.btnCadMetragem, this.btnExcluirMetragem, this.btnGerarTotal, this.btnImprimir
            });

            // === ABA 2: PESQUISAR OBRA ===
            this.txtObraProp = new TextBox { Location = new Point(14, 28), Size = new Size(140, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtObraProp.KeyDown += new KeyEventHandler(this.FiltroObra_KeyDown);
            this.txtObraCli = new TextBox { Location = new Point(162, 28), Size = new Size(340, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtObraCli.KeyDown += new KeyEventHandler(this.FiltroObra_KeyDown);
            this.txtObraEnd = new TextBox { Location = new Point(510, 28), Size = new Size(340, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtObraEnd.KeyDown += new KeyEventHandler(this.FiltroObra_KeyDown);
            this.btnPesqObras = new Button { Text = "Pesquisar", Location = new Point(858, 26), Size = new Size(96, 26) };
            this.btnPesqObras.Click += new System.EventHandler(this.BtnPesqObras_Click);

            this.dgvObras = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 64), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(986, 406)
            };
            this.dgvObras.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "InicioObra", HeaderText = "Início Obra", FillWeight = 12F, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Cliente", FillWeight = 32F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PropN", HeaderText = "Proposta Nº", FillWeight = 14F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 32F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Pedido Nº", FillWeight = 10F }
            });
            this.dgvObras.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvObras_CellDoubleClick);
            this.dgvObras.KeyDown += new KeyEventHandler(this.DgvObras_KeyDown);
            this.tabPesqObra.Controls.AddRange(new Control[]
            {
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(14, 12) }, this.txtObraProp,
                new Label { Text = "Cliente:", AutoSize = true, Location = new Point(162, 12) }, this.txtObraCli,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(510, 12) }, this.txtObraEnd,
                this.btnPesqObras, this.dgvObras
            });

            // === ABA 3: PESQUISAR MÃO DE OBRA ===
            this.txtPesqEmpresa = new TextBox { Location = new Point(14, 28), Size = new Size(320, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqEmpresa.KeyDown += new KeyEventHandler(this.FiltroMO_KeyDown);
            this.txtPesqObraMO = new TextBox { Location = new Point(342, 28), Size = new Size(320, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqObraMO.KeyDown += new KeyEventHandler(this.FiltroMO_KeyDown);
            this.txtPesqPropMO = new TextBox { Location = new Point(670, 28), Size = new Size(140, 22), CharacterCasing = CharacterCasing.Upper };
            this.txtPesqPropMO.KeyDown += new KeyEventHandler(this.FiltroMO_KeyDown);
            this.btnPesqMO = new Button { Text = "Pesquisar", Location = new Point(818, 26), Size = new Size(92, 26) };
            this.btnPesqMO.Click += new System.EventHandler(this.BtnPesqMO_Click);
            this.lblTotalMO = new Label { Text = "", AutoSize = true, Location = new Point(14, 58), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138) };

            this.dgvPesqMaoObra = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(14, 80), MultiSelect = false, ReadOnly = true, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(986, 390)
            };
            this.dgvPesqMaoObra.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Empresa", HeaderText = "Empresa Contratada", FillWeight = 24F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Obra", HeaderText = "Obra", FillWeight = 23F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PropostaN", HeaderText = "Proposta Nº", FillWeight = 11F },
                new DataGridViewTextBoxColumn { DataPropertyName = "PedidoN", HeaderText = "Pedido Nº", FillWeight = 9F },
                new DataGridViewTextBoxColumn { DataPropertyName = "RazaoSocial", HeaderText = "Razão Social", FillWeight = 15F },
                new DataGridViewTextBoxColumn { DataPropertyName = "ValorTotalGeral", HeaderText = "Total Geral", FillWeight = 10F, DefaultCellStyle = { Format = "N2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", FillWeight = 8F, DefaultCellStyle = { Format = "dd/MM/yyyy" } }
            });
            this.dgvPesqMaoObra.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPesqMaoObra_CellDoubleClick);
            this.dgvPesqMaoObra.KeyDown += new KeyEventHandler(this.DgvPesqMaoObra_KeyDown);
            this.tabPesqMaoObra.Controls.AddRange(new Control[]
            {
                new Label { Text = "Empresa Contratada:", AutoSize = true, Location = new Point(14, 12) }, this.txtPesqEmpresa,
                new Label { Text = "Obra:", AutoSize = true, Location = new Point(342, 12) }, this.txtPesqObraMO,
                new Label { Text = "Proposta Nº:", AutoSize = true, Location = new Point(670, 12) }, this.txtPesqPropMO,
                this.btnPesqMO, this.lblTotalMO, this.dgvPesqMaoObra
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabDados, this.tabPesqObra, this.tabPesqMaoObra });

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1022, 600);
            this.Controls.AddRange(new Control[] { this.tabMain, pnlBar, pnlTop });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmMaoObraTerceirizada";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Mão de Obra Terceirizada — Tecnocril";
            this.Load += new System.EventHandler(this.FrmMaoObraTerceirizada_Load);
            this.KeyDown += new KeyEventHandler(this.FrmMaoObraTerceirizada_KeyDown);
            this.FormClosing += new FormClosingEventHandler(this.FrmMaoObraTerceirizada_FormClosing);
        }
    }
}
