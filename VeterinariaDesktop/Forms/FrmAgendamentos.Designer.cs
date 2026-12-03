namespace VeterinariaDesktop.Forms
{
    partial class FrmAgendamentos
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
            dataGridView1 = new DataGridView();
            pnlCabecalho = new Panel();
            btnPesquisar = new Button();
            tbxPesquisa = new TextBox();
            lblTitulo = new Label();
            pnlAcoes = new Panel();
            button2 = new Button();
            button1 = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlCabecalho.SuspendLayout();
            pnlAcoes.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 373);
            dataGridView1.TabIndex = 2;
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(btnPesquisar);
            pnlCabecalho.Controls.Add(tbxPesquisa);
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(800, 100);
            pnlCabecalho.TabIndex = 3;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(639, 53);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(122, 23);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            // 
            // tbxPesquisa
            // 
            tbxPesquisa.Location = new Point(12, 54);
            tbxPesquisa.Name = "tbxPesquisa";
            tbxPesquisa.PlaceholderText = "Digite o nome ou CPF do tutor";
            tbxPesquisa.Size = new Size(588, 23);
            tbxPesquisa.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(147, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gerenciamento de Tutores";
            // 
            // pnlAcoes
            // 
            pnlAcoes.Controls.Add(button2);
            pnlAcoes.Controls.Add(button1);
            pnlAcoes.Dock = DockStyle.Bottom;
            pnlAcoes.Location = new Point(0, 373);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(800, 77);
            pnlAcoes.TabIndex = 1;
            // 
            // button2
            // 
            button2.Location = new Point(707, 29);
            button2.Name = "button2";
            button2.Size = new Size(81, 23);
            button2.TabIndex = 6;
            button2.Text = "Pesquisar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(603, 29);
            button1.Name = "button1";
            button1.Size = new Size(81, 23);
            button1.TabIndex = 5;
            button1.Text = "Pesquisar";
            button1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(pnlAcoes);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 4;
            // 
            // FrmAgendamentos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlCabecalho);
            Controls.Add(panel1);
            Name = "FrmAgendamentos";
            Text = "FrmAgendamentos";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            pnlAcoes.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel pnlCabecalho;
        private Button btnPesquisar;
        private TextBox tbxPesquisa;
        private Label lblTitulo;
        private Panel pnlAcoes;
        private Button button2;
        private Button button1;
        private Panel panel1;
    }
}