using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int _copiaOriginalValue = originalValue;
            _copiaOriginalValue++;

            Product copiaProducto = product;

            copiaProducto.SetDescription("Producto Modificado");

            return $"{originalValue}-{_copiaOriginalValue}-{product.GetDescription()}";

        }
    }
}
