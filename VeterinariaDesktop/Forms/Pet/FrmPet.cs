
using System;
using System.Windows.Forms;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;
using VeterinariaDesktop.Helpers;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmPet : Form
    {
        private readonly PetRepository _petRepository = new PetRepository();

        public FrmPet()
        {
            InitializeComponent();
            CarregarPets();
        }

        private void CarregarPets()
        {
            dgvPets.AutoGenerateColumns = false;
            dgvPets.DataSource = _petRepository.ListarTodos();
        }

        private Pet ObterPetSelecionado()
        {
            if (dgvPets.CurrentRow == null)
            {
                MessageBox.Show("Selecione um pet primeiro.");
                return null;
            }

            return (Pet)dgvPets.CurrentRow.DataBoundItem;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Pet pet = ObterPetSelecionado();

            if (pet == null)
                return;

            DialogResult resposta = MessageBox.Show(
                $"Deseja realmente excluir o pet {pet.Nome}?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                bool excluido = _petRepository.Excluir(pet.Id);

                if (excluido)
                {
                    MessageBox.Show("Pet excluído com sucesso!");
                    CarregarPets();
                }
                else
                {
                    MessageBox.Show("Não foi possível excluir o pet.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Não foi possível excluir este pet. Verifique se existem agendamentos associados a ele.",
                    "Erro na exclusão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            using var formulario = new FrmCadastrarPet();

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                CarregarPets();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Pet pet = ObterPetSelecionado();

            if (pet == null)
                return;

            using var formulario = new FrmEditarPet(pet);

            DialogResult resultado = formulario.ShowDialog(this);

            if (resultado == DialogResult.OK)
            {
                CarregarPets();
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string cpf = CpfHelper.ObterSomenteNumeros(tbxPesquisa.Text);

            if (string.IsNullOrWhiteSpace(cpf))
            {
                MessageBox.Show("Informe algum número do CPF para pesquisar.");
                return;
            }

            dgvPets.DataSource = _petRepository.BuscarPorCpfTutor(cpf);
        }

        private void FrmPet_Load(object sender, EventArgs e)
        {

        }
    }
}
