using Cuentas_bancarias_con_herencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_div.Clases
{
    /// <summary>
    /// DEGM 26/06/2024
    /// Esta clase representa una cuenta de ahorros, la cual hereda de la clase CuentaBancaria. Esta clase tiene un atributo adicional para almacenar la tasa de interés y una comisión mensual fija. Además, se implementan los métodos para calcular intereses y retirar dinero, con reglas específicas para este tipo de cuenta.
    /// </summary>
    public class CuentaAhorros : CuentaBancaria
    {
        private decimal tasaInteres;
        private decimal comisionMensual = 5m;

        public decimal ComisionMensual { get { return comisionMensual; } }

        public CuentaAhorros(int numeroCuenta, string titular, decimal tasaInteres) : base(numeroCuenta, titular)
        {
            this.tasaInteres = tasaInteres;
            this.saldo = 1000m;
        }

        public override decimal CalcularIntereses()
        {
            return saldo * tasaInteres;
        }

        public override bool Retirar(decimal monto)
        {
            if (monto <= 0m)
            {
                Console.WriteLine("El monto a retirar debe ser mayor que 0.");
                return false;
            }

            decimal nuevoSaldo = saldo - monto;
            if (nuevoSaldo < 500m)
            {
                Console.WriteLine("Retiro denegado. El saldo no puede quedar por debajo de $500.");
                return false;
            }

            saldo = nuevoSaldo;
            Console.WriteLine($"Retiro exitoso. Saldo actual: ${saldo:F2}");
            return true;
        }
    }
    
                 
}
