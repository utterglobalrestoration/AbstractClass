// This is the nickel class where it uses the coin abstract class and returns 0.05 as the value


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass
{
    internal class Nickel : Coin
    {
        public Nickel(int count) : base(count)
        {
            this.count = count;
        }
        public override decimal getValue()
        {
            return count * value;
        }
        public override decimal value
        {
            get
            {
                return 0.05m;
            }
        }
    }


}
