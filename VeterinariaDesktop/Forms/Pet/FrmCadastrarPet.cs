
using System;
using System.Windows.Forms;
using VeterinariaDesktop.Helpers;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;
using VeterinariaDesktop.Helpers;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmCadastrarPet : Form
    {
        public FrmCadastrarPet()
        {
            InitializeComponent();
            CarregarTutores();
        }

        private void CarregarTutores()
        {
            TutorRepository tutorRepository = new TutorRepository();

            var tutores = tutorRepository.ListarTodos();

            cmbTutor.DataSource = tutores;
            cmbTutor.DisplayMember = "NomeCompleto";
            cmbTutor.ValueMember = "Id";
        }


        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            
            if (!ConversorHelper.TentarConverterIdade(tbxIdade.Text, out int idade))
            {
                MessageBox.Show("Informe uma idade válida.");
                tbxIdade.Focus();
                return;
            }

            
            if (!ConversorHelper.TentarConverterPeso(tbxPeso.Text, out decimal peso))
            {
                MessageBox.Show("Informe um peso válido.");
                tbxPeso.Focus();
                return;
            }

            
            if (string.IsNullOrWhiteSpace(tbxNome.Text) ||
                string.IsNullOrWhiteSpace(tbxEspecie.Text) ||
                string.IsNullOrWhiteSpace(tbxRaca.Text) ||
                string.IsNullOrWhiteSpace(tbxCor.Text) ||
                string.IsNullOrWhiteSpace(tbxTipoPelagem.Text))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            if (cmbTutor.SelectedValue == null)
            {
                MessageBox.Show("Selecione um tutor.");
                return;
            }

          
            Pet pet = new Pet
            {
                Nome = tbxNome.Text.Trim(),
                Idade = idade,
                Especie = tbxEspecie.Text.Trim(),
                Raca = tbxRaca.Text.Trim(),
                Cor = tbxCor.Text.Trim(),
                Peso = peso,
                TipoPelagem = tbxTipoPelagem.Text.Trim(),
                fk_Tutor_Id = Convert.ToInt32(cmbTutor.SelectedValue)
            };

        
            PetRepository petRepository = new PetRepository();

            bool sucesso = petRepository.Cadastrar(pet);

            if (sucesso)
            {
                MessageBox.Show("Pet cadastrado com sucesso!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Não foi possível cadastrar o Pet.");
            }
        }

    }
}
