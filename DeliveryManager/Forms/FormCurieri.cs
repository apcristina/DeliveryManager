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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace DeliveryManager.Forms
{
    public partial class FormCurieri : Form
    {
        private BindingList<Curier> curieri;
        private CurierRepository repository = new CurierRepository();
        public FormCurieri()
        {
            InitializeComponent();
        }

        private void FormCurieri_Load(object sender, EventArgs e)
        {
            RefreshLista();
        }

        private void RefreshLista()
        {
            List<Curier> lista = repository.GetAllCurieri();
            curieri = new BindingList<Curier>(lista);
            dgvCurieri.DataSource = curieri;
        }

        private void btnAdaugaCurier_Click(object sender, EventArgs e)
        {
            FormAdaugaCurier form=new FormAdaugaCurier();
            form.ShowDialog();
            RefreshLista();
        }

        private void btnEditeazaCurier_Click(object sender, EventArgs e)
        {
            if (dgvCurieri.CurrentRow != null)
            {
                Curier selectat = (Curier)dgvCurieri.CurrentRow.DataBoundItem;

                FormAdaugaCurier formEditare = new FormAdaugaCurier(
                    selectat.IdCurier,
                    selectat.Nume,
                    selectat.Telefon,
                    selectat.Zona
                );

                if (formEditare.ShowDialog() == DialogResult.OK)
                {
                    RefreshLista();
                }
            }
        }
        private void StergeCurier_Click(object sender, EventArgs e)
        {
            Curier selectat = (Curier)dgvCurieri.CurrentRow.DataBoundItem;

            if (MessageBox.Show($"Sunteti sigur ca vreti sa stergeti curierul {selectat.Nume} ?",
                "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                repository.DeleteCurier(selectat.IdCurier);
            RefreshLista();
        }   }
    }
}
