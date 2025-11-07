using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAM_1A_ED_Cajas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hola");
            MessageBox.Show(
                    "Soy el mensaje",
                    "Soy el título",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1
                );
        }

        private void button2_Click(object sender, EventArgs e)
        {
            VentanaEmergente ve = new VentanaEmergente();
            ve.Show(); // NO MODAL
            //ve.ShowDialog(); // MODAL
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AboutBox1 ab = new AboutBox1();
            ab.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.ShowDialog();

            FontDialog fd = new FontDialog();
            fd.ShowDialog();

            PrintDialog pd = new PrintDialog();
            pd.ShowDialog();
        }
    }
}
