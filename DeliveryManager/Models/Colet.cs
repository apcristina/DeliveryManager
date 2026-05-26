using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryManager.Models
{
    public class Colet
    {
        public string AWB { get; set; }
        public Client Destinatar { get; set; }
        public Client Expeditor { get; set; }
        public decimal Valoare { get; set; }
        public double Greutate { get; set; }
        public DateTime DataLivrare { get; set; }
        public DateTime DataPlasare { get; set; }

        public Colet() 
        { 
            this.DataLivrare = DateTime.Now.AddDays(2);
            this.DataPlasare = DateTime.Now;
            this.AWB = GenereazaAWB();
        }

        public Colet(Client destinatar, Client expeditor, decimal valoare, double greutate)
        {
            this.AWB = GenereazaAWB();
            this.Destinatar = destinatar;
            this.Expeditor = expeditor;
            this.Valoare = valoare;
            this.Greutate = greutate;
            this.DataLivrare = DateTime.Now.AddDays(2);
            this.DataPlasare = DateTime.Now;

        }

        private string GenereazaAWB()
        {
            string data= DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"AWB{data}";
        }

        public override string ToString()
        {
            return this.AWB; 
        }
    }
}
