namespace VeterinariaDesktop.Forms
{
    partial class FrmEditarPet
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
            btnCancelar = new Button();
            btnConfirmar = new Button();
            pnlAcoes = new Panel();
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
            pnlCabecalho = new Panel();
            lblTitulo = new Label();
            pnlAcoes.SuspendLayout();
            pnlCabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(421, 26);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(306, 26);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 0;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // pnlAcoes
            // 
            pnlAcoes.Controls.Add(btnCancelar);
            pnlAcoes.Controls.Add(btnConfirmar);
            pnlAcoes.Dock = DockStyle.Bottom;
            pnlAcoes.Location = new Point(0, 370);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(800, 80);
            pnlAcoes.TabIndex = 2;
            // 
            // lblTutor
            // 
            lblTutor.AutoSize = true;
            lblTutor.Location = new Point(527, 276);
            lblTutor.Name = "lblTutor";
            lblTutor.Size = new Size(36, 15);
            lblTutor.TabIndex = 31;
            lblTutor.Text = "Tutor";
            // 
            // lblTipoPelagem
            // 
            lblTipoPelagem.AutoSize = true;
            lblTipoPelagem.Location = new Point(527, 228);
            lblTipoPelagem.Name = "lblTipoPelagem";
            lblTipoPelagem.Size = new Size(53, 15);
            lblTipoPelagem.TabIndex = 30;
            lblTipoPelagem.Text = "Pelagem";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(527, 181);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(32, 15);
            lblPeso.TabIndex = 29;
            lblPeso.Text = "Peso";
            // 
            // lblCor
            // 
            lblCor.AutoSize = true;
            lblCor.Location = new Point(527, 133);
            lblCor.Name = "lblCor";
            lblCor.Size = new Size(26, 15);
            lblCor.TabIndex = 28;
            lblCor.Text = "Cor";
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Location = new Point(52, 276);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(36, 15);
            lblIdade.TabIndex = 27;
            lblIdade.Text = "Idade";
            // 
            // lblRaca
            // 
            lblRaca.AutoSize = true;
            lblRaca.Location = new Point(52, 228);
            lblRaca.Name = "lblRaca";
            lblRaca.Size = new Size(32, 15);
            lblRaca.TabIndex = 26;
            lblRaca.Text = "Raça";
            // 
            // lblEspecie
            // 
            lblEspecie.AutoSize = true;
            lblEspecie.Location = new Point(52, 181);
            lblEspecie.Name = "lblEspecie";
            lblEspecie.Size = new Size(46, 15);
            lblEspecie.TabIndex = 25;
            lblEspecie.Text = "Especie";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(52, 133);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 24;
            lblNome.Text = "Nome";
            // 
            // tbxIdade
            // 
            tbxIdade.Location = new Point(52, 294);
            tbxIdade.Name = "tbxIdade";
            tbxIdade.Size = new Size(222, 23);
            tbxIdade.TabIndex = 23;
            // 
            // cmbTutor
            // 
            cmbTutor.FormattingEnabled = true;
            cmbTutor.Location = new Point(527, 294);
            cmbTutor.Name = "cmbTutor";
            cmbTutor.Size = new Size(222, 23);
            cmbTutor.TabIndex = 22;
            // 
            // tbxTipoPelagem
            // 
            tbxTipoPelagem.Location = new Point(527, 246);
            tbxTipoPelagem.Name = "tbxTipoPelagem";
            tbxTipoPelagem.Size = new Size(222, 23);
            tbxTipoPelagem.TabIndex = 21;
            // 
            // tbxPeso
            // 
            tbxPeso.Location = new Point(527, 199);
            tbxPeso.Name = "tbxPeso";
            tbxPeso.Size = new Size(222, 23);
            tbxPeso.TabIndex = 20;
            // 
            // tbxCor
            // 
            tbxCor.Location = new Point(527, 151);
            tbxCor.Name = "tbxCor";
            tbxCor.Size = new Size(222, 23);
            tbxCor.TabIndex = 19;
            // 
            // tbxRaca
            // 
            tbxRaca.Location = new Point(52, 246);
            tbxRaca.Name = "tbxRaca";
            tbxRaca.Size = new Size(222, 23);
            tbxRaca.TabIndex = 18;
            // 
            // tbxEspecie
            // 
            tbxEspecie.Location = new Point(52, 199);
            tbxEspecie.Name = "tbxEspecie";
            tbxEspecie.Size = new Size(222, 23);
            tbxEspecie.TabIndex = 17;
            // 
            // tbxNome
            // 
            tbxNome.Location = new Point(52, 151);
            tbxNome.Name = "tbxNome";
            tbxNome.Size = new Size(222, 23);
            tbxNome.TabIndex = 16;
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(800, 83);
            pnlCabecalho.TabIndex = 32;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(78, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Edição de Pet";
            // 
            // FrmEditarPet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlCabecalho);
            Controls.Add(lblTutor);
            Controls.Add(lblTipoPelagem);
            Controls.Add(lblPeso);
            Controls.Add(lblCor);
            Controls.Add(lblIdade);
            Controls.Add(lblRaca);
            Controls.Add(lblEspecie);
            Controls.Add(lblNome);
            Controls.Add(tbxIdade);
            Controls.Add(cmbTutor);
            Controls.Add(tbxTipoPelagem);
            Controls.Add(tbxPeso);
            Controls.Add(tbxCor);
            Controls.Add(tbxRaca);
            Controls.Add(tbxEspecie);
            Controls.Add(tbxNome);
            Controls.Add(pnlAcoes);
            Name = "FrmEditarPet";
            Text = "FrmEditarPet";
            pnlAcoes.ResumeLayout(false);
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private Button btnCancelar;
        private Button btnConfirmar;
        private Panel pnlAcoes;
        private Label lblTutor;
        private Label lblTipoPelagem;
        private Label lblPeso;
        private Label lblCor;
        private Label lblIdade;
        private Label lblRaca;
        private Label lblEspecie;
        private Label lblNome;
        private TextBox tbxIdade;
        private ComboBox cmbTutor;
        private TextBox tbxTipoPelagem;
        private TextBox tbxPeso;
        private TextBox tbxCor;
        private TextBox tbxRaca;
        private TextBox tbxEspecie;
        private TextBox tbxNome;
        private Panel pnlCabecalho;
        private Label lblTitulo;
    }
}