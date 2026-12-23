using System.Drawing;
using System.Windows.Forms;

namespace Tecnocril.WinForms.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlBanner;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblSenha;
        private TextBox txtSenha;
        private Label lblErro;
        private Button btnEntrar;
        private Button btnSair;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBanner = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Color.FromArgb(24, 38, 63) };
            this.lblTitulo = new Label { Text = "TECNOCRIL", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(22, 16) };
            this.lblSubtitulo = new Label { Text = "Sistema Administrativo — Indústria e Comércio de Tintas", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(180, 198, 220), AutoSize = true, Location = new Point(24, 52) };
            this.pnlBanner.Controls.AddRange(new Control[] { this.lblTitulo, this.lblSubtitulo });

            this.lblUsuario = new Label { Text = "Usuário:", AutoSize = true, Location = new Point(26, 108), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.txtUsuario = new TextBox { Location = new Point(26, 128), Size = new Size(344, 24), Font = new Font("Segoe UI", 10F) };

            this.lblSenha = new Label { Text = "Senha:", AutoSize = true, Location = new Point(26, 164), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.txtSenha = new TextBox { Location = new Point(26, 184), Size = new Size(344, 24), Font = new Font("Segoe UI", 10F), UseSystemPasswordChar = true };

            this.lblErro = new Label { Location = new Point(26, 218), Size = new Size(344, 28), ForeColor = Color.Firebrick, Font = new Font("Segoe UI", 8.5F) };

            this.btnSair = new Button { Text = "Sair", Location = new Point(166, 254), Size = new Size(96, 32), UseVisualStyleBackColor = true };
            this.btnSair.Click += new System.EventHandler(this.BtnSair_Click);

            this.btnEntrar = new Button { Text = "Entrar", Location = new Point(270, 254), Size = new Size(100, 32), BackColor = Color.FromArgb(30, 111, 217), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            this.btnEntrar.FlatAppearance.BorderSize = 0;
            this.btnEntrar.Click += new System.EventHandler(this.BtnEntrar_Click);

            this.AcceptButton = this.btnEntrar;
            this.CancelButton = this.btnSair;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(398, 306);
            this.Controls.AddRange(new Control[] { this.lblUsuario, this.txtUsuario, this.lblSenha, this.txtSenha, this.lblErro, this.btnSair, this.btnEntrar, this.pnlBanner });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Acesso ao Sistema — Tecnocril";
        }
    }
}
