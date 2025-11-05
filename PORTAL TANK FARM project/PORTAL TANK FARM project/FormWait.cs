using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace PORTAL_TANK_FARM
{
    public partial class FormWait : Form
    {
        public int cont = 0;
        public string Showbutton = "OFF";

        public FormWait()
        {
            InitializeComponent();
            timer1.Enabled = true;
            if (Showbutton =="ON")
            {
                buttonOK.Visible = true;
            }
            else
            {
                buttonOK.Visible = false;

            }
            //pictureBoxLogo.Location = new Point(this.Width/2 - pictureBoxLogo.Width/2, this.Width / 2 - pictureBoxLogo.Width / 2);
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            cont++;
            if (cont == 8)
            {
                timer1.Enabled = false;
                this.Close();
            }
        }
    }
}
