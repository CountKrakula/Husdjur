using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Husdjur
{
    internal class Parrot : Pet 
    {
        public Parrot(string name) : base(name) 
        {
           
        }
        public void Talk()
        {
            Console.WriteLine($"{Name} talks!");
        }
    }
}
