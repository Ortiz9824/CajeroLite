using System; // Es necesario para usar 'string.IsNullOrWhiteSpace'

namespace CajeroLitePoo.Entities
{
    public class Usuario
    {
        public string IdUsuario { get; private set; }
        public string Nombre { get; private set; }

        private string Pin { get; set; }

        
        public Cuenta MiCuenta { get; private set; }

        public Usuario(string idUsuario, string nombre, string pin, Cuenta cuentaAsociada)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Pin = pin;
            MiCuenta = cuentaAsociada;         }

      
        public bool ValidarPin(string pinIngresado)
        {
            return Pin == pinIngresado;
        }
                       

        public string CambiarPin(string pinActual, string nuevoPin)
        {
            // 1. Validar el PIN actual
            if (!ValidarPin(pinActual))
            {
                return "ERROR: El PIN actual es incorrecto. No se pudo realizar el cambio.";
            }

            // 2. Validar el nuevo PIN (puedes agregar más reglas)
            if (string.IsNullOrWhiteSpace(nuevoPin) || nuevoPin.Length != 4)
            {
                // Podríamos validar si son solo números, pero 4 dígitos es una buena regla.
                return "ERROR: El nuevo PIN debe tener exactamente 4 dígitos.";
            }

            // 3. Validar que no sea el mismo PIN
            if (pinActual == nuevoPin)
            {
                return "ERROR: El nuevo PIN no puede ser igual al actual.";
            }

            this.Pin = nuevoPin;
            return "¡Éxito! Su PIN ha sido actualizado correctamente.";
        }
    }
}