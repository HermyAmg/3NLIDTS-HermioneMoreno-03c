using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_HermioneMoreno_03c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ingresa valores para calcular la temperatura: ");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("");
        }
    }
}
