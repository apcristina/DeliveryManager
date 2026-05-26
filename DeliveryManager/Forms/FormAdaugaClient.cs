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
    public partial class FormAdaugaClient : Form
    {
        private bool esteEditare = false;
        private int idClientDeEditat;
        ClientRepository repository = new ClientRepository();

        public FormAdaugaClient()
        {
            InitializeComponent();
        }

        public FormAdaugaClient(int idClient, string nume, string prenume, string telefon, string email, string localitate, string strada, string numar, string judet, string codPostal)
        {
            InitializeComponent();
            esteEditare = true;
            idClientDeEditat = idClient;

            this.Text = "Editeaza date client";
            btnSalveazaClient.Text = "Actualizeaza";

            txtNume.Text = nume;
            txtPrenume.Text = prenume;
            txtTelefon.Text = telefon;
            txtEmail.Text = email;
            txtLocalitate.Text = localitate;
            txtStrada.Text = strada;
            txtNumar.Text = numar;
            txtJudet.Text = judet;
            txtCodPostal.Text = codPostal;
        }

        private void btnSalveazaClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text) ||
               string.IsNullOrWhiteSpace(txtPrenume.Text) ||
               string.IsNullOrWhiteSpace(txtTelefon.Text) ||
               string.IsNullOrWhiteSpace(txtStrada.Text) ||
               string.IsNullOrWhiteSpace(txtNumar.Text) ||
               string.IsNullOrWhiteSpace(txtCodPostal.Text))
            {
                MessageBox.Show("Va rugam sa completati toate campurile obligatorii!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTelefon.Text.Length > 15)
            {
                MessageBox.Show("Numarul de telefon nu poate depasi 15 caractere!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Adresa adresaNoua = new Adresa(
                txtStrada.Text,
                txtNumar.Text,
                txtLocalitate.Text,
                txtJudet.Text,
                txtCodPostal.Text);

                Client clientNou = new Client();
                clientNou.Nume = txtNume.Text;
                clientNou.Prenume = txtPrenume.Text;
                clientNou.Telefon = txtTelefon.Text;

                clientNou.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;
                clientNou.Adresa = adresaNoua;

                if (esteEditare)
                {
                    clientNou.IdClient = idClientDeEditat;
                    repository.UpdateClient(clientNou);
                    MessageBox.Show("Datele clientului au fost actualizate!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    repository.AddClient(clientNou);
                    MessageBox.Show("Clientul a fost adaugat!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la baza de date: " + ex.Message, "Eroare Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
