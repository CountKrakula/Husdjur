using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Husdjur
{
    internal class Pet
    {
        public string Name { get; set; }
        public string Owner { get; set; }  
        
        public Pet(string name)
        {
            Name = name;
        }

        public void Feed()
        {
            Console.WriteLine($"{Name} is eating");
        }

    }
}
