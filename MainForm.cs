using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School.Cafeteria
{
    public partial class MainForm : Form
    {
        public bool IsCookInterface
        {
            set
            {
                buttonPersonal.Visible = !value;
                buttonDoc.Visible = !value;
                if (value) this.Height = 500;
            }
        }
        public MainForm(string title, bool isCook = false)
        {
            InitializeComponent();
            
        }
    }
}
