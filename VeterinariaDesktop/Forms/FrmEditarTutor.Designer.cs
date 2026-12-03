namespace VeterinariaDesktop.Forms
{
    partial class FrmEditarTutor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlTitulo = new Panel();
            lblTitulo = new Label();
            pnlEditar = new Panel();
            panel1 = new Panel();
            panel2 = new Panel();
            btnCancelar = new Button();
            btnConfirmar = new Button();
            lblEmail = new Label();
            lblEndereco = new Label();
            lblTelefone = new Label();
            lblSobrenome = new Label();
            lblCPF = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            label1 = new Label();
            tbxEmail = new TextBox();
            tbxEndereco = new TextBox();
            tbxTelefone = new TextBox();
            tbxSobrenome = new TextBox();
            tbxCPF = new TextBox();
            tbxNome = new TextBox();
            pnlTitulo.SuspendLayout();
            pnlEditar.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitulo
            // 
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(800, 51);
            pnlTitulo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(17, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(69, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Editar Tutor";
            // 
            // pnlEditar
            // 
            pnlEditar.Controls.Add(panel1);
            pnlEditar.Controls.Add(label1);
            pnlEditar.Controls.Add(tbxEmail);
            pnlEditar.Controls.Add(tbxEndereco);
            pnlEditar.Controls.Add(tbxTelefone);
            pnlEditar.Controls.Add(tbxSobrenome);
            pnlEditar.Controls.Add(tbxCPF);
            pnlEditar.Controls.Add(tbxNome);
            pnlEditar.Dock = DockStyle.Fill;
            pnlEditar.Location = new Point(0, 51);
            pnlEditar.Name = "pnlEditar";
            pnlEditar.Size = new Size(800, 399);
            pnlEditar.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblEndereco);
            panel1.Controls.Add(lblTelefone);
            panel1.Controls.Add(lblSobrenome);
            panel1.Controls.Add(lblCPF);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox8);
            panel1.Controls.Add(textBox9);
            panel1.Controls.Add(textBox10);
            panel1.Controls.Add(textBox11);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 399);
            panel1.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCancelar);
            panel2.Controls.Add(btnConfirmar);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 321);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 78);
            panel2.TabIndex = 15;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(592, 21);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(687, 21);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 0;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(34, 274);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 14;
            lblEmail.Text = "Email";
            // 
            // lblEndereco
            // 
            lblEndereco.AutoSize = true;
            lblEndereco.Location = new Point(34, 206);
            lblEndereco.Name = "lblEndereco";
            lblEndereco.Size = new Size(56, 15);
            lblEndereco.TabIndex = 13;
            lblEndereco.Text = "Endereço";
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(424, 151);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(52, 15);
            lblTelefone.TabIndex = 12;
            lblTelefone.Text = "Telefone";
            // 
            // lblSobrenome
            // 
            lblSobrenome.AutoSize = true;
            lblSobrenome.Location = new Point(424, 81);
            lblSobrenome.Name = "lblSobrenome";
            lblSobrenome.Size = new Size(68, 15);
            lblSobrenome.TabIndex = 11;
            lblSobrenome.Text = "Sobrenome";
            // 
            // lblCPF
            // 
            lblCPF.AutoSize = true;
            lblCPF.Location = new Point(34, 151);
            lblCPF.Name = "lblCPF";
            lblCPF.Size = new Size(28, 15);
            lblCPF.TabIndex = 10;
            lblCPF.Text = "CPF";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 81);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 9;
            label2.Text = "Nome";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(34, 292);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(728, 23);
            textBox1.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(34, 224);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(728, 23);
            textBox3.TabIndex = 7;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(424, 169);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(338, 23);
            textBox8.TabIndex = 5;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(424, 99);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(338, 23);
            textBox9.TabIndex = 4;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(34, 169);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(338, 23);
            textBox10.TabIndex = 2;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(34, 99);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(338, 23);
            textBox11.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 81);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 9;
            label1.Text = "Nome";
            // 
            // tbxEmail
            // 
            tbxEmail.Location = new Point(34, 342);
            tbxEmail.Name = "tbxEmail";
            tbxEmail.Size = new Size(728, 23);
            tbxEmail.TabIndex = 8;
            tbxEmail.Text = "Email";
            // 
            // tbxEndereco
            // 
            tbxEndereco.Location = new Point(34, 274);
            tbxEndereco.Name = "tbxEndereco";
            tbxEndereco.Size = new Size(728, 23);
            tbxEndereco.TabIndex = 7;
            tbxEndereco.Text = "Endereço";
            // 
            // tbxTelefone
            // 
            tbxTelefone.Location = new Point(424, 169);
            tbxTelefone.Name = "tbxTelefone";
            tbxTelefone.Size = new Size(338, 23);
            tbxTelefone.TabIndex = 5;
            tbxTelefone.Text = "Telefone";
            // 
            // tbxSobrenome
            // 
            tbxSobrenome.Location = new Point(424, 99);
            tbxSobrenome.Name = "tbxSobrenome";
            tbxSobrenome.Size = new Size(338, 23);
            tbxSobrenome.TabIndex = 4;
            tbxSobrenome.Text = "Sobrenome";
            // 
            // tbxCPF
            // 
            tbxCPF.Location = new Point(34, 169);
            tbxCPF.Name = "tbxCPF";
            tbxCPF.Size = new Size(338, 23);
            tbxCPF.TabIndex = 2;
            tbxCPF.Text = "CPF";
            // 
            // tbxNome
            // 
            tbxNome.Location = new Point(34, 99);
            tbxNome.Name = "tbxNome";
            tbxNome.Size = new Size(338, 23);
            tbxNome.TabIndex = 0;
            tbxNome.Text = "Nome";
            // 
            // FrmEditarTutor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlEditar);
            Controls.Add(pnlTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditarTutor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmEditarTutor";
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            pnlEditar.ResumeLayout(false);
            pnlEditar.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitulo;
        private Label lblTitulo;
        private Panel pnlEditar;
        private TextBox tbxEmail;
        private TextBox tbxEndereco;
        private TextBox tbxNome;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox2;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox tbxCPF;
        private TextBox tbxTelefone;
        private TextBox tbxSobrenome;
        private Label label1;
        private Panel panel1;
        private Label lblSobrenome;
        private Label lblCPF;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox3;
        private TextBox textBox8;
        private TextBox textBox9;
        private TextBox textBox10;
        private TextBox textBox11;
        private Label lblEmail;
        private Label lblEndereco;
        private Label lblTelefone;
        private Panel panel2;
        private Button btnCancelar;
        private Button btnConfirmar;
    }
}