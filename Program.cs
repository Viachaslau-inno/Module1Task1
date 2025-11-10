using System;

namespace Module1Task1
{
    class Program
    {
        static void Main()
        {
            Data data1 = new Data(FirstName: "ignat", LastName: "investor", CurrencyCode: "USD ");
            Console.WriteLine("Test: 1\n" + data1.ToString());

            Data data2 = new Data(FirstName: "Igor", LastName: "Radin", CurrencyCode: "USDT");
            Console.WriteLine("Test: 2\n" + data2.ToString());

            Data data3 = new Data(FirstName: "Sasha", LastName: "verov", CurrencyCode: "Rub");
            Console.WriteLine("Test: 3\n" + data3.ToString());
            Console.ReadKey();
        }
    }
}
