using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Sistema
{
    partial class FrmPerfis
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvDados;
        private DataGridViewTextBoxColumn colCodNivel;
        private DataGridViewTextBoxColumn colDescricao;
        private GroupBox grpDados;
        private Label lblCodigo;
        private Label lblDescricao;
        private TextBox txtId;
        private TextBox txtDescricao;
        private CheckBox chkCadastro, chkProposta, chkFormulacao, chkEstoque, chkConsumo, chkProdutividade, chkCReceber, chkCPagar, chkFinanceiro, chkFolha, chkUtilitario;
        private Button btnNovo, btnSalvar, btnExcluir, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvDados = new DataGridView();
            this.colCodNivel = new DataGridViewTextBoxColumn();
            this.colDescricao = new DataGridViewTextBoxColumn();
            this.grpDados = new GroupBox();
            this.lblCodigo = new Label();
            this.lblDescricao = new Label();
            this.txtId = new TextBox();
            this.txtDescricao = new TextBox();
            this.chkCadastro = new CheckBox();
            this.chkProposta = new CheckBox();
            this.chkFormulacao = new CheckBox();
            this.chkEstoque = new CheckBox();
            this.chkConsumo = new CheckBox();
            this.chkProdutividade = new CheckBox();
            this.chkCReceber = new CheckBox();
            this.chkCPagar = new CheckBox();
            this.chkFinanceiro = new CheckBox();
            this.chkFolha = new CheckBox();
            this.chkUtilitario = new CheckBox();
            this.btnNovo = new Button();
            this.btnSalvar = new Button();
            this.btnExcluir = new Button();
            this.btnFechar = new Button();

            this.dgvDados.AllowUserToAddRows = false;
            this.dgvDados.AllowUserToDeleteRows = false;
            this.dgvDados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDados.Location = new Point(12, 12);
            this.dgvDados.MultiSelect = false;
            this.dgvDados.ReadOnly = true;
            this.dgvDados.RowHeadersVisible = false;
            this.dgvDados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDados.Size = new Size(340, 386);
            this.colCodNivel.DataPropertyName = "CodNivel";
            this.colCodNivel.HeaderText = "Cód.";
            this.colCodNivel.FillWeight = 22F;
            this.colDescricao.DataPropertyName = "Descricao";
            this.colDescricao.HeaderText = "Descrição";
            this.colDescricao.FillWeight = 78F;
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[] { this.colCodNivel, this.colDescricao });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.grpDados.Location = new Point(364, 12);
            this.grpDados.Size = new Size(440, 336);
            this.grpDados.Text = "Permissões do Nível";
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new Point(14, 24);
            this.lblCodigo.Text = "Cód.:";
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Location = new Point(94, 24);
            this.lblDescricao.Text = "Descrição (máx. 20):";
            this.txtId.Location = new Point(14, 42);
            this.txtId.ReadOnly = true;
            this.txtId.Size = new Size(70, 22);
            this.txtDescricao.Location = new Point(94, 42);
            this.txtDescricao.MaxLength = 20;
            this.txtDescricao.Size = new Size(328, 22);

            this.chkCadastro.AutoSize = true;
            this.chkCadastro.Location = new Point(14, 80);
            this.chkCadastro.Text = "Cadastros Base";
            this.chkProposta.AutoSize = true;
            this.chkProposta.Location = new Point(14, 108);
            this.chkProposta.Text = "Comercial / Propostas";
            this.chkFormulacao.AutoSize = true;
            this.chkFormulacao.Location = new Point(14, 136);
            this.chkFormulacao.Text = "Formulação / OF";
            this.chkEstoque.AutoSize = true;
            this.chkEstoque.Location = new Point(14, 164);
            this.chkEstoque.Text = "Estoque / Ferramentas";
            this.chkConsumo.AutoSize = true;
            this.chkConsumo.Location = new Point(14, 192);
            this.chkConsumo.Text = "Consumo / Medições";
            this.chkProdutividade.AutoSize = true;
            this.chkProdutividade.Location = new Point(14, 220);
            this.chkProdutividade.Text = "Fechamento Obra";
            this.chkCReceber.AutoSize = true;
            this.chkCReceber.Location = new Point(226, 80);
            this.chkCReceber.Text = "Faturamento / C. Receber";
            this.chkCPagar.AutoSize = true;
            this.chkCPagar.Location = new Point(226, 108);
            this.chkCPagar.Text = "Compras / C. Pagar";
            this.chkFinanceiro.AutoSize = true;
            this.chkFinanceiro.Location = new Point(226, 136);
            this.chkFinanceiro.Text = "Financeiro / Fluxo";
            this.chkFolha.AutoSize = true;
            this.chkFolha.Location = new Point(226, 164);
            this.chkFolha.Text = "RH / Horas / Folha";
            this.chkUtilitario.AutoSize = true;
            this.chkUtilitario.Location = new Point(226, 192);
            this.chkUtilitario.Text = "Utilitários / Admin";

            this.grpDados.Controls.AddRange(new Control[]
            {
                this.lblCodigo, this.txtId, this.lblDescricao, this.txtDescricao,
                this.chkCadastro, this.chkProposta, this.chkFormulacao, this.chkEstoque, this.chkConsumo, this.chkProdutividade,
                this.chkCReceber, this.chkCPagar, this.chkFinanceiro, this.chkFolha, this.chkUtilitario
            });

            this.btnNovo.Location = new Point(364, 362);
            this.btnNovo.Size = new Size(96, 36);
            this.btnNovo.Text = "Novo";
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar.Location = new Point(474, 362);
            this.btnSalvar.Size = new Size(96, 36);
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir.Location = new Point(584, 362);
            this.btnExcluir.Size = new Size(96, 36);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar.Location = new Point(708, 362);
            this.btnFechar.Size = new Size(96, 36);
            this.btnFechar.Text = "Fechar";
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(818, 412);
            this.Controls.AddRange(new Control[] { this.dgvDados, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPerfis";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Perfis / Níveis de Acesso — Tecnocril";
            this.Load += new System.EventHandler(this.FrmPerfis_Load);
        }
    }
}
