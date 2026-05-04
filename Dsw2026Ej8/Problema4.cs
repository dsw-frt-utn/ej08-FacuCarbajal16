using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            int sumaValores = 0;
            int cantidad = 0;

            void validarNota(int? nota)
            {
                if (nota.HasValue && nota.Value >= 0 && nota.Value <= 10)
                {
                    sumaValores += nota.Value;
                    cantidad++;
                }
            }

            validarNota(nota1);
            validarNota(nota2);
            validarNota(nota3);

            if (cantidad == 0)
                return 0;

            return (double)sumaValores / cantidad;

        }
    }
}
