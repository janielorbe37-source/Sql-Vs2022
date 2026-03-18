using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void RegisterStudent_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { "ACT","BSOA","HM"});
            cmbSection.Items.AddRange(new string[] { "ACT-1F", "BSOA-1G", "HM-1E" });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text.Trim();
            string lastname = txtLastName.Text.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int age = 0;

            if (string.IsNullOrEmpty(firstname))
            {
                MessageBox.Show("Enter Your firstname");
                return;
            }
            else if (string.IsNullOrEmpty(lastname)) {

                MessageBox.Show("Enter Your LastName");
                return;
            }
            else if (string.IsNullOrEmpty(course))
            {

                MessageBox.Show("Enter Your Course");
                return;
            }
            else if (string.IsNullOrEmpty(section))
            {

                MessageBox.Show("Enter Your Section");
                return;
            }
            else if (! int.TryParse(txtAge.Text.Trim(),out age)) 
            {
                MessageBox.Show("Please enter valid age");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = " INSERT INTO tblstudentlist";
                query += "(firstname,lastname,age,course,section) ";
                query += "VALUES (@firstnameVal, @lastnameVal, @ageVal, @courseVal, @section)";
                
                MySql.Data.MySqlClient.MySqlCommand cmb = 
                    new MySql.Data.MySqlClient.MySqlCommand(query , db.Connection);

                cmb.Parameters.AddWithValue("@firstnameVal", firstname);
                cmb.Parameters.AddWithValue("@lastnameVal", lastname);
                cmb.Parameters.AddWithValue("@ageVal", age);
                cmb.Parameters.AddWithValue("@courseVal", course);
                cmb.Parameters.AddWithValue("@section", section);

                cmb.ExecuteNonQuery();

                MessageBox.Show("Registered Successfull");
                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();
                cmbCourse.Text = "";
                cmbSection.Text = "";
            }
            catch (Exception ex)
            { 
            
                MessageBox.Show("something went wrong");

                MessageBox.Show(ex.ToString());
            }
            finally { db.Close(); }
        }
    }
}
