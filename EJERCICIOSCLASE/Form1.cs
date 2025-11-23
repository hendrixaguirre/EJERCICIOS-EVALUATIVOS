using EJERCICIOSCLASE.FORMS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIOSCLASE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
           
        }

        private void btnEjer1_Click(object sender, EventArgs e)
        {
            FrmEJER1 formEjer1 = new FrmEJER1();
            formEjer1.Show();
        }

        private void btnEjer2_Click(object sender, EventArgs e)
        {
            FrmEJER2 formEjer2 = new FrmEJER2();
            formEjer2.Show();
        }

        private void btnEjer3_Click(object sender, EventArgs e)
        {
            FrmEJER3 formEjer3 = new FrmEJER3();
            formEjer3.Show();
        }

        private void btnEjer4_Click(object sender, EventArgs e)
        {
            FrmEJER4 formEjer4 = new FrmEJER4();
            formEjer4.Show();
        }

        private void btnEjer5_Click(object sender, EventArgs e)
        {
            FrmEJER5 formEjer5 = new FrmEJER5();
            formEjer5.Show();
        }
    }
}
