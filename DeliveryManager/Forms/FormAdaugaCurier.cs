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
    public partial class FormAdaugaCurier : Form
    {
        private bool esteEditare = false;
        private int idCurierDeEditat;
        CurierRepository repository = new CurierRepository();

        public FormAdaugaCurier()
        {
            InitializeComponent();
        }

        public FormAdaugaCurier(int idCurier, string nume, string telefon, int zona)
        {
            InitializeComponent();
            esteEditare = true;
            idCurierDeEditat = idCurier;
            this.Text = "Editează Date Curier";
            btnSalveazaCurier.Text = "Actualizează";
            txtNumeCurier.Text = nume;
            txtTelefonCurier.Text = telefon;
            txtZonaCurier.Text = zona.ToString();
        }

        private void btnSalveazaCurier_Click(object sender, EventArgs e)
        {
            epCurier.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtNumeCurier.Text))
            {
                epCurier.SetError(txtNumeCurier, "Numele curierului este obligatoriu!");
                valid = false; 
            }

            if (string.IsNullOrWhiteSpace(txtTelefonCurier.Text))
            {
                epCurier.SetError(txtTelefonCurier, "Numarul de telefon este obligatoriu!");
                valid = false;
            }
            else if (txtTelefonCurier.Text.Trim().Length > 15)
            {
                epCurier.SetError(txtTelefonCurier, "Numarul de telefon nu poate depăși 15 caractere!");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtZonaCurier.Text))
            {
                epCurier.SetError(txtZonaCurier, "Zona este obligatorie!");
                valid = false;
            }
            else if (!int.TryParse(txtZonaCurier.Text.Trim(), out int zonaValidata))
            {
                epCurier.SetError(txtZonaCurier, "Zona trebuie sa fie un numar intreg valid!");
                valid = false;
            }

            if (valid == false)
            {
                return;
            }

            try
            {
                int zona = int.Parse(txtZonaCurier.Text.Trim());

                if (esteEditare)
                {
                    Curier curierModificat = new Curier();
                    curierModificat.IdCurier = idCurierDeEditat;
                    curierModificat.Nume = txtNumeCurier.Text.Trim();
                    curierModificat.Telefon = txtTelefonCurier.Text.Trim();
                    curierModificat.Zona = zona;

                    repository.UpdateCurier(curierModificat);
                    MessageBox.Show("Datele curierului au fost actualizate cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Curier curierNou = new Curier(txtNumeCurier.Text.Trim(), txtTelefonCurier.Text.Trim(), zona);

                    repository.AddCurier(curierNou); 
                    MessageBox.Show("Curierul a fost adaugat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A aparut o eroare la salvarea in baza de date: " + ex.Message, "Eroare Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

