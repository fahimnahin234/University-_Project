namespace Loginpage
{
    partial class Admin_Controll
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin_Controll));
            this.txtbookcate = new System.Windows.Forms.ComboBox();
            this.txtbook = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtedition = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtquantity = new System.Windows.Forms.TextBox();
            this.btnsubmitbook = new System.Windows.Forms.Button();
            this.btnbackadmin = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtbookcate
            // 
            this.txtbookcate.FormattingEnabled = true;
            this.txtbookcate.Items.AddRange(new object[] {
            "Academic Books",
            "Stroy Books",
            "Comics Books"});
            this.txtbookcate.Location = new System.Drawing.Point(323, 198);
            this.txtbookcate.Name = "txtbookcate";
            this.txtbookcate.Size = new System.Drawing.Size(121, 24);
            this.txtbookcate.TabIndex = 9;
            // 
            // txtbook
            // 
            this.txtbook.Location = new System.Drawing.Point(323, 134);
            this.txtbook.Name = "txtbook";
            this.txtbook.Size = new System.Drawing.Size(129, 22);
            this.txtbook.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("PanRoman", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label3.Location = new System.Drawing.Point(170, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Book Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("PanRoman", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label2.Location = new System.Drawing.Point(189, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Category";
            // 
            // txtedition
            // 
            this.txtedition.Location = new System.Drawing.Point(323, 266);
            this.txtedition.Name = "txtedition";
            this.txtedition.Size = new System.Drawing.Size(129, 22);
            this.txtedition.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("PanRoman", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label1.Location = new System.Drawing.Point(74, 268);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "Edition and Publication";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("PanRoman", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label4.Location = new System.Drawing.Point(170, 343);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Quantity";
            // 
            // txtquantity
            // 
            this.txtquantity.Location = new System.Drawing.Point(323, 341);
            this.txtquantity.Name = "txtquantity";
            this.txtquantity.Size = new System.Drawing.Size(129, 22);
            this.txtquantity.TabIndex = 13;
            // 
            // btnsubmitbook
            // 
            this.btnsubmitbook.BackColor = System.Drawing.Color.Transparent;
            this.btnsubmitbook.Font = new System.Drawing.Font("PanRoman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnsubmitbook.Location = new System.Drawing.Point(725, 401);
            this.btnsubmitbook.Name = "btnsubmitbook";
            this.btnsubmitbook.Size = new System.Drawing.Size(109, 34);
            this.btnsubmitbook.TabIndex = 14;
            this.btnsubmitbook.Text = "Submit";
            this.btnsubmitbook.UseVisualStyleBackColor = false;
            this.btnsubmitbook.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnbackadmin
            // 
            this.btnbackadmin.BackColor = System.Drawing.Color.Transparent;
            this.btnbackadmin.Font = new System.Drawing.Font("PanRoman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnbackadmin.Location = new System.Drawing.Point(970, 401);
            this.btnbackadmin.Name = "btnbackadmin";
            this.btnbackadmin.Size = new System.Drawing.Size(103, 34);
            this.btnbackadmin.TabIndex = 15;
            this.btnbackadmin.Text = "Back";
            this.btnbackadmin.UseVisualStyleBackColor = false;
            this.btnbackadmin.Click += new System.EventHandler(this.btnbackadmin_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(170)))));
            this.label5.Font = new System.Drawing.Font("PanRoman", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label5.Location = new System.Drawing.Point(511, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(188, 38);
            this.label5.TabIndex = 16;
            this.label5.Text = "Book Entry";
            // 
            // Admin_Controll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1333, 582);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnbackadmin);
            this.Controls.Add(this.btnsubmitbook);
            this.Controls.Add(this.txtquantity);
            this.Controls.Add(this.txtedition);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtbookcate);
            this.Controls.Add(this.txtbook);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "Admin_Controll";
            this.Text = "Admin_Controll";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox txtbookcate;
        private System.Windows.Forms.TextBox txtbook;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtedition;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtquantity;
        private System.Windows.Forms.Button btnsubmitbook;
        private System.Windows.Forms.Button btnbackadmin;
        private System.Windows.Forms.Label label5;
    }
}