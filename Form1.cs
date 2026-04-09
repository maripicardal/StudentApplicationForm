using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace StudentRegistrationApplication
{
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();
        }

        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 31; i++)
            {
                cbDay.Items.Add(i.ToString());
            }

            for (int i = 1; i <= 12; i++)
            {
                cbMonth.Items.Add(i.ToString());
            }

            int currentYear = DateTime.Now.Year;
            for (int i = 1900; i <= currentYear; i++)
            {
                cbYear.Items.Add(i.ToString());
            }
        }



        private void btnRegister_Click(object sender, EventArgs e)
        {
            string gender = rbMale.Checked ? "Male" : "Female";
            string lastName = txtLastname.Text;
            string firstName = txtFirstname.Text;
            string middleName = txtMiddlename.Text;

            if (cbDay.SelectedIndex != -1 && cbMonth.SelectedIndex != -1 && cbYear.SelectedIndex != -1)
            {
                string day = cbDay.SelectedItem.ToString();
                string month = cbMonth.SelectedItem.ToString();
                string year = cbYear.SelectedItem.ToString();

                MessageBox.Show($"Student name: {firstName} {middleName} {lastName}\n" +
                                $"Gender: {gender}\n" +
                                $"Date of birth: {day}/{month}/{year}");
            }
            else
            {
                MessageBox.Show("Please select a complete Date of Birth.");
            }
        }
    }
}

