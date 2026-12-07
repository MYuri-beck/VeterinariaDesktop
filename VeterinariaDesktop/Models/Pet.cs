
namespace VeterinariaDesktop.Models
{
    public class Pet
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Especie { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public decimal Peso { get; set; }
        public string TipoPelagem { get; set; } = string.Empty;

        public int fk_Tutor_Id { get; set; }

        public Tutor Tutor { get; set; } = new Tutor();

        public string NomeTutor =>
    $"{Tutor?.Nome} {Tutor?.Sobrenome}".Trim();
    }
}
