using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinariaDesktop.Helpers;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;

using AgendamentoModel = VeterinariaDesktop.Models.Agendamento;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmCadastrarAgendamento : Form
    {
        private readonly PetRepository _petRepository = new PetRepository();
        private readonly AgendamentoRepository _agendamentoRepository = new AgendamentoRepository();

        public FrmCadastrarAgendamento()
        {
            InitializeComponent();

            cmbPet.DataSource = null;
            cmbPet.Enabled = false;

            tbxCpfTutor.TextChanged += tbxCpfTutor_TextChanged;
        }

        private void FiltrarPetsPorCpf()
        {
            string cpf = CpfHelper.ObterSomenteNumeros(tbxCpfTutor.Text);

            cmbPet.DataSource = null;
            cmbPet.Enabled = false;

            if (string.IsNullOrWhiteSpace(cpf))
                return;

            List<Pet> pets = _petRepository.BuscarPorCpfTutor(cpf);

            cmbPet.DisplayMember = "Nome";
            cmbPet.ValueMember = "Id";
            cmbPet.DataSource = pets;

            cmbPet.SelectedIndex = -1;
            cmbPet.Enabled = pets.Count > 0;
        }

        private void tbxCpfTutor_TextChanged(object sender, EventArgs e)
        {
            FiltrarPetsPorCpf();
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            if (cmbPet.SelectedIndex == -1 || cmbPet.SelectedValue == null)
            {
                MessageBox.Show("Digite o CPF do tutor e selecione um pet.");
                return;
            }

            AgendamentoModel agendamento = new AgendamentoModel
            {
                Data = dtpDataHora.Value,
                fk_Pet_Id = Convert.ToInt32(cmbPet.SelectedValue)
            };

            try
            {
                agendamento.Protocolo = _agendamentoRepository.GerarProximoProtocolo();

                DialogResult resposta = MessageBox.Show(
                    $"Confirme os dados do agendamento:\n\n" +
                    $"Protocolo: {agendamento.Protocolo}\n" +
                    $"Pet: {cmbPet.Text}\n" +
                    $"Data e horário: {agendamento.Data:dd/MM/yyyy HH:mm}\n\n" +
                    "Deseja confirmar o agendamento?",
                    "Confirmar agendamento",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resposta != DialogResult.Yes)
                    return;

                bool cadastrado = _agendamentoRepository.Cadastrar(agendamento);

                if (cadastrado)
                {
                    MessageBox.Show("Agendamento realizado com sucesso!");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar o agendamento.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocorreu um erro ao realizar o agendamento:\n{ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}