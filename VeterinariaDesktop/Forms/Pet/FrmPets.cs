using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VeterinariaDesktop.Repositories;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmPets : Form
    {
        PetRepository _petRepository = new PetRepository();
        public FrmPets()
        {
            InitializeComponent();
            CarregarTodos();
        }


        private void CarregarTodos()
        {
            var pets = _petRepository.ListarTodos();

            dgvPets.AutoGenerateColumns = false;
            dgvPets.DataSource = pets;

            string resultado =
                $"Visível: {dgvPets.Visible}\n" +
                $"Tamanho: {dgvPets.Width} x {dgvPets.Height}\n" +
                $"Linhas: {dgvPets.Rows.Count}\n" +
                $"Colunas: {dgvPets.Columns.Count}\n" +
                $"Painel pai: {dgvPets.Parent?.Name}\n\n";

            foreach (DataGridViewColumn coluna in dgvPets.Columns)
            {
                resultado +=
                    $"Coluna: {coluna.Name}\n" +
                    $"Visível: {coluna.Visible}\n" +
                    $"Largura: {coluna.Width}\n" +
                    $"DataPropertyName: {coluna.DataPropertyName}\n\n";
            }

            MessageBox.Show(resultado);
        }



    }
}
