using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryManager.Models
{
    public class Client
    {
        public int IdClient { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public Adresa Adresa { get; set; }

        public Client() { }

        public Client(string nume, string prenume, string telefon, string email, Adresa adresa)
        {
            this.Nume = nume;
            this.Prenume = prenume;
            this.Telefon = telefon;
            this.Email = email;
            this.Adresa = adresa;
        }

        public override string ToString()
        {
            return $"{Nume} {Prenume} - {Telefon}";
        }

    }
}
