using System; // Agregado para Console
using System.Collections.Generic;
using System.Linq;
using CajeroLitePoo.Entities;
using CajeroLitePoo.Utils; 
namespace CajeroLitePoo.core
{
    public class Cajero
    {
        private List<Usuario> _usuariosRegistrados;
        private Usuario? _usuarioActual;
        

        
        public Cajero()
        {
          
            Cuenta cuenta1 = new Cuenta(500000m);
            Cuenta cuenta2 = new Cuenta(1200000m);

            _usuariosRegistrados = new List<Usuario>

            {
                new Usuario("1001", "Juan Pérez", "1234", cuenta1),
                new Usuario("2002", "María López", "5678", cuenta2)
            };
        }


        public void Iniciar()
        {
            IO.MostrarTitulo("CajeroLite - Bienvenido (POO)");

            if (ProcesoDeLogin())
            {
                // CORREGIDO: Se agregó '!'
                IO.MostrarMensaje($"\n✅ Acceso concedido. ¡Bienvenido, {_usuarioActual!.Nombre}!\n", "exito");
                IO.Pausar();
                MostrarMenuPrincipal();
            }
            else
            {
                IO.MostrarMensaje("🚫 Demasiados intentos fallidos.", "error");
            }
            IO.MostrarMensaje("\n Gracias por usar CajeroLite.", "info");
            System.Console.ReadKey();
        }

        private bool ProcesoDeLogin()
        {
            int intentosFallidos = 0;
            const int maxIntentos = 3;

            while (intentosFallidos < maxIntentos)
            {

                string idIngresado = IO.LeerTexto("Ingrese su número de usuario");


                _usuarioActual = _usuariosRegistrados.FirstOrDefault(u => u.IdUsuario == idIngresado);

                // 3. Verificamos si el usuario EXISTE
                if (_usuarioActual == null)
                {
                    // El usuario NO existe.
                    intentosFallidos++;
                    IO.MostrarError($"❌ Usuario no encontrado. Intentos restantes: {maxIntentos - intentosFallidos}\n");
                    continue;
                }

                // 4. SI LLEGAMOS AQUÍ, el usuario SÍ existe.
                //    Ahora SÍ pedimos el PIN.
                string pinIngresado = IO.LeerPIN("Ingrese su PIN:");

                // 5. Validamos el PIN
                if (_usuarioActual.ValidarPin(pinIngresado))
                {
                    return true; // ¡Éxito! Login correcto
                }
                else
                {
                    // El usuario existe, pero el PIN es incorrecto.
                    intentosFallidos++;
                    IO.MostrarError($"❌ PIN incorrecto. Intentos restantes: {maxIntentos - intentosFallidos}\n");
                }
            }

            // Si se superan los 3 intentos
            return false;
        }

        private void MostrarMenuPrincipal()
        {
            bool bucleActivo = true;
            while (bucleActivo)
            {

                Console.Clear();

                // CORREGIDO: Se agregó '!'
                Console.WriteLine($"\n--- CajeroLite POO - Bienvenido, {_usuarioActual!.Nombre} ---");
                Console.WriteLine("1. Consultar Saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Salir");

                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        OperacionConsultarSaldo();
                        IO.Pausar();
                        break;
                    case "2":
                        OperacionDepositar();
                        IO.Pausar(); // Añadimos pausa
                        break;
                    case "3":
                        OperacionRetirar();
                        IO.Pausar(); // Añadimos pausa
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("--- CAMBIO DE PIN ---");

                        string pinActual = IO.LeerPIN("Por seguridad, ingrese su PIN actual: ");
                        string pinNuevo = IO.LeerPIN("Ingrese su NUEVO PIN (4 dígitos): ");

                        // CORREGIDO: Se agregó '!'
                        string resultado = _usuarioActual!.CambiarPin(pinActual, pinNuevo);

                        IO.MostrarMensaje(resultado);
                        IO.Pausar();
                        break;
                    case "5":
                        bucleActivo = false;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        IO.Pausar();
                        break;
                }
            }
        }

      
        private void OperacionConsultarSaldo()
        {
            
            decimal saldo = _usuarioActual!.MiCuenta.ConsultarSaldo();
            IO.MostrarMensaje($"Su saldo actual es: {Utilidades.FormatearMoneda(saldo)}\n", "info");
        }

        private void OperacionDepositar()
        {
            decimal monto = IO.LeerMonto("Ingrese el monto a depositar");

            
            _usuarioActual!.MiCuenta.Depositar(monto);

            
            IO.MostrarMensaje($"Depósito exitoso. Nuevo saldo: {Utilidades.FormatearMoneda(_usuarioActual!.MiCuenta.Saldo)}\n", "exito");
        }

        private void OperacionRetirar()
        {
            decimal monto = IO.LeerMonto("Ingrese el monto a retirar");

            
            bool exito = _usuarioActual!.MiCuenta.Retirar(monto);

            if (exito)
            {
                
                IO.MostrarMensaje($"Retiro exitoso. Nuevo saldo: {Utilidades.FormatearMoneda(_usuarioActual!.MiCuenta.Saldo)}\n", "exito");
            }
            else
            {
                
                IO.MostrarMensaje($"❌ Fondos insuficientes. Su saldo es: {Utilidades.FormatearMoneda(_usuarioActual!.MiCuenta.Saldo)}\n", "error");
            }
        }
    }
}