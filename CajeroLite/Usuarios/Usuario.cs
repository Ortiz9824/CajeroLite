namespace CajeroLite.App // (Usa el namespace de tu proyecto)
{
    public class Usuario
    {
        // 1. Propiedades automáticas (IdUsuario, Nombre, Pin)
        public string IdUsuario { get; private set; }
        public string Nombre { get; private set; }

        // El PIN es privado para que nadie fuera de la clase pueda verlo.
        // Solo puede ser modificado por la propia clase (ej. CambiarPin).
        private string Pin { get; set; }

        // 2. Asociación (Relación 1:1)
        //    "Un Usuario TIENE UNA Cuenta"
        //    Esto es Abstracción y Composición.
        public Cuenta MiCuenta { get; private set; }

        // 3. Constructor: Se ejecuta al crear un nuevo Usuario
        public Usuario(string idUsuario, string nombre, string pinInicial, Cuenta cuentaAsociada)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Pin = pinInicial;
            MiCuenta = cuentaAsociada; // Asocia la cuenta al usuario
        }

        // 4. Métodos (Comportamientos)

        /// <summary>
        /// Compara el pin ingresado con el pin almacenado.
        /// </summary>
        public bool ValidarPin(string pinIngresado)
        {
            // (La imagen pide 'int' pero un PIN es mejor como 'string' 
            //  para manejar "0000". Usaré string como en tu código base)
            return Pin == pinIngresado;
        }

        /// <summary>
        /// Cambia el PIN si el nuevo PIN es válido (ej. no está vacío).
        /// (La imagen dice 'int nuevoPin', pero sigo con string)
        /// </summary>
        public void CambiarPin(string nuevoPin)
        {
            // (Aquí podrías agregar validación: que no sea nulo, que tenga 4 dígitos, etc.)
            if (!string.IsNullOrWhiteSpace(nuevoPin))
            {
                Pin = nuevoPin;
            }
        }
    }
}
