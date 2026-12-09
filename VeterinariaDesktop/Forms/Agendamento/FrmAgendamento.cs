
using System;
using System.Windows.Forms;
using VeterinariaDesktop.Models;
using VeterinariaDesktop.Repositories;

namespace VeterinariaDesktop.Forms
{
    public partial class FrmAgendamento : Form
    {
        private readonly AgendamentoRepository _agendamentoRepository = new AgendamentoRepository();

        public FrmAgendamento()
        {
            InitializeComponent();
            ConfigurarColunas();
            CarregarAgendamentos();
        }

        private void ConfigurarColunas()
        {
            dgvAgendamentos.AutoGenerateColumns = false;
            dgvAgendamentos.Columns.Clear();

            dgvAgendamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProtocolo",
                HeaderText = "Protocolo",
                DataPropertyName = "Protocolo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAgendamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colData",
                HeaderText = "Data e Horário",
                DataPropertyName = "Data",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm"
                },
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAgendamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPet",
                HeaderText = "Pet",
                DataPropertyName = "NomePet",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAgendamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTutor",
                HeaderText = "Tutor",
                DataPropertyName = "NomeTutor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void CarregarAgendamentos()
        {
            dgvAgendamentos.DataSource = _agendamentoRepository.ListarTodos();
        }

        private Agendamento ObterAgendamentoSelecionado()
        {
            if (dgvAgendamentos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um agendamento primeiro.");
                return null;
            }

            return (Agendamento)dgvAgendamentos.CurrentRow.DataBoundItem;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string pesquisa = tbxPesquisar.Text.Trim();

            if (string.IsNullOrWhiteSpace(pesquisa))
            {
                CarregarAgendamentos();
                return;
            }

            dgvAgendamentos.DataSource = _agendamentoRepository.Buscar(pesquisa);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Agendamento agendamento = ObterAgendamentoSelecionado();

            if (agendamento == null)
                return;

            DialogResult resposta = MessageBox.Show(
                $"Deseja realmente excluir o agendamento {agendamento.Protocolo}?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                bool excluido = _agendamentoRepository.Excluir(agendamento.Id);

                if (excluido)
                {
                    MessageBox.Show("Agendamento excluído com sucesso!");
                    CarregarAgendamentos();
                }
                else
                {
                    MessageBox.Show("Não foi possível excluir o agendamento.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Não foi possível excluir este agendamento.",
                    "Erro na exclusão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            using var formulario = new FrmCadastrarAgendamento();

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                CarregarAgendamentos();
            }
        }
    }
}

