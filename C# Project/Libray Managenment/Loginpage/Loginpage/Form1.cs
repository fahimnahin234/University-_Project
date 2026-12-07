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
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True";

            SqlConnection conn = new SqlConnection(connString);

            string query = "SELECT Category FROM logintable WHERE Name=@n AND [Password]=@p";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@n", txtname.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtpassword.Text.Trim());

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string name = txtname.Text.Trim();

                string category = dr["Category"].ToString();

                MessageBox.Show("Login Successful");

                if (category == "Admin")
                {
                    AdminDashboard a = new AdminDashboard(name,category);
                    a.Show();
                }
                else if (category == "Student")
                {
                    Studentdashboard s = new Studentdashboard(name,category);
                    s.Show();
                }
                else if (category == "Libarian")
                {
                    Libarian l = new Libarian(name);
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



        private void btncreate_Click(object sender, EventArgs e)
        {
            Registration1 r = new Registration1();
            r.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
