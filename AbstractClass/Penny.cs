// This is the penny class where it uses the coin abstract class and returns 0.01 as the value

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass
{
    internal class Penny : Coin
    {
        public Penny(int count) : base(count)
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
                return 0.01m;
            }
        }
    }


}
