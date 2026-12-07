namespace Loginpage
{
    partial class AdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnbokadmin = new System.Windows.Forms.Button();
            this.btnbookslot = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtavaiable = new System.Windows.Forms.ComboBox();
            this.cmbpayment = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtduration = new System.Windows.Forms.TextBox();
            this.b = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbslot = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.cmbtype = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtuser = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtdriving = new System.Windows.Forms.TextBox();
            this.txtnumber = new System.Windows.Forms.TextBox();
            this.txtmodel = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbvehicle = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btndlt = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnbokadmin
            // 
            this.btnbokadmin.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbokadmin.Location = new System.Drawing.Point(61, 505);
            this.btnbokadmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnbokadmin.Name = "btnbokadmin";
            this.btnbokadmin.Size = new System.Drawing.Size(260, 50);
            this.btnbokadmin.TabIndex = 15;
            this.btnbokadmin.Text = "Booking Slot";
            this.btnbokadmin.UseVisualStyleBackColor = true;
            this.btnbokadmin.Click += new System.EventHandler(this.btnbooking_Click);
            // 
            // btnbookslot
            // 
            this.btnbookslot.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbookslot.Location = new System.Drawing.Point(43, 439);
            this.btnbookslot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnbookslot.Name = "btnbookslot";
            this.btnbookslot.Size = new System.Drawing.Size(313, 62);
            this.btnbookslot.TabIndex = 16;
            this.btnbookslot.Text = "Registration For Vehicle";
            this.btnbookslot.UseVisualStyleBackColor = true;
            this.btnbookslot.Click += new System.EventHandler(this.btnbookslot_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(370, 53);
            this.label1.TabIndex = 17;
            this.label1.Text = "Admin Dashboard";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 31);
            this.label2.TabIndex = 18;
            this.label2.Text = "Slot";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 31);
            this.label3.TabIndex = 19;
            this.label3.Text = "Vehicle Type";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtavaiable);
            this.panel1.Controls.Add(this.cmbpayment);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.btnbokadmin);
            this.panel1.Controls.Add(this.btnbookslot);
            this.panel1.Controls.Add(this.txtduration);
            this.panel1.Controls.Add(this.b);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cmbslot);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.cmbtype);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(11, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(454, 662);
            this.panel1.TabIndex = 20;
            // 
            // txtavaiable
            // 
            this.txtavaiable.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtavaiable.FormattingEnabled = true;
            this.txtavaiable.Items.AddRange(new object[] {
            "12:00 AM To 02:00 AM",
            "12:30 AM To 02:30 AM",
            "01:00 AM To 03:00 AM",
            "01:30 AM To 03:30 AM",
            "02:00 AM To 04:00 AM",
            "02:30 AM To 04:30 AM",
            "03:00 AM To 05:00 AM",
            "03:30 AM To 05:30 AM",
            "04:00 AM To 06:00 AM",
            "04:30 AM To 06:30 AM",
            "05:00 AM To 07:00 AM",
            "05:30 AM To 07:30 AM",
            "06:00 AM To 08:00 AM",
            "06:30 AM To 08:30 AM",
            "07:00 AM To 09:00 AM",
            "07:30 AM To 09:30 AM",
            "08:00 AM To 10:00 AM",
            "08:30 AM To 10:30 AM",
            "09:00 AM To 11:00 AM",
            "09:30 AM To 11:30 AM",
            "10:00 AM To 12:00 PM",
            "10:30 AM To 12:30 PM",
            "11:00 AM To 01:00 PM",
            "11:30 AM To 01:30 PM",
            "12:00 PM To 02:00 PM",
            "12:30 PM To 02:30 PM",
            "01:00 PM To 03:00 PM",
            "01:30 PM To 03:30 PM",
            "02:00 PM To 04:00 PM",
            "02:30 PM To 04:30 PM",
            "03:00 PM To 05:00 PM",
            "03:30 PM To 05:30 PM",
            "04:00 PM To 06:00 PM",
            "04:30 PM To 06:30 PM",
            "05:00 PM To 07:00 PM",
            "05:30 PM To 07:30 PM",
            "06:00 PM To 08:00 PM",
            "06:30 PM To 08:30 PM",
            "07:00 PM To 09:00 PM",
            "07:30 PM To 09:30 PM",
            "08:00 PM To 10:00 PM",
            "08:30 PM To 10:30 PM",
            "09:00 PM To 11:00 PM",
            "09:30 PM To 11:30 PM",
            "10:00 PM To 12:00 AM",
            "10:30 PM To 12:30 AM",
            "11:00 PM To 01:00 AM",
            "11:30 PM To 01:30 AM",
            "12:00 AM To 03:00 AM",
            "12:30 AM To 03:30 AM",
            "01:00 AM To 04:00 AM",
            "01:30 AM To 04:30 AM",
            "02:00 AM To 05:00 AM",
            "02:30 AM To 05:30 AM",
            "03:00 AM To 06:00 AM",
            "03:30 AM To 06:30 AM",
            "04:00 AM To 07:00 AM",
            "04:30 AM To 07:30 AM",
            "05:00 AM To 08:00 AM",
            "05:30 AM To 08:30 AM",
            "06:00 AM To 09:00 AM",
            "06:30 AM To 09:30 AM",
            "07:00 AM To 10:00 AM",
            "07:30 AM To 10:30 AM",
            "08:00 AM To 11:00 AM",
            "08:30 AM To 11:30 AM",
            "09:00 AM To 12:00 PM",
            "09:30 AM To 12:30 PM",
            "10:00 AM To 01:00 PM",
            "10:30 AM To 01:30 PM",
            "11:00 AM To 02:00 PM",
            "11:30 AM To 02:30 PM",
            "12:00 PM To 03:00 PM",
            "12:30 PM To 03:30 PM",
            "01:00 PM To 04:00 PM",
            "01:30 PM To 04:30 PM",
            "02:00 PM To 05:00 PM",
            "02:30 PM To 05:30 PM",
            "03:00 PM To 06:00 PM",
            "03:30 PM To 06:30 PM",
            "04:00 PM To 07:00 PM",
            "04:30 PM To 07:30 PM",
            "05:00 PM To 08:00 PM",
            "05:30 PM To 08:30 PM",
            "06:00 PM To 09:00 PM",
            "06:30 PM To 09:30 PM",
            "07:00 PM To 10:00 PM",
            "07:30 PM To 10:30 PM",
            "08:00 PM To 11:00 PM",
            "08:30 PM To 11:30 PM",
            "09:00 PM To 12:00 AM",
            "09:30 PM To 12:30 AM",
            "10:00 PM To 01:00 AM",
            "10:30 PM To 01:30 AM",
            "11:00 PM To 02:00 AM",
            "11:30 PM To 02:30 AM",
            "12:00 AM To 04:00 AM",
            "12:30 AM To 04:30 AM",
            "01:00 AM To 05:00 AM",
            "01:30 AM To 05:30 AM",
            "02:00 AM To 06:00 AM",
            "02:30 AM To 06:30 AM",
            "03:00 AM To 07:00 AM",
            "03:30 AM To 07:30 AM",
            "04:00 AM To 08:00 AM",
            "04:30 AM To 08:30 AM",
            "05:00 AM To 09:00 AM",
            "05:30 AM To 09:30 AM"});
            this.txtavaiable.Location = new System.Drawing.Point(260, 261);
            this.txtavaiable.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtavaiable.Name = "txtavaiable";
            this.txtavaiable.Size = new System.Drawing.Size(167, 39);
            this.txtavaiable.TabIndex = 28;
            // 
            // cmbpayment
            // 
            this.cmbpayment.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbpayment.FormattingEnabled = true;
            this.cmbpayment.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Mobile Banking"});
            this.cmbpayment.Location = new System.Drawing.Point(260, 322);
            this.cmbpayment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbpayment.Name = "cmbpayment";
            this.cmbpayment.Size = new System.Drawing.Size(167, 39);
            this.cmbpayment.TabIndex = 27;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 322);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(201, 31);
            this.label5.TabIndex = 26;
            this.label5.Text = "Payment Method";
            // 
            // txtduration
            // 
            this.txtduration.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtduration.Location = new System.Drawing.Point(260, 200);
            this.txtduration.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtduration.Name = "txtduration";
            this.txtduration.Size = new System.Drawing.Size(167, 38);
            this.txtduration.TabIndex = 24;
            // 
            // b
            // 
            this.b.AutoSize = true;
            this.b.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b.Location = new System.Drawing.Point(20, 207);
            this.b.Name = "b";
            this.b.Size = new System.Drawing.Size(111, 31);
            this.b.TabIndex = 23;
            this.b.Text = "Duration";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(177, 31);
            this.label4.TabIndex = 22;
            this.label4.Text = "Available Time";
            // 
            // cmbslot
            // 
            this.cmbslot.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbslot.Location = new System.Drawing.Point(260, 141);
            this.cmbslot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbslot.Name = "cmbslot";
            this.cmbslot.Size = new System.Drawing.Size(167, 38);
            this.cmbslot.TabIndex = 21;
            this.cmbslot.TextChanged += new System.EventHandler(this.cmbslot_TextChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(102, 385);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(175, 50);
            this.button1.TabIndex = 21;
            this.button1.Text = "Add Slot";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbtype
            // 
            this.cmbtype.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbtype.FormattingEnabled = true;
            this.cmbtype.Items.AddRange(new object[] {
            "Car",
            "Bike",
            "Cycle"});
            this.cmbtype.Location = new System.Drawing.Point(260, 81);
            this.cmbtype.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbtype.Name = "cmbtype";
            this.cmbtype.Size = new System.Drawing.Size(167, 39);
            this.cmbtype.TabIndex = 21;
            this.cmbtype.SelectedIndexChanged += new System.EventHandler(this.cmbtype_SelectedIndexChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtuser);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtdriving);
            this.panel2.Controls.Add(this.txtnumber);
            this.panel2.Controls.Add(this.txtmodel);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.cmbvehicle);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.btnsearch);
            this.panel2.Controls.Add(this.btndlt);
            this.panel2.Controls.Add(this.btnupdate);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(513, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(770, 566);
            this.panel2.TabIndex = 21;
            // 
            // txtuser
            // 
            this.txtuser.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtuser.Location = new System.Drawing.Point(233, 262);
            this.txtuser.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtuser.Name = "txtuser";
            this.txtuser.Size = new System.Drawing.Size(167, 38);
            this.txtuser.TabIndex = 34;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(27, 269);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(93, 31);
            this.label10.TabIndex = 33;
            this.label10.Text = "User Id";
            // 
            // txtdriving
            // 
            this.txtdriving.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdriving.Location = new System.Drawing.Point(233, 498);
            this.txtdriving.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtdriving.Name = "txtdriving";
            this.txtdriving.Size = new System.Drawing.Size(167, 38);
            this.txtdriving.TabIndex = 29;
            // 
            // txtnumber
            // 
            this.txtnumber.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnumber.Location = new System.Drawing.Point(233, 439);
            this.txtnumber.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtnumber.Name = "txtnumber";
            this.txtnumber.Size = new System.Drawing.Size(167, 38);
            this.txtnumber.TabIndex = 30;
            // 
            // txtmodel
            // 
            this.txtmodel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmodel.Location = new System.Drawing.Point(233, 385);
            this.txtmodel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtmodel.Name = "txtmodel";
            this.txtmodel.Size = new System.Drawing.Size(167, 38);
            this.txtmodel.TabIndex = 31;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(27, 505);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(184, 31);
            this.label9.TabIndex = 32;
            this.label9.Text = "Driving License";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(21, 446);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(190, 31);
            this.label8.TabIndex = 31;
            this.label8.Text = "Vehicle Number";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(21, 385);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(174, 31);
            this.label7.TabIndex = 30;
            this.label7.Text = "Vehicle Model";
            // 
            // cmbvehicle
            // 
            this.cmbvehicle.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbvehicle.FormattingEnabled = true;
            this.cmbvehicle.Items.AddRange(new object[] {
            "Car",
            "Bike",
            "Cycle"});
            this.cmbvehicle.Location = new System.Drawing.Point(233, 314);
            this.cmbvehicle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbvehicle.Name = "cmbvehicle";
            this.cmbvehicle.Size = new System.Drawing.Size(167, 39);
            this.cmbvehicle.TabIndex = 29;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(21, 314);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 31);
            this.label6.TabIndex = 29;
            this.label6.Text = "Vehicle Type";
            // 
            // btnsearch
            // 
            this.btnsearch.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.Location = new System.Drawing.Point(562, 261);
            this.btnsearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(175, 50);
            this.btnsearch.TabIndex = 24;
            this.btnsearch.Text = "Search";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btndlt
            // 
            this.btndlt.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndlt.Location = new System.Drawing.Point(562, 385);
            this.btndlt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btndlt.Name = "btndlt";
            this.btndlt.Size = new System.Drawing.Size(175, 50);
            this.btndlt.TabIndex = 23;
            this.btndlt.Text = "Delete";
            this.btndlt.UseVisualStyleBackColor = true;
            this.btndlt.Click += new System.EventHandler(this.btndlt_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.Location = new System.Drawing.Point(562, 322);
            this.btnupdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(175, 50);
            this.btnupdate.TabIndex = 22;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(764, 238);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1295, 685);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AdminDashboard";
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnbokadmin;
        private System.Windows.Forms.Button btnbookslot;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbtype;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox cmbslot;
        private System.Windows.Forms.TextBox txtduration;
        private System.Windows.Forms.Label b;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbpayment;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox txtavaiable;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btndlt;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cmbvehicle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtdriving;
        private System.Windows.Forms.TextBox txtnumber;
        private System.Windows.Forms.TextBox txtmodel;
        private System.Windows.Forms.TextBox txtuser;
        private System.Windows.Forms.Label label10;
    }
}