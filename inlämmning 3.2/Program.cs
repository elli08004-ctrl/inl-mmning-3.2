using System;

namespace upg3._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Har du gått ut gymnasiet? Svara \"j\" för ja och \"n\" för nej");
            string gymnasie = Console.ReadLine();

            switch (gymnasie)
            {
                case ("j"):
                    Console.WriteLine("Hur gammal är du?");
                    int ålder = int.Parse(Console.ReadLine());

                    if (ålder < 22)
                    {
                        Console.WriteLine("Vi vill gärna anställa dig!");
                    }
                    else
                    {
                        Console.WriteLine("Vi letar tyvärr efter annan personal just nu.");
                    }
                    break;
                
                default:
                    Console.WriteLine("Vi letar tyvärr efter annan personal just nu");
                    break;
            }
        }
    }
}