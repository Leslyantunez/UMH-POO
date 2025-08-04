using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int cantidadHorasTrabajadas;
            double costoHoraTrabajada, totalDevengado; 

            //Solicitar horas trabajadas
            Console.WriteLine("Ingrese el numero de horas trabajadas: ");
            cantidadHorasTrabajadas = Convert.ToInt32(Console.ReadLine());

            //Solicitar el sueldo por hora
            Console.WriteLine("Ingrese el costo por hora trabajada: ");
            costoHoraTrabajada = Convert.ToDouble(Console.ReadLine());

            //Calcular el total devengado
            totalDevengado = cantidadHorasTrabajadas * costoHoraTrabajada;

            //Mostrar resultado de su sueldo total devengado
            Console.WriteLine("El total devengado correspondiente por sus horas trabajadas es de: L. " + totalDevengado.ToString());





        }
    }
}
