using Aufgabe_Vererbng_Konto.Klassen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vererbng_Konto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Sparkonto konto1 = new Sparkonto("Rachow", "Janis", 9.99, 374527592);
            Console.WriteLine(konto1.Ausgabe());

        }
    }
}
