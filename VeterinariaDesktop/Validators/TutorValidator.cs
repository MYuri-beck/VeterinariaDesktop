
using System;
using VeterinariaDesktop.Helpers;
using VeterinariaDesktop.Models;

namespace VeterinariaDesktop.Validators
{
    public static class TutorValidator
    {
        public static bool ValidarCampos(Tutor tutor)
        {
            if (string.IsNullOrWhiteSpace(tutor.Nome))
                return false;

            if (string.IsNullOrWhiteSpace(tutor.Sobrenome))
                return false;

            if (string.IsNullOrWhiteSpace(tutor.CPF))
                return false;

            if (string.IsNullOrWhiteSpace(tutor.Email))
                return false;

            string cpf = CpfHelper.ObterSomenteNumeros(tutor.CPF);

            if (cpf.Length != 11)
                return false;

            return true;
        }
    }
}
