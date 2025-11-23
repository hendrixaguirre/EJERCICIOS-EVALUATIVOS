using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIOSCLASE.FORMS
{


    public partial class FrmEJER5 : Form
    {
        List<int> numeros = new List<int>();
        public FrmEJER5()
        {
            InitializeComponent();
            CargarNumeros();
        }

        private void CargarNumeros()
        {
            numeros.Add(5);
            numeros.Add(12);
            numeros.Add(99);
            numeros.Add(3);
            numeros.Add(44);
            numeros.Add(7);
            numeros.Add(81);
            numeros.Add(1);
            numeros.Add(27);
            numeros.Add(63);

            lbNumeros.Items.Clear();
            foreach (var n in numeros)
            {
                lbNumeros.Items.Add(n);
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int max = ObtenerMaximo();
            int min = ObtenerMinimo();
            int iteraciones = numeros.Count; // misma cantidad que elementos

            lblMaximo.Text = max.ToString();
            lblMinimo.Text = min.ToString();
            lblIteraciones.Text = iteraciones.ToString();
        }

        private int ObtenerMaximo()
        {
            int max = numeros[0];
            foreach (int n in numeros)
            {
                if (n > max)
                    max = n;
            }
            return max;
        }
        private int ObtenerMinimo()
        {
            int min = numeros[0];
            foreach (int n in numeros)
            {
                if (n < min)
                    min = n;
            }
            return min;
        }
    }
}
