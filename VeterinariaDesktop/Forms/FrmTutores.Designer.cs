
namespace VeterinariaDesktop.Forms
{
    partial class FrmTutores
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

        private void InitializeComponent()
        {
            pnlCabecalho = new Panel();
            btnPesquisar = new Button();
            tbxPesquisa = new TextBox();
            lblTitulo = new Label();
            pnlAcoes = new Panel();
            btnExcluir = new Button();
            btnEditar = new Button();
            panel1 = new Panel();
            dgvTutores = new DataGridView();
            pnlCabecalho.SuspendLayout();
            pnlAcoes.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTutores).BeginInit();
            SuspendLayout();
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
            pnlCabecalho.TabIndex = 0;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(639, 53);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(122, 23);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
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
            pnlAcoes.Controls.Add(btnExcluir);
            pnlAcoes.Controls.Add(btnEditar);
            pnlAcoes.Dock = DockStyle.Bottom;
            pnlAcoes.Location = new Point(0, 273);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(800, 77);
            pnlAcoes.TabIndex = 1;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(707, 29);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(81, 23);
            btnExcluir.TabIndex = 6;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(603, 29);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(81, 23);
            btnEditar.TabIndex = 5;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvTutores);
            panel1.Controls.Add(pnlAcoes);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 100);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 350);
            panel1.TabIndex = 2;
            // 
            // dgvTutores
            // 
            dgvTutores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTutores.Dock = DockStyle.Fill;
            dgvTutores.Location = new Point(0, 0);
            dgvTutores.Name = "dgvTutores";
            dgvTutores.Size = new Size(800, 273);
            dgvTutores.TabIndex = 2;
            // 
            // FrmTutores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(pnlCabecalho);
            Name = "FrmTutores";
            Text = "FrmTutores";
            Load += FrmTutores_Load;
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            pnlAcoes.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTutores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Button btnPesquisar;
        private TextBox tbxPesquisa;
        private Label lblTitulo;
        private Panel pnlAcoes;
        private Button btnEditar;
        private Button btnExcluir;
        private Panel panel1;
        private DataGridView dgvTutores;
    }
}
