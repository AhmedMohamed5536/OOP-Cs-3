using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Cs_3.Interface_EX03
{
    internal class IMovable
    {
        int speed { get; set; }
        void Forward();

        void Backward();
        void left();
        void right();

    }
}
