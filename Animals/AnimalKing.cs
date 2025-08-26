using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals
{
    public class AnimalKing : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("King roars");
        }

        public virtual void ShowDominance()
        {
            Console.WriteLine("King's dominance");
        }
    }
}