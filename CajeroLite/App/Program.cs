using System;
using CajeroLite.App; // Para IO, Datos y Operaciones

namespace CajeroLite.App
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Title = "💳 CajeroLite v1.0";
            IO.MostrarTitulo("CajeroLite - Bienvenido al sistema");

            // --- 1️⃣ INICIO DE SESIÓN CON CONTROL DE INTENTOS ---
            int intentosFallidos = 0;
            const int maxIntentos = 3;
            bool accesoConcedido = false;
            string usuarioActivo = "";

            while (intentosFallidos < maxIntentos && !accesoConcedido)
            {
                string usuario = IO.LeerTexto("Ingrese su número de usuario");
                string pin = IO.LeerPIN("Ingrese su PIN");

                // Validar existencia y PIN
                if (Datos.ExisteUsuario(usuario) && Datos.VerificarPin(usuario, pin))
                {
                    accesoConcedido = true;
                    usuarioActivo = usuario;
                    IO.MostrarMensaje("\n✅ Acceso concedido. ¡Bienvenido!\n", "exito");
                }
                else
                {
                    intentosFallidos++;
                    IO.MostrarMensaje($"❌ Usuario o PIN incorrectos. Intentos restantes: {maxIntentos - intentosFallidos}\n", "error");
                }
            }

            if (!accesoConcedido)
            {
                IO.MostrarMensaje("🚫 Demasiados intentos fallidos. El sistema se cerrará.", "error");
                return;
            }

            // --- 2️⃣ MENÚ PRINCIPAL ---
            bool continuar = true;

            while (continuar)
            {
                IO.MostrarMensaje("Menú Principal","Exito");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Retirar dinero");
                Console.WriteLine("3. Depositar dinero");
                IO.MostrarMensaje("4. Salir","Error");

                string opcion = IO.LeerTexto("Seleccione una opción");
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        var consulta = Operaciones.ConsultarSaldo(usuarioActivo);
                        IO.MostrarMensaje(consulta.mensaje + "\n", consulta.exito ? "exito" : "error");
                        break;

                    case "2":
                        decimal montoRetiro = IO.LeerMonto("Ingrese el monto a retirar");
                        var resultadoRetiro = Operaciones.Retirar(usuarioActivo, montoRetiro);
                        IO.MostrarMensaje(resultadoRetiro.mensaje + "\n", resultadoRetiro.exito ? "exito" : "error");
                        break;

                    case "3":
                        decimal montoDeposito = IO.LeerMonto("Ingrese el monto a depositar");
                        var resultadoDeposito = Operaciones.Depositar(usuarioActivo, montoDeposito);
                        IO.MostrarMensaje(resultadoDeposito.mensaje + "\n", resultadoDeposito.exito ? "exito" : "error");
                        break;

                    case "4":
                        IO.MostrarMensaje("👋 Gracias por usar CajeroLite. ¡Hasta luego!", "info");
                        continuar = false;
                        break;

                    default:
                        IO.MostrarMensaje("⚠️ Opción no válida, intente nuevamente.\n", "error");
                        break;
                }

                if (continuar)
                    IO.Pausar();
            }

            IO.MostrarMensaje("\nFin del programa. Presione cualquier tecla para salir...", "info");
            Console.ReadKey();
        }
    }
}
