namespace Loginpage
{
    partial class BookingSlot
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
            this.label10 = new System.Windows.Forms.Label();
            this.cmbpayment = new System.Windows.Forms.ComboBox();
            this.cmbduration = new System.Windows.Forms.ComboBox();
            this.txttime = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtentry = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnbackcustomer = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbvehicletype = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnsearch = new System.Windows.Forms.Button();
            this.txtslot = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(78, 349);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(201, 31);
            this.label10.TabIndex = 35;
            this.label10.Text = "Payment Method";
            // 
            // cmbpayment
            // 
            this.cmbpayment.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbpayment.FormattingEnabled = true;
            this.cmbpayment.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Mobile Banking"});
            this.cmbpayment.Location = new System.Drawing.Point(311, 349);
            this.cmbpayment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbpayment.Name = "cmbpayment";
            this.cmbpayment.Size = new System.Drawing.Size(241, 39);
            this.cmbpayment.TabIndex = 34;
            // 
            // cmbduration
            // 
            this.cmbduration.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbduration.FormattingEnabled = true;
            this.cmbduration.Items.AddRange(new object[] {
            "1Hour",
            "1Hour",
            "1Hour",
            "1Hour"});
            this.cmbduration.Location = new System.Drawing.Point(311, 171);
            this.cmbduration.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbduration.Name = "cmbduration";
            this.cmbduration.Size = new System.Drawing.Size(241, 39);
            this.cmbduration.TabIndex = 33;
            // 
            // txttime
            // 
            this.txttime.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttime.Location = new System.Drawing.Point(311, 286);
            this.txttime.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txttime.Name = "txttime";
            this.txttime.Size = new System.Drawing.Size(241, 38);
            this.txttime.TabIndex = 32;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(105, 286);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 31);
            this.label5.TabIndex = 31;
            this.label5.Text = "Avaiable Time";
            // 
            // txtentry
            // 
            this.txtentry.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtentry.Location = new System.Drawing.Point(311, 228);
            this.txtentry.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtentry.Name = "txtentry";
            this.txtentry.Size = new System.Drawing.Size(241, 38);
            this.txtentry.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(143, 228);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 31);
            this.label7.TabIndex = 28;
            this.label7.Text = "Duration";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(119, 171);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(155, 31);
            this.label8.TabIndex = 27;
            this.label8.Text = "Vehcile Type";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(52, 106);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(222, 31);
            this.label9.TabIndex = 26;
            this.label9.Text = "Select Parking Slot";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(292, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 53);
            this.label1.TabIndex = 36;
            this.label1.Text = "Booking Slot";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(148, 439);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(215, 54);
            this.button1.TabIndex = 37;
            this.button1.Text = "Book Now";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnbackcustomer
            // 
            this.btnbackcustomer.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbackcustomer.Location = new System.Drawing.Point(400, 439);
            this.btnbackcustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnbackcustomer.Name = "btnbackcustomer";
            this.btnbackcustomer.Size = new System.Drawing.Size(215, 54);
            this.btnbackcustomer.TabIndex = 38;
            this.btnbackcustomer.Text = "Back";
            this.btnbackcustomer.UseVisualStyleBackColor = true;
            this.btnbackcustomer.Click += new System.EventHandler(this.btnbackcustomer_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(701, 352);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 31);
            this.label2.TabIndex = 39;
            this.label2.Text = "Vehcile Type";
            // 
            // cmbvehicletype
            // 
            this.cmbvehicletype.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbvehicletype.FormattingEnabled = true;
            this.cmbvehicletype.Items.AddRange(new object[] {
            "Car",
            "Bike",
            "Cycle"});
            this.cmbvehicletype.Location = new System.Drawing.Point(906, 352);
            this.cmbvehicletype.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbvehicletype.Name = "cmbvehicletype";
            this.cmbvehicletype.Size = new System.Drawing.Size(241, 39);
            this.cmbvehicletype.TabIndex = 40;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(707, 106);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(533, 194);
            this.dataGridView1.TabIndex = 42;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // btnsearch
            // 
            this.btnsearch.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.Location = new System.Drawing.Point(906, 417);
            this.btnsearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(215, 54);
            this.btnsearch.TabIndex = 43;
            this.btnsearch.Text = "Search";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // txtslot
            // 
            this.txtslot.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtslot.Location = new System.Drawing.Point(311, 106);
            this.txtslot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtslot.Name = "txtslot";
            this.txtslot.Size = new System.Drawing.Size(241, 38);
            this.txtslot.TabIndex = 44;
            // 
            // BookingSlot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 518);
            this.Controls.Add(this.txtslot);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cmbvehicletype);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnbackcustomer);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cmbpayment);
            this.Controls.Add(this.cmbduration);
            this.Controls.Add(this.txttime);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtentry);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "BookingSlot";
            this.Text = "BookingSlot";
            this.Load += new System.EventHandler(this.BookingSlot_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbpayment;
        private System.Windows.Forms.ComboBox cmbduration;
        private System.Windows.Forms.TextBox txttime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtentry;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnbackcustomer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbvehicletype;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.TextBox txtslot;
    }
}