using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms.Sistema
{
    partial class FrmUsuarios
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private DataGridView dgvDados;
        private GroupBox grpDados;
        private TextBox txtId;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private ComboBox cboPerfil;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnExcluir;
        private Button btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPesquisa = new TextBox { Location = new Point(12, 12), Size = new Size(320, 22) };
            this.btnPesquisar = new Button { Text = "Pesquisar", Location = new Point(340, 10), Size = new Size(92, 26) };
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);

            this.dgvDados = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(12, 44),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(420, 286)
            };
            this.dgvDados.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "CodAcesso", HeaderText = "Cód.", FillWeight = 16F },
                new DataGridViewTextBoxColumn { DataPropertyName = "Login", HeaderText = "Usuário", FillWeight = 44F },
                new DataGridViewTextBoxColumn { DataPropertyName = "NivelDescricao", HeaderText = "Nível", FillWeight = 40F }
            });
            this.dgvDados.SelectionChanged += new System.EventHandler(this.DgvDados_SelectionChanged);

            this.grpDados = new GroupBox { Text = "Dados do Usuário", Location = new Point(444, 12), Size = new Size(356, 268) };
            this.txtId = new TextBox { Location = new Point(14, 42), Size = new Size(80, 22), ReadOnly = true };
            this.txtLogin = new TextBox { Location = new Point(104, 42), Size = new Size(236, 22), MaxLength = 50 };
            this.txtSenha = new TextBox { Location = new Point(14, 98), Size = new Size(326, 22), UseSystemPasswordChar = true };
            this.cboPerfil = new ComboBox { Location = new Point(14, 154), Size = new Size(326, 24), DropDownStyle = ComboBoxStyle.DropDownList };

            this.grpDados.Controls.AddRange(new Control[]
            {
                new Label { Text = "Código:", AutoSize = true, Location = new Point(14, 24) }, this.txtId,
                new Label { Text = "Login *:", AutoSize = true, Location = new Point(104, 24) }, this.txtLogin,
                new Label { Text = "Senha (em branco mantém atual):", AutoSize = true, Location = new Point(14, 80) }, this.txtSenha,
                new Label { Text = "Nível de Acesso *:", AutoSize = true, Location = new Point(14, 136) }, this.cboPerfil
            });

            this.btnNovo = new Button { Text = "Novo", Location = new Point(444, 294), Size = new Size(82, 36) };
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            this.btnSalvar = new Button { Text = "Salvar", Location = new Point(534, 294), Size = new Size(82, 36) };
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            this.btnExcluir = new Button { Text = "Excluir", Location = new Point(624, 294), Size = new Size(82, 36) };
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            this.btnFechar = new Button { Text = "Fechar", Location = new Point(716, 294), Size = new Size(84, 36) };
            this.btnFechar.Click += new System.EventHandler(this.BtnFechar_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(814, 344);
            this.Controls.AddRange(new Control[] { this.txtPesquisa, this.btnPesquisar, this.dgvDados, this.grpDados, this.btnNovo, this.btnSalvar, this.btnExcluir, this.btnFechar });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmUsuarios";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Usuários — Tecnocril";
            this.Load += new System.EventHandler(this.FrmUsuarios_Load);
        }
    }
}
