using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_div.Clases
{
    /// <summary>
    /// DEGM 26/06/2024
    /// Esta clase representa una cuenta bancaria genérica, con atributos para el número de cuenta, el titular y el saldo. Además, se implementan métodos para pedir información al usuario, mostrar la información de la cuenta, depositar dinero, obtener el saldo actual, retirar dinero y calcular intereses. Esta clase servirá como base para las clases específicas de cuentas corrientes, de ahorros y de nómina que heredan de ella.
    /// </summary>
    public class CuentaBancaria
    {
   
        protected int numeroCuenta;
        protected string titular;
        protected decimal saldo = 0m;
        public CuentaBancaria(int numeroCuenta, string titular)
        {
            this.numeroCuenta = numeroCuenta;
            this.titular = titular;
            this.saldo = 0m;
        }

        public void PedirInformacion()
        {
            Console.WriteLine("Ingrese el numero de cuenta: ");
            int numero;
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Entrada inválida. Ingrese un número de cuenta válido: ");
            }
            this.numeroCuenta = numero;

            Console.WriteLine("Ingrese el nombre del titular: ");
            this.titular = Console.ReadLine();

            Console.WriteLine($"Su Saldo Actual es de: ${saldo:F2}");
        }
        public void MostrarInformacion()
        {
            Console.WriteLine($"Numero de cuenta: {numeroCuenta}");
            Console.WriteLine($"Titular: {titular}");
            Console.WriteLine($"Saldo: ${saldo:F2}");
        }
        public void Depositar()
        {
            Console.WriteLine("Ingrese la cantidad a depositar: ");
            decimal cantidad;
            while (!decimal.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0m)
            {
                Console.WriteLine("Entrada inválida. Ingrese una cantidad positiva: ");
            }
            saldo += cantidad;
            Console.WriteLine($"Depósito exitoso. Saldo total: ${saldo:F2}");
        }

        public void Depositar(decimal cantidad)
        {
            if (cantidad <= 0m)
            {
                Console.WriteLine("La cantidad a depositar debe ser mayor que 0.");
                return;
            }
            saldo += cantidad;
            Console.WriteLine($"Depósito de ${cantidad:F2} realizado. Saldo: ${saldo:F2}");
        }

        public decimal ObtenerSaldo()
        {
            return saldo;
        }

        public virtual bool Retirar(decimal monto)
        {
            if (monto <= 0m)
            {
                Console.WriteLine("El monto a retirar debe ser mayor que 0.");
                return false;
            }
            if (monto > saldo)
            {
                Console.WriteLine("Fondos insuficientes.");
                return false;
            }
            saldo -= monto;
            Console.WriteLine($"Retiro exitoso. Saldo actual: ${saldo:F2}");
            return true;
        }

        public virtual decimal CalcularIntereses()
        {
            return 0m;
        }
    }
}
