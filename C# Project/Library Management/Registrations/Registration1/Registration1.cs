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

namespace Loginpage
{
    public partial class Registration1 : Form
    {
        public Registration1()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;
            string email = txtemail.Text;
            string password = txtpassword.Text;
            string confirm = txtconfirm.Text;
            string phone = txtphone.Text;
            string dob = dateTimePicker1.Text;
            string address = txtaddress.Text;
            string category = comboBox1.Text;
            string gender = "";
            if (rdmale.Checked)
                gender = "Male";
            else if (rdfemale.Checked)
                gender = "Female";

            if (name == "" || password == "" || confirm == "" || gender == "")
            {
                MessageBox.Show("All fields are required!");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True";
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query =
        "INSERT INTO Registration1(Name, Email, Password, [Phone Number], [Date of Birth], Gender, Category, Address) " +
        "OUTPUT INSERTED.[User Id] " +
        "VALUES ('" + name + "','" + email + "','" + password + "','" + phone + "','" +
        dob + "','" + gender + "','" + category + "','" + address + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            int newUserId = Convert.ToInt32(cmd.ExecuteScalar());

            // customerdata table insert
            // loginQuery পরিবর্তন করুন এভাবে:
            string loginQuery = "INSERT INTO logintable( Name, Password, Category) " +
                                "VALUES ( '" + name + "', '" + password + "', '" + category + "')";

            SqlCommand loginCmd = new SqlCommand(loginQuery, conn);
            loginCmd.ExecuteNonQuery();

            MessageBox.Show(
                "Registration Successful!\nYour User ID is: " + newUserId,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            conn.Close();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Form login = new System.Windows.Forms.Form();
            login.Show();
            this.Hide();
        }
    }
}
