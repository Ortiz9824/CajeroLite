using System;

namespace CajeroLite.App
{
    public static class Datos
    {
        // Arreglos paralelos: el índice i corresponde al mismo usuario en los 3 arreglos.
        public static string[] Usuarios = { "1001", "2002" };
        public static string[] Pines = { "1234", "5678" };
        public static decimal[] Saldos = { 500000m, 1200000m };

        // Determina si un usuario existe dentro del sistema
        public static bool ExisteUsuario(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario)) return false;
            return Array.IndexOf(Usuarios, usuario) >= 0;
        }

        // Verifica si el PIN ingresado corresponde al usuario
        public static bool VerificarPin(string usuario, string pin)
        {
            int indice = Array.IndexOf(Usuarios, usuario);
            if (indice < 0) return false;
            if (string.IsNullOrWhiteSpace(pin)) return false;
            return Pines[indice] == pin;
        }

        // Permite conocer el saldo actual del usuario
        public static decimal ObtenerSaldo(string usuario)
        {
            int indice = Array.IndexOf(Usuarios, usuario);
            if (indice < 0) throw new ArgumentException("Usuario no existe.");
            return Saldos[indice];
        }

        // Actualiza el saldo al realizar depósitos o retiros
        public static bool ActualizarSaldo(string usuario, decimal nuevoSaldo)
        {
            int indice = Array.IndexOf(Usuarios, usuario);
            if (indice < 0) return false;
            if (nuevoSaldo < 0) return false;
            Saldos[indice] = nuevoSaldo;
            return true;
        }

        // Método auxiliar para obtener el índice del usuario
        public static int ObtenerIndiceUsuario(string usuario)
        {
            return Array.IndexOf(Usuarios, usuario);
        }
    }
}
