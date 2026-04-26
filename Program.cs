using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Looop_Of_Nest
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.WriteLine();
            Console.WriteLine();

            //Multiplication table

            for (int i= 1; i <=12; i++)
            {
                for (int J = 1; J <=12; J++)
                {
                    Console.Write(i*J + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
