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
    public partial class FormAdaugaLivrare : Form
    {
        private ClientRepository clientRepository = new ClientRepository();
        private CurierRepository curierRepository = new CurierRepository();
        private LivrareRepository livrareRepository = new LivrareRepository();
       
        public FormAdaugaLivrare()
        {
            InitializeComponent();
        }

        private void FormAdaugaLivrare_Load(object sender, EventArgs e)
        {
            var clienti = clientRepository.GetAllClienti();
            cmbExpeditor.DataSource = new BindingList<Client>(clienti);
            cmbDestinatar.DataSource = new BindingList<Client>(clienti);

            var curieri = curierRepository.GetAllCurieri();
            cmbCurier.DataSource = new BindingList<Curier>(curieri);

        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtValoare.Text) || string.IsNullOrEmpty(txtGreutate.Text))
            {
                MessageBox.Show("Va rugam sa completati toate campurile coletului!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Client expeditorSelectat = (Client)cmbExpeditor.SelectedItem;
                Client destinatarSelectat = (Client)cmbDestinatar.SelectedItem;
                

                if (expeditorSelectat.IdClient == destinatarSelectat.IdClient)
                {
                    MessageBox.Show("Expeditorul nu poate fi aceeași persoană cu destinatarul!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Adresa adresaDestinatar = destinatarSelectat.Adresa;

                int zonaCalculata = adresaDestinatar.GetCodZona();

                Curier curierAlocatAutomat = curierRepository.GetCurierByZona(zonaCalculata);

                if (curierAlocatAutomat == null)
                {
                    MessageBox.Show($"Nu exista curieri in {adresaDestinatar.GetNumeZona()}.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    curierAlocatAutomat = curierRepository.GetCurierByZona(0);
                }
                decimal valoare = Convert.ToDecimal(txtValoare.Text);
                double greutate = Convert.ToDouble(txtGreutate.Text);

                Colet coletNou = new Colet(destinatarSelectat, expeditorSelectat, valoare, greutate);

                Livrare livrareNoua = new Livrare();
                livrareNoua.Comanda = coletNou;
                livrareNoua.Curier = curierAlocatAutomat;
                livrareNoua.Status = Status.InDepozit;
                livrareNoua.AdresaLivrare = destinatarSelectat.Adresa;

                livrareRepository.AddLivrare(livrareNoua, destinatarSelectat.IdClient, expeditorSelectat.IdClient);

                MessageBox.Show($"Livrare salvata!\nCurier alocat: {curierAlocatAutomat.Nume}\nZona: {adresaDestinatar.GetNumeZona()}", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvarea livrarii: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
