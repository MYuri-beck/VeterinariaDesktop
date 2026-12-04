
using System;
using System.Windows.Forms;
using VeterinariaDesktop.Helpers;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;
using VeterinariaDesktop.Validators;

namespace VeterinariaDesktop
{
    public partial class FrmCadastrarTutor : Form
    {
        private readonly TutorRepository _tutorRepository = new TutorRepository();

        public FrmCadastrarTutor()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Tutor tutor = new Tutor
            {
                Nome = tbxNome.Text.Trim(),
                Sobrenome = tbxSobrenome.Text.Trim(),
                CPF = CpfHelper.ObterSomenteNumeros(tbxCPF.Text),
                Endereco = tbxEndereco.Text.Trim(),
                Telefone = tbxTelefone.Text.Trim(),
                Email = tbxEmail.Text.Trim()
            };

            if (!TutorValidator.ValidarCampos(tutor))
            {
                MessageBox.Show(
                    "Preencha corretamente os campos obrigatórios e informe um CPF com 11 números.",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                bool cadastrado = _tutorRepository.Cadastrar(tutor);

                if (cadastrado)
                {
                    MessageBox.Show("Tutor cadastrado com sucesso!");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível cadastrar o tutor.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Erro ao cadastrar. Verifique se o CPF já está cadastrado.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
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
