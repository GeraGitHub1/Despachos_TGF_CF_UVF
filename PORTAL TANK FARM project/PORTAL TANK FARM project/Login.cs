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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        public bool acceso = false;
        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (textBoxUser.Text =="Admin" && textBoxPassword.Text == "Admin")
            {
                acceso = true;

                this.Close();
            }
            else
            {
                acceso = false;
                labelError.Visible = true;
            }
        }

        private void textBoxUser_TextChanged(object sender, EventArgs e)
        {
            labelError.Visible = false;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            labelError.Visible = false;
            this.Close();
        }
    }
}
