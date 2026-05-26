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
    public partial class FormLivrari : Form
    {
       
        private LivrareRepository repository = new LivrareRepository();
        private BindingList<Livrare> bindingListLivrari;
        public FormLivrari()
        {
            InitializeComponent();
        }

        private void FormLivrari_Load(object sender, EventArgs e)
        {
            RefreshLista();
        }

        private void RefreshLista()
        {
            var listaLivrari = repository.GetAllLivrari();
            bindingListLivrari = new BindingList<Livrare>(listaLivrari);

            dgvLivrari.AutoGenerateColumns = false;
            dgvLivrari.Columns.Clear();
        
            dgvLivrari.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdLivrare", 
                HeaderText = "ID Livrare",
                Width = 90
            });
            
            dgvLivrari.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Comanda", 
                HeaderText = " AWB",
                Width = 250
            });
            
            dgvLivrari.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Curier", 
                HeaderText = "Curier alocat",
                Width = 180
            });

            dgvLivrari.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status", 
                HeaderText = "Status curent",
                Width = 120
            });

            dgvLivrari.DataSource = bindingListLivrari;
        }

        private void btnAdaugaLivrare_Click(object sender, EventArgs e)
        {
            FormAdaugaLivrare form=new FormAdaugaLivrare();
            form.ShowDialog();
            RefreshLista();
        }

        private void btnSchimbaStatus_Click(object sender, EventArgs e)
        {
            if (dgvLivrari.CurrentRow != null)
            {
                Livrare selectata = (Livrare)dgvLivrari.CurrentRow.DataBoundItem;

                if (selectata.Status == Status.Finalizat)
                {
                    MessageBox.Show("Aceasta livrare este deja predata destinatarului!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                selectata.AvanseazaStatus();

                try
                {
                    repository.UpdateLivrare(selectata);
                    MessageBox.Show($"Status actualizat!\n{selectata.ObtineEstimareLivrare()}", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    bindingListLivrari.ResetBindings();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la salvarea statusului: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Selectati o livrare din tabel!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStergeLivrare_Click(object sender, EventArgs e)
        {
            if (dgvLivrari.CurrentRow != null)
            {
                Livrare selectata = (Livrare)dgvLivrari.CurrentRow.DataBoundItem;

                var rezultat = MessageBox.Show($"Sigur doriti sa stergeti livrarea cu id-ul {selectata.IdLivrare}?",
                                               "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    try
                    {
                        repository.DeleteLivrare(selectata.IdLivrare);
                        bindingListLivrari.Remove(selectata);

                        MessageBox.Show("Livrarea a fost stearsa din istoric.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la stergerea livrarii: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selectati livrarea pe care doriti sa o stergeti!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
