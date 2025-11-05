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
    public partial class NumericPad2 : Form
    {
        public delegate void Alerta(string mensaje1, string mensaje2, string tipoAlerta);
        public event Alerta PasarAlerta;
        public string paso = "";
        public string cantidad = "";
        public int LimiteOdomero =0;
        public int LimiteTexto = 3;
        public bool testOdometro= false;
        public bool btnCancel= false;
        public NumericPad2(int LimiteExternoOdometro=0)
        {
            InitializeComponent();
            /*if (labelEnter.Text == "Enter  the odometer")
            {
                LimiteTexto = 7;
            }
            if(labelEnter.Text == "Enter the value")
            {
                LimiteTexto = 4;
            }*/
            LimiteOdomero = LimiteExternoOdometro;
            textBoxOdometer.MaxLength = 4;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            btnCancel = true;
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 1;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 2;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 3;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 4;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 5;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 6;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 7;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 8;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 9;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBoxOdometer.Text += 0;
        }

        private void textBoxOdometer_TextChanged(object sender, EventArgs e)
        {
            if (textBoxOdometer.Text!="" && textBoxOdometer.Text.Length > 0 && textBoxOdometer.Text.Length < LimiteTexto)
            {
                var x = int.Parse(textBoxOdometer.Text);
                textBoxOdometer.Text = x.ToString();

            }
            else
            {
                textBoxOdometer.Text = 0.ToString();
            }
            
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (paso == "Paso3")
            {
                if (textBoxOdometer.Text == "")
                {
                    textBoxOdometer.Text = "0";
                }
                var x = int.Parse(textBoxOdometer.Text);
                if (x <= LimiteOdomero)
                {
                    testOdometro = false;
                    SendAlert("The entered value must be greater than the previous", "(" + LimiteOdomero.ToString() + ") reading, Please try again!", "Warning", "OK");

                }
                else
                {
                    testOdometro = true;
                }
                
                

            }
            if (paso == "Paso5")
            {
                try
                {
                   
                    if (textBoxOdometer.Text == "")
                    {
                        testOdometro = false;
                        SendAlert("Error:", "Please enter a correct value!", "Error","OK");

                    }
                    else
                    {
                        //var x = int.Parse(textBoxOdometer.Text);
                        testOdometro = true;
                    }
                }
                catch (Exception)
                {

                    testOdometro = true;
                }
                

            }
            this.Close();
            
            //textBoxOdometer.Text= textBoxOdometer.Text.Substring(0, textBoxOdometer.Text.Length - 1);
        }
        public void SendAlert(string mensaje1, string mensaje2, string tipoAlerta, string Botones)
        {
            Form formBackground2 = new Form();
            try
            {

                //Location.
                using (VentanaAvisos FormAboutBox = new VentanaAvisos(Mensaje: mensaje1,  TipoAlerta: tipoAlerta, Botones: Botones))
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

                    FormAboutBox.Owner = formBackground2;
                    FormAboutBox.ShowDialog();

                    //User = FormLoginObj.User;
                    //Pass = FormLoginObj.Pass;
                    // Validacion = FormLoginObj.Validacion;
                    formBackground2.Dispose();
                    // buttonEnter.Visible = true;

                }
            }
            catch (Exception e)
            {
                // SendAlert("Error", "Error: " + e.Message.ToString(), "Error");
                formBackground2.Dispose();

            }

        }

    }
}
