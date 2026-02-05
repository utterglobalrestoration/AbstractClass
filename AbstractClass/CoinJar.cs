// This is where the addition of coins to find total value is handled

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass
{
    internal class CoinJar
    {
        List<Coin> coins = new List<Coin>();
        public void AddCoin(Coin coin)
        {
            coins.Add(coin);
        }

        public decimal totalValue()
        {
            decimal sum = 0;
            for (int i = 0; i < coins.Count(); i++)
            {
                sum += coins[i].getValue();
            }
            return sum;
        }
    }
}