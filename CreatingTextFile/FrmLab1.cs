using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CreatingTextFile
{
    public partial class FrmLab1 : Form
    {
        public FrmLab1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string path = $@"C:\inetpub\{FrmFileName.SetFileName}.txt";
            using (var stream = new FileStream(path, FileMode.Create))
            using (StreamWriter outputFile = new StreamWriter(stream))
            {
                outputFile.WriteLine(txtInput.Text);
                Console.WriteLine(txtInput.Text);
            }

            Hide();

            FrmRegistration fr = new FrmRegistration();
            fr.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
