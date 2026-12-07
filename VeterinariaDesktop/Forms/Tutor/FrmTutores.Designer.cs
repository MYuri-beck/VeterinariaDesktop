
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
            dgvTutores = new DataGridView();
            panel1 = new Panel();
            btnEditar = new Button();
            btnExcluir = new Button();
            btnCadastrar = new Button();
            pnlAcoes = new Panel();
            lblTitulo = new Label();
            tbxPesquisa = new TextBox();
            btnPesquisar = new Button();
            pnlCabecalho = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvTutores).BeginInit();
            panel1.SuspendLayout();
            pnlAcoes.SuspendLayout();
            pnlCabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTutores
            // 
            dgvTutores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTutores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTutores.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTutores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTutores.Location = new Point(-3, 0);
            dgvTutores.Name = "dgvTutores";
            dgvTutores.Size = new Size(800, 173);
            dgvTutores.TabIndex = 2;
            dgvTutores.CellContentClick += dgvTutores_CellContentClick;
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
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditar.AutoSize = true;
            btnEditar.BackColor = Color.Orange;
            btnEditar.Location = new Point(583, 25);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(101, 27);
            btnEditar.TabIndex = 5;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnCadastrar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExcluir.AutoSize = true;
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Location = new Point(687, 25);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(101, 27);
            btnExcluir.TabIndex = 6;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnCadastrar_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCadastrar.AutoSize = true;
            btnCadastrar.BackColor = Color.LightGreen;
            btnCadastrar.Location = new Point(485, 25);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(95, 27);
            btnCadastrar.TabIndex = 7;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // pnlAcoes
            // 
            pnlAcoes.Controls.Add(btnCadastrar);
            pnlAcoes.Controls.Add(btnExcluir);
            pnlAcoes.Controls.Add(btnEditar);
            pnlAcoes.Dock = DockStyle.Bottom;
            pnlAcoes.Location = new Point(0, 273);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(800, 77);
            pnlAcoes.TabIndex = 1;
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
            // tbxPesquisa
            // 
            tbxPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbxPesquisa.Location = new Point(12, 54);
            tbxPesquisa.Name = "tbxPesquisa";
            tbxPesquisa.PlaceholderText = "Digite o nome ou CPF do tutor";
            tbxPesquisa.Size = new Size(588, 23);
            tbxPesquisa.TabIndex = 1;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPesquisar.Location = new Point(639, 53);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(122, 23);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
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
            ((System.ComponentModel.ISupportInitialize)dgvTutores).EndInit();
            panel1.ResumeLayout(false);
            pnlAcoes.ResumeLayout(false);
            pnlAcoes.PerformLayout();
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvTutores;
        private Panel panel1;
        private Panel pnlAcoes;
        private Button btnCadastrar;
        private Button btnExcluir;
        private Button btnEditar;
        private Label lblTitulo;
        private TextBox tbxPesquisa;
        private Button btnPesquisar;
        private Panel pnlCabecalho;
    }
}
