using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiskSpaceWatcher
{
    public partial class AlertBox : Form
    {
        public AlertBox(string alertImageFile)
        {
            InitializeComponent();
            AlertImage.ImageLocation = alertImageFile;
            if(Screen.PrimaryScreen != null) { 
                StartPosition = FormStartPosition.Manual;
                Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - Width, Screen.PrimaryScreen.WorkingArea.Height - Height);
            }
        }

        private void AlertImage_Click(object sender, EventArgs e)
        {
            Close();
            Hide();
        }
    }
}
