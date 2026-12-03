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

            MessageBox.Show($"Resultado: {resultado}");

            if (resultado == DialogResult.OK)
            {
                CarregarTutores();
            }
        }
    }
}
