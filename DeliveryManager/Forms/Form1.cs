using DeliveryManager.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeliveryManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void clientiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormClienti form = new FormClienti();
            form.ShowDialog();
        }

        private void curieriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCurieri form = new FormCurieri();
            form.ShowDialog();
        }

        private void livrariToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLivrari form = new FormLivrari();
            form.ShowDialog();
        }

        private void coleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormColete form= new FormColete();
            form.ShowDialog();
        }
    }
}
