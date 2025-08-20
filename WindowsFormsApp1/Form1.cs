using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLer_Click(object sender, EventArgs e)
        {
            if (txbTemperatura.Text == "")
            {

                MessageBox.Show("Digite a temperatura!!!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            else
            {
                double temperatura = double.Parse(txbTemperatura.Text);

                if (temperatura > 30)
                {
                    pibClima.Image = Properties.Resources.promotional;
                }
                else if (temperatura >= 16 && temperatura <= 30)
                {
                    pibClima.Image = Properties.Resources.meio_a_meio;
                }
                else
                {
                    pibClima.Image = Properties.Resources.frio;
                }
                lblData.Text = $"Data: {DateTime.Now.Day.ToString()} / {DateTime.Now.Month}";



            }
        }

        private void txbTemperatura_KeyDown(object sender, KeyEventArgs e)
        {
           if(e.KeyCode == Keys.Enter)
            {
                btnLer.PerformClick();
            }
        }

        private void txbTemperatura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '-' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}


    