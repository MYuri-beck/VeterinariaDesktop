
using System;
using System.Windows.Forms;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;
using VeterinariaDesktop.Helpers;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmEditarPet : Form
    {
        private readonly PetRepository petRepository = new PetRepository();
        private Pet _pet;

        public FrmEditarPet()
        {
            InitializeComponent();
        }

        public FrmEditarPet(Pet pet) : this()
        {
            _pet = pet;

            CarregarTutores();
            CarregarDadosPet();
        }

        private void CarregarTutores()
        {
            TutorRepository tutorRepository = new TutorRepository();

            cmbTutor.DataSource = tutorRepository.ListarTodos();
            cmbTutor.DisplayMember = "NomeCompleto";
            cmbTutor.ValueMember = "Id";
        }

        private void CarregarDadosPet()
        {
            tbxNome.Text = _pet.Nome;
            tbxIdade.Text = _pet.Idade.ToString();
            tbxEspecie.Text = _pet.Especie;
            tbxRaca.Text = _pet.Raca;
            tbxCor.Text = _pet.Cor;
            tbxPeso.Text = _pet.Peso.ToString();
            tbxTipoPelagem.Text = _pet.TipoPelagem;

            cmbTutor.SelectedValue = _pet.fk_Tutor_Id;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxNome.Text) ||
                string.IsNullOrWhiteSpace(tbxEspecie.Text) ||
                string.IsNullOrWhiteSpace(tbxRaca.Text) ||
                string.IsNullOrWhiteSpace(tbxCor.Text) ||
                string.IsNullOrWhiteSpace(tbxTipoPelagem.Text))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            if (!ConversorHelper.TentarConverterIdade(
                tbxIdade.Text, out int idade))
            {
                MessageBox.Show("Informe uma idade válida.");
                return;
            }

            if (!ConversorHelper.TentarConverterPeso(
                tbxPeso.Text, out decimal peso))
            {
                MessageBox.Show("Informe um peso válido.");
                return;
            }

            if (cmbTutor.SelectedValue == null)
            {
                MessageBox.Show("Selecione um tutor.");
                return;
            }

            // Atualiza o objeto com os novos valores
            _pet.Nome = tbxNome.Text.Trim();
            _pet.Idade = idade;
            _pet.Especie = tbxEspecie.Text.Trim();
            _pet.Raca = tbxRaca.Text.Trim();
            _pet.Cor = tbxCor.Text.Trim();
            _pet.Peso = peso;
            _pet.TipoPelagem = tbxTipoPelagem.Text.Trim();
            _pet.fk_Tutor_Id = Convert.ToInt32(cmbTutor.SelectedValue);

            try
            {
                bool sucesso = petRepository.Atualizar(_pet);

                if (sucesso)
                {
                    MessageBox.Show("Pet atualizado com sucesso!");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível atualizar o pet.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao atualizar o pet: " + ex.Message,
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
    }
}
