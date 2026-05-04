using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema5
{
    internal class Sale
    {
        public decimal _value;

        public Sale(decimal value)
        {
            _value = value;
        }

        public virtual decimal CalculateTotal()
        {
            return _value;
        }
    }
}
