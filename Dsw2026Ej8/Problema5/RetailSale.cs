using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema5
{
    internal class RetailSale : Sale
    {
        public RetailSale(decimal value) : base(value) { }

        public override decimal CalculateTotal()
        {
            return _value;
        }
    }
}
