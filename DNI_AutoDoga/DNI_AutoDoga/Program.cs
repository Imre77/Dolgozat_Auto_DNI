using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DNI_AutoDoga
{
    class Program
    {
        static void Main(string[] args)
        {
            Auto auto1 = new Auto(
                "Toyota",
                "Corolla",
                2015,
                6.5,
                120000);

            auto1.adatkiiras();

            Console.ReadKey();
        }
       
    }
}
