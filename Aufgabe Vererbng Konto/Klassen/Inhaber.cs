using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vererbng_Konto.Klassen
{
    internal class Inhaber
    {
        protected string _nachname;
        protected string _vorname;

        protected Inhaber(string nachname, string vorname)
        {
            _nachname = nachname;
            _vorname = vorname;

        }

        public string GetVorname()
        {
            return _vorname;
        }

        public string GetNachname()
        {
            return _nachname;
        }

        public void Ausgabe()
        {
            Console.WriteLine($"Name {_nachname}, {_vorname}");
        }

    }
}
