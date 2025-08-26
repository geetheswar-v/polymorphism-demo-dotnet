using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals
{
    public class Lion : AnimalKing
    {
        public override void MakeSound()
        {
            Console.WriteLine("roars");
        }

        public override void ShowDominance()
        {
            Console.WriteLine("Lion's dominance");
        }

        public void Hunt()
        {
            Console.WriteLine("Lion hunts");
        }
    }
}