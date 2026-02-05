// This is the whole frontend

using AbstractClass;
using System;

public class Program
{
    public static void Main()
    {
        CoinJar coinJar = new CoinJar();

        Console.WriteLine($@"Add coins to your coin jar
quarter - add a quarter
dime - add a dime
nickel - add a nickel
penny - add a penny
");
        while(true)
        {
            Console.WriteLine("What coin would you like to add: ");
            string coinType = Console.ReadLine().ToLower();
            Console.WriteLine("How many coins?");
            int count;
            string input = Console.ReadLine();
            bool success = int.TryParse(input, out count);
            if (success && count > 0)
            {
                switch(coinType)
                {
                    case "quarter":
                        coinJar.AddCoin(new Quarter(count));
                        break;
                    case "dime":
                        coinJar.AddCoin(new Dime(count));
                        break;
                    case "penny":
                        coinJar.AddCoin(new Penny(count));
                        break;
                    case "nickel":
                        coinJar.AddCoin(new Nickel(count));
                        break;
                    default:
                        Console.WriteLine("Plese put a valid coin Quarter/Dime/Nickle/Penny");
                        break;
                }
                Console.WriteLine($"Your new total is {coinJar.totalValue()}\n");
            }
            else
            {
                Console.WriteLine("You must put a valid non negative number of coins");
            }
        }

    }

}