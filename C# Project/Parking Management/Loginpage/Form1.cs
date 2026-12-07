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
using System.Xml.Linq;

namespace Loginpage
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

        private void btnregistration_Click(object sender, EventArgs e)
        {
            Registration r = new Registration();
            r.Show();
            this.Hide();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=ParkingManagementSystem; Integrated Security=True";

            SqlConnection conn = new SqlConnection(connString);

            string query = "SELECT [User Id], Category FROM logintable WHERE Name=@n AND Password=@p";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@n", txtusername.Text);
            cmd.Parameters.AddWithValue("@p", txtpassword.Text);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string userid = dr["User Id"].ToString();
                string category = dr["Category"].ToString();

                MessageBox.Show("Login Successful");

                if (category == "Admin")
                {
                    string name = txtusername.Text;
                    AdminDashboard s = new AdminDashboard(name);
                    s.Show();
                }
                else if (category == "Customer")
                {
                    string name = txtusername.Text;

                    CustomerDashboard a = new CustomerDashboard(name);
                    a.Show();
                }
                else if (category == "Manager")
                {
                    string name = txtusername.Text;
                    ManagerDashboard l = new ManagerDashboard(name);
                    l.Show();
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong Name or Password!");
            }

            conn.Close();
        }
    }
}
