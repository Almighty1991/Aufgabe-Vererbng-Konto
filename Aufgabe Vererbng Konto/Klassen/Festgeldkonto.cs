using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vererbng_Konto.Klassen
{
    internal class Festgeldkonto:Konto
    {
        private DateTime _minLaufzeit;

        public Festgeldkonto(DateTime min_laufzeit, string nachname, string vorname, double kontostand,int kontonummer)
                        : base(nachname, vorname, kontostand, kontonummer)
        {
            _minLaufzeit = min_laufzeit;
        }



    }
}
