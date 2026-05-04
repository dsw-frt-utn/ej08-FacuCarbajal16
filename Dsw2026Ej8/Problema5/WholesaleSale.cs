using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema5
{
    internal class WholesaleSale : Sale
    {
        public WholesaleSale(decimal value) : base(value) { }
        
        public override decimal CalculateTotal()
        {
            return _value * 0.9m;
        }
    }
}
