using System;
using System.Collections.Generic;
using System.Text;

namespace VeterinariaDesktop.Helpers
{
    internal class ConversorHelper
    {
        public static bool TentarConverterIdade(string valor, out int idade)
        {
            return int.TryParse(valor, out idade);
        }

        public static bool TentarConverterPeso(string valor, out decimal peso)
        {
            return decimal.TryParse(valor, out peso);
        }
    }
}
