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
    public partial class BookingSlot : Form
    {
        string uname;
        public BookingSlot()
        {
            InitializeComponent();
        }

        private void BookingSlot_Load(object sender, EventArgs e)
        {
            SqlConnection conn = Connect();

            string query = "SELECT DISTINCT VehicleType FROM VehicleRegistration";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbvehicletype.Items.Add(dr["VehicleType"].ToString());
            }

            conn.Close();
        }

        private void btnbackcustomer_Click(object sender, EventArgs e)
        {
            CustomerDashboard c = new CustomerDashboard(uname);
            c.Show();
            this.Hide();
        }
        private SqlConnection Connect()
        {
            string connString = @"Data Source=LAPTOP-16OPIDMQ\SQLEXPRESS; Initial Catalog=ParkingManagementSystem; Integrated Security=True";

            SqlConnection conn = new SqlConnection(connString);
            conn.Open();
            return conn;
        }
        private void InsertBookingSlot()
        {
            SqlConnection conn = Connect();

            string vehicleType = cmbvehicletype.Text;

            string query = "INSERT INTO BookingSlot (VehicleType,Slot,Duration,EntryTime,ExitTime,PaymentMethod) " +
                           "VALUES ('" + vehicleType + "','" + txtslot.Text + "','" + cmbduration.Text + "','" + txtentry.Text + "','" + txttime.Text + "','" + cmbpayment.Text + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Slot = txtslot.Text;
            string Duration = cmbduration.Text;
            string Entry = txtentry.Text;
            string Exit = txttime.Text;
            string payment = cmbpayment.Text;
            InsertBookingSlot();
            MessageBox.Show("Booking Successful!");
        }
        private void CheckAvailableSlot(string slot)
        {
            SqlConnection conn = Connect();

            string query = "SELECT COUNT(*) FROM BookingSlot WHERE Slot='" + slot + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            int count = (int)cmd.ExecuteScalar();

            if (count == 0)
            {
                txtslot.Text = slot;
            }

            conn.Close();
        }
        private void cmbvehicletype_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtslot.Text = "";

            if (cmbvehicletype.Text == "Bike")
            {
                CheckAvailableSlot("B1");
                CheckAvailableSlot("B2");
                CheckAvailableSlot("B3");
                CheckAvailableSlot("B4");
                CheckAvailableSlot("B5");
            }
            else if (cmbvehicletype.Text == "Car")
            {
                CheckAvailableSlot("A1");
                CheckAvailableSlot("A2");
                CheckAvailableSlot("A3");
                CheckAvailableSlot("A4");
                CheckAvailableSlot("A5");
            }
            else if (cmbvehicletype.Text == "Cycle")
            {
                CheckAvailableSlot("C1");
                CheckAvailableSlot("C2");
                CheckAvailableSlot("C3");
                CheckAvailableSlot("C4");
                CheckAvailableSlot("C5");
            }

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void LoadAvailableSlots()
        {
            SqlConnection conn = Connect();

            string vehicleType = cmbvehicletype.Text;
            string query = "SELECT Slot, VehicleType, Duration, AvailableTime, Payment FROM AllSlots1 " +
                           "WHERE VehicleType='" + vehicleType + "' " +
                           "AND Slot NOT IN (SELECT Slot FROM BookingSlot)";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conn.Close();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

            LoadAvailableSlots();

        }

      

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtslot.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

            cmbvehicletype.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

            cmbduration.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            txttime.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

            cmbpayment.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }
    }
}
