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

        // El Constructor "
        public Cajero()
        {
            // 1. Crear Cuentas
            Cuenta cuenta1 = new Cuenta(500000m);
            Cuenta cuenta2 = new Cuenta(1200000m);

            // 2. Crear Usuarios y asociar cuentas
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
                IO.MostrarMensaje($"\n✅ Acceso concedido. ¡Bienvenido, {_usuarioActual.Nombre}!\n", "exito");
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
                // 1. Pedimos el ID de usuario PRIMERO
                string idIngresado = IO.LeerTexto("Ingrese su número de usuario");

                // 2. Buscamos al usuario en la lista
                _usuarioActual = _usuariosRegistrados.FirstOrDefault(u => u.IdUsuario == idIngresado);

                // 3. Verificamos si el usuario EXISTE
                if (_usuarioActual == null)
                {
                    // El usuario NO existe.
                    intentosFallidos++;
                    IO.MostrarError($"❌ Usuario no encontrado. Intentos restantes: {maxIntentos - intentosFallidos}\n");

                    // 'continue' salta a la siguiente iteración del bucle 'while'
                    // (vuelve a pedir el ID, sin pedir el PIN)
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

            // Si se superan los 3 intentos (ya sea por ID o PIN incorrecto)
            return false;
        }

        private void MostrarMenuPrincipal()
        {
            bool continuar = true;
            while (continuar)
            {
                IO.MostrarTitulo($"Menú Principal - Usuario: {_usuarioActual.Nombre}");
                System.Console.WriteLine("1. Consultar saldo");
                System.Console.WriteLine("2. Retirar dinero");
                System.Console.WriteLine("3. Depositar dinero");
                System.Console.WriteLine("4. Salir");
                string opcion = IO.LeerTexto("Seleccione una opción:");

                switch (opcion)
                {
                    case "1": OperacionConsultarSaldo(); break;
                    case "2": OperacionRetirar(); break;
                    case "3": OperacionDepositar(); break;
                    case "4": continuar = false; break;
                    default: IO.MostrarMensaje(" Opción no válida.", "error"); break;
                }
                if (continuar) IO.Pausar();
            }
        }

       
        private void OperacionConsultarSaldo()
        {
            
            decimal saldo = _usuarioActual.MiCuenta.ConsultarSaldo();
            IO.MostrarMensaje($"Su saldo actual es: {Utilidades.FormatearMoneda(saldo)}\n", "info");
        }

        private void OperacionDepositar()
        {
            decimal monto = IO.LeerMonto("Ingrese el monto a depositar");

            // Le pedimos a la cuenta que se deposite
            _usuarioActual.MiCuenta.Depositar(monto);

            IO.MostrarMensaje($"Depósito exitoso. Nuevo saldo: {Utilidades.FormatearMoneda(_usuarioActual.MiCuenta.Saldo)}\n", "exito");
        }

        private void OperacionRetirar()
        {
            decimal monto = IO.LeerMonto("Ingrese el monto a retirar");

            // Le pedimos a la cuenta que intente retirar
            bool exito = _usuarioActual.MiCuenta.Retirar(monto);

            if (exito)
            {
                IO.MostrarMensaje($"Retiro exitoso. Nuevo saldo: {Utilidades.FormatearMoneda(_usuarioActual.MiCuenta.Saldo)}\n", "exito");
            }
            else
            {
                IO.MostrarMensaje($"❌ Fondos insuficientes. Su saldo es: {Utilidades.FormatearMoneda(_usuarioActual.MiCuenta.Saldo)}\n", "error");
            }
        }
    }
}

