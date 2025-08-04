using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Cs_3.Interface
{
    internal interface IMyType

    {

        // What can Write Interface The Interface :
        // 1. Signature of Property 
        // 2. Signature of Method    { Name , Parameter , Return Type}
        // 3. Default Implmented Methods  { fully Implemented Methods }


        //  2. Signature of Methods  { Name  , Paramter  , Return Type}

        void MyFun();

        // 1. Signature of properties 
         
        double salary { set; get; }

        // 3. Default Implmented Methods  { fully Implemented Methods }

        void print()
        {
            Console.WriteLine("  ");
        }


    }
}
