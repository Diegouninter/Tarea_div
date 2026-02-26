using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_div.Clases
{
    /// <summary>
    /// DEGM 26/06/2024
    /// ESta clase representa una cuenta corriente, la cual hereda de la clase CuentaBancaria. Esta clase tiene atributos adicionales para almacenar la comisión mensual y el límite de sobregiro. Además, se implementan los métodos para calcular intereses y retirar dinero, con reglas específicas para este tipo de cuenta.
    /// </summary>
    internal class CuentaCorriente : CuentaBancaria
    {
        private decimal comisionMensual;
        private decimal limiteSobregiro;

        public CuentaCorriente(int numeroCuenta, string titular, decimal comisionMensual, decimal limiteSobregiro) : base(numeroCuenta, titular)
        {
            this.comisionMensual = comisionMensual;
            this.limiteSobregiro = limiteSobregiro;
        }

        public override decimal CalcularIntereses()
        {
            return 0m;
        }

        public override bool Retirar(decimal monto)
        {
            if (monto <= 0m)
            {
                Console.WriteLine("El monto a retirar debe ser mayor que 0.");
                return false;
            }

            decimal disponible = saldo + limiteSobregiro;
            if (monto > disponible)
            {
                Console.WriteLine("Retiro denegado. Excede el límite de sobregiro.");
                return false;
            }

            saldo -= monto;

            if (saldo < 0m)
            {
                saldo -= 20m;
                Console.WriteLine("La cuenta quedó en negativo. Se aplicó una comisión de $20.");
            }

            Console.WriteLine($"Retiro realizado. Saldo actual: ${saldo:F2}");
            return true;
        }
    }
}
