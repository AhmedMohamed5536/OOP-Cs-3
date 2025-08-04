using OOP_Cs_3.Interface;
using OOP_Cs_3.Interface_Ex02;
using OOP_Cs_3.Interface_EX03;

namespace OOP_Cs_3
{
    internal class Program
    {
        
        #region EX01
		
        // class
        // struct
        // enum
        // interface

        static void Print10Number(SeriesByTwo series)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{series.Current}");
                series.Next();
            }
            Console.WriteLine();
            series.Reset();

        }


        static void Print10Number(SeriesByThree series)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{series.Current}");
                series.Next();
            }
            Console.WriteLine();
            series.Reset();

        }


        static void Print10Number(SeriesByFour series)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{series.Current}");
                series.Next();
            }
            Console.WriteLine();
            series.Reset();

        }


        static void Print10Number(ISeries series)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{series.Current}");
                series.Next();
            }
            Console.WriteLine();
            series.Reset();

        }


        static void Main(string[] args)
        {

            #region Interface Ex01
            // Interface  : Reference Type
            // code Contract Between The Develobor Who write it and the Develober Who Use it {Implmentation}

            // ImyType myType = new ImuType();      ------>> // Note :  Can't create From Any Interface


            //MyType myType = new MyType();
            //myType.salary = 1200;
            //Console.WriteLine(myType.salary);
            //muType.MyFun();

            IMyType myType;
            // Ref --. can Refer To object From Any Class Witch Implemented The Interafce  'ImyType'

            //myType = new MyType();
            //Console.WriteLine(MyType.salary);
            //myType.MyFun();
            //myType.print(); 
            #endregion

            //SeriesByTwo seriesByTwo = new SeriesByTwo();
            //SeriesByThree seriesByThree = new SeriesByThree();
            //SeriesByFour seriesByFour = new SeriesByFour();


            //Print10Number(seriesByTwo);


            Employee[] employees = new Employee[3];
            {

                new Employee() { Id = 1, Name = "Ahmed", Age = 30, salary = 1200 };
                new Employee() { Id = 2, Name = "Omer", Age = 20, salary = 1000 };
                new Employee() { Id = 3, Name = "Yasmien", Age = 10, salary = 500 };

            }

            Array.Sort(employees);

            foreach (Employee item in employees)
            {
                Console.WriteLine(item);
            }


            #endregion


            Car car = new Car();

            car.Speed = 120;
            car.Forward();









        }
    }


}
