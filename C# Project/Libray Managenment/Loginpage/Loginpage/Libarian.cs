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
    public partial class Libarian : System.Windows.Forms.Form
    {
        string uname;
        public Libarian(string name)
        {
            InitializeComponent();
            uname = name;
        }

        private void Libarian_Load(object sender, EventArgs e)
        {

        }
    }
}
