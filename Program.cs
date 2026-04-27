using System;
using System.Threading;
namespace Stopwatch
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();

        }
        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("S = Segundos => 10 segundos");
            Console.WriteLine("M = Minutos => 1 minuto");
            Console.WriteLine("0 = Sair");
            Console.WriteLine("Quantos tempo deseja contar?");

            string data = Console.ReadLine().ToLower();
            char type = char.Parse (data.Substring(data.Length - 1, 1));

            Console.WriteLine(data);
            Console.WriteLine(type);

        }

        static void Start(int time)
        {
            int currentTime = 0;

            while (currentTime != time)
            {
                Console.Clear();
                currentTime++;
                Console.WriteLine(currentTime);
                Thread.Sleep(1000);
            }
            Console.Clear();
            Console.WriteLine("stopwatch finalizado... retornado para o menu");
            Thread.Sleep(2000);


        }
    }
}