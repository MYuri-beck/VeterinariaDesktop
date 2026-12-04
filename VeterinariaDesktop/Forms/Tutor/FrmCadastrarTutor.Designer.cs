
namespace VeterinariaDesktop
{
    partial class FrmCadastrarTutor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tbxEndereco = new TextBox();
            lblEmail = new Label();
            lblEndereco = new Label();
            lblTelefone = new Label();
            btnCancelar = new Button();
            btnConfirmar = new Button();
            tbxEmail = new TextBox();
            panel2 = new Panel();
            lblSobrenome = new Label();
            lblCPF = new Label();
            tbxTelefone = new TextBox();
            tbxSobrenome = new TextBox();
            tbxCPF = new TextBox();
            tbxNome = new TextBox();
            pnlEditar = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            lblTitulo = new Label();
            pnlTitulo = new Panel();

            panel2.SuspendLayout();
            pnlEditar.SuspendLayout();
            panel1.SuspendLayout();
            pnlTitulo.SuspendLayout();
            SuspendLayout();

            // tbxEndereco
            tbxEndereco.Location = new Point(34, 224);
            tbxEndereco.Name = "tbxEndereco";
            tbxEndereco.Size = new Size(728, 23);
            tbxEndereco.TabIndex = 6;

            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(34, 274);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.Text = "Email";

            // lblEndereco
            lblEndereco.AutoSize = true;
            lblEndereco.Location = new Point(34, 206);
            lblEndereco.Name = "lblEndereco";
            lblEndereco.Size = new Size(56, 15);
            lblEndereco.Text = "Endereço";

            // lblTelefone
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(424, 151);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(52, 15);
            lblTelefone.Text = "Telefone";

            // btnCancelar
            btnCancelar.Location = new Point(592, 21);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;

            // btnConfirmar
            btnConfirmar.Location = new Point(687, 21);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.Text = "Cadastrar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnCadastrar_Click;

            // tbxEmail
            tbxEmail.Location = new Point(34, 292);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(728, 23);
            tbxEmail.TabIndex = 7;

            // panel2
            panel2.Controls.Add(btnCancelar);
            panel2.Controls.Add(btnConfirmar);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 321);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 78);

            // lblSobrenome
            lblSobrenome.AutoSize = true;
            lblSobrenome.Location = new Point(424, 81);
            lblSobrenome.Name = "lblSobrenome";
            lblSobrenome.Size = new Size(68, 15);
            lblSobrenome.Text = "Sobrenome";

            // lblCPF
            lblCPF.AutoSize = true;
            lblCPF.Location = new Point(34, 151);
            lblCPF.Name = "lblCPF";
            lblCPF.Size = new Size(28, 15);
            lblCPF.Text = "CPF";

            // tbxTelefone
            tbxTelefone.Location = new Point(424, 169);
            tbxTelefone.Name = "tbxTelefone";
            tbxTelefone.Size = new Size(338, 23);
            tbxTelefone.TabIndex = 5;

            // tbxSobrenome
            tbxSobrenome.Location = new Point(424, 99);
            tbxSobrenome.Name = "tbxSobrenome";
            tbxSobrenome.Size = new Size(338, 23);
            tbxSobrenome.TabIndex = 3;

            // tbxCPF
            tbxCPF.Location = new Point(34, 169);
            tbxCPF.Name = "tbxCPF";
            tbxCPF.Size = new Size(338, 23);
            tbxCPF.TabIndex = 4;
            tbxCPF.TextChanged += tbxCPF_TextChanged;

            // tbxNome
            tbxNome.Location = new Point(34, 99);
            tbxNome.Name = "tbxNome";
            tbxNome.Size = new Size(338, 23);
            tbxNome.TabIndex = 2;

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(34, 81);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.Text = "Nome";

            // panel1
            panel1.Controls.Add(tbxEndereco);
            panel1.Controls.Add(tbxEmail);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblEndereco);
            panel1.Controls.Add(lblTelefone);
            panel1.Controls.Add(lblSobrenome);
            panel1.Controls.Add(lblCPF);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 399);

            // pnlEditar
            pnlEditar.Controls.Add(tbxTelefone);
            pnlEditar.Controls.Add(tbxSobrenome);
            pnlEditar.Controls.Add(tbxCPF);
            pnlEditar.Controls.Add(tbxNome);
            pnlEditar.Controls.Add(label1);
            pnlEditar.Controls.Add(panel1);
            pnlEditar.Controls.Add(panel2);
            pnlEditar.Dock = DockStyle.Fill;
            pnlEditar.Location = new Point(0, 51);
            pnlEditar.Name = "pnlEditar";
            pnlEditar.Size = new Size(800, 399);

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(17, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(89, 15);
            lblTitulo.Text = "Cadastrar Tutor";

            // pnlTitulo
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(800, 51);

            // FrmCadastrarTutor
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlEditar);
            Controls.Add(pnlTitulo);
            Name = "FrmCadastrarTutor";
            Text = "Cadastrar Tutor";

            panel2.ResumeLayout(false);
            pnlEditar.ResumeLayout(false);
            pnlEditar.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox tbxEndereco;
        private Label lblEmail;
        private Label lblEndereco;
        private Label lblTelefone;
        private Button btnCancelar;
        private Button btnConfirmar;
        private TextBox tbxEmail;
        private Panel panel2;
        private Label lblSobrenome;
        private Label lblCPF;
        private TextBox tbxTelefone;
        private TextBox tbxSobrenome;
        private TextBox tbxCPF;
        private TextBox tbxNome;
        private Panel pnlEditar;
        private Label label1;
        private Panel panel1;
        private Label lblTitulo;
        private Panel pnlTitulo;
    }
}
