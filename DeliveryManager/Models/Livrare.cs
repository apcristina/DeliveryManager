using DeliveryManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryManager.Models
{
    public class Livrare
    {
        public int IdLivrare { get; set; }
        public Colet Comanda { get; set; }
        public Curier Curier { get; set; }
        public Adresa AdresaLivrare { get; set; }
        public Status Status { get; set; }

        public Livrare() { }

        public Livrare(Colet comanda, Curier curier, Adresa adresaLivrare, Status status)
        {
            this.Comanda = comanda;
            this.Curier = curier;
            this.AdresaLivrare = adresaLivrare;
            this.Status = status;
        }

        public override string ToString()
        {
            return $"Livrare #{IdLivrare} [{Status}] - Destinație: {AdresaLivrare}";
        }

        public void AvanseazaStatus()
        {
            switch (this.Status)
            {
                case Status.InDepozit:
                    this.Status = Status.InCurs;
                    break;
                case Status.InCurs:
                    this.Status = Status.Finalizat;
                    if (this.Comanda != null)
                        this.Comanda.DataLivrare = DateTime.Now;
                    break;
            }
        }

        public string ObtineEstimareLivrare()
        {
            if (Status == Status.Finalizat)
            {
                return $"Livrat la data: {Comanda.DataLivrare.ToString("dd/MM/yyyy HH:mm")}";
            }

            if (this.Status == Status.InCurs)
            {
                return "Curierul este pe traseu. Se livreaza astazi!";
            }

            return $"Coletul este in depozit. Estimam livrarea pana la: {Comanda.DataLivrare.ToString("dd/MM/yyyy")}";
        }
    }

}
