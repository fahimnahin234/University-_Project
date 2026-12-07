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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Loginpage
{
    public partial class BookRegistration : Form
    {
        string uname;
        public BookRegistration()
        {
            InitializeComponent();
            btnbooking.Enabled = false;
        }

        private void BookSlot_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {

            CustomerDashboard d = new CustomerDashboard(uname);
            d.Show();
            this.Hide();
        }

        private void btnbooking_Click(object sender, EventArgs e)
        {
            BookingSlot c = new BookingSlot();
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
        private void InsertVehicleInfo()
        {
            SqlConnection conn = Connect();

            string query = "INSERT INTO VehicleRegistration (VehicleType,VehicleModel,VehicleNumber,DrivingLicense) " +
                           "VALUES ('" + cmbvehicletype.Text + "','" + txtmodel.Text + "','" + txtvehnumber.Text + "','" + txtdriving.Text + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string vehicleType = cmbvehicletype.Text;
            string vehicleModel = txtmodel.Text;
            string vehicleNumber = txtvehnumber.Text;
            string drivingLicense = txtdriving.Text;

            try
            {
                InsertVehicleInfo();

                MessageBox.Show("Submitted Successfully!");

                btnbooking.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Submission Failed!");
                btnbooking.Enabled = false;
            }


        }
       
    }
}
