// Namespace que agrupa todo lo relacionado con las transacciones del cajero
namespace CajeroLite.App
{
    // Clase estática: no necesita instanciarse para usar sus métodos
    public static class TransaccionManager
    {
        // Método de demostración: ejecuta un retiro simulado
        public static void RealizarRetiroDemo()
        {
            System.Console.WriteLine("[Transacciones] Retiro demo: 100.0");
            // Simulación: aquí podrías luego agregar la lógica real de validación de saldo
        }

        // Método que ejecuta un retiro real desde una cuenta específica
        public static bool Retirar(int cuentaId, double monto)
        {
            // Imprime en consola lo que se está intentando hacer
            System.Console.WriteLine($"Retirando {monto} de la cuenta {cuentaId}");

            // Aquí se debería consultar el saldo actual de la cuenta
            // y verificar si hay fondos suficientes antes de permitir el retiro.
            // En este demo devolvemos siempre 'true' como si el retiro fuera exitoso.

            return true;
        }
    }
}

