using System.Data.Common;

namespace Husdjur
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet pet = new Pet("Eldor");

            Console.WriteLine($"{pet.Name}");

            Dog dog = new Dog("Lassie");

            Console.WriteLine($"{dog.Name}");

            pet.Feed(); 

            dog.Feed();

            dog.Fetch();

            Parrot parrot = new Parrot("Einstein");

            parrot.Talk();

            parrot.Feed();

            Console.WriteLine($"{parrot.Name}");

            Console.ReadKey();  

        }
    }
}
