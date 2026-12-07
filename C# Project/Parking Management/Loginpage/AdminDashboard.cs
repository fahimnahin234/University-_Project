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
    public partial class AdminDashboard : Form
    {
        string uid;

        public AdminDashboard(string userid)
        {
            InitializeComponent();
            uid = userid;
        }
        
        private void btnbooking_Click(object sender, EventArgs e)
        {
            BookingSlot c = new BookingSlot();
            c.Show();
            this.Hide();
        }

        private void btnbookslot_Click(object sender, EventArgs e)
        {
            BookRegistration v = new BookRegistration();
            v.Show();
            this.Hide();
        }
        private SqlConnection Connect()
        {
            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=ParkingManagementSystem; Integrated Security=True";
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();
            return conn;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Connect();

            string type = cmbtype.Text;
            

            int count;
            if (!int.TryParse(cmbslot.Text, out count))
            {
                MessageBox.Show("Enter valid number!");
                return;
            }

            string duration = txtduration.Text;

            string availableTime = txtavaiable.Text;

            string prefix = "";

            if (type == "Bike") prefix = "B";
            else if (type == "Car") prefix = "C";
            else if (type == "Cycle") prefix = "CY";

            for (int i = 1; i <= count; i++)
            {
                string slot = prefix + i;
                string payment = cmbpayment.Text;

                string query = "INSERT INTO AllSlots1 (Slot, VehicleType, Duration, AvailableTime, Payment) " +
 "VALUES ('" + slot + "','" + type + "','" + duration + "','" +
 availableTime + "','" + payment + "')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }

            conn.Close();

            MessageBox.Show("Slots Generated Successfully!");
        }

        private void cmbtype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void cmbslot_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=ParkingManagementSystem;Integrated Security=True;");

            conn.Open();

            string query = "select * from VehicleRegistration WHERE VehicleType='" + cmbvehicle.Text + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataAdapter adp = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();

            adp.Fill(ds);

            DataTable dt = ds.Tables[0];

            dataGridView1.DataSource = dt;

            dataGridView1.AutoGenerateColumns = true;

            conn.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtuser.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

            cmbvehicle.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

            txtmodel.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            txtnumber.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

            txtdriving.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();


        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=ParkingManagementSystem;Integrated Security=True;");

            conn.Open();

            string query = "Update VehicleRegistration set " +
               "VehicleType='" + cmbvehicle.Text + "'," +
               "VehicleModel='" + txtmodel.Text + "'," +
               "VehicleNumber='" + txtnumber.Text + "'," +
               "DrivingLicense='" + txtdriving.Text + "' " +
               "where ID=" + txtuser.Text;

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Data Updated Successfully!");
        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS;Initial Catalog=ParkingManagementSystem;Integrated Security=True;");

            conn.Open();

            string query = "Delete from VehicleRegistration where ID=" + txtuser.Text;

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Data Deleted Successfully!");

            cmbvehicle.Text = "";
            txtmodel.Text = "";
            txtnumber.Text = "";
            txtdriving.Text = "";

           
        }
    }
}
