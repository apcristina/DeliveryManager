using DeliveryManager.Models;
using DeliveryManager.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeliveryManager.Forms
{
    public partial class FormClienti : Form
    {
        private BindingList<Client> clienti;
        private ClientRepository repository = new ClientRepository();
        public FormClienti()
        {
            InitializeComponent();
        }

        private void FormClienti_Load(object sender, EventArgs e)
        {
            RefreshLista();
        }

        private void RefreshLista()
        {
            List<Client> lista = repository.GetAllClienti();
            clienti = new BindingList<Client>(lista);
            dgvClienti.DataSource = clienti;
        }
        private void btnAdaugaClient_Click(object sender, EventArgs e)
        {
            FormAdaugaClient form = new FormAdaugaClient();
            form.ShowDialog();
            RefreshLista();
        }

        private void btnEditeazaClient_Click(object sender, EventArgs e)
        {
            Client selectat = (Client)dgvClienti.CurrentRow.DataBoundItem;

            FormAdaugaClient formEditare = new FormAdaugaClient(
                selectat.IdClient,
                selectat.Nume,
                selectat.Prenume,
                selectat.Telefon,
                selectat.Email,
                selectat.Adresa.Localitate,
                selectat.Adresa.Strada,
                selectat.Adresa.Numar,
                selectat.Adresa.Judet,
                selectat.Adresa.CodPostal
            );

            if (formEditare.ShowDialog() == DialogResult.OK)
            {
                RefreshLista();
            }
        }
    }
}
    

