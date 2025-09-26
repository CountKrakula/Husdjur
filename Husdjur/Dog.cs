using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Husdjur
{
    internal class Dog : Pet 

    {

        public Dog(string name) : base (name)
        {
            
        }
        public void Fetch()
        {
            Console.WriteLine($"{Name} fetches!");
        }
    }
}
