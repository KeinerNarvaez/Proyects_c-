using System;

namespace notas
{
    class promedio
    {
        public void notas(float nota1, float nota2, float nota3, float nota4, float nota5)
        {
            var suma= nota1 + nota2 + nota3 + nota4 + nota5;
            var promedio = suma / 5;// La cantidad de notas
            var residuo = suma % 5;
            Console.WriteLine($"La suma de las notas es {suma} y el promedio de las notas es {promedio} el residuo es {residuo}");
        }
    }
    class Program
    {
        public static void Main(string[] args)
        {
            promedio promedio = new promedio();
            Console.WriteLine("Escribe las 5 notas");
            Console.WriteLine("Primer nota");
            var nota1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Segunda nota");
            var nota2 = float.Parse(Console.ReadLine());
            Console.WriteLine("Tercer nota");
            var nota3 = float.Parse(Console.ReadLine());
            Console.WriteLine("Cuarta nota");
            var nota4 = float.Parse(Console.ReadLine());
            Console.WriteLine("Quinta nota");
            var nota5= float.Parse(Console.ReadLine());
            promedio.notas(nota1, nota2, nota3, nota4, nota5);
        }
    }
}