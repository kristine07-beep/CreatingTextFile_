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
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void txtMiddle_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmRegistration_Load(object sender, EventArgs e)
        {
            var programs = new List<string>
            {
                "Computer Science",
                "Information Technology",
                "Accountancy",
                "Business Administration",
                "Psychology",
                "Engineering"
            };

            foreach (var program in programs) cbProgram.Items.Add(program);

            var genders = new List<string>
            {
                "Male",
                "Female",
            };

            foreach (var gender in genders) cbGender.Items.Add(gender);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try {

                string path = $@"C:\inetpub\{txtStudentNo.Text}.txt";
                using (var stream = new FileStream(path, FileMode.Create))
                using (StreamWriter outputFile = new StreamWriter(stream))
                {
                    var builder = new StringBuilder();
                    builder.AppendLine("Student No.: " + txtStudentNo.Text);
                    builder.AppendLine("Full Name: " + txtLastName.Text + ", " + txtFirstName.Text + " " + txtMiddle.Text);
                    builder.AppendLine("Program: " + cbProgram.SelectedItem.ToString());
                    builder.AppendLine("Gender: " + cbGender.SelectedItem.ToString());
                    builder.AppendLine("Age: " + txtAge.Text);
                    builder.AppendLine("Birthday: " + dtpBirthday.Value.ToShortDateString());
                    builder.AppendLine("Contact No.: " + txtContactNo.Text);

                    outputFile.Write(builder.ToString());
                }
            } catch (Exception ex) {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FrmStudentRecord().Show();
        }
    }
}
