using System;

namespace CajeroLitePoo.Entities// <-- ¡Usa el namespace de tu App!
{
    public class Cuenta
    {
        // Atributo privado que guarda el saldo
        private decimal _saldo;

        // Propiedad pública de SOLO LECTURA
        public decimal Saldo { get { return _saldo; } }

        public Cuenta(decimal saldoInicial)
        {
            _saldo = (saldoInicial >= 0) ? saldoInicial : 0;
        }

        public void Depositar(decimal monto)
        {
            if (monto > 0)
            {
                _saldo += monto;
            }
        }

        public bool Retirar(decimal monto)
        {
            // Valida que el retiro no deje saldo negativo
            if (monto > 0 && (_saldo - monto) >= 0)
            {
                _saldo -= monto;
                return true; // Éxito
            }
            return false; // Fondos insuficientes
        }

        public decimal ConsultarSaldo()
        {
            return _saldo;
        }
    }

}
