using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aufgabe_Vererbng_Konto.Klassen
{
    internal class Konto : Inhaber
    {
        protected int _kontonummer;
        protected double _kontostand;
        protected string _anlegeDatum;
        protected double _zinssatz;

        protected Konto(string nachname, string vorname, double kontostand, int kontonummer) : base(nachname, vorname)
        { 
            _kontostand = kontostand;
            _kontonummer = kontonummer;
            DateTime now = DateTime.Now;
            _anlegeDatum = now.ToString("dd.MM.yyyy");

        }

        public void Einzahlen(double wert)
        {
            if (wert > 0)
            {
                _kontostand += wert;
            }

        }


        public void Auszahlen(double wert)
        {
            if (wert <0)
            {
                _kontostand -= wert;
            }
        }


        public double GetKontostand()
        {
            return _kontostand;
        }

        public double GetZinssatz()
        {
            return _zinssatz;
        }

        public string GetDate()
        {
            return _anlegeDatum;
        }

        public int GetKontonummer()
        {
            return _kontonummer;
        }

        public void Ausgabe()
        {
            base.InhaberAusgabe();
            Console.WriteLine($"Kontonr.: {GetKontonummer()}" +
                $"\nErstellungsdatum: {GetDate()}\nKontostand: {GetKontostand()}";); 
        }
        

    }
}
