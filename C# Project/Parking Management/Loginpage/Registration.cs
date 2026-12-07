using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Loginpage
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void btnbacklogin_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void btnaccountlogin_Click(object sender, EventArgs e)
        {
            string name = txtname.Text; 
            string email = txtemail.Text; 
            string password = txtpassword.Text; 
            string confirm = txtconfirm.Text;
            string phone = txtphone.Text;
            DateTime dob = dateTimePicker1.Value;
            string dob1 = dob.ToString("yyyy-MM-dd");
            string address = txtaddress.Text;
            string category = cmbcategory.Text; 
            string gender = rdmale.Checked ? "Male" : "Female";

            if (name == "" || password == "" || confirm == "")

            {

                MessageBox.Show("All fields are required!");

                return;

            }

            if (password != confirm)

            {

                MessageBox.Show("Passwords do not match!");

                return;

            }

            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=ParkingManagementSystem; Integrated Security=True";
            SqlConnection conn = new SqlConnection(connString); conn.Open();


            string query = "INSERT INTO Registration1(Name, Email, [Password], [Phone Number], [Date of Birth], Gender, Category, Address) " +
"VALUES ('" + name + "','" + email + "','" + password + "','" + phone + "','" + dob1 + "','" + gender + "','" + category + "','" + address + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            string loginQuery = "INSERT INTO logintable (Name, Password, Category) " + "VALUES ('" + name + "','" + password + "','" + category + "')";

            SqlCommand loginCmd = new SqlCommand(loginQuery, conn); loginCmd.ExecuteNonQuery();

            MessageBox.Show("Registration Successful!");

            conn.Close();
        }
    }
}
