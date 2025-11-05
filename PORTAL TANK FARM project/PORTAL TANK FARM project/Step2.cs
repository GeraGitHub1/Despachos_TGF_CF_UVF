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
using System.IO;

namespace PORTAL_TANK_FARM
{
    public partial class Step2 : UserControl
    {
        public Vehiculo oVehiculo;
        public delegate void pasar(string Description, int Odometro, string tag, string CodCompany, string nroveh, string tar, string ProfileVehicle, string Fuel, string cargaMaxima, string stationCar, string Departamentos, string ValidacionOdometro);
        public event pasar pasado;
        //********ALEETASSS Y WAIT FORMS *******
        public delegate void PonerInicio(string dato, string Action, string Comando);
        public event PonerInicio PonerInicio1;

        public delegate void CloseAlertWait();
        public event CloseAlertWait CloseWait;

        public delegate void Alerta(string mensaje1, string tipoAlerta, string Botones);
        public event Alerta PasarAlerta;
        public int cont = 0;
        public string Action = "";
        public Step2()
        {
            InitializeComponent();
            labelCarName.Text = "";
            labelPlacas.Text = "";
            Loader.Visible = false;
            labelWait.Visible = false;
            textBoxBarCode.Enabled = true;
        }

        private async void textBoxBarCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                textBoxBarCode.Enabled = false;
                Loader.Visible = true;
                labelWait.Visible = true;
                Task oTask = new Task(DoProcess);
                oTask.Start();
                await oTask;


                if (oVehiculo != null)
                {
                    labelCarName.Text = oVehiculo.den.ToString().Trim();
                    labelPlacas.Text = oVehiculo.plc.ToString();
                    if (oVehiculo.profileName.ToString() == "VEHICLE-PRODUCTION")
                    {
                        labelBandProduction.Visible = true;
                    }
                    else
                    {
                        labelBandProduction.Visible = false;
                    }

                    timer1.Enabled = true;

                }
                else
                {
                    textBoxBarCode.Text = "";
                    labelCarName.Text = "";
                    labelPlacas.Text = "";
                    timer1.Enabled = false;
                    Loader.Visible = false;
                    textBoxBarCode.Enabled = true;
                    labelWait.Visible = false;
                    labelBandProduction.Visible = false;
                    textBoxBarCode.Focus();
                }

            }
        }
        public void DoProcess()
        {

            oVehiculo = GetCarData();
            if (oVehiculo != null)
            {
                var DATOSv = " ={CODCLI=" + oVehiculo.codcli.ToString() + ",TAG=" + oVehiculo.tag.ToString() + "}";
                AgregaLog("DATOS DEL VEHICULO " + DATOSv, "GetCarData");
            }
            else
            {
                AgregaLog("ERROR AL OPTENER LOS DATOS DEL VEHICULO, oVehiculo = null " , "GetCarData");
            }
            
        }
        public Vehiculo GetCarData()
        {
            AgregaLog("INICIO GetCarData CON TAG VEHICULO=" + textBoxBarCode.Text, "GetCarData");
            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "GetVehiculos");
            request.Method = Method.GET;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddParameter("tag", textBoxBarCode.Text.Trim());
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
            try
            {
                if (data.Message == "NO DATA FOUND")
                {
                    AgregaLog("NO ENCONTRO EL VEHICULO TAG VEHICULO=" + textBoxBarCode.Text, "GetCarData");
                    PasarAlerta("Vehicle  was not found.".ToUpper() + Environment.NewLine + " Please try an existing vehicle!".ToUpper(), "Warning", "OK");

                    return null;
                }
                else
                {
                    if (ValidaHorarioVehiculo(textBoxBarCode.Text.Trim()))
                    {
                        
                        AgregaLog("ENCONTRO VEHICULO, HORARIO OK  CON TAG VEHICULO=" + textBoxBarCode.Text, "GetCarData");
                        return data.lstVehicles[0];
                    }
                    else
                    {
                        return null;
                    }

                }
            }
            catch (Exception e)
            {
                AgregaLog("ENTRO AL CATH CON TAG VEHICULO=" + textBoxBarCode.Text+" ERROR:"+ e.Message.ToString(), "GetCarData");
                PasarAlerta("There is no connection with the server".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                return null;
                //throw;
            }

        }

        private bool ValidaHorarioVehiculo(string barCode)
        {
            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "ValidarHorarioVehiculo");
            request.Method = Method.GET;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddParameter("tag", textBoxBarCode.Text);
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            string data = restResponse.Content;
            try
            {
                if (data != "Ready")
                {

                    PasarAlerta("Vehicle out of schedule".ToUpper() + Environment.NewLine + data, "Warning", "OK");

                    return false;
                }
                else
                {

                    return true;

                }
            }
            catch (Exception e)
            {

                PasarAlerta("There is no connection with the server".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                return false;
                //throw;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            cont++;

            if (cont > 1)
            {
                cont = 0;
                textBoxBarCode.Text = "";
                textBoxBarCode.Enabled = true;
                labelCarName.Text = "";
                labelPlacas.Text = "";
                timer1.Enabled = false;
                Loader.Visible = false;
                labelWait.Visible = false;
                var stationCarL = "";
                int Odometro = int.Parse(oVehiculo.ultodm.ToString());
                if (oVehiculo.codgas.ToString() == "0")
                {
                    stationCarL = "ALL";
                }
                if (oVehiculo.codgas.ToString() == "1")
                {
                    stationCarL = "TANK FARM";
                }
                if (oVehiculo.codgas.ToString() == "2")
                {
                    stationCarL = "TGF";
                }
                if (evaluarStation(stationCarL) == 1)
                {
                    if (oVehiculo.codprd.ToString() == "1" || oVehiculo.ultodm.ToString() == "2")
                    {

                                                                                                                                                                                 
                        pasado(oVehiculo.den.ToString(), Odometro, oVehiculo.tag.ToString(), oVehiculo.codcli.ToString(), oVehiculo.nroveh.ToString(), oVehiculo.tar.ToString(), oVehiculo.profileName.ToString(), "GASOLINE", oVehiculo.carmax.ToString(), stationCarL,oVehiculo.Departamentos.ToString(), oVehiculo.ValidacionOdometro.ToString());

                    }
                    else
                    {
                        pasado(oVehiculo.den.ToString(), Odometro, oVehiculo.tag.ToString(), oVehiculo.codcli.ToString(), oVehiculo.nroveh.ToString(), oVehiculo.tar.ToString(), oVehiculo.profileName.ToString(), "DIESEL", oVehiculo.carmax.ToString(), stationCarL, oVehiculo.Departamentos.ToString(), oVehiculo.ValidacionOdometro.ToString());
                    }
                }
                else
                {
                    if (evaluarStation(stationCarL) == 3)
                    {

                        //la estacion no contiene el combustible seleccionado por el vehiculo
                        PasarAlerta("NO SE PUEDE DESPACHAR EN ESTA ESTACION" + Environment.NewLine + " POR QUE  NO EXISTE EL COMBUSTIBLE DEL VEHICULO", "Warning", "OK");
                        PonerInicio1("", "", "");
                    }
                    else
                    {
                        // no pertenece a la estacion
                        PasarAlerta("NO SE PUEDE DESPACHAR EN ESTA ESTACION" + Environment.NewLine + " POR QUE EL VEHICULO PERTENECE" + Environment.NewLine + "A LA ESTACION [" + stationCarL + "]", "Warning", "OK");

                        PonerInicio1("", "", "");
                    }

                }

            }
        }
        public int evaluarStation(string stationCarL)
        {
            //TANK FARM
            //evaluar si el vehiculo esta autorizado para despachar en la estacion
            if (ConfigurationManager.AppSettings.Get("Estacion") == stationCarL || stationCarL == "ALL")
            {
                //evaluar si la estacion contiene el combustible del vehiculo
                if (ConfigurationManager.AppSettings.Get("Estacion") == "TANK FARM" && oVehiculo.codprd.ToString() == "1")
                {
                    //RETORNAR 3 PORQUE NO CORRESPONGE LA GASOLINA AL DISPENSADOR
                    return 3;
                }
                else
                {
                    return 1;
                }

            }
            else
            {
                return 0;
            }

        }
        private void textBoxBarCode_EnabledChanged(object sender, EventArgs e)
        {
            textBoxBarCode.Visible = textBoxBarCode.Enabled;
        }

        private async void buttonOK_Click(object sender, EventArgs e)
        {
            textBoxBarCode.Enabled = false;
            Loader.Visible = true;
            labelWait.Visible = true;
            Task oTask = new Task(DoProcess);
            oTask.Start();
            await oTask;


            if (oVehiculo != null)
            {
                labelCarName.Text = oVehiculo.den.ToString().Trim();
                labelPlacas.Text = oVehiculo.plc.ToString();
                timer1.Enabled = true;

            }
            else
            {
                textBoxBarCode.Text = "";
                labelCarName.Text = "";
                labelPlacas.Text = "";
                timer1.Enabled = false;
                Loader.Visible = false;
                textBoxBarCode.Enabled = true;
                labelWait.Visible = false;
                textBoxBarCode.Focus();
            }
        }
        public void ShowAlertWait()
        {

            Form formBackground2 = new Form();
            try
            {

                //Location.
                using (FormWait FormAboutBox = new FormWait())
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
        private void buttonCancelDispach_Click(object sender, EventArgs e)
        {

            //PasarAlerta("Do you want to cancel the dispatch?", "Warning", "OK,CANCEL");
            SendAlert("Do you want to cancel the dispatch?".ToUpper(), "", "Warning", "OK,CANCEL");
            if (Action == "RESTART")
            {
                AgregaLog("SE DIO CLICK EN CANCELAR, SE VA A REINICIAR LA APLICACION" , "GetCarData");
                ShowAlertWait();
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

        private void buttonFullDispach_Click(object sender, EventArgs e)
        {
            textBoxBarCode.Focus();
        }

        public static void AgregaLog(string Valor, string metodo)
        {
            StreamWriter log;
            FileStream fileStream = null;
            DirectoryInfo logDirInfo = null;
            FileInfo logFileInfo;

            string logFilePath = "C:\\LogsAPP\\";
            try
            {
                if (!Directory.Exists(logFilePath))
                {
                    Directory.CreateDirectory(logFilePath);
                }
            }
            catch (Exception ex)
            {
                // handle them here
            }
            logFilePath = logFilePath + "Log-" + System.DateTime.Today.ToString("MM-dd-yyyy") + "." + "txt";
            logFileInfo = new FileInfo(logFilePath);
            logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
            if (!logDirInfo.Exists) logDirInfo.Create();
            if (!logFileInfo.Exists)
            {
                fileStream = logFileInfo.Create();
            }
            else
            {
                fileStream = new FileStream(logFilePath, FileMode.Append);
            }
            log = new StreamWriter(fileStream);
            log.WriteLine("[" + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt") + "]" + "-" + Valor + " METODO:[" + metodo + "]");
            log.Close();
            AddLogBDD(Valor + " METODO:[" + metodo + "]");

        }
        public static void AddLogBDD(string Descripcion)
        {

            try
            {

                var client = new RestClient();
                var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "wsInsertarLogs");
                request.Method = Method.POST;
                //request.Timeout = 200;
                request.AddHeader("Accept", "application/json");
                request.AddParameter("Descripcion", Descripcion);
                //request.AddParameter("tag", textBoxBarCode.Text.Trim());
                //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
                //t.Wait();
                //var restResponse = await t;
                var restResponse = client.Execute(request);
                var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);

            }
            catch (Exception e)
            {

            }
        }

        private void Step2_Load(object sender, EventArgs e)
        {

        }
    }
}
