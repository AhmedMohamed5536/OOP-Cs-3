using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Cs_3.Interface_EX03
{
    internal class Car : IMovable
    {
        public int Speed { get; set; }
        public void Backward()
        {
            Console.WriteLine( " Car Imovable Backward");
        }
        public void Forward()
        {
            Console.WriteLine("Car Imovable Forward");
        }
        public void left()
        {
            Console.WriteLine("Car Imovable left");
        }
        public void Right()
        {
            Console.WriteLine("Car IMovable Right");
        }
    }
}
