using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;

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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            _tutor.Nome = tbxNome.Text;
            _tutor.Sobrenome = tbxSobrenome.Text;
            _tutor.CPF = tbxCPF.Text;
            _tutor.Endereco = tbxEndereco.Text;
            _tutor.Telefone = tbxTelefone.Text;
            _tutor.Email = tbxEmail.Text;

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

        public FrmEditarTutor(Tutor tutor) : this()
{
            _tutor = tutor;

            MessageBox.Show(
                $"Nome: {_tutor.Nome}\n" +
                $"Sobrenome: {_tutor.Sobrenome}\n" +
                $"CPF: {_tutor.CPF}"
            );

            tbxNome.Text = _tutor.Nome;
            tbxSobrenome.Text = _tutor.Sobrenome;
            tbxCPF.Text = _tutor.CPF;
            tbxEndereco.Text = _tutor.Endereco;
            tbxTelefone.Text = _tutor.Telefone;
            tbxEmail.Text = _tutor.Email;
        }
    }
}
