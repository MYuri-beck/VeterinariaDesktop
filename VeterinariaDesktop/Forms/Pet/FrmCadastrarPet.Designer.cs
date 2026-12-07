namespace VeterinariaDesktop.Forms
{
    partial class FrmCadastrarPet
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
            pnlCabecalho = new Panel();
            lblTitulo = new Label();
            pnlAcoes = new Panel();
            btnCancelar = new Button();
            btnCadastrar = new Button();
            pnlCadastro = new Panel();
            lblTutor = new Label();
            lblTipoPelagem = new Label();
            lblPeso = new Label();
            lblCor = new Label();
            lblIdade = new Label();
            lblRaca = new Label();
            lblEspecie = new Label();
            lblNome = new Label();
            tbxIdade = new TextBox();
            cmbTutor = new ComboBox();
            tbxTipoPelagem = new TextBox();
            tbxPeso = new TextBox();
            tbxCor = new TextBox();
            tbxRaca = new TextBox();
            tbxEspecie = new TextBox();
            tbxNome = new TextBox();
            pnlCabecalho.SuspendLayout();
            pnlAcoes.SuspendLayout();
            pnlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(800, 76);
            pnlCabecalho.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(90, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cadastro de Pet";
            // 
            // pnlAcoes
            // 
            pnlAcoes.Controls.Add(btnCancelar);
            pnlAcoes.Controls.Add(btnCadastrar);
            pnlAcoes.Dock = DockStyle.Bottom;
            pnlAcoes.Location = new Point(0, 370);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(800, 80);
            pnlAcoes.TabIndex = 1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(421, 26);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(306, 26);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 0;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // pnlCadastro
            // 
            pnlCadastro.Controls.Add(lblTutor);
            pnlCadastro.Controls.Add(lblTipoPelagem);
            pnlCadastro.Controls.Add(lblPeso);
            pnlCadastro.Controls.Add(lblCor);
            pnlCadastro.Controls.Add(lblIdade);
            pnlCadastro.Controls.Add(lblRaca);
            pnlCadastro.Controls.Add(lblEspecie);
            pnlCadastro.Controls.Add(lblNome);
            pnlCadastro.Controls.Add(tbxIdade);
            pnlCadastro.Controls.Add(cmbTutor);
            pnlCadastro.Controls.Add(tbxTipoPelagem);
            pnlCadastro.Controls.Add(tbxPeso);
            pnlCadastro.Controls.Add(tbxCor);
            pnlCadastro.Controls.Add(tbxRaca);
            pnlCadastro.Controls.Add(tbxEspecie);
            pnlCadastro.Controls.Add(tbxNome);
            pnlCadastro.Dock = DockStyle.Fill;
            pnlCadastro.Location = new Point(0, 76);
            pnlCadastro.Name = "pnlCadastro";
            pnlCadastro.Size = new Size(800, 294);
            pnlCadastro.TabIndex = 2;
            // 
            // lblTutor
            // 
            lblTutor.AutoSize = true;
            lblTutor.Location = new Point(524, 161);
            lblTutor.Name = "lblTutor";
            lblTutor.Size = new Size(36, 15);
            lblTutor.TabIndex = 15;
            lblTutor.Text = "Tutor";
            // 
            // lblTipoPelagem
            // 
            lblTipoPelagem.AutoSize = true;
            lblTipoPelagem.Location = new Point(524, 113);
            lblTipoPelagem.Name = "lblTipoPelagem";
            lblTipoPelagem.Size = new Size(53, 15);
            lblTipoPelagem.TabIndex = 14;
            lblTipoPelagem.Text = "Pelagem";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(524, 66);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(32, 15);
            lblPeso.TabIndex = 13;
            lblPeso.Text = "Peso";
            // 
            // lblCor
            // 
            lblCor.AutoSize = true;
            lblCor.Location = new Point(524, 18);
            lblCor.Name = "lblCor";
            lblCor.Size = new Size(26, 15);
            lblCor.TabIndex = 12;
            lblCor.Text = "Cor";
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Location = new Point(49, 161);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(36, 15);
            lblIdade.TabIndex = 11;
            lblIdade.Text = "Idade";
            // 
            // lblRaca
            // 
            lblRaca.AutoSize = true;
            lblRaca.Location = new Point(49, 113);
            lblRaca.Name = "lblRaca";
            lblRaca.Size = new Size(32, 15);
            lblRaca.TabIndex = 10;
            lblRaca.Text = "Raça";
            // 
            // lblEspecie
            // 
            lblEspecie.AutoSize = true;
            lblEspecie.Location = new Point(49, 66);
            lblEspecie.Name = "lblEspecie";
            lblEspecie.Size = new Size(46, 15);
            lblEspecie.TabIndex = 9;
            lblEspecie.Text = "Especie";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(49, 18);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 8;
            lblNome.Text = "Nome";
            // 
            // tbxIdade
            // 
            tbxIdade.Location = new Point(49, 179);
            tbxIdade.Name = "tbxIdade";
            tbxIdade.Size = new Size(222, 23);
            tbxIdade.TabIndex = 7;
            // 
            // cmbTutor
            // 
            cmbTutor.FormattingEnabled = true;
            cmbTutor.Location = new Point(524, 179);
            cmbTutor.Name = "cmbTutor";
            cmbTutor.Size = new Size(222, 23);
            cmbTutor.TabIndex = 6;
            // 
            // tbxTipoPelagem
            // 
            tbxTipoPelagem.Location = new Point(524, 131);
            tbxTipoPelagem.Name = "tbxTipoPelagem";
            tbxTipoPelagem.Size = new Size(222, 23);
            tbxTipoPelagem.TabIndex = 5;
            // 
            // tbxPeso
            // 
            tbxPeso.Location = new Point(524, 84);
            tbxPeso.Name = "tbxPeso";
            tbxPeso.Size = new Size(222, 23);
            tbxPeso.TabIndex = 4;
            // 
            // tbxCor
            // 
            tbxCor.Location = new Point(524, 36);
            tbxCor.Name = "tbxCor";
            tbxCor.Size = new Size(222, 23);
            tbxCor.TabIndex = 3;
            // 
            // tbxRaca
            // 
            tbxRaca.Location = new Point(49, 131);
            tbxRaca.Name = "tbxRaca";
            tbxRaca.Size = new Size(222, 23);
            tbxRaca.TabIndex = 2;
            // 
            // tbxEspecie
            // 
            tbxEspecie.Location = new Point(49, 84);
            tbxEspecie.Name = "tbxEspecie";
            tbxEspecie.Size = new Size(222, 23);
            tbxEspecie.TabIndex = 1;
            // 
            // tbxNome
            // 
            tbxNome.Location = new Point(49, 36);
            tbxNome.Name = "tbxNome";
            tbxNome.Size = new Size(222, 23);
            tbxNome.TabIndex = 0;
            // 
            // FrmCadastrarPet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlCadastro);
            Controls.Add(pnlAcoes);
            Controls.Add(pnlCabecalho);
            Name = "FrmCadastrarPet";
            Text = "FrmCadastrarPet";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            pnlAcoes.ResumeLayout(false);
            pnlCadastro.ResumeLayout(false);
            pnlCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblTitulo;
        private Panel pnlAcoes;
        private Button btnCancelar;
        private Button btnCadastrar;
        private Panel pnlCadastro;
        private TextBox tbxNome;
        private ComboBox cmbTutor;
        private TextBox tbxTipoPelagem;
        private TextBox tbxPeso;
        private TextBox tbxCor;
        private TextBox tbxRaca;
        private TextBox tbxEspecie;
        private TextBox tbxIdade;
        private Label lblEspecie;
        private Label lblNome;
        private Label lblTutor;
        private Label lblTipoPelagem;
        private Label lblPeso;
        private Label lblCor;
        private Label lblIdade;
        private Label lblRaca;
    }
}