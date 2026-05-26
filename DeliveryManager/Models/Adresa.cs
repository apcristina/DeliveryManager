using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryManager.Models
{
    public class Adresa
    {
        public string Strada { get; set; }
        public string Numar { get; set; }
        public string Localitate { get; set; }
        public string Judet { get; set; }
        public string CodPostal { get; set; }
        public int Zona { get; set; }

        public override string ToString()
        {
            return $"{Strada}, Nr. {Numar}, {Localitate}, {Judet} - Zona: {GetNumeZona()}";
        }

        public Adresa() { }
        public Adresa(string strada, string numar, string localitate, string judet, string codPostal)
        {
            this.Strada = strada;
            this.Numar = numar;
            this.Localitate = localitate;
            this.Judet = judet;
            this.CodPostal = codPostal;
            this.Zona = GetCodZona();
        }

        public int GetCodZona()
        { 
            if (!CodPostal.StartsWith("0"))
                return 9;

            int aDouaCifra = int.Parse(CodPostal[1].ToString());

            return aDouaCifra;
        
        }

        public string GetNumeZona()
        {
            int cod = GetCodZona();
            switch (cod)
            {
                case 1: return "Bucuresti - Sector 1";
                case 2: return "Bucuresti - Sector 2";
                case 3: return "Bucuresti - Sector 3";
                case 4: return "Bucuresti - Sector 4";
                case 5: return "Bucuresti - Sector 5";
                case 6: return "Bucuresti - Sector 6";
                case 7: return "Ilfov Nord";
                case 8: return "Ilfov Sud";
                case 9: return "Zona Exterioara";
                default: return "Bucuresti - Centru - Distributie"; 
            }
        }
    }
}
