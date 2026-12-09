
namespace VeterinariaDesktop.Forms
{
    partial class FrmCadastrarAgendamento
    {
        private System.ComponentModel.IContainer components = null;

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
            panel1 = new Panel();
            lblTitulo = new Label();
            panel2 = new Panel();
            btnCancelar = new Button();
            btnAgendar = new Button();
            panel3 = new Panel();
            dtpDataHora = new DateTimePicker();
            cmbPet = new ComboBox();
            lblData = new Label();
            lblPet = new Label();
            tbxCpfTutor = new TextBox();
            lblCpfTutor = new Label();
            dateTimePicker1 = new DateTimePicker();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SlateBlue;
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 69);
            panel1.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.ForeColor = SystemColors.Window;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(115, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Novo Agendamento";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCancelar);
            panel2.Controls.Add(btnAgendar);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 374);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 76);
            panel2.TabIndex = 1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(437, 25);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAgendar
            // 
            btnAgendar.Location = new Point(262, 25);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(75, 23);
            btnAgendar.TabIndex = 0;
            btnAgendar.Text = "Agendar";
            btnAgendar.UseVisualStyleBackColor = true;
            btnAgendar.Click += btnAgendar_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dateTimePicker1);
            panel3.Controls.Add(dtpDataHora);
            panel3.Controls.Add(cmbPet);
            panel3.Controls.Add(lblData);
            panel3.Controls.Add(lblPet);
            panel3.Controls.Add(tbxCpfTutor);
            panel3.Controls.Add(lblCpfTutor);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 69);
            panel3.Name = "panel3";
            panel3.Size = new Size(800, 305);
            panel3.TabIndex = 2;
            // 
            // dtpDataHora
            // 
            dtpDataHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDataHora.Format = DateTimePickerFormat.Custom;
            dtpDataHora.Location = new Point(281, 157);
            dtpDataHora.Name = "dtpDataHora";
            dtpDataHora.Size = new Size(238, 23);
            dtpDataHora.TabIndex = 11;
            // 
            // cmbPet
            // 
            cmbPet.FormattingEnabled = true;
            cmbPet.Location = new Point(281, 94);
            cmbPet.Name = "cmbPet";
            cmbPet.Size = new Size(238, 23);
            cmbPet.TabIndex = 10;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new Point(370, 138);
            lblData.Name = "lblData";
            lblData.Size = new Size(60, 15);
            lblData.TabIndex = 8;
            lblData.Text = "Data/hora";
            // 
            // lblPet
            // 
            lblPet.AutoSize = true;
            lblPet.Location = new Point(388, 76);
            lblPet.Name = "lblPet";
            lblPet.Size = new Size(24, 15);
            lblPet.TabIndex = 6;
            lblPet.Text = "Pet";
            // 
            // tbxCpfTutor
            // 
            tbxCpfTutor.Location = new Point(281, 31);
            tbxCpfTutor.Name = "tbxCpfTutor";
            tbxCpfTutor.Size = new Size(238, 23);
            tbxCpfTutor.TabIndex = 5;
            // 
            // lblCpfTutor
            // 
            lblCpfTutor.AutoSize = true;
            lblCpfTutor.Location = new Point(343, 13);
            lblCpfTutor.Name = "lblCpfTutor";
            lblCpfTutor.Size = new Size(114, 15);
            lblCpfTutor.TabIndex = 4;
            lblCpfTutor.Text = "Digite o cpf do tutor";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(394, 228);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 12;
            // 
            // FrmCadastrarAgendamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmCadastrarAgendamento";
            Text = "FrmCadastrarAgendamento";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitulo;
        private Panel panel2;
        private Button btnCancelar;
        private Button btnAgendar;
        private Panel panel3;
        private DateTimePicker dtpDataHora;
        private ComboBox cmbPet;
        private Label lblData;
        private Label lblPet;
        private TextBox tbxCpfTutor;
        private Label lblCpfTutor;
        private DateTimePicker dateTimePicker1;
    }
}
