using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Cs_3.Interface
{
    internal class MyType :  IMyType  , IComparable , ICloneable  /*  -> Implement */
    {
        double IMyType.salary { get; set; }

        public double Clone()
        {
            throw new NotImplementedException();
        }

        public int CompareTo( object? obj)
        {
            throw new NotImplementedException();
        }

        void IMyType.MyFun()
        {
            Console.WriteLine( " Hello World");
        }
    }
}
