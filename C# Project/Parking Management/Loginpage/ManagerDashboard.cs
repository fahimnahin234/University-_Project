using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Loginpage
{
    public partial class ManagerDashboard : Form
    {
        string uid;

        public ManagerDashboard(string userid)
        {
            InitializeComponent();
            uid = userid;
        }

        private void ManagerDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
