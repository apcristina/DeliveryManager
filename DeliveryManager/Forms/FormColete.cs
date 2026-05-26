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
    public partial class FormColete : Form
    {
        private ColetRepository repository=new ColetRepository();
        private List<Colet> colete=new List<Colet>();
        public FormColete()
        {
            InitializeComponent();
        }

        private void FormColete_Load(object sender, EventArgs e)
        {
            RefreshLista();
        }

        private void RefreshLista()
        {
            colete = repository.GetAllColete();
            dgvColete.DataSource = new BindingList<Colet>(colete);
        }
        private void txtColeteCautare_TextChanged(object sender, EventArgs e)
        {
            string textCautat = txtColeteCautare.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(textCautat))
            {
                dgvColete.DataSource = new BindingList<Colet>(colete);
            }
            else
            {
                var listaFiltrata = colete.Where(c => c.AWB.ToLower().Contains(textCautat)).ToList();
                dgvColete.DataSource = new BindingList<Colet>(listaFiltrata);
            }
        }
    }
}
