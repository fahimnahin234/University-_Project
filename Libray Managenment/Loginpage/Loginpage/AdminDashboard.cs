using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Loginpage
{
    public partial class AdminDashboard : System.Windows.Forms.Form
    {
        string uname;
        string category;
        public AdminDashboard(string name,string cat)
        {
            InitializeComponent();
            uname = name;
            category = cat;
        }
     


        private void button1_Click(object sender, EventArgs e)
        {
            Admin_Controll b = new Admin_Controll(uname,category);
            b.Show();
            this.Hide();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=LibaryManganmentSystem; Integrated Security=True";

            SqlConnection conn = new SqlConnection(connString);

            conn.Open();

            string input = txtbookname.Text.Trim();

            string category = cmbcategory.Text;

            if (input == "" || category == "")
            {
                MessageBox.Show("Select category and enter name");

                conn.Close();

                return;
            }

            string query = "";

            if (category == "Book")
            {
                query = "SELECT * FROM Book WHERE [Book Name] LIKE '%" + input + "%'";
            }
            else if (category == "Student")
            {
                query = "SELECT * FROM Registration1 WHERE Name LIKE '%" + input + "%'";
            }

            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
        }

       

        private void btnupdate_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();
            this.BindingContext[dataGridView1.DataSource].EndCurrentEdit();

            SqlConnection conn = new SqlConnection(
            @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=LibaryManganmentSystem;Integrated Security=True;");
            conn.Open();

            string category = cmbcategory.Text;

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a row first");
                conn.Close();
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;

            string query = "";

            if (category == "Book")
            {
                query = "Update Book set [Book Name]='" + row.Cells[1].Value +
                        "', Category='" + row.Cells[2].Value +
                        "', [Edition&Publication]='" + row.Cells[3].Value +
                        "', Quantity='" + row.Cells[4].Value +
                        "' where UserID=" + row.Cells[0].Value;
            }
            else if (category == "Student")
            {
                query = "Update Registration1 set Name='" + row.Cells[1].Value +
                        "', Email='" + row.Cells[2].Value +
                        "', [Phone Number]='" + row.Cells[3].Value +
                        "', Gender='" + row.Cells[4].Value +
                        "', [Date of Birth]='" + row.Cells[5].Value +
                        "', Category='" + row.Cells[6].Value +
                        "', Address='" + row.Cells[7].Value +
                        "' where ID=" + row.Cells[0].Value;
            }

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Updated Successfully");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

     

        private void button2_Click(object sender, EventArgs e)
        {
            Registration1 r = new Registration1();
            r.Show();
            this.Hide();
        }

        private void btnupdat_Click(object sender, EventArgs e)
        {

          
            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=LibaryManganmentSystem;Integrated Security=True;");

            conn.Open();

            string category = cmbcategory.Text;

            string query = "";

            dataGridView1.Columns[0].ReadOnly = true;

            if (category == "Book")
            {
                query = "Update Book set " +
                        "[Book Name]='" + dataGridView1.CurrentRow.Cells[0].Value.ToString() + "'," +
                        "Category='" + dataGridView1.CurrentRow.Cells[1].Value.ToString() + "'," +
                        "[Edition&Publication]='" + dataGridView1.CurrentRow.Cells[2].Value.ToString() + "'," +
                        "Quantity='" + dataGridView1.CurrentRow.Cells[3].Value.ToString() + "' " +
                        "where UserID='" + dataGridView1.CurrentRow.Cells[4].Value.ToString() + "'";
            }
            else if (category == "Student")
            {
                query = "Update Registration1 set " +
          "Name='" + dataGridView1.CurrentRow.Cells[0].Value.ToString() + "'," +
          "Email='" + dataGridView1.CurrentRow.Cells[2].Value.ToString() + "'," +
          "[Phone Number]='" + dataGridView1.CurrentRow.Cells[3].Value.ToString() + "'," +
          "[Password]='" + dataGridView1.CurrentRow.Cells[4].Value.ToString() + "'," +
          "Gender='" + dataGridView1.CurrentRow.Cells[5].Value.ToString() + "'," +
          "[Date of Birth]='" + Convert.ToDateTime(dataGridView1.CurrentRow.Cells[6].Value).ToString("yyyy-MM-dd") + "'," +
          "Category='" + dataGridView1.CurrentRow.Cells[7].Value.ToString() + "'," +
          "Address='" + dataGridView1.CurrentRow.Cells[8].Value.ToString() + "' " +
          "where [User Id]=" + dataGridView1.CurrentRow.Cells[1].Value.ToString();
            }

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Updated Successfully");

            Show();
        
        
        
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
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
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Form1 c = new Form1();
            c.Show();
            this.Hide();
        }

        private void Btndelete_Click(object sender, EventArgs e)
        {
            
            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=LibaryManganmentSystem;Integrated Security=True;");

            conn.Open();

            string category = cmbcategory.Text;

            string query = "";

            if (category == "Book")
            {
                query = "Delete from Book where UserID=" +
                        dataGridView1.CurrentRow.Cells[1].Value.ToString();
            }
            else if (category == "Student")
            {
                query = "Delete from Registration1 where [User Id]=" +
                        dataGridView1.CurrentRow.Cells[1].Value.ToString();
            }

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Deleted Successfully");

            Show();
        
    }
    }
}
