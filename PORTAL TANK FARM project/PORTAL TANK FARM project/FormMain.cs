using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PORTAL_TANK_FARM
{
    public partial class FormMain : Form
    {
        public UserControl Steps;
        public string showIP;
        public string ShowAppStatus;
        Step1 step1 = new Step1();
        Step2 step2 = new Step2();
        Step3 step3 = new Step3();
        Step4 step4 = new Step4();
        public string Paso = "";
        public FormMain()
        {

            InitializeComponent();
            showConfig();
            

            Paso = "Paso1";
            Pasos();

        }
        public void mensajeAdvertencia()
        {
            Form formBackground2 = new Form();
            //Location.
            using (VentanaAvisos FormAboutBox = new VentanaAvisos(Mensaje:"THIS VERSION ONLY IS TESTING",TipoAlerta:"Warning"))
            {

                formBackground2.StartPosition = FormStartPosition.Manual;
                formBackground2.FormBorderStyle = FormBorderStyle.None;
                formBackground2.Opacity = .50d;
                formBackground2.BackColor = Color.Black;
                formBackground2.WindowState = FormWindowState.Maximized;
                formBackground2.TopMost = true;
                formBackground2.Location = this.Location;
                formBackground2.ShowInTaskbar = false;
                formBackground2.Show();
                // AddOwnedForm(FormLoginObj);
               
                FormAboutBox.Owner = formBackground2;
                FormAboutBox.ShowDialog();

                //User = FormLoginObj.User;
                //Pass = FormLoginObj.Pass;
                // Validacion = FormLoginObj.Validacion;
                formBackground2.Dispose();
                // buttonEnter.Visible = true;
                
            }
        }
        public void showConfig()
        {
            timer1.Enabled = true;

            showIP = ConfigurationManager.AppSettings.Get("ShowIP");
            ShowAppStatus = ConfigurationManager.AppSettings.Get("ShowAppStatus");

            getIP();
            if (ShowAppStatus == "true")
            {
                ToolLabelStatusAPP.Text = ConfigurationManager.AppSettings.Get("AppStatus");
            }
            else
            {
                ToolLabelStatusAPP.Text = "";
            }
            if (ConfigurationManager.AppSettings.Get("ShowAppStatusBar") == "true")
            {
                statusStrip1.Visible = true;
            }
            else
            {
                statusStrip1.Visible = false;
            }
            ToolLabelAppVersion.Text = ConfigurationManager.AppSettings.Get("AppVersion");
        }
        public void getIP()
        {
            IPHostEntry host;
            string localIP = "";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    if (showIP == "true")
                    {
                        ToolLabelIP.Text = ip.ToString();
                        labelIP.Text = ip.ToString();
                    }
                    else
                    {
                        ToolLabelIP.Text = "";
                        labelIP.Text = "";
                    }

                }
            }

        }
        private void AbrirFormEnPanel(object formhija)
        {
            if (this.panelContenedorProcess.Controls.Count > 0)
                this.panelContenedorProcess.Controls.RemoveAt(0);
            Form fh = formhija as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.panelContenedorProcess.Controls.Add(fh);
            this.panelContenedorProcess.Tag = fh;
            fh.Show();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelDate.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");


        }
        public void Pasos()
        {
            if (Paso == "Paso1")
            {
                pictureBoxPasos.BackgroundImage = null;
                pictureBoxPasos.BackgroundImage = Properties.Resources.PASO1;
                pictureBoxPasos.BackgroundImageLayout = ImageLayout.Center;
               
                PonerSpets(step1);
                step1.Select();
                step1.Focus();
                step1.textBoxRFID.Focus();
            }
            if (Paso == "Paso2")
            {

                PonerSpets(step2);
                step2.Select();
                step2.Focus();
                step2.textBoxBarCode.Focus();
                pictureBoxPasos.BackgroundImage = null;
                pictureBoxPasos.BackgroundImage = Properties.Resources.PASO2;
            }
            if (Paso == "Paso3")
            {

                PonerSpets(step3);
                step3.Select();
                step3.Focus();
                step3.textBoxOdometer.Focus(); 
                pictureBoxPasos.BackgroundImage = null;
                pictureBoxPasos.BackgroundImage = Properties.Resources.PASO3;
            }
            if (Paso == "Paso4")
            {

                PonerSpets(step4);
                step4.Select();
                step4.Focus();
               // step4.textBoxBarCode.Focus();
                pictureBoxPasos.BackgroundImage = null;
                pictureBoxPasos.BackgroundImage = Properties.Resources.PASO4                    ;
            }
            
            pictureBoxPasos.BackgroundImageLayout = ImageLayout.Center;

        }
        public void PonerSpets(UserControl Steps)
        {
            if (panelContenedorProcess.Contains(Steps) == false)
            {
                if (this.panelContenedorProcess.Controls.Count > 0)
                    this.panelContenedorProcess.Controls.RemoveAt(0);
                panelContenedorProcess.Controls.Add(Steps);
                Steps.Dock = DockStyle.Fill;
                Steps.BringToFront();
            }
            else
            {
                Steps.BringToFront();
            }
        }

        private void pASO1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //PASO 1 PEDIR  BADGE
            Paso = "Paso1";
            Pasos();
        }

        private void pASO2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //PASO 2 PEDIR EL DATO DEL VEHICULO
            Paso = "Paso2";
            Pasos();
        }

        private void pASO1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //PASO 3 PEDIR ODOMETRO 
            Paso = "Paso3";
            Pasos();
        }

        private void pASO21ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //PASO 4 DISPENSAR COMBUSTIBLE 
            Paso = "Paso4";
            Pasos();
        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {
            mensajeAdvertencia();
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
