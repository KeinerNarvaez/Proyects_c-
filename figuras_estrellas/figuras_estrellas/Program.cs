using System;
namespace estrella
{
    class estrellas
    {
        public void cubo(int numero)
        {
            for (int fila = 0; fila < numero; fila++)
            {
                for (int columna = 0; columna < numero; columna++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        public void creciente(int numero)
        {
            for (int fila = 0;fila < numero; fila++)
            {
                for(int columna = 0;columna < fila; columna++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        public void decre(int numero)
        {
            for (int fila = numero; fila >= 1; fila--)
            {
                for (int columna = 1; columna <= fila ; columna++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        public void piramide(int numero)
        {
            for (int fila = 1; fila <= numero; fila++)
            {
                for (int espacio= numero - fila; espacio > 0; espacio--)
                {
                    Console.Write(" ");
                }

                for (int columna = 1 ; columna <= (2* fila - 1); columna++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

        }
        public void piramideReversa(int numero)
        {
            for (int fila = numero- 1; fila >= 1; fila--)
            {
                for (int espacio = numero - fila; espacio > 0; espacio--)
                    Console.Write(" ");
                for (int col = 1; col <= (2 * fila - 1); col++)
                    Console.Write("*");
                Console.WriteLine();
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            estrellas estrellas = new estrellas();
            estrellas.cubo(20);
            Console.WriteLine("\n");
            estrellas.decre(20);
            estrellas.creciente(20);
            Console.WriteLine("\n");
            estrellas.piramide(20);
            estrellas.piramideReversa(20);
        }

    }
}