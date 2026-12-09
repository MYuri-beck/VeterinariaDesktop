using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VeterinariaDesktop.Forms;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void AbrirFormulario(Form formulario)
        {
            pnlConteudo.Controls.Clear(); //Remove os controles da tela anterior

            formulario.TopLevel = false; //Permite incorporar o formulário a outro controle.
            formulario.FormBorderStyle = FormBorderStyle.None; //Remove a borda da janela interna.
            formulario.Dock = DockStyle.Fill; //Faz o formulário ocupar todo o painel.

            pnlConteudo.Controls.Add(formulario); //	Adiciona o formulário ao painel.
            formulario.Show(); //Exibe o formulário.
        }

        private void btnTutores_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmTutores());
        }

        private void btnPets_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPet());
        }

        private void btnAgendamentos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmAgendamento());
        }

        
    }
}
