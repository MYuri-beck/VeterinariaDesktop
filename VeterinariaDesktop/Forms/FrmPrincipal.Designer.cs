namespace VeterinariaDesktop.Forms
{
    partial class FrmPrincipal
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
            pnlMenu = new Panel();
            button1 = new Button();
            btnAgendamentos = new Button();
            btnPets = new Button();
            btnTutores = new Button();
            lblTitulo = new Label();
            pnlConteudo = new Panel();
            label1 = new Label();
            lblBoasVindas = new Label();
            pnlMenu.SuspendLayout();
            pnlConteudo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.Indigo;
            pnlMenu.Controls.Add(button1);
            pnlMenu.Controls.Add(btnAgendamentos);
            pnlMenu.Controls.Add(btnPets);
            pnlMenu.Controls.Add(btnTutores);
            pnlMenu.Controls.Add(lblTitulo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(220, 561);
            pnlMenu.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Crimson;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(20, 493);
            button1.Name = "button1";
            button1.Size = new Size(180, 40);
            button1.TabIndex = 5;
            button1.Text = "Sair";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnAgendamentos
            // 
            btnAgendamentos.BackColor = Color.MediumPurple;
            btnAgendamentos.FlatStyle = FlatStyle.Flat;
            btnAgendamentos.Location = new Point(20, 193);
            btnAgendamentos.Name = "btnAgendamentos";
            btnAgendamentos.Size = new Size(180, 40);
            btnAgendamentos.TabIndex = 4;
            btnAgendamentos.Text = "Agendamentos";
            btnAgendamentos.UseVisualStyleBackColor = false;
            btnAgendamentos.Click += btnAgendamentos_Click;
            // 
            // btnPets
            // 
            btnPets.BackColor = Color.MediumPurple;
            btnPets.FlatStyle = FlatStyle.Flat;
            btnPets.Location = new Point(20, 128);
            btnPets.Name = "btnPets";
            btnPets.Size = new Size(180, 40);
            btnPets.TabIndex = 3;
            btnPets.Text = "Pets";
            btnPets.UseVisualStyleBackColor = false;
            btnPets.Click += btnPets_Click;
            // 
            // btnTutores
            // 
            btnTutores.BackColor = Color.MediumPurple;
            btnTutores.FlatStyle = FlatStyle.Flat;
            btnTutores.Location = new Point(20, 64);
            btnTutores.Name = "btnTutores";
            btnTutores.Size = new Size(180, 40);
            btnTutores.TabIndex = 2;
            btnTutores.Text = "Tutores";
            btnTutores.UseVisualStyleBackColor = false;
            btnTutores.Click += btnTutores_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(33, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(154, 30);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "VETERINÁRIA";
            // 
            // pnlConteudo
            // 
            pnlConteudo.Controls.Add(label1);
            pnlConteudo.Controls.Add(lblBoasVindas);
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.Location = new Point(220, 0);
            pnlConteudo.Name = "pnlConteudo";
            pnlConteudo.Size = new Size(764, 561);
            pnlConteudo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(203, 41);
            label1.Name = "label1";
            label1.Size = new Size(356, 20);
            label1.TabIndex = 4;
            label1.Text = "Selecione uma opção do menu lateral para começar";
            // 
            // lblBoasVindas
            // 
            lblBoasVindas.AutoSize = true;
            lblBoasVindas.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBoasVindas.Location = new Point(197, 11);
            lblBoasVindas.Name = "lblBoasVindas";
            lblBoasVindas.Size = new Size(368, 30);
            lblBoasVindas.TabIndex = 3;
            lblBoasVindas.Text = "Bem-Vindo ao Sistema Veterinário";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(984, 561);
            Controls.Add(pnlConteudo);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1000, 600);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Veterinário";
            WindowState = FormWindowState.Maximized;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlConteudo.ResumeLayout(false);
            pnlConteudo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblTitulo;
        private Button button1;
        private Button btnAgendamentos;
        private Button btnPets;
        private Button btnTutores;
        private Panel pnlConteudo;
        private Label label1;
        private Label lblBoasVindas;
    }
}