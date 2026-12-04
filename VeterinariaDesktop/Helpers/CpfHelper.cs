
using System.Linq;

namespace VeterinariaDesktop.Helpers
{
    public static class CpfHelper
    {
        public static string ObterSomenteNumeros(string cpf)
        {
            return new string(cpf.Where(char.IsDigit).ToArray());
        }

        public static string Formatar(string cpf)
        {
            cpf = ObterSomenteNumeros(cpf);

            if (cpf.Length > 11)
                cpf = cpf.Substring(0, 11);

            if (cpf.Length > 9)
                cpf = cpf.Insert(9, "-");

            if (cpf.Length > 6)
                cpf = cpf.Insert(6, ".");

            if (cpf.Length > 3)
                cpf = cpf.Insert(3, ".");

            return cpf;
        }
    }
}
