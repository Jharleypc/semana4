using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer3();
            Console.ReadKey();
        }
        static void ejer1()
        {
            string nombre, carrera;

            Console.Write("ingresa tu nombre: ");
            nombre = Console.ReadLine();

            Console.Write("ingresa tu carrera : ");
            carrera = Console.ReadLine();

            Console.WriteLine($"\n hola {nombre}, bienvenido al curso de {carrera}");
            

        }
        static void ejer2()
        {
            Console.WriteLine("\"jharley\"");

        }
        static void ejer3()
        {
            Console.Write("ingrese x: ");
                int x = int.Parse(Console.ReadLine());

            Console.Write("ingrese y: ");
                int y = Convert.ToInt32(Console.ReadLine()); 
            int sum = x + y;
            double divi = x / y;

            Console.WriteLine("\nSuma: " + (x+y));
            Console.WriteLine("resta: " + (x - y));
            Console.WriteLine("multi: " + (x * y));
            Console.WriteLine("divi: " + divi ); 
        }
    }
}
