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
using System.Configuration;
using Newtonsoft.Json;

namespace PORTAL_TANK_FARM
{
    public partial class Step5 : UserControl
    {
        public delegate void pasar(string QuantityFuel, string Action, string Comando);
        public event pasar pasado;

        public delegate void Alerta(string mensaje1, string tipoAlerta, string Botones);
        public event Alerta PasarAlerta;

        public delegate void PonerInicio(string dato, string Action, string Comando);
        public event PonerInicio PonerInicio1;

        public string Action = "";
        public string tagCar = "";

        ControlGasLib controlGasLib = new ControlGasLib();
        public int IDCombustible = 0;
        Combustible Combustible = new Combustible();
        public Step5(string tag = "", int CombustibleSeleccionado = 0)
        {
            tagCar = tag;
            InitializeComponent();
            IDCombustible = CombustibleSeleccionado;
        }

        private async void buttonFullDispach_Click(object sender, EventArgs e)
        {
            textBoxFuelLitersDispach.Text = "800";
            Action = "FULL";
            int Cantidad = int.Parse(textBoxFuelLitersDispach.Text);
            if (Cantidad > 0)
            {

                if (ValidaVolumenVehiculo(tagCar, Cantidad))
                {



                    Task oTask = new Task(enviarPreset);
                    oTask.Start();
                    await oTask;
                    pasado(textBoxFuelLitersDispach.Text, Action, "");
                }

            }
            else
            {
                SendAlert("Please enter a correct value!".ToUpper(), "", "Error", "OK");
                //SendAlert("Error:", "Please enter a correct value!", "Error","OK");
            }
        }

        private void buttonCancelDispach_Click(object sender, EventArgs e)
        {
            textBoxFuelLitersDispach.Text = "0";
            SendAlert("Do you want to cancel the dispatch?".ToUpper(), "", "Warning", "OK,CANCEL");
            if (Action == "RESTART")
            {
                PonerInicio1("", "", "");
            }
        }
        public void enviarPreset()
        {
            int Cantidad = int.Parse(textBoxFuelLitersDispach.Text);
            int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
            int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
            var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
            string Comando = "preset";
            Comando = controlGasLib.preset(nEmpresa, nBomba, IDCombustible, Cantidad);
            var rsp = controlGasLib.Conexion(IPServidorControlGas, Comando);
        }
        private async void buttonEnterDispach_Click(object sender, EventArgs e)
        {
            int Cantidad = int.Parse(textBoxFuelLitersDispach.Text);
            if (Cantidad > 0)
            {
                if (Cantidad < 988)
                {
                    if (ValidaVolumenVehiculo(tagCar, Cantidad))
                    {

                        Task oTask = new Task(enviarPreset);
                        oTask.Start();
                        await oTask;
                        pasado(textBoxFuelLitersDispach.Text, Action, "");
                    }
                }
                else
                {
                    SendAlert("Please enter a value less than 988!".ToUpper(), "", "Error", "OK");
                }


            }
            else
            {
                SendAlert("Please enter a correct value!".ToUpper(), "", "Error", "OK");
                //SendAlert("Error:", "Please enter a correct value!", "Error","OK");
            }


         }

        private bool ValidaVolumenVehiculo(string Tag, decimal Vol)
        {
            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "ValidaVolumenVehiculo");
            request.Method = Method.GET;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddParameter("Tag", Tag);
            request.AddParameter("Vol", Vol);

            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            string data = restResponse.Content;
            try
            {
                if (data != "true")
                {

                    PasarAlerta("Invalid supply quantity".ToUpper() + Environment.NewLine + data, "Warning", "OK");

                    return false;
                }
                else
                {

                    return true;

                }
            }
            catch (Exception e)
            {

                PasarAlerta("There is no connection with the server".ToUpper() + Environment.NewLine + Environment.NewLine + e.Message, "WarningNotify", "OK");
                return false;
                //throw;
            }
        }

        private void textBoxFuelLitersDispach_Click(object sender, EventArgs e)
        {
            Form formBackground2 = new Form();
            //Location.
            using (NumericPad2 FormAboutBox = new NumericPad2())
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

                FormAboutBox.labelEnter.Text = "Enter the value";
                FormAboutBox.LimiteTexto = 5;
                FormAboutBox.paso = "Paso5";
                FormAboutBox.Owner = formBackground2;
                FormAboutBox.ShowDialog();


                formBackground2.Dispose();

                if (FormAboutBox.testOdometro == true && FormAboutBox.btnCancel == false)
                {


                    textBoxFuelLitersDispach.Text = FormAboutBox.textBoxOdometer.Text;

                    // buttonEnter.Visible = true;
                    //Loader.Visible = true;
                    //labelWait.Visible = true;
                    //textBoxOdometer.Text = FormAboutBox.textBoxOdometer.Text;
                    //Task oTask = new Task(DoProcess);
                    //oTask.Start();
                    //await oTask;
                    //timer1.Enabled = true;
                }
                else
                {
                    textBoxFuelLitersDispach.Text = "0";
                    // no hace nada no paso el test
                }



            }
        }
        public void DoProcess()
        {

            //var oReturn = UpdateOdometerData();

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
