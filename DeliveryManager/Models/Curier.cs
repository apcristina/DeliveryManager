using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryManager.Models
{
    public class Curier
    {
        public int IdCurier { get; set; }
        public string Nume { get; set; }

        public string Telefon { get; set; }
        public int Zona { get; set; }
        public Curier() { }

        public Curier(string nume, string telefon, int zona)
        {
            this.Nume = nume;
            this.Telefon = telefon;
            this.Zona = zona;
        }

        public override string ToString()
        {
            return $"{Nume} - Zona: {Zona.ToString()}";
        }
    }
}
