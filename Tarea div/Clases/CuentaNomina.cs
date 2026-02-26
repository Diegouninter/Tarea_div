using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_div.Clases
{
    /// <summary>
    /// DEGM 26/06/2024
    /// En esta clase se representa una cuenta de nomina, la cual hereda de la clase CuentaBancaria. Esta clase tiene un atributo adicional para almacenar el nombre de la empresa a la que pertenece el titular de la cuenta. Además, se implementan los métodos para calcular intereses y retirar dinero, con reglas específicas para este tipo de cuenta.
    /// </summary>
    internal class CuentaNomina : CuentaBancaria
    {
      
            private string empresa;

            public CuentaNomina(int numeroCuenta, string titular, string empresa) : base(numeroCuenta, titular)
            {
                this.empresa = empresa;
            }

            public override decimal CalcularIntereses()
            {
                return saldo * 0.01m;
            }

            public override bool Retirar(decimal monto)
            {
                if (monto <= 0m)
                {
                    Console.WriteLine("El monto a retirar debe ser mayor que 0.");
                    return false;
                }
                if (monto > saldo)
                {
                    Console.WriteLine("Fondos insuficientes en cuenta nómina.");
                    return false;
                }
                saldo -= monto;
                Console.WriteLine($"Retiro exitoso. Saldo actual: ${saldo:F2}");
                return true;
            }
        
    }
}
