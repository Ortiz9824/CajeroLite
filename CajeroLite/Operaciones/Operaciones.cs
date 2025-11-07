using System;


namespace CajeroLite.App
{
    public static class Operaciones
    {
        // Registra un depósito y refleja el cambio en el saldo del usuario
        public static (bool exito, string mensaje) Depositar(string usuario, decimal monto)
        {
            try
            {
                // Validar que el usuario existe
                if (!Datos.ExisteUsuario(usuario))
                {
                    return (false, "Usuario no encontrado en el sistema.");
                }

                // Validar el monto usando Utilidades
                if (!Utilidades.EsMontoValido(monto))
                {
                    return (false, "Monto inválido. Debe ser mayor a $0 y menor a $1,000,000.");
                }

                // Obtener saldo actual
                decimal saldoActual = Datos.ObtenerSaldo(usuario);
                
                // Calcular nuevo saldo
                decimal nuevoSaldo = saldoActual + monto;
                
                // Actualizar el saldo en Datos
                bool actualizacionExitosa = Datos.ActualizarSaldo(usuario, nuevoSaldo);
                
                if (actualizacionExitosa)
                {
                    string mensajeExito = $"Depósito exitoso. Monto: {Utilidades.FormatearMoneda(monto)}. " +
                                        $"Saldo anterior: {Utilidades.FormatearMoneda(saldoActual)}. " +
                                        $"Saldo actual: {Utilidades.FormatearMoneda(nuevoSaldo)}.";
                    return (true, mensajeExito);
                }
                else
                {
                    return (false, "Error al actualizar el saldo. Intente nuevamente.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error inesperado durante el depósito: {ex.Message}");
            }
        }

        // Intenta realizar un retiro, validando previamente que haya fondos suficientes
        public static (bool exito, string mensaje) Retirar(string usuario, decimal monto)
        {
            try
            {
                // Validar que el usuario existe
                if (!Datos.ExisteUsuario(usuario))
                {
                    return (false, "Usuario no encontrado en el sistema.");
                }

                // Validar el monto usando Utilidades
                if (!Utilidades.EsMontoValido(monto))
                {
                    return (false, "Monto inválido. Debe ser mayor a $0 y menor a $1,000,000.");
                }

                // Obtener saldo actual
                decimal saldoActual = Datos.ObtenerSaldo(usuario);
                
                // Validar fondos suficientes usando Utilidades
                if (!Utilidades.TieneFondosSuficientes(saldoActual, monto))
                {
                    return (false, $"Fondos insuficientes. Saldo disponible: {Utilidades.FormatearMoneda(saldoActual)}. " +
                                 $"Monto solicitado: {Utilidades.FormatearMoneda(monto)}.");
                }

                // Calcular nuevo saldo
                decimal nuevoSaldo = saldoActual - monto;
                
                // Actualizar el saldo en Datos
                bool actualizacionExitosa = Datos.ActualizarSaldo(usuario, nuevoSaldo);
                
                if (actualizacionExitosa)
                {
                    string mensajeExito = $"Retiro exitoso. Monto: {Utilidades.FormatearMoneda(monto)}. " +
                                        $"Saldo anterior: {Utilidades.FormatearMoneda(saldoActual)}. " +
                                        $"Saldo actual: {Utilidades.FormatearMoneda(nuevoSaldo)}.";
                    return (true, mensajeExito);
                }
                else
                {
                    return (false, "Error al actualizar el saldo. Intente nuevamente.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error inesperado durante el retiro: {ex.Message}");
            }
        }

        // Consulta y devuelve el saldo disponible del usuario
        public static (bool exito, decimal saldo, string mensaje) ConsultarSaldo(string usuario)
        {
            try
            {
                // Validar que el usuario existe
                if (!Datos.ExisteUsuario(usuario))
                {
                    return (false, 0, "Usuario no encontrado en el sistema.");
                }

                // Obtener saldo actual
                decimal saldoActual = Datos.ObtenerSaldo(usuario);
                
                string mensajeExito = $"Saldo actual: {Utilidades.FormatearMoneda(saldoActual)}";
                return (true, saldoActual, mensajeExito);
            }
            catch (Exception ex)
            {
                return (false, 0, $"Error al consultar el saldo: {ex.Message}");
            }
        }

        // Mecanismo de validación que distingue operaciones exitosas de aquellas que deben informar una condición no cumplida
        public static (bool exito, string mensaje) ValidarOperacion(string usuario, decimal monto, string tipoOperacion)
        {
            // Validar usuario
            if (!Datos.ExisteUsuario(usuario))
            {
                return (false, "Usuario no encontrado en el sistema.");
            }

            // Validar monto
            if (!Utilidades.EsMontoValido(monto))
            {
                return (false, "Monto inválido. Debe ser mayor a $0 y menor a $1,000,000.");
            }

            // Validaciones específicas por tipo de operación
            if (tipoOperacion.ToLower() == "retiro")
            {
                decimal saldoActual = Datos.ObtenerSaldo(usuario);
                if (!Utilidades.TieneFondosSuficientes(saldoActual, monto))
                {
                    return (false, $"Fondos insuficientes. Saldo disponible: {Utilidades.FormatearMoneda(saldoActual)}.");
                }
            }

            return (true, "Validación exitosa.");
        }

        // Método auxiliar para obtener información completa de la cuenta
        public static string ObtenerInfoCuenta(string usuario)
        {
            try
            {
                if (!Datos.ExisteUsuario(usuario))
                {
                    return "Usuario no encontrado.";
                }

                decimal saldo = Datos.ObtenerSaldo(usuario);
                return $"Usuario: {usuario} | Saldo: {Utilidades.FormatearMoneda(saldo)}";
            }
            catch (Exception ex)
            {
                return $"Error al obtener información: {ex.Message}";
            }
        }

        // Método para verificar si una operación es posible antes de ejecutarla
        public static bool PuedeRealizarOperacion(string usuario, decimal monto, string tipoOperacion)
        {
            var validacion = ValidarOperacion(usuario, monto, tipoOperacion);
            return validacion.exito;
        }
    }
}
