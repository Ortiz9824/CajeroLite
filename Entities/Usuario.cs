namespace CajeroLitePoo.Entities
{
    public class Usuario
    {
        public string IdUsuario { get; private set; }
        public string Nombre { get; private set; }
        private string Pin { get; set; }

        // Asociación 1 a 1: Este usuario ES DUEÑO de esta cuenta
        public Cuenta MiCuenta { get; private set; }

        public Usuario(string idUsuario, string nombre, string pin, Cuenta cuentaAsociada)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Pin = pin;
            MiCuenta = cuentaAsociada; // Asocia la cuenta
        }

        public bool ValidarPin(string pinIngresado)
        {
            return Pin == pinIngresado;
        }

        // (Método 'CambiarPin' de la guía POO)
        public bool CambiarPin(string pinActual, string nuevoPin)
        {
            if (ValidarPin(pinActual) && !string.IsNullOrWhiteSpace(nuevoPin))
            {
                Pin = nuevoPin;
                return true;
            }
            return false;
        }
    }
}

