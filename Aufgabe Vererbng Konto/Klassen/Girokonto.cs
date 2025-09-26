using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vererbng_Konto.Klassen
{
    internal class Girokonto:Konto
    {
        private string _gebuehrenTarif;
        private double _dispo;

        public Girokonto(string tarif,string nachname, string vorname,double kontostand, int kontonummer)
                        : base(nachname, vorname, kontostand, kontonummer)
        {
            _gebuehrenTarif = tarif;
        }

        public void SetGiroZins()
        {
            if (GetKontostand() < 0)
            {
                _zinssatz = 16;
            }
            else
            {
                _zinssatz = 0;
            }
        }

        public void Ausgabe()
        {
            base.Ausgabe();


        }




    }
}
