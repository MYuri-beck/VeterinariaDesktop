namespace VeterinariaDesktop.Forms
{
    partial class FrmPet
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
            tbxPesquisa = new TextBox();
            lblTitulo = new Label();
            pnlAcoes = new Panel();
            btnExcluir = new Button();
            btnEditar = new Button();
            btnCadastrar = new Button();
            dgvPets = new DataGridView();
            colNome = new DataGridViewTextBoxColumn();
            colEspecie = new DataGridViewTextBoxColumn();
            colRaca = new DataGridViewTextBoxColumn();
            colIdade = new DataGridViewTextBoxColumn();
            colPeso = new DataGridViewTextBoxColumn();
            colTutor = new DataGridViewTextBoxColumn();
            pnlCabecalho.SuspendLayout();
            pnlAcoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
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
            pnlCabecalho.TabIndex = 1;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPesquisar.Location = new Point(667, 54);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(122, 23);
            btnPesquisar.TabIndex = 2;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // tbxPesquisa
            // 
            tbxPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbxPesquisa.Location = new Point(12, 54);
            tbxPesquisa.Name = "tbxPesquisa";
            tbxPesquisa.PlaceholderText = "Digite CPF do tutor";
            tbxPesquisa.Size = new Size(649, 23);
            tbxPesquisa.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(129, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gerenciamento de Pets";
            // 
            // pnlAcoes
            // 
            pnlAcoes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAcoes.Controls.Add(btnExcluir);
            pnlAcoes.Controls.Add(btnEditar);
            pnlAcoes.Controls.Add(btnCadastrar);
            pnlAcoes.Location = new Point(0, 379);
            pnlAcoes.Name = "pnlAcoes";
            pnlAcoes.Size = new Size(800, 71);
            pnlAcoes.TabIndex = 2;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExcluir.AutoSize = true;
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Location = new Point(667, 15);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(101, 27);
            btnExcluir.TabIndex = 6;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEditar.AutoSize = true;
            btnEditar.BackColor = Color.Orange;
            btnEditar.Location = new Point(560, 15);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(101, 27);
            btnEditar.TabIndex = 5;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCadastrar.AutoSize = true;
            btnCadastrar.BackColor = Color.LightGreen;
            btnCadastrar.Location = new Point(459, 15);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(95, 27);
            btnCadastrar.TabIndex = 7;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // dgvPets
            // 
            dgvPets.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPets.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvPets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPets.Columns.AddRange(new DataGridViewColumn[] { colNome, colEspecie, colRaca, colIdade, colPeso, colTutor });
            dgvPets.Location = new Point(0, 100);
            dgvPets.Name = "dgvPets";
            dgvPets.Size = new Size(800, 273);
            dgvPets.TabIndex = 3;
            // 
            // colNome
            // 
            colNome.DataPropertyName = "Nome";
            colNome.HeaderText = "Nome";
            colNome.Name = "colNome";
            // 
            // colEspecie
            // 
            colEspecie.DataPropertyName = "Especie";
            colEspecie.HeaderText = "Espécie";
            colEspecie.Name = "colEspecie";
            // 
            // colRaca
            // 
            colRaca.DataPropertyName = "Raca";
            colRaca.HeaderText = "Raça";
            colRaca.Name = "colRaca";
            // 
            // colIdade
            // 
            colIdade.DataPropertyName = "Idade";
            colIdade.HeaderText = "Idade";
            colIdade.Name = "colIdade";
            // 
            // colPeso
            // 
            colPeso.DataPropertyName = "Peso";
            colPeso.HeaderText = "Peso";
            colPeso.Name = "colPeso";
            // 
            // colTutor
            // 
            colTutor.DataPropertyName = "NomeTutor";
            colTutor.HeaderText = "Tutor";
            colTutor.Name = "colTutor";
            // 
            // FrmPet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvPets);
            Controls.Add(pnlCabecalho);
            Controls.Add(pnlAcoes);
            Name = "FrmPet";
            Text = "FrmPet";
            Load += FrmPet_Load;
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            pnlAcoes.ResumeLayout(false);
            pnlAcoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Button btnPesquisar;
        private TextBox tbxPesquisa;
        private Label lblTitulo;
        private Button btnExcluir;
        private Panel pnlAcoes;
        private Button btnCadastrar;
        private Button btnEditar;
        private DataGridView dgvPets;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colEspecie;
        private DataGridViewTextBoxColumn colRaca;
        private DataGridViewTextBoxColumn colIdade;
        private DataGridViewTextBoxColumn colPeso;
        private DataGridViewTextBoxColumn colTutor;
    }
}