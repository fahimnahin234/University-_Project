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
    public partial class Book_Portal : System.Windows.Forms.Form
    {
        string uname;
        string category;

        public Book_Portal(string name,string cat)
        {
            InitializeComponent();
            uname=name;
            category = cat;
        }
      





        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtnamestudent.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtcategory.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtedition.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtquantity.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True";

            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string input = txtnamestudent.Text.Trim();

            if (input == "")
            {
                MessageBox.Show("Enter book name");
                conn.Close();
                return;
            }

            string query = "SELECT * FROM Book WHERE [Book Name] LIKE '%" + input + "%'";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(
    @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=LibaryManganmentSystem;Integrated Security=True;");
            conn.Open();

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a book first");
                conn.Close();
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;

            string query = "INSERT INTO Studentprofile ([Book Name], Category, [Edition&Publication], Quantity) VALUES ('"
                            + row.Cells[1].Value + "','"
                            + row.Cells[2].Value + "','"
                            + row.Cells[3].Value + "','"
                            + row.Cells[4].Value + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Book Added to StudentProfile");
        }

        private void btnbackstudent_Click(object sender, EventArgs e)
        {
            Studentdashboard s = new Studentdashboard(uname, category);
            s.Show();
            this.Hide();
        }
    }
}
