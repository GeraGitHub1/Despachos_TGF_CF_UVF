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
using System.Threading;
using System.Configuration;
using System.IO;

namespace PORTAL_TANK_FARM
{
    public partial class Step1 : UserControl
    {
        Choferes datosChoferes;
        //DatosVehiculo datosVehiculo;

        public delegate void pasar(string RFID, string CodDriver, string nrocho, string codclie, string IDDepartamento, string IDCentroCostos, string NombDepartamento, string NomCentroCostos);
        public event pasar pasado;
        //********ALEETASSS Y WAIT FORMS *******
        public delegate void ShowAlertWait();
        public event ShowAlertWait ShowWait;

        public delegate void CloseAlertWait();
        public event CloseAlertWait CloseWait;

        public delegate void Alerta(string mensaje1, string tipoAlerta, string Botones);
        public event Alerta PasarAlerta;
        public int cont = 0;
        int conta2 = 0;
        public string CodDriver = "";
        public Step1()
        {
            InitializeComponent();
            labelUserName.Text = "";
            labelDeparment.Text = "";
            labelEmail.Text = "";
            Loader.Visible = false;
            labelWait.Visible = false;
            textBoxRFID.Enabled = true;
        }


        private async void textBoxRFID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                textBoxRFID.Enabled = false;
                textBoxRFID.Visible = false;
                Loader.Visible = true;
                labelWait.Visible = true;
                Task oTask = new Task(DoProcess);
                oTask.Start();
                await oTask;


                if (datosChoferes != null)
                {

                    labelEmail.Text = datosChoferes.Correo.ToString();
                    labelUserName.Text = datosChoferes.Nombre.ToString();
                    labelDeparment.Text = "";
                    textBoxRFID.Text = "";
                    timer1.Enabled = true;

                }
                else
                {
                    labelEmail.Text = "";
                    labelUserName.Text = "";
                    labelDeparment.Text = "";
                    textBoxRFID.Text = "";
                    timer1.Enabled = false;
                    Loader.Visible = false;
                    textBoxRFID.Enabled = true;
                    labelWait.Visible = false;
                    textBoxRFID.Focus();
                }






                //textBoxRFID.Text = "";





                // MessageBox.Show("SUCCESSFULL", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public void DoProcess()
        {

            datosChoferes = GetUserData();

        }
        //var datosConductor = getConductor(dato);
        public Choferes GetUserData()
        {
            AgregaLog("INICIO GetChoferes CON TAG=" + textBoxRFID.Text, "GetUserData");
            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "GetChoferes");
            request.Method = Method.GET;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddParameter("tag", textBoxRFID.Text);
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
            try
            {
                if (data.Message == "NO DATA FOUND")
                {
                    AgregaLog("NO ENCONTRO EL CHOFER GetChoferes CON TAG=" + textBoxRFID.Text, "GetUserData");
                    PasarAlerta("User was not found.".ToUpper() + Environment.NewLine + " Please try an existing user!".ToUpper(), "Warning", "OK");

                    return null;
                }
                else
                {
                    if (ValidacionHorarioUsuario(data.lstChoferes[0].tag.ToString()))
                    {
                        AgregaLog("CHOFER OK CON HORARIO OK GetChoferes CON TAG=" + textBoxRFID.Text, "GetUserData");
                        CodDriver = data.lstChoferes[0].tag.ToString();
                        return data.lstChoferes[0];
                    }
                    else
                    {
                        return null;
                    }


                }
            }
            catch (Exception)
            {
                AgregaLog("ENTRO AL CATH OK GetChoferes CON TAG=" + textBoxRFID.Text, "GetUserData");
                PasarAlerta("There is no connection with the server".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                return null;
                //throw;
            }

        }
        private void timer1_Tick(object sender, EventArgs e)
        {

            cont++;
            if (cont == 1)
            {

                timer1.Enabled = false;
                cont = 0;
                Loader.Visible = false;
                labelWait.Visible = false;
                labelEmail.Text = "";
                labelUserName.Text = "";
                labelDeparment.Text = "";
                textBoxRFID.Text = "";
                textBoxRFID.Enabled = true; 
                pasado(datosChoferes.Nombre.ToString(), CodDriver, datosChoferes.nrocho.ToString(), datosChoferes.codcli.ToString(), datosChoferes.Departamento, datosChoferes.CentroCostos, datosChoferes.DepartamentoName, datosChoferes.CentroCostosName);


            }
        }

        public bool ValidacionHorarioUsuario(string Usuario)
        {

            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "ValidarHorarioChofer");
            request.Method = Method.GET;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddParameter("tag", textBoxRFID.Text);
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            string data = restResponse.Content;
            try
            {
                if (data == "false")
                {

                    PasarAlerta("User out of schedule.".ToUpper(), "Warning", "OK");

                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {

                PasarAlerta("There is no connection with the server".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                return false;
                //throw;
            }
        }

        private void textBoxRFID_EnabledChanged(object sender, EventArgs e)
        {
            textBoxRFID.Visible = textBoxRFID.Enabled;
        }

        private async void textBoxRFID_TextChanged(object sender, EventArgs e)
        {

            //35530431269
            if (textBoxRFID.Text.Trim().Length >= 11)
            {
                //MessageBox.Show("entro el codigo");
                textBoxRFID.Enabled = false;
                textBoxRFID.Visible = false;
                Loader.Visible = true;
                labelWait.Visible = true;
                pictureBox1.Image = Properties.Resources.rfid3;
                timer2.Enabled = false;
                Task oTask = new Task(DoProcess);
                oTask.Start();
                await oTask;
                pictureBox1.Image = Properties.Resources.rfid3;
                timer2.Enabled = false;

                if (datosChoferes != null)
                {

                    labelEmail.Text = datosChoferes.Correo.ToString();
                    labelUserName.Text = datosChoferes.Nombre.ToString();
                    labelDeparment.Text = "";
                    textBoxRFID.Text = "";
                    timer1.Enabled = true;
                    pictureBox1.Image = Properties.Resources.rfid3;
                    timer2.Enabled = false;
                }
                else
                {
                    labelEmail.Text = "";
                    labelUserName.Text = "";
                    labelDeparment.Text = "";
                    textBoxRFID.Text = "";
                    timer1.Enabled = false;
                    Loader.Visible = false;
                    textBoxRFID.Enabled = true;
                    labelWait.Visible = false;
                    textBoxRFID.Focus();
                }
            }
        }

        private void buttonFullDispach_Click(object sender, EventArgs e)
        {
             textBoxRFID.Focus();
            timer2.Enabled = true;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            conta2++;
            if (conta2 % 2 == 0)
            {
                pictureBox1.Image = Properties.Resources.rfid34;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.rfid3;
            }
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

        //private DatosVehiculo GetCarData(string Tag)
        //{
        //    var client = new RestClient();
        //    var request = new RestRequest("http://localhost/WSControlGas/home/GetCarID");
        //    request.Method = Method.POST;
        //    request.AddHeader("Accept", "application/json");
        //    request.AddParameter("Tag", Tag);
        //    //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
        //    //t.Wait();
        //    //var restResponse = await t;
        //    var restResponse = client.Execute(request);
        //    var data = JsonConvert.DeserializeObject<DatosVehiculo>(restResponse.Content);
        //    //DatosUsuario datosUsuario2 = JsonConvert.DeserializeObject(restResponse.Content);
        //    //datosUsuario.ID = data.ID;// data["ID"].toString() ;
        //    return data;
        //    //Console.WriteLine(data); // Will output the HTML contents of the requested page
        //}
    }
}
