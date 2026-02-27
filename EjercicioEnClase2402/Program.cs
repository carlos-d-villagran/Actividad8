using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EjercicioEnClase2402
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nombres = new List<string>();
            do
            {
                Console.Write("Ingrese un Nombre (o 0 para finalizar):   ");
                string nombre = Console.ReadLine();
                if(nombre != "0")
                {
                    nombres.Add(nombre);
                }
                else
                {
                    break;
                }
            }
            while (true);
            Console.WriteLine("Verifique si un nombre existe: ");
            bool existe = nombres.Contains(Console.ReadLine());
            if(existe)
            {
                Console.WriteLine($"El nombre existe");
            }
            else
            {
                Console.WriteLine("El nombre no se encuentra en esta lista");
            }
            Console.WriteLine("Desia eliminar la lista (s / n): ");
            string respuesta = Console.ReadLine();
            if(respuesta == "s")
            {
                nombres.Clear();
            }
            else
            {
                Console.WriteLine("Pues así se queda la lista");
            }


        }
    }
}
