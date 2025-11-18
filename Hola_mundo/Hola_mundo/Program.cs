using System;

namespace holaMundo
{
    enum dias
    {
        Lunes,
        Martes,
        Miércoles,
        Jueves,
        Viernes,
        Sábado,
        Domingo
    }
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Hola mundo"+dias.Lunes);
        }
    }
}