using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_Progra
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void BtnSuma_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(num1.Text);
            int n2 = int.Parse(num2.Text);
            int n3 = int.Parse(num3.Text);
            int suma = n1 + n2 + n3;
            MessageBox.Show("El resultado de la suma es: " + suma);
        }

        private void BtnResta_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(num1.Text);
            int n2 = int.Parse(num2.Text);
            int n3 = int.Parse(num3.Text);
            int resta = n1 - n2 - n3;
            MessageBox.Show("El resultado de la resta es: " + resta);
        }

        private void BtnDiv_Click(object sender, EventArgs e)
        {
            float n1 = int.Parse(num1.Text);
            float n2 = int.Parse(num2.Text);
            if(n2>0)
            {
                float division = n1 / n2;
                MessageBox.Show("El resultado es" + division);
            }
            else
            {
                MessageBox.Show("La division es indefinida");
            }
        }

        private void BtnProduc_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(num1.Text);
            int n2 = int.Parse(num2.Text);
            int n3 = int.Parse(num3.Text);
            int producto = n1 * n2 * n3;
            MessageBox.Show("El producto es" + producto);
        }
    }
}
