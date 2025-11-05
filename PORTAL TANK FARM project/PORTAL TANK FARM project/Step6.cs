using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.IO;
using RestSharp;
using Newtonsoft.Json;

namespace PORTAL_TANK_FARM
{
    public partial class Step6 : UserControl
    {
        public delegate void pasar(string dato, string Action, string Comando);
        public event pasar pasado;
        public string Action = "";

        public delegate void PonerInicio(string dato, string Action, string Comando);
        public event PonerInicio PonerInicio1;

        ControlGasLib controlGasLib = new ControlGasLib();
        public int IDCombustible = 0;
        Combustible Combustible = new Combustible();

        public int cont = 0;
        public string CantidadLitrosDespachar = "";
        public string CantidadLitros = "";
        public double cont2 = 0;
        public string accion = "";

        public Step6()
        {
            InitializeComponent();
            timer1.Enabled = true;
            Loader.Visible = false;
            labelWait.Visible = false;
            AgregaLog("ENTRO AL PASO 6", "INICIAR PASO 6");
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
        private void timer1_Tick(object sender, EventArgs e)
        {
            cont++;
            if (cont > 0 && cont < 3)
            {
                if (cont % 2 == 0)
                {
                    labelCantidadDespachar.Text = "----.--";
                    labelLecturaLitros.Text = "----.--";

                }
                else
                {
                    labelCantidadDespachar.Text = "0000.00";
                    labelLecturaLitros.Text = "0000.00";

                }
            }

            if (cont == 3)
            {
                timer1.Enabled = false;
                if (CantidadLitrosDespachar.Length == 1)
                {
                    labelCantidadDespachar.Text = "000" + CantidadLitrosDespachar + ".00";
                }
                if (CantidadLitrosDespachar.Length == 2)
                {
                    labelCantidadDespachar.Text = "00" + CantidadLitrosDespachar + ".00";
                }
                if (CantidadLitrosDespachar.Length == 3)
                {
                    labelCantidadDespachar.Text = "0" + CantidadLitrosDespachar + ".00";
                }
                if (CantidadLitrosDespachar.Length == 4)
                {
                    labelCantidadDespachar.Text = CantidadLitrosDespachar + ".00";
                }

                timerLecturaLitros.Enabled = true;
            }
        }

        private void timerLecturaLitros_Tick(object sender, EventArgs e)
        {
            try
            {
                timer1.Enabled = false;
                //info|1|47454|51|3000|49|1000|3000|49|0|3000|1
                int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
                int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
                var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
                //var comand = controlGasLib.getInfo(nEmpresa, nBomba);
                //var rsp = controlGasLib.Conexion(IPServidorControlGas, comand);
                //char delimitador = '|';
                //string[] btns = rsp.Split(delimitador);

                //if (btns.Length > 0)
                //{
                //    cont2 = double.Parse(btns[4].Trim());
                //    cont2 = cont2 / 1000;
                //    var total = double.Parse(CantidadLitrosDespachar);

                //    //ponerValorProgressBar(cont2, total);
                //    labelLecturaLitros.Text = cont2.ToString();

                //    //var num = btns[4].Substring(0, 1);
                //    //var decimales = btns[4].Substring(1, 4);
                //    //cont2 = 33520;
                //    //decimales = cont2 / 100;



                //}
                //cont2++  

                if (ConfigurationManager.AppSettings.Get("ValidacionButtonCancel") =="YES")
                {
                    buttonCancelDispach.Visible = true;
                }
                else
                {
                    buttonCancelDispach.Visible = false;
                }
               
                //getStatus|[Bomba]|<Empresa> info|[Estado]  Regresa el estado de las bombas
                int nEmpresa2 = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
                int nBomba2 = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));

                var comando2 = controlGasLib.getStatus(nEmpresa, nBomba);
                //comando = "49";
                var rsp2 = controlGasLib.Conexion(IPServidorControlGas, comando2);
                var StatusBomba = "";

                char delimitador2 = '|';
                string[] btns2 = rsp2.Split(delimitador2);

                if (btns2.Length > 0)
                {
                    StatusBomba = btns2[1].Trim();
                    //StatusBomba ==49 es que ya se paro
                    var presset = true;
                    AgregaLog("LECTURA DE ESTATUS DE LA BOMBA:" + StatusBomba, "PASO 6");
                    if (presset == true && StatusBomba == "49")
                    {

                        AgregaLog("LECTURA DE StatusBomba:" + StatusBomba, "PASO 6");
                        AgregaLog("FINALIZO EL DESPACHADO StatusBomba:" + StatusBomba, "PASO 6");
                        timerLecturaLitros.Enabled = false;
                        timerFinal.Enabled = true;
                        cont = 0;


                    }
                    else
                    {

                    }
                }
                /*var x = int.Parse(CantidadLitrosDespachar);
                if (cont2 <= x)
                {
                    if (cont2.ToString().Length == 1)
                    {
                        labelLecturaLitros.Text = "000" + cont2.ToString() + "." + decimales;

                    }
                    if (cont2.ToString().Length == 2)
                    {
                        labelLecturaLitros.Text = "00" + cont2.ToString() + "." + decimales;

                    }
                    if (cont2.ToString().Length == 3)
                    {
                        labelLecturaLitros.Text = "0" + cont2.ToString() + "." + decimales;

                    }
                    if (cont2.ToString().Length == 4)
                    {
                        labelLecturaLitros.Text = cont2.ToString() + "." + decimales;

                    }

                    
                }*/
            }
            catch (Exception ex)
            {
                var error = ex.Message.ToString();
                AgregaLog("ENTRO AL CATCH EN EL TIMER, ERROR:" + ex.Message.ToString(), "PASO 6");

            }



        }

        public double ponerValorProgressBar(double value, double total)
        {

            try
            {
                var porcen = (value * 100) / total;
                progressBar1.Value = Convert.ToInt32(porcen);
                return porcen;
            }
            catch (Exception)
            {
                return 1;

            }
        }
        private void timerFinal_Tick(object sender, EventArgs e)
        {
            cont++;
            Loader.Visible = true;
            labelWait.Visible = true;
            AgregaLog("TIMER CONTADOR:" + cont.ToString(), "timerFinal_Tick");
            if (cont == 5)
            {
                AgregaLog("TIMER CONTADOR" + cont.ToString(), "timerFinal_Tick");
                Loader.Visible = false;
                labelWait.Visible = false;
                //System.Threading.Thread.Sleep(3000);
                labelCantidadDespachar.Text = "9999.99";
                labelLecturaLitros.Text = "9999.99";
                timerFinal.Enabled = false;
                AgregaLog("FINALIZO TIMER CONTADOR:" + cont.ToString(), "timerFinal_Tick");
                pasado("", "", "comando para liberar la bomba");
            }
        }

        private void buttonCancelDispach_Click(object sender, EventArgs e)
        {
            SendAlert("Do you want to cancel the dispatch?".ToUpper(), "", "Warning", "OK,CANCEL");
            if (Action == "RESTART")
            {

                timerLecturaLitros.Enabled = false;
                timerFinal.Enabled = false;
                PonerInicio1("", "PAROBOMBA", "");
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
