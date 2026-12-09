namespace VeterinariaDesktop.Forms
{
    partial class FrmAgendamento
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
            btnPesquisar = new Button();
            tbxPesquisar = new TextBox();
            lblTitulo = new Label();
            panel1 = new Panel();
            btnCadastrar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            dgvAgendamentos = new DataGridView();
            pnlCabecalho.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAgendamentos).BeginInit();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(btnPesquisar);
            pnlCabecalho.Controls.Add(tbxPesquisar);
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(800, 86);
            pnlCabecalho.TabIndex = 0;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPesquisar.Location = new Point(671, 43);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(104, 23);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            // 
            // tbxPesquisar
            // 
            tbxPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbxPesquisar.Location = new Point(12, 44);
            tbxPesquisar.Name = "tbxPesquisar";
            tbxPesquisar.Size = new Size(617, 23);
            tbxPesquisar.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(188, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gerenciamento de Agendamentos";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCadastrar);
            panel1.Controls.Add(btnEditar);
            panel1.Controls.Add(btnExcluir);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 373);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 77);
            panel1.TabIndex = 1;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCadastrar.BackColor = Color.LightGreen;
            btnCadastrar.Location = new Point(481, 26);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 22);
            btnCadastrar.TabIndex = 2;
            btnCadastrar.Text = "Agendar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditar.BackColor = Color.Orange;
            btnEditar.Location = new Point(577, 26);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 22);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Location = new Point(671, 26);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 22);
            btnExcluir.TabIndex = 0;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // dgvAgendamentos
            // 
            dgvAgendamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgendamentos.Dock = DockStyle.Fill;
            dgvAgendamentos.Location = new Point(0, 86);
            dgvAgendamentos.Name = "dgvAgendamentos";
            dgvAgendamentos.Size = new Size(800, 287);
            dgvAgendamentos.TabIndex = 2;
            // 
            // FrmAgendamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAgendamentos);
            Controls.Add(panel1);
            Controls.Add(pnlCabecalho);
            Name = "FrmAgendamento";
            Text = "FrmAgendamento";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAgendamentos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Button btnPesquisar;
        private TextBox tbxPesquisar;
        private Label lblTitulo;
        private Panel panel1;
        private Button btnCadastrar;
        private Button button2;
        private Button btnExcluir;
        private Button btnEditar;
        private DataGridView dgvAgendamentos;
    }
}