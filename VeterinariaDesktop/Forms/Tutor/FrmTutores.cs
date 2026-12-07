using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VeterinariaDesktop.Data;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmTutores : Form
    {
        public FrmTutores()
        {
            InitializeComponent();
            CarregarTutores();
        }

        private void FrmTutores_Load(object sender, EventArgs e)
        {

        }

        private readonly TutorRepository _tutorRepository = new TutorRepository();

        private void CarregarTutores()
        {
            dgvTutores.DataSource = _tutorRepository.ListarTodos();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string busca = tbxPesquisa.Text;

            dgvTutores.DataSource = _tutorRepository.Buscar(busca);
        }


        //métodos auxiliares gereais
        private Tutor ObterTutorSelecionado()
        {
            if (dgvTutores.CurrentRow == null)
            {
                MessageBox.Show("Selecione um tutor primeiro.");
                return null;
            }

            return (Tutor)dgvTutores.CurrentRow.DataBoundItem;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Tutor tutor = ObterTutorSelecionado();

            if (tutor == null)
                return;

            using var formulario = new FrmEditarTutor(tutor);

            DialogResult resultado = formulario.ShowDialog(this);

            if (resultado == DialogResult.OK)
            {
                CarregarTutores();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Tutor tutor = ObterTutorSelecionado();

            if (tutor == null)
                return;

            DialogResult resposta = MessageBox.Show(
                $"Deseja realmente excluir o tutor {tutor.Nome} {tutor.Sobrenome}?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                bool excluido = _tutorRepository.Excluir(tutor.Id);

                if (excluido)
                {
                    MessageBox.Show("Tutor excluído com sucesso!");
                    CarregarTutores();
                }
                else
                {
                    MessageBox.Show("Não foi possível excluir o tutor.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Não foi possível excluir este tutor. Verifique se existem pets associados a ele.",
                    "Erro na exclusão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            using (FrmCadastrarTutor formulario = new FrmCadastrarTutor())
            {
                if (formulario.ShowDialog() == DialogResult.OK)
                {
                    CarregarTutores();
                }
            }
        }

        private void dgvTutores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
