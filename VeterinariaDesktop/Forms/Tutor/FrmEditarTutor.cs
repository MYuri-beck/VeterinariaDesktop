
using System;
using System.Windows.Forms;
using VeterinariaDesktop.Helpers;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;
using VeterinariaDesktop.Validators;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmEditarTutor : Form
    {
        private readonly TutorRepository _tutorRepository = new TutorRepository();
        private Tutor _tutor;

        public FrmEditarTutor()
        {
            InitializeComponent();
        }

        public FrmEditarTutor(Tutor tutor) : this()
        {
            _tutor = tutor;

            tbxNome.Text = _tutor.Nome;
            tbxSobrenome.Text = _tutor.Sobrenome;
            tbxCPF.Text = _tutor.CPF;
            tbxEndereco.Text = _tutor.Endereco;
            tbxTelefone.Text = _tutor.Telefone;
            tbxEmail.Text = _tutor.Email;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            Tutor tutorValidacao = new Tutor
            {
                Nome = tbxNome.Text.Trim(),
                Sobrenome = tbxSobrenome.Text.Trim(),
                CPF = tbxCPF.Text,
                Email = tbxEmail.Text.Trim()
            };

            if (!TutorValidator.ValidarCampos(tutorValidacao))
            {
                MessageBox.Show("Preencha corretamente os campos obrigatórios e informe um CPF com 11 números.");
                return;
            }

            _tutor.Nome = tbxNome.Text.Trim();
            _tutor.Sobrenome = tbxSobrenome.Text.Trim();
            _tutor.CPF = CpfHelper.ObterSomenteNumeros(tbxCPF.Text);
            _tutor.Endereco = tbxEndereco.Text.Trim();
            _tutor.Telefone = tbxTelefone.Text.Trim();
            _tutor.Email = tbxEmail.Text.Trim();

            bool atualizado = _tutorRepository.Atualizar(_tutor);

            if (atualizado)
            {
                MessageBox.Show("Tutor atualizado com sucesso!");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Não foi possível atualizar o tutor.");
            }
        }


        private void tbxCPF_TextChanged(object sender, EventArgs e)
        {
            string cpfFormatado = CpfHelper.Formatar(tbxCPF.Text);

            if (tbxCPF.Text != cpfFormatado)
            {
                tbxCPF.Text = cpfFormatado;
                tbxCPF.SelectionStart = tbxCPF.Text.Length;
            }
        }
    }
}
