using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vererbng_Konto.Klassen
{
    internal class Sparkonto:Konto
    {

        public Sparkonto(string nachname, string vorname, double kontostand, int kontonummer)
                        : base(nachname, vorname, kontostand, kontonummer)
        {

        }

        public void ZinsAbfrage()
        {

        }


    }
}
