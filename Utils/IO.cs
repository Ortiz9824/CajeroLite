using System;

namespace CajeroLitePoo.Utils
{
    public static class IO
    {
        public static void MostrarMensaje(string mensaje, string tipo = "info")
        {
            switch (tipo.ToLower())
            {
                case "exito": Console.ForegroundColor = ConsoleColor.Green; break;
                case "info": Console.ForegroundColor = ConsoleColor.Cyan; break;
                case "error": Console.ForegroundColor = ConsoleColor.Red; break;
                default: Console.ResetColor(); break;
            }
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public static string LeerTexto(string mensaje)
        {
            Console.Write($"{mensaje}: ");
            return Console.ReadLine() ?? string.Empty;
        }

        public static decimal LeerMonto(string mensaje)
        {
            decimal monto;
            while (true)
            {
                Console.Write($"{mensaje}: ");
                if (decimal.TryParse(Console.ReadLine(), out monto) && monto > 0)
                    return monto;
                MostrarMensaje("⚠️ Monto inválido. Intenta nuevamente.", "error");
            }
        }

        public static string LeerPIN(string mensaje)
        {
            Console.Write($"{mensaje}: ");
            string pin = string.Empty;
            ConsoleKeyInfo tecla;
            do
            {
                tecla = Console.ReadKey(intercept: true);
                if (tecla.Key != ConsoleKey.Backspace && tecla.Key != ConsoleKey.Enter)
                {
                    pin += tecla.KeyChar;
                    Console.Write("*");
                }
                else if (tecla.Key == ConsoleKey.Backspace && pin.Length > 0)
                {
                    pin = pin[0..^1];
                    Console.Write("\b \b");
                }
            } while (tecla.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return pin;
        }

        public static void Pausar()
        {
            Console.WriteLine("\nPresiona una tecla para continuar...");
            Console.ReadKey();
        }

        public static void MostrarTitulo(string titulo)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"==== {titulo} ====\n");
            Console.ResetColor();
        }

        public static void MostrarError(string mensaje)
        {
            
            MostrarMensaje(mensaje, "error");
        }
    }
}