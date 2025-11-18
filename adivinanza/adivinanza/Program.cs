using System;

namespace adivinanza
{
    class adivinar
    {
        static int Gcontador = 0;
        static int Pcontador = 0;
        public void Adivina(int valor)
        {
            Random random = new Random();
            int numero = random.Next(1, 6);
            Console.WriteLine("--------------------------------------------------------------------------------");
            if (numero == valor)
            {
                Console.WriteLine($"Adivinaste, si era {valor}");
                Gcontador++;
            }
            else
            {
                Console.WriteLine($"Mal, el numero era {numero}");
                Pcontador++;
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
        }
        public string puntos()
        {
            return $"\n \nVeces ganado: {Gcontador} \nVeces perdido: {Pcontador} ";
        }
    }
    class Program
    {
        static void Main(string[] args) {
            bool seguir = true;
            adivinar adivinar = new adivinar();
            
            while (seguir ==true)
            {
                Console.WriteLine("!!Incia el juego!! \n Por favor ingresa un numero que sea entre 1 a 10");
                Console.WriteLine("Adivina el numero random");
                int valor= int.Parse(Console.ReadLine());
                adivinar.Adivina(valor);
                Console.WriteLine("Quieres seguir jugando");
                Console.WriteLine("--------------------------------------------------------------------------------");
                Console.WriteLine("Escribe y si quieres seguir jugando o escribe n si no");
                string respuesta= Console.ReadLine();
                switch (respuesta)
                {
                    case "y":
                        continue;
                        break;
                    case "Y":
                        continue;
                        break;
                    case "n":
                        seguir = false;
                        break;
                    case "N":
                        seguir = false;
                        break;
                    case null:
                        break;
                            
                }
            }
            Console.WriteLine(adivinar.puntos());
            
        }

    }
}
