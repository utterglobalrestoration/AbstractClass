// This is the coin abstract class which is used to make all the coin types

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass
{
    abstract class Coin
    {
        public abstract decimal value { get; }
        public int count { get; set; }

        protected Coin(int count)
        {
            if (count > 0)
            {
                this.count = count;
            }
        }

        public abstract decimal getValue();
    }
}
