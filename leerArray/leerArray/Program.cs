using System;
using System.Runtime;

namespace look
{
    class looking
    {
        public void lector(string[] array,string letra) {
            int contador =0;
            for (int iteracion = 0; iteracion < array.Length ; ++iteracion)
            {
                Console.WriteLine($"El valor {array[iteracion]} esta en la posición {iteracion}");
                if (array[iteracion] == letra)
                {
                    contador++;
                }
                else
                {
                    continue;
                }
            }
            Console.WriteLine($"Se repite {contador} veces");
            Console.WriteLine("--------------------------------------------------------------------");
        }
        public void reverso(string[] array) {
            for (int iteracion = array.Length -1; iteracion>= 0; --iteracion)
            {
                Console.WriteLine($"El valor {array[iteracion]} esta en la posición {iteracion}");
            }
        }
        
    }
    class Program
    {
        static void Main(string[] args) {
            int[] generico = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            string[] generic = { "k","e","i","n","e","r" };

            Console.WriteLine($"Del arreglo que contiene {string.Join(",",generic)} que letra quieres saber cuantas veces se repite");
            string le= Console.ReadLine();
            looking looking = new looking();
            looking.lector(generic,le);
            Console.WriteLine("De reversa");
            Console.WriteLine("--------------------------------------------------------------------");
            looking.reverso(generic);
        }
    }
}