using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PORTAL_TANK_FARM
{
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = .50d;
            this.BackColor = Color.Black;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.Location = this.Location;
            //pictureBox1.Location = new Point(this.Width/2 -pictureBox1.Width/2, this.Height / 2 - pictureBox1.Height / 2);
        }
    }
}
