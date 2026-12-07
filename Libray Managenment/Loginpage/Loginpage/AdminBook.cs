using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Loginpage
{
    public partial class Admin_Controll : System.Windows.Forms.Form
    {
        string uname;
        string category;
        public Admin_Controll(string name,string cat)
        {
            InitializeComponent();
            uname = name;
            category = cat;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtbook.Text;
            string category = txtbookcate.Text;
            string edition = txtedition.Text;
            string quantity = txtquantity.Text;

            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True";

            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "INSERT INTO Book([Book Name],Category,[Edition&Publication],Quantity) VALUES('"
                + name + "','"
                + category + "','"
                + edition + "','"
                + quantity + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Book Added Successfully!");

            conn.Close();
        }

        private void btnbackadmin_Click(object sender, EventArgs e)
        {
            AdminDashboard b = new AdminDashboard(uname,category);
            b.Show();
            this.Close();
        }
    }
}
