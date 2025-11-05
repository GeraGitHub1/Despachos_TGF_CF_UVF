using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestSharp;
using Newtonsoft.Json;
using System.Configuration;

namespace PORTAL_TANK_FARM
{
    public partial class Step3 : UserControl
    {
        public delegate void Alerta(string mensaje1, string mensaje2, string tipoAlerta, string Botones);
        public event Alerta PasarAlerta;

        public delegate void PonerInicio(string dato, string Action, string Comando);
        public event PonerInicio PonerInicio1;
        public int cont = 0;
        public int OdometroL = 0;
        public string tagAuto = "";
        public string odometro1 = "";
        public string odometro2 = "";
        public string Action = "";
        public Step3(int Odometro = 0, string tag = "")
        {
            InitializeComponent();
            OdometroL = Odometro;
            tagAuto = tag;
            textBoxOdometer.Text = "";
            textBoxOdometer2.Text = "";
            Loader.Visible = false;
            labelWait.Visible = false;
            labelIndicacion.Text = "Last registered value " + Odometro + " Kms ";
        }

        public delegate void pasar(string Odometer);
        public event pasar pasado;

        private async void textBoxOdometer_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(""+ textBoxOdometer.Location);
            Form formBackground2 = new Form();
            //Location.
            using (NumericPad2 FormAboutBox = new NumericPad2(LimiteExternoOdometro: OdometroL))
            {
                // FormAboutBox.PasarAlerta += new FormAboutBox.Alerta(SendAlert);
                formBackground2.StartPosition = FormStartPosition.Manual;
                formBackground2.FormBorderStyle = FormBorderStyle.None;
                formBackground2.Opacity = .50d;
                formBackground2.BackColor = Color.Black;
                formBackground2.WindowState = FormWindowState.Maximized;
                formBackground2.TopMost = true;
                formBackground2.Location = this.Location;
                formBackground2.ShowInTaskbar = false;
                formBackground2.Show();

                FormAboutBox.labelEnter.Text = "Enter  the odometer";
                FormAboutBox.LimiteTexto = 7;
                FormAboutBox.paso = "Paso3";
                FormAboutBox.Owner = formBackground2;
                FormAboutBox.ShowDialog();


                formBackground2.Dispose();
                if (FormAboutBox.testOdometro == true)
                {

                    textBoxOdometer.Text = FormAboutBox.textBoxOdometer.Text;
                    labelError.Visible = false;
                    buttonOK.Image = Properties.Resources.OK;

                }
                else
                {
                    // no hace nada no paso el test
                }



            }
        }
        public void DoProcess()
        {

            var oReturn = UpdateOdometerData();

        }
        public Vehiculo UpdateOdometerData()
        {

            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "WsUpdateOdometro");
            request.Method = Method.POST;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddParameter("tag", tagAuto);
            request.AddParameter("odometro", textBoxOdometer.Text);
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
            try
            {
                if (data.Message != "SUCCESSFUL UPGRADE ODOMETER")
                {

                    PasarAlerta("Error:", "No update Odometer, Please notify support!".ToUpper(), "Warning", "OK");

                    return null;
                }
                else
                {

                    return null;

                }
            }
            catch (Exception e)
            {

                PasarAlerta("There is no connection with the server".ToUpper(), " Please notify support!".ToUpper(), "WarningNotify", "OK");
                return null;
                //throw;
            }

        }

        private void textBoxOdometer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar))
            {
                if (textBoxOdometer.Text != "")
                {
                    if (OdometroL > int.Parse(textBoxOdometer.Text))
                    {
                        e.Handled = !Char.IsDigit(e.KeyChar);
                    }
                    else
                    {
                        textBoxOdometer.Text = "";
                    }
                }

            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            cont++;

            if (cont > 1)
            {
                cont = 0;

                Loader.Visible = false;
                labelWait.Visible = false;
                timer1.Enabled = false;
                pasado(textBoxOdometer.Text);
                textBoxOdometer.Text = "";
                textBoxOdometer2.Text = "";
            }
        }

        private async void buttonEnterDispach_Click(object sender, EventArgs e)
        {
            if (textBoxOdometer2.Text == textBoxOdometer.Text)
            {
                if (textBoxOdometer2.Text != "" && textBoxOdometer.Text != "")
                {
                    labelError.Visible = false;
                    buttonOK2.Image = Properties.Resources.cancel;
                    buttonOK.Image = Properties.Resources.cancel;
                    SendAlert("Do you want to continue the dispatch?".ToUpper(), "", "Warning", "OK,CANCEL");
                    buttonOK2.Image = Properties.Resources.OK;
                    buttonEnterDispach.Visible = true;
                    if (Action == "RESTART")
                    {
                        // buttonEnter.Visible = true;
                        Loader.Visible = true;

                        //Task oTask = new Task(DoProcess);
                        //oTask.Start();
                        //await oTask;
                        timer1.Enabled = true;
                    }
                }
                else
                {

                    labelError.Visible = true;
                    buttonOK2.Image = Properties.Resources.cancel;
                    buttonOK.Image = Properties.Resources.cancel;
                    SendAlert("please enter correct values".ToUpper(), "", "Warning", "OK");

                }

            }
            else
            {
                labelError.Visible = true;
                buttonOK2.Image = Properties.Resources.cancel;
            }

        }



        private void textBoxOdometer2_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(""+ textBoxOdometer.Location);
            Form formBackground2 = new Form();
            //Location.
            using (NumericPad2 FormAboutBox = new NumericPad2(LimiteExternoOdometro: OdometroL))
            {
                // FormAboutBox.PasarAlerta += new FormAboutBox.Alerta(SendAlert);
                formBackground2.StartPosition = FormStartPosition.Manual;
                formBackground2.FormBorderStyle = FormBorderStyle.None;
                formBackground2.Opacity = .50d;
                formBackground2.BackColor = Color.Black;
                formBackground2.WindowState = FormWindowState.Maximized;
                formBackground2.TopMost = true;
                formBackground2.Location = this.Location;
                formBackground2.ShowInTaskbar = false;
                formBackground2.Show();

                FormAboutBox.labelEnter.Text = "Enter  the odometer";
                FormAboutBox.LimiteTexto = 7;
                FormAboutBox.paso = "Paso3";
                FormAboutBox.Owner = formBackground2;
                FormAboutBox.ShowDialog();


                formBackground2.Dispose();
                if (FormAboutBox.testOdometro == true)
                {
                    // buttonEnter.Visible = true;
                    /* Loader.Visible = true;
                     labelWait.Visible = true;
                     textBoxOdometer.Text = FormAboutBox.textBoxOdometer.Text;
                     Task oTask = new Task(DoProcess);
                     oTask.Start();
                     await oTask;
                     timer1.Enabled = true;*/
                    textBoxOdometer2.Text = FormAboutBox.textBoxOdometer.Text;
                    if (textBoxOdometer2.Text == textBoxOdometer.Text)
                    {
                        labelError.Visible = false;
                        buttonOK2.Image = Properties.Resources.OK;
                    }


                }
                else
                {
                    // no hace nada no paso el test
                }



            }
        }

        private void textBoxOdometer2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar))
            {
                if (textBoxOdometer.Text != "")
                {
                    if (OdometroL > int.Parse(textBoxOdometer.Text))
                    {
                        e.Handled = !Char.IsDigit(e.KeyChar);
                    }
                    else
                    {
                        textBoxOdometer.Text = "";
                    }
                }

            }
        }

        private void buttonCancelDispach_Click(object sender, EventArgs e)
        {
            //PasarAlerta("Do you want to cancel the dispatch?", "Warning", "OK,CANCEL");
            SendAlert("Do you want to cancel the dispatch?".ToUpper(), "", "Warning", "OK,CANCEL");
            if (Action == "RESTART")
            {
                PonerInicio1("", "", "");
            }
        }

        public void SendAlert(string mensaje1, string mensaje2, string tipoAlerta, string Botones)
        {
            Form formBackground2 = new Form();
            try
            {

                //Location.
                using (VentanaAvisos FormAboutBox = new VentanaAvisos(Mensaje: mensaje1, TipoAlerta: tipoAlerta, Botones: Botones))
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

                    if (FormAboutBox.res == true)
                    {
                        Action = "RESTART";
                    }
                    else
                    {
                        Action = "";
                    }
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
