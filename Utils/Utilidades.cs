using System;
using System.Linq;

namespace CajeroLitePoo.Utils 
{


// Tu clase Utilidades.cs, pero con el namespace correcto
public static class Utilidades
{
    public static bool EsMontoValido(decimal monto)
    {
        return monto > 0;
    }

    public static string FormatearMoneda(decimal monto)
    {
        return monto.ToString("C");
    }

    // ... (podemos agregar más métodos de tu archivo original si son necesarios)
    }
}