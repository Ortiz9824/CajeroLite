// 1. Importamos las carpetas que creamos
using CajeroLitePoo.core;
using CajeroLitePoo.Utils;
using CajeroLitePoo.Entities;

namespace CajeroLitePoo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Title = "💳 CajeroLite v2.0 (POO)";

            // 1. Crear el objeto Cajero
            Cajero miCajero = new Cajero();

            // 2. Iniciar la aplicación
            miCajero.Iniciar();
        }
    }


}
