using System;
using System.Collections.Generic;
using System.Text;

namespace VeterinariaDesktop.Models
{
    public class Agendamento
    {
        public int Id { get; set; }
        public String Protocolo { get; set; } = string.Empty;
        public DateTime Data {  get; set; }
        public int fk_Pet_Id { get; set; }
        public Pet Pet { get; set; }

        public string NomePet => Pet?.Nome ?? string.Empty;

        public string NomeTutor => Pet?.Tutor?.NomeCompleto ?? string.Empty;
    }
}
