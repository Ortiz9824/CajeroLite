using System;

namespace CajeroLite.App
{
    public static class Utilidades
    {
        // Valida si un monto es aceptable para operaciones financieras
        public static bool EsMontoValido(decimal monto)
        {
            return monto > 0 && monto <= 1000000; // Máximo 1 millón
        }

        // Verifica si una opción ingresada corresponde a las opciones del menú
        public static bool EsOpcionValida(string opcion, string[] opcionesValidas)
        {
            if (string.IsNullOrWhiteSpace(opcion)) return false;
            
            foreach (string opcionValida in opcionesValidas)
            {
                if (opcion.Equals(opcionValida, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Método auxiliar para pausar la ejecución de forma consistente donde sea necesario
        public static void PausarConsistente()
        {
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        // Valida si un usuario existe y no está vacío
        public static bool EsUsuarioValido(string usuario)
        {
            return !string.IsNullOrWhiteSpace(usuario) && usuario.Length >= 4;
        }

        // Valida si un PIN tiene el formato correcto
        public static bool EsPinValido(string pin)
        {
            return !string.IsNullOrWhiteSpace(pin) && pin.Length == 4 && pin.All(char.IsDigit);
        }

        // Formatea un monto como moneda
        public static string FormatearMoneda(decimal monto)
        {
            return monto.ToString("C");
        }

        // Valida si hay fondos suficientes para un retiro
        public static bool TieneFondosSuficientes(decimal saldoActual, decimal montoRetiro)
        {
            return saldoActual >= montoRetiro;
        }
    }
}
