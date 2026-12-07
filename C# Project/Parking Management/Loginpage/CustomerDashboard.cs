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
    public partial class CustomerDashboard : Form
    {
        string uname;

        public CustomerDashboard(string name)
        {
            InitializeComponent();
            uname = name;
        }

        private void btnbookslot_Click(object sender, EventArgs e)
        {
            BookRegistration b = new BookRegistration();
            b.Show();
            this.Hide();
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {


            string query = "SELECT Name, [Phone Number] FROM Registration1 WHERE Name=@name";

            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=ParkingManagementSystem; Integrated Security=True");

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", uname);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtname.Text = dr["Name"].ToString();
                txtnumber.Text = dr["Phone Number"].ToString();
            }

            dr.Close();
            con.Close();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BookingSlot s=new BookingSlot();
            s.Show();
            this.Hide();
        }
    }
}
