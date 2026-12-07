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
    public partial class Studentdashboard : System.Windows.Forms.Form
    {
        string uname;
        string category;
        public Studentdashboard()
        {
            InitializeComponent();
        }
        public Studentdashboard(string name, string cat)
        {
            InitializeComponent();
            uname = name;
            category = cat;
        }





        private void button3_Click(object sender, EventArgs e)
        {
            Book_Portal b = new Book_Portal(uname, category);
            b.Show();
            this.Hide();
        }



        private void Studentdashboard_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True");

            conn.Open();

            string query = "SELECT * FROM Registration1 WHERE Name='" + uname + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtname.Text = dr["Name"].ToString();
                txtuserid.Text = dr["User Id"].ToString();
                txtemail.Text = dr["Email"].ToString();
                txtnumber.Text = dr["Phone Number"].ToString();
                txtpassword.Text = dr["Password"].ToString();
                txtgender.Text = dr["Gender"].ToString();
                txtdob.Text = dr["Date Of Birth"].ToString();
                txtaddress.Text = dr["Address"].ToString();
            }

            conn.Close();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Form1 c = new Form1();
            c.Show();
            this.Hide();

        }
        private void show()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True");

            conn.Open();

            string query = "select * from Studentprofile";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            adp.Fill(ds);

            DataTable dt = ds.Tables[0];

            dataGridView1.DataSource = dt;
            dataGridView1.AutoGenerateColumns = true;

            conn.Close();
        }

        private void btnshow_Click(object sender, EventArgs e)
        {
            show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnreturn_Click(object sender, EventArgs e)
        {



            if (dataGridView1.SelectedRows.Count > 0)
            {
                SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=LibaryManganmentSystem;Integrated Security=True");

                conn.Open();

                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["UserID"].Value);

                string query = "Delete from Studentprofile where UserID = " + id;

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.ExecuteNonQuery();

                conn.Close();

                show();
            }
            else
            {
                MessageBox.Show("Please select a row first");
           }
        


    }
    }
}
