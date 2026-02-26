using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using Tarea_div.Clases;

namespace Cuentas_bancarias_con_herencia
{

    /// <summary>
    /// DEGM 26/06/2024
    /// Este programa simula un sistema bancario con diferentes tipos de cuentas (corriente, nómina y ahorros) utilizando herencia en C#. El programa permite al usuario crear cada tipo de cuenta, realizar depósitos, retiros y mostrar la información final de cada cuenta, incluyendo el cálculo de intereses para la cuenta de ahorros. Además, se implementan validaciones para asegurar que las entradas del usuario sean correctas y se manejen adecuadamente los casos de retiro que podrían dejar el saldo por debajo del mínimo requerido.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine();
            Console.WriteLine("-- Crear Cuenta Corriente --");
            int numC;
            Console.WriteLine("Número de cuenta: ");
            while (!int.TryParse(Console.ReadLine(), out numC))
            {
                Console.WriteLine("Entrada inválida. Ingrese un número entero para la cuenta: ");
            }
            Console.WriteLine("Titular: ");
            string titC = Console.ReadLine();
            Console.WriteLine("Comisión mensual 10");
            decimal comision = 10;

            Console.WriteLine("Límite de sobregiro 500");
            decimal limite = 500;

            CuentaCorriente corriente = new CuentaCorriente(numC, titC, comision, limite);
            Console.WriteLine("Cuánto desea depositar en la cuenta corriente?: ");
            decimal depC;
            while (!decimal.TryParse(Console.ReadLine(), out depC) || depC <= 0m)
            {
                Console.WriteLine("Entrada inválida. Ingrese una cantidad positiva: ");
            }
            corriente.Depositar(depC);

            Console.WriteLine();
            Console.WriteLine("-- Crear Cuenta Nómina --");
            int numN;
            Console.WriteLine("Número de cuenta: ");
            while (!int.TryParse(Console.ReadLine(), out numN))
            {
                Console.WriteLine("Entrada inválida. Ingrese un número entero para la cuenta: ");
            }
            Console.WriteLine("Titular: ");
            string titN = Console.ReadLine();
            Console.WriteLine("Empresa: ");
            string empresa = Console.ReadLine();
            CuentaNomina nomina = new CuentaNomina(numN, titN, empresa);
            Console.WriteLine("Cuánto desea depositar en la cuenta nómina?: ");
            decimal depN;
            while (!decimal.TryParse(Console.ReadLine(), out depN) || depN <= 0m)
            {
                Console.WriteLine("Entrada inválida. Ingrese una cantidad positiva: ");
            }
            nomina.Depositar(depN);

            Console.WriteLine();
            Console.WriteLine("-- Crear Cuenta de Ahorros --");
            int numA;
            Console.WriteLine("Número de cuenta: ");
            while (!int.TryParse(Console.ReadLine(), out numA))
            {
                Console.WriteLine("Entrada inválida. Ingrese un número entero para la cuenta: ");
            }
            Console.WriteLine("Titular: ");
            string titA = Console.ReadLine();
            Console.WriteLine("Tasa de interés anual del 5%");
            decimal tasa = 0.05m;
            CuentaAhorros ahorros = new CuentaAhorros(numA, titA, tasa);

            Console.WriteLine($"Saldo inicial de la cuenta de ahorros: ${ahorros.ObtenerSaldo():F2}");
            Console.Write("¿Desea retirar de la cuenta de ahorros? (s/n): ");
            string respRet = Console.ReadLine();
            if (!string.IsNullOrEmpty(respRet) && respRet.ToLower().StartsWith("s"))
            {
                while (true)
                {
                    Console.Write("Ingrese el monto a retirar: ");
                    decimal montoRet;
                    while (!decimal.TryParse(Console.ReadLine(), out montoRet) || montoRet <= 0m)
                    {
                        Console.Write("Entrada inválida. Ingrese una cantidad positiva: ");
                    }

                    decimal nuevoSaldo = ahorros.ObtenerSaldo() - montoRet;
                    if (nuevoSaldo < 500m)
                    {
                        Console.WriteLine("Retiro denegado. El saldo no puede quedar por debajo de $500.");
                        Console.Write("¿Desea intentar otro monto? (s/n): ");
                        string intentar = Console.ReadLine();
                        if (string.IsNullOrEmpty(intentar) || !intentar.ToLower().StartsWith("s"))
                        {
                            break;
                        }
                        else
                        {
                            continue;
                        }
                    }

                    ahorros.Retirar(montoRet);
                    break;
                }
            }

            Console.WriteLine();
            Console.WriteLine("--- Información final de las cuentas ---");
            Console.WriteLine();
            Console.WriteLine("Cuenta Ahorros:");
            ahorros.MostrarInformacion();
            Console.WriteLine($"Intereses (saldo * tasa): ${ahorros.CalcularIntereses():F2}");
            Console.WriteLine();
            Console.WriteLine("Cuenta Corriente:");
            corriente.MostrarInformacion();
            Console.WriteLine();
            Console.WriteLine("Cuenta Nómina:");
            nomina.MostrarInformacion();

            Console.WriteLine();
            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();

        } 
    }
}