using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trbajoprogra2
{
    ///Ronaldo Nuñez Arciga
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int opcion = Menu();

                switch (opcion)
                {
                    case 1:
                        mayoromenor();
                        break;
                    case 2:
                        Tabla();
                        break;
                    case 3:
                        pares();
                        break;
                    case 4:
                        Environment.Exit(0);
                        return;
                    default:
                        Console.WriteLine("Opción no válida, por favor intenta de nuevo.");
                        break;
                }
            }




        }

        static int Menu()
        {
            Console.WriteLine("1) Mayor o menor ");
            Console.WriteLine("2) Tabla de multiplicar:");
            Console.WriteLine("3) Numeros pares:");
            Console.WriteLine("Salir");
            int opcion = Convert.ToInt32(Console.ReadLine());
            return opcion;
        }

        static void mayoromenor()
        {
            Console.WriteLine("Ingresa tu edad:");
            int edad = Convert.ToInt32(Console.ReadLine());
           
            if (edad >= 18 )
            {
                Console.WriteLine("Eres mayor de edad ");
            }
           
            else
            {
                Console.WriteLine("Eres menor de edad ");
            }
        }

        static void Tabla()
        {
            Console.WriteLine("Ingresa una tabla de multiplicar");
            int tabla = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{tabla}x{i} = {tabla * i}");
            }
        }

        static void pares()
        {
            int numero = 1;
            int suma = 0;

            while (numero <= 20)
            {
                if (numero%2  ==  0)
                {
                    suma += numero;
                    Console.WriteLine($"Numero par: {numero}, suma : {suma}");
                }
                numero++;
            }
            Console.WriteLine($" total de los numeros pares: {suma}");
        }
    }
}