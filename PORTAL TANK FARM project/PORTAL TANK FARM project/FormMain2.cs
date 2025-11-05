using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PORTAL_TANK_FARM
{
    public partial class FormMain2 : Form
    {
        ControlGasLib controlGasLib = new ControlGasLib();
        public int IDCombustible = 0;
        Combustible Combustible = new Combustible();
        public UserControl Steps;
        public string showIP;
        public string ShowAppStatus;
        public Color ColorOK = Color.FromArgb(94, 209, 173);
        public Color ColorError = Color.FromArgb(222, 56, 88);
        Step1 step1;
        Step2 step2;
        Step3 step3;
        Step4 step4;
        Step5 step5;
        Step6 step6;
        Step7 step7;
        LOGDESPACHOS objLogs = new LOGDESPACHOS();
        FormWait formWait = new FormWait();
        Login login;
        public string cargaMaximaL = "";
        public string ProfileVehicl = "";
        public string Paso = "";
        public int OdometroVehiculo = 0;
        public string TagAuto = "";
        public string LitrosADespachar = "";
        public string stationCar = "";
        public string FuelVehicle = "";
        public string Accion = "";
        public string[] statusBomba = new string[] { "avaliable", "Busy", "Stop", "Error" };
        public Boolean minimized = false;
        public Configuracion dataConfiguracion;
        public Configuracion DataConfig;
        public FormMain2()
        {
            InitializeComponent();
            DoubleBuffered = true;
            showConfig();

            //buttonConfig.Visible = false;
           
            ///*PONER FULL SCREEN*/
            var windowMAx1 = ConfigurationManager.AppSettings.Get("WindowMax");
            if (windowMAx1 == "YES")
            {
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                TopMost = true;
                minimized = false;
                statusStrip1.Visible = false;
            }
            else
            {
                buttonMenu.Visible = false;
            }
            
            AgregaLog("INICIAR LA APP", "INICIAR APP");
        }
        #region Validaciones
        public void ValidacionBombaStatus()
        {
            try
            {
                //getStatus|[Bomba]|<Empresa> info|[Estado]  Regresa el estado de las bombas
                int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
                int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
                var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
                var comando = controlGasLib.getStatus(nEmpresa, nBomba);
                var rsp= "";
                //comando = "49";
                if (ConfigurationManager.AppSettings.Get("ValidacionControlGas") == "YES")
                {
                    rsp = controlGasLib.Conexion(IPServidorControlGas, comando);
                }
                else
                {
                    rsp = "info|49 ";

                }
               
                var res = true;

                char delimitador = '|';
                string[] btns = rsp.Split(delimitador);
                try
                {
                    if (btns.Length > 0)
                    {
                        comando = btns[1].Trim();
                        AgregaLog("COMANDO: " + comando, "ValidacionBombaStatus");
                    }

                }
                catch (Exception)
                {

                    labelStatusDispenser.ForeColor = ColorError;
                    SendAlert("Error:".ToUpper() + Environment.NewLine + "The fuel pump is not avaliable at this time please notify the manager".ToUpper() + System.Environment.NewLine + "Error Code: ".ToUpper() + comando + " - " + labelStatusDispenser.Text, "WarningNotify", "OK");
                    AgregaLog("ENTRO AL CATCH COMANDO: " + rsp, "ValidacionBombaStatus");
                    panelScreenSever.Visible = true;
                    // buttonConfig.Visible = false;
                    buttonMenu.Visible = false;
                }

                /*  **TIPOS DE STATUS**
                48 ⇒ SGPM_S_OFFLINE(Fuera de Línea)
                49 ⇒ SGPM_S_IDLE(En Espera)
                50 ⇒ SGPM_S_BUSY(Despachando)
                51 ⇒ SGPM_S_USED(Registrando el Despacho)
                53 ⇒ SGPM_S_CALL(Pide Autorización)
                54 ⇒ SGPM_S_CLOSE(Bomba inhabilitada)
                55 ⇒ SGPM_S_ERROR
                56 ⇒ SGPM_S_STOP(Bomba detenida)
                57 ⇒ SGPM_S_AUTHORIZED(Al mandar un Preset)*/


                switch (comando)
                {
                    case "49": //Bomba en espera (49)
                        res = true;
                        break;
                    default:
                        res = false;
                        break;
                }
                //comando = "49";
                //res = true;
                if (ConfigurationManager.AppSettings.Get("ValidacionControlGas") == "YES")
                {
                    labelStatusDispenser.Text = controlGasLib.ListStatus.Find(x => x.valor == Convert.ToInt32(comando)).nombre;
                }
                else
                {
                    labelStatusDispenser.Text = "MODE TEST";

                }
                

                if (res == true)
                {
                    //labelStatusDispenser.Text = "avaliable";
                    Paso = "Paso1";
                    Pasos();
                    labelStatusDispenser.ForeColor = ColorOK;
                    AgregaLog("STATUS DE LA BOMBA: " + comando, "ValidacionBombaStatus");
                }
                else
                {
                    labelStatusDispenser.ForeColor = ColorError;
                    SendAlert("Error:".ToUpper() + Environment.NewLine + "The fuel pump is not avaliable at this time Please notify the manager".ToUpper() + System.Environment.NewLine + "Error Code: ".ToUpper() + comando + " - " + labelStatusDispenser.Text, "WarningNotify", "OK");
                    panelScreenSever.Visible = true;
                    AgregaLog("BOMBA NO DISPONIBLE, STATUS DE LA BOMBA: " + comando, "ValidacionBombaStatus");
                    //buttonConfig.Visible = false;
                    buttonMenu.Visible = false;
                }
            }
            catch (Exception EX)
            {
                AgregaLog("ENTRO AL CATH AL VALIDAR LA CONEXION CON EL SGPM GATEWAY MENSAJE: " + EX.Message.ToString(), "ValidacionBombaStatus");
                SendAlert("There is no connection with the server gateway ".ToUpper() + Environment.NewLine + "please notify support".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                reiniciarAPPWindows();
            }

        }

        public void reiniciarAPPWindows()
        {
            AgregaLog("se va a reiniciar la aplicacion en windows ", "reiniciarAPPWindows");
            Application.Restart();
        }

        //public bool ValidacionCombustibleSolicitadoConfigurado(int  FuelType)
        //{
        //    int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
        //    var comando = controlGasLib.getGrado(1, nBomba);
        //    if (comando == FuelType.ToString())
        //    {
        //        //Indicar el tipo de combustible seleccionado
        //        labelTypeFuel.Text = controlGasLib.ListCombustible.Find(x => x.valor == Convert.ToInt32(comando)).nombre;
        //        return true;
        //    }
        //    else {
        //        //Indicar que la bomba no contiene el tipo de combustible seleccionado
        //        labelTypeFuel.Text = "LA BOMBA NO CONTIENE EL TIPO DE COMBUSTIBLE SELECCIONADO";
        //        return false;
        //    }

        //}


        #endregion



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
        }

        public void SendAlert(string mensaje1, string tipoAlerta, string Botones)
        {
            Form formBackground2 = new Form();
            try
            {

                //Location.
                using (VentanaAvisos FormAboutBox = new VentanaAvisos(Mensaje: mensaje1, TipoAlerta: tipoAlerta, Botones: Botones, localDataConfig: DataConfig))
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
        public void CloseAlertWait()
        {
            formWait.Close();
        }
        public async void showConfig()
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
            try
            {
                if (ConfigurationManager.AppSettings.Get("ValidacionControlGas") == "YES")
                {
                    Task oTask = new Task(DoProcess);
                    oTask.Start();
                    await oTask;
                }
                
            }
            catch (Exception)
            {

                SendAlert("There is no connection with the server".ToUpper() + Environment.NewLine + "please notify support".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
            }

        }
        public void DoProcess()
        {
            try
            {
                DataConfig = GetConfigServer();
            }
            catch (Exception)
            {

                // throw;
            }


        }

        public Configuracion GetConfigServer()
        {
            AgregaLog("ENTRO A OBTENER LOS DATOS DE CONFIGURACION ", "GetConfigServer");
            var client = new RestClient();
            var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "GetConfiguracion");
            request.Method = Method.GET;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
            try
            {
                if (data != null)
                {
                    if (data.Message == "NO DATA FOUND")
                    {
                        SendAlert("User was not found.".ToUpper() + Environment.NewLine + " Please try an existing user!".ToUpper(), "Warning", "OK");
                        AgregaLog("NO ENCONTRO LOS DATOS DE CONFIGURACION ", "GetConfigServer");

                        return null;
                    }
                    else
                    {
                        if (data?.lstConfiguracion?.Any() == true)
                        {
                             AgregaLog("SE ENCONTRARON LOS DATOS DE CONFIGURACION ", "GetConfigServer");
                            return data.lstConfiguracion[0];
                        }
                        else
                        {
                            AgregaLog("NO SE ENCONTRARON LOS DATOS DE CONFIGURACION ", "GetConfigServer");
                            return null;
                        }



                    }
                }
                else
                {
                    //SendAlert("There is no connection with the server".ToUpper() + Environment.NewLine + "please notify support".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                    AgregaLog("ENCONTRO LOS DATOS DE CONFIGURACION ", "GetConfigServer");
                    return null;

                }

            }
            catch (Exception)
            {
                SendAlert("There is no connection with the server".ToUpper() + Environment.NewLine + "please notify support".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
                //SendAlert("There is no connection with the server" + Environment.NewLine , "WarningNotify", "OK");
                return null;
                //throw;
            }

        }
        //public Configuracion GetConfigServer()
        //{
        //    AgregaLog("ENTRO A OBTENER LOS DATOS DE CONFIGURACION ", "GetConfigServer");
        //    var client = new RestClient();
        //    var request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "GetConfiguracion");
        //    request.Method = Method.GET;
        //    //request.Timeout = 200;
        //    request.AddHeader("Accept", "application/json");
        //    //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
        //    //t.Wait();
        //    //var restResponse = await t;
        //    var restResponse = client.Execute(request);
        //    var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
        //    try
        //    {
        //        if (data != null)
        //        {
        //            if (data.Message == "NO DATA FOUND")
        //            {
        //                SendAlert("User was not found.".ToUpper() + Environment.NewLine + " Please try an existing user!".ToUpper(), "Warning", "OK");
        //                AgregaLog("NO ENCONTRO LOS DATOS DE CONFIGURACION ", "GetConfigServer");

        //                return null;
        //            }
        //            else
        //            {
        //                AgregaLog("ENCONTRO LOS DATOS DE CONFIGURACION ", "GetConfigServer");
        //                return data.lstConfiguracion[0];


        //            }
        //        }
        //        else
        //        {
        //            SendAlert("There is no connection with the server".ToUpper() + Environment.NewLine + "please notify support".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
        //            AgregaLog("NO ENCONTRO LOS DATOS DE CONFIGURACION ", "GetConfigServer");
        //            return null;

        //        }

        //    }
        //    catch (Exception)
        //    {
        //        SendAlert("There is no connection with the server".ToUpper() + Environment.NewLine + "please notify support".ToUpper() + Environment.NewLine, "WarningNotify", "OK");
        //        //SendAlert("There is no connection with the server" + Environment.NewLine , "WarningNotify", "OK");
        //        return null;
        //        //throw;
        //    }

        //}
        public void getIP()
        {
            IPHostEntry host;

            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    if (showIP == "true")
                    {
                        ToolLabelIP.Text = ip.ToString();
                        ToolLabelIP.Text = ip.ToString();
                    }
                    else
                    {
                        ToolLabelIP.Text = "";
                        ToolLabelIP.Text = "";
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


        public async void Pasos()
        {
            QuitarImagenes();
            if (Paso == "Paso1")
            {
                step1 = new Step1();
                PonerSpets(step1);
                step1.Select();
                step1.Focus();
                step1.textBoxRFID.Focus();
                objLogs.CodDriver = step1.textBoxRFID.Text.Trim();
                step1.pasado += new Step1.pasar(PonerConductor);
                step1.PasarAlerta += new Step1.Alerta(SendAlert);
                step1.ShowWait += new Step1.ShowAlertWait(ShowAlertWait);
                step1.CloseWait += new Step1.CloseAlertWait(CloseAlertWait);
                buttonPaso1.BackgroundImage = Properties.Resources.BotonInicio2;
            }
            if (Paso == "Paso2")
            {

                step2 = new Step2();
                PonerSpets(step2);
                step2.Select();
                step2.Focus();
                step2.pasado += new Step2.pasar(PonerAutomovil);
                step2.PasarAlerta += new Step2.Alerta(SendAlert);
                step2.PonerInicio1 += new Step2.PonerInicio(PonerInicio);
                step2.textBoxBarCode.Focus();
                buttonPaso2.BackgroundImage = Properties.Resources.BotonIntermedio2;


            }
            if (Paso == "Paso3")
            {
                step3 = new Step3(Odometro: OdometroVehiculo, tag: TagAuto);
                PonerSpets(step3);
                step3.Select();
                step3.Focus();
                step3.textBoxOdometer.Focus();
                step3.pasado += new Step3.pasar(PonerOdometro);
                step3.PonerInicio1 += new Step3.PonerInicio(PonerInicio);
                buttonPaso3.BackgroundImage = Properties.Resources.BotonIntermedio2;

                //objLogs.CodVehicle = step2.textBoxBarCode.Text.Trim();
            }
            if (Paso == "Paso4")
            {
                step4 = new Step4();
                step4.ValidateFuel = FuelVehicle;
                step4.MostrarBotones();
                PonerSpets(step4);
                step4.Select();
                step4.Focus();
                step4.ValidateFuel = FuelVehicle;
                buttonPaso4.BackgroundImage = Properties.Resources.BotonIntermedio2;
                //labelTypeFuel.Text = step4.FuelType;
                step4.pasado += new Step4.pasar(PonerCombustible);

                //objLogs.Odometer = step3.textBoxOdometer.Text.Trim();


            }
            if (Paso == "Paso5")
            {
                step5 = new Step5(tag: TagAuto, CombustibleSeleccionado: IDCombustible);
                PonerSpets(step5);
                step5.Select();
                step5.Focus();
                step5.pasado += new Step5.pasar(PasarLecturaDespachado);
                step5.PasarAlerta += new Step5.Alerta(SendAlert);
                step5.PonerInicio1 += new Step5.PonerInicio(PonerInicio);
                buttonPaso5.BackgroundImage = Properties.Resources.BotonFinal2;

                // step4.textBoxBarCode.Focus();

            }
            if (Paso == "Paso6")
            {
                step6 = new Step6();
                step6.CantidadLitrosDespachar = LitrosADespachar;
                step6.CantidadLitros = Accion;
                PonerSpets(step6);
                step6.Select();
                step6.Focus();
                step6.pasado += new Step6.pasar(PonerPaso7);
                step6.PonerInicio1 += new Step6.PonerInicio(PonerInicio);
                buttonPaso5.BackgroundImage = Properties.Resources.BotonFinal2;

                objLogs.Quantity = step6.CantidadLitrosDespachar.Trim();


            }
            if (Paso == "Paso7")
            {
                AgregaLog("inicio transaccion", "-----PASOS IF PASO == 7-----");
                obtenerTransacion();
                AgregaLog("finalizo transaccion", "-----PASOS IF PASO == 7-----");
                step7 = new Step7();
                PonerSpets(step7);
                step7.Select();
                step7.Focus();



                step7.pasado += new Step7.pasar(PonerInicio);
                buttonPaso5.BackgroundImage = Properties.Resources.BotonFinal2;


                //AQUI ESTABA REGISTRAR LA TRANSACCION
                //Task oTask = new Task(obtenerTransacion);
                //oTask.Start();
                //await oTask;

                



            }



        }
        public void obtenerTransacion()
        {
            //obtener el numero de transaccion
            //info|1|47454|51|3000|49|1000|3000|49|0|3000|1
            int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
            int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
            var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
            var comand = controlGasLib.getInfo(nEmpresa, nBomba);
            var rsp = controlGasLib.Conexion(IPServidorControlGas, comand);
            char delimitador = '|';
            string[] btns = rsp.Split(delimitador);

            if (btns.Length > 0)
            {
                AgregaLog("ENTRO A TRANSACCION", "obtenerTransacion");
                AgregaLog("COMANDO:" + comand + ",  DATOS: " + rsp, "obtenerTransacion");

                objLogs.nrotrn = btns[2].Trim();
                objLogs.AddLog();
                objLogs.addDespacho();
                //var qlty = double.Parse(btns[4].Trim()) / 1000;
                //objLogs.Quantity = qlty.ToString();
                //var num = btns[4].Substring(0, 1);
                //var decimales = btns[4].Substring(1, 4);
                //cont2 = 33520;
                //decimales = cont2 / 100;



            }
        }
        public void PonerConductor(string dato, string TagDriver, string nrocho, string codClieChofer, string IDDepartamento, string IDCentroCostos, string NombDepartamento, string NomCentroCostos)
        {
            objLogs.CodDriver = TagDriver.Trim();
            objLogs.NameDriver = dato;
            objLogs.nrocho = int.Parse(nrocho);
            objLogs.codClieChofer = codClieChofer;
            objLogs.IDDepartamentoChofer = IDDepartamento;
            objLogs.IDCentroCostosChofer = IDCentroCostos;
            objLogs.NombDepartamento = NombDepartamento;
            objLogs.NomCentroCostos = NomCentroCostos;
            labelDriverName.Text = dato;//datosConductor.UserName;

            AgregaLog("SE IDENTIFICO AL CHOFER CON ESTOS DATOS = {TAG=" + TagDriver+ ",nrocho=" +nrocho + ",NameDriver=" + dato + ",codClieChofer=" + codClieChofer + ",IDDepartamento=" + IDDepartamento + ",IDCentroCostos=" + IDCentroCostos + ",NombDepartamento=" + NombDepartamento + ",NomCentroCostos=" + NomCentroCostos + "}", "PonerConductor");
            Paso = "Paso2";
            Pasos();
        }
        public void PonerAutomovil(string dato, int Odometro, string tagAuto, string CodCompany, string nroveh, string tar, string ProfileVehicle, string FuelVehicleI, string cargaMaxima, string stationCarL, string Departamentos, string validacionOdometro)
        {
            TagAuto = tagAuto;
            OdometroVehiculo = Odometro;
            labelVehicle.Text = dato;
            objLogs.DesVehicle = dato.Trim();
            objLogs.CodVehicle = tagAuto.Trim();
            objLogs.CodCompany = CodCompany.Trim();
            objLogs.nroveh = int.Parse(nroveh);
            objLogs.tar = int.Parse(tar);
            FuelVehicle = FuelVehicleI;
            cargaMaximaL = cargaMaxima;
            ProfileVehicl = ProfileVehicle;
            stationCar = stationCarL;
            objLogs.profileName = ProfileVehicle;
            objLogs.Departamentos = Departamentos;
            objLogs.ValidacionOdometro = validacionOdometro;

            AgregaLog("SE IDENTIFICO AL VEHICULO CON ESTOS DATOS = {TAG=" + tagAuto + ",dato=" + dato +
                ",Odometro=" + Odometro + ",CodCompany=" + CodCompany + ",nroveh=" + nroveh +
                ",ProfileVehicle=" + ProfileVehicle + ",FuelVehicleI=" + FuelVehicleI + ",stationCarL=" + stationCarL + ",cargaMaxima=" + cargaMaxima + ",stationCarL=" + stationCarL +
                ",Departamentos=" + Departamentos + ",validacionOdometro=" + validacionOdometro + "}", "PonerAutomovil");
            //AgregaLog("EVALUA CL CODIGO DEL CLIENTE  CHOFER:" + objLogs.codClieChofer + ",  VEHICULO: " + objLogs.CodCompany, "PonerAutomovil");
            if (ConfigurationManager.AppSettings.Get("ValidacionControlGas") == "YES")
            {
                if (true && objLogs.CodCompany == objLogs.codClieChofer)
                {
                    var bandValidacionDepartamrnto = 0;
                    string[] ArrDepartamentos = Departamentos.Split(',');
                    for (int i = 0; i < ArrDepartamentos.Length; i++)
                    {
                        if (ArrDepartamentos[i] != "" && ArrDepartamentos[i] == objLogs.IDDepartamentoChofer)
                        {
                            bandValidacionDepartamrnto = 1;
                            break;
                        }
                        else
                        {
                            bandValidacionDepartamrnto = 0;
                        }
                    }
                    if (bandValidacionDepartamrnto == 1)
                    {
                        if (validacionOdometro == "false")
                        {
                            //Paso = "Paso4";
                            //Pasos();
                            PonerOdometro("0");
                        }
                        else
                        {
                            Paso = "Paso3";
                            Pasos();
                        }
                    }
                    else
                    {


                        SendAlert("YOU CANNOT CONTINUE BECAUSE " + Environment.NewLine + "THE DRIVER AND THE VEHICLE BELONG TO ANOTHER DEPARTMENT" + System.Environment.NewLine + "FAVOR DE COMUNICARSE CON EL ADMINISTRADOR DEL SISTEMA", "WarningNotify", "OK");
                        AgregaLog("ECEPCION DE DEPARTAMENTOS DIFERENTES ESTOS DATOS = {TAG=" + tagAuto + ",dato=" + dato +
                   ",Odometro=" + Odometro + ",CodCompany=" + CodCompany + ",nroveh=" + nroveh +
                   ",ProfileVehicle=" + ProfileVehicle + ",FuelVehicleI=" + FuelVehicleI + ",stationCarL=" + stationCarL + ",cargaMaxima=" + cargaMaxima + ",stationCarL=" + stationCarL +
                   ",Departamentos=" + Departamentos + ",validacionOdometro=" + validacionOdometro + "}", "PonerAutomovil");
                        PonerInicio("", "ReiniciarAPP", "");
                    }

                }
                else
                {
                    //el codigo del cliente del chofer, no concide con el codigo del clieente del vehiculo
                    //no se puede despachar
                    SendAlert("YOU CANNOT CONTINUE BECAUSE " + Environment.NewLine + "THE DRIVER AND THE VEHICLE BELONG TO ANOTHER DEPARTMENT" + System.Environment.NewLine + "FAVOR DE INGRESAR USUARIOS DE LA MISMA EMPRESA", "WarningNotify", "OK");
                }
            }
            else
            {
                Paso = "Paso3";
                Pasos();
            }
            


        }


        public void PonerOdometro(string dato)
        {
            objLogs.Odometer = dato.Trim();
            labelOdometer.Text = dato;
            PonerCombustible(FuelVehicle);

            //Paso = "Paso4";
            //Pasos();
        }
        public void PonerCombustible(string dato)
        {
            //preset | 1 | 49 | 1 | 15 | 0  tfg para gasolina

            //if (ValidacionCombustibleSolicitadoConfigurado(dato)) {
            objLogs.NameCombustible = dato.Trim();
            if (dato.Trim() == "GASOLINE")
            {

                IDCombustible = 49;
            }
            else
            {
                //si es tgf el cpodigo del diesel es 50, pero si es tankfarm el codigo es 51
                var CodStation = ConfigurationManager.AppSettings.Get("Estacion");
                if (CodStation == "TGF")
                {
                    IDCombustible = 50;
                }
                else
                {
                    IDCombustible = 51;
                }

            }
            labelTypeFuel.Text = dato;

            if (ProfileVehicl == "VEHICLE-PRODUCTION")
            {
                pasarVehiculoProduccionFuel();
            }
            else
            {
                Paso = "Paso5";
                Pasos();
            }

            //}
        }
        public void PasarLecturaDespachado(string dato, string action, string comando)
        {
            LitrosADespachar = dato;

            Accion = action;
            Paso = "Paso6";
            Pasos();
        }
        public void PonerPaso7(string dato, string action, string comando)
        {
            Paso = "Paso7";
            Pasos();
        }
        public void PonerInicio(string dato, string action, string comando)
        {

            if (action == "PAROBOMBA")
            {
                //poner la bomba en reinicio si accion es de paso 6
                //getStatus|[Bomba]|<Empresa> info|[Estado]  Regresa el estado de las bombas
                int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
                int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
                var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
                var comand = controlGasLib.stop(nEmpresa, nBomba);
                var rsp = controlGasLib.Conexion(IPServidorControlGas, comand);
                AgregaLog("ACCION PAROBOMBA COMANDO:" + comand + ",  DATOS: " + rsp, "PonerInicio");

                AgregaLog("inicio transaccion", "--------PONER INICIO----------");
                obtenerTransacion();
                AgregaLog("finalizo transaccion", "--------PONER INICIO----------");
                ShowAlertWait();


            }
            //por si no se libera la bomba yo la libero
            if (action == "ReiniciarAPP")
            {
                //poner la bomba en reinicio si accion es de paso 6
                //getStatus|[Bomba]|<Empresa> info|[Estado]  Regresa el estado de las bombas
                int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
                int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
                var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
                var comand = controlGasLib.stop(nEmpresa, nBomba);
                var rsp = controlGasLib.Conexion(IPServidorControlGas, comand);
                AgregaLog("ACCION PAROBOMBA AL REINICIAR LA APP COMANDO:" + comand + ",  DATOS: " + rsp, "PonerInicio");
            }
            panelScreenSever.Visible = true;
            //buttonConfig.Visible = false;
            buttonMenu.Visible = false;
            labelTypeFuel.Text = "";
            labelOdometer.Text = "";
            labelDriverName.Text = "";
            labelVehicle.Text = "";
            Paso = "Paso1";
            Pasos();


        }

        private void Step4_Disposed(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //cargaMaximaL
        public async void pasarVehiculoProduccionFuel()
        {
            int Cantidad = int.Parse(cargaMaximaL);
            if (Cantidad > 0)
            {

                if (Cantidad < 998)
                {
                    Task oTask = new Task(enviarPreset);
                    oTask.Start();
                    await oTask;

                    PasarLecturaDespachado(cargaMaximaL, "preset produccion", "preset");
                }
                else
                {
                    SendAlert("NO SE PUEDE DESPACHAR PORQUE EL VALOR ASIGNADO ES MAYOR A 998" + Environment.NewLine + "FAVOR DE MODIFICAR LA CARGA POR DIA SEA  MENOR A 998.", "WarningNotify", "OK");
                    AgregaLog("ERROR LA CANTIDAD EXCEDE EL LIMITE PORQUE :" + Cantidad + "ES MAYOR A 998", "enviarPreset");
                    PonerInicio("", "ReiniciarAPP", "comando para liberar la bomba");
                }

            }
            else
            {

                //SendAlert("Please enter a correct value!", "", "Error", "OK");
                //SendAlert("Error:", "Please enter a correct value!", "Error","OK");
            }
        }
        public void enviarPreset()
        {
            int Cantidad = int.Parse(cargaMaximaL);

            int nEmpresa = int.Parse(ConfigurationManager.AppSettings.Get("NumeroEmpresa"));
            int nBomba = int.Parse(ConfigurationManager.AppSettings.Get("NumeroBomba"));
            var IPServidorControlGas = ConfigurationManager.AppSettings.Get("IPServidor");
            string Comando = "preset";
            Comando = controlGasLib.preset(nEmpresa, nBomba, IDCombustible, Cantidad);
            var rsp = controlGasLib.Conexion(IPServidorControlGas, Comando);

            AgregaLog("SE ENVIO EL PRESET COMANDO:" + Comando + ",  DATOS: " + rsp, "enviarPreset");


        }
        public void QuitarImagenes()
        {
            buttonPaso1.BackgroundImage = Properties.Resources.BotonInicio1;
            buttonPaso2.BackgroundImage = Properties.Resources.BotonIntermedio1;
            buttonPaso3.BackgroundImage = Properties.Resources.BotonIntermedio1;
            buttonPaso4.BackgroundImage = Properties.Resources.BotonIntermedio1;
            buttonPaso5.BackgroundImage = Properties.Resources.BotonFinal1;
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
        private void timer1_Tick(object sender, EventArgs e)
        {
            labelDate.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
            //DateTime date2 = Convert.ToDateTime(ConfigurationManager.AppSettings.Get("ReiniciarA"));
            //var res = DateTime.Compare(DateTime.Now, date2);
            label2.Text = DateTime.Now.ToString("hh:mm:ss tt");
            if (ConfigurationManager.AppSettings.Get("ReiniciarA") == DateTime.Now.ToString("hh:mm:ss tt") )
            {
                AgregaLog("SE REINICIO LA APLICACION A LA HORA PROGRAMADA:" + ConfigurationManager.AppSettings.Get("ReiniciarA"), "timer1_Tick");
                Application.Restart();
            }

            //if ("05:40:00 p. m." == DateTime.Now.ToString("hh:mm:ss tt"))
            //{
            //    AgregaLog("SE REINICIO LA APLICACION A LA HORA PROGRAMADA:" + ConfigurationManager.AppSettings.Get("ReiniciarA"), "timer1_Tick");
            //    Application.Restart();
            //}
            System.GC.Collect();
        }

        private void buttonConfig_Click(object sender, EventArgs e)
        {
            Form formBackground2 = new Form();
            formBackground2.Show();

            using (Login login = new Login())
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

                login.Owner = formBackground2;
                login.ShowDialog();

                //User = FormLoginObj.User;
                //Pass = FormLoginObj.Pass;
                // Validacion = FormLoginObj.Validacion;
                formBackground2.Dispose();
                if (login.acceso == true)
                {
                    Form formBackground3 = new Form();
                    formBackground3.Show();

                    using (Config config = new Config())
                    {

                        formBackground3.StartPosition = FormStartPosition.Manual;
                        formBackground3.FormBorderStyle = FormBorderStyle.None;
                        formBackground3.Opacity = .50d;
                        formBackground3.BackColor = Color.Black;
                        formBackground3.WindowState = FormWindowState.Maximized;
                        formBackground3.TopMost = true;
                        formBackground3.Location = this.Location;
                        formBackground3.ShowInTaskbar = false;
                        formBackground3.Show();

                        config.Owner = formBackground3;
                        config.ShowDialog();

                        //User = FormLoginObj.User;
                        //Pass = FormLoginObj.Pass;
                        // Validacion = FormLoginObj.Validacion;
                        formBackground3.Dispose();

                        // buttonEnter.Visible = true;

                    }
                }
                // buttonEnter.Visible = true;

            }

            if (statusStrip1.Visible == true)
            {
                statusStrip1.Visible = false;

            }
            else
            {
                statusStrip1.Visible = true;
            }
        }

        private void pASO1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Paso = "Paso1";
            Pasos();
        }

        private void pASO2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Paso = "Paso2";
            Pasos();
        }

        private void pASO1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Paso = "Paso3";
            Pasos();
        }

        private void pASO21ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Paso = "Paso4";
            Pasos();
        }

        private void pASO5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Paso = "Paso5";
            Pasos();
        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {
            ShowAlertWait();
        }


        private void paso6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Paso = "Paso6";
            Pasos();
        }

        private void toolStripSplitButton2_ButtonClick(object sender, EventArgs e)
        {
            SendAlert("NO SE PUEDE DESPACHAR " + Environment.NewLine + "PORQUE EL CHOFER Y EL VEHICULO PERTENECEN A DIFERENTES EMPRESAS.", "WarningNotify", "OK");
            //SendAlert("Error:" + Environment.NewLine + "The fuel pump is not avaliable at this time Please notify the manager" + System.Environment.NewLine + "Error Code: RTX  - " + labelStatusDispenser.Text, "WarningNotify", "OK");
        }



        private void ScreenSever_Click_1(object sender, EventArgs e)
        {

            /* panelScreenSever.Visible = false;
             buttonConfig.Visible = true;
             buttonMenu.Visible = true;
             ValidacionBombaStatus();*/
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

            /*panelScreenSever.Visible = false;
            buttonConfig.Visible = true;
            buttonMenu.Visible = true;
            ValidacionBombaStatus();*/
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (Paso != "Paso6")
            {
                PonerInicio("", "ReiniciarAPP", "comando para liberar la bomba");
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (Paso != "Paso6")
            {
                // PonerInicio("", "ReiniciarAPP", "comando para liberar la bomba");
            }
        }

        private void buttonMenu_Click(object sender, EventArgs e)
        {
            if (minimized == true)
            {
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                TopMost = true;
                minimized = false;
            }
            else
            {
                //back full screen to normal screen
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = FormWindowState.Normal;
                TopMost = false;
                minimized = true;
            }
        }

        private void buttonFullDispach_Click(object sender, EventArgs e)
        {
            panelScreenSever.Visible = false;
            buttonConfig.Visible = true;
            //buttonMenu.Visible = true;
            ValidacionBombaStatus();
        }

        private void buttonConfig_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = false;
            }

        }

        private void buttonConfig_KeyDown(object sender, KeyEventArgs e)
        {



        }

        private void buttonConfig_KeyUp(object sender, KeyEventArgs e)
        {
            e.Handled = false;
        }

        private void buttonEnterStep1_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = false;
        }

        private void buttonEnterStep1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = false;
        }

        private void buttonEnterStep1_KeyUp(object sender, KeyEventArgs e)
        {
            e.Handled = false;
        }

        private void buttonConfig_Enter(object sender, EventArgs e)
        {
            //e.Handled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panelScreenSever.Visible = false;
            buttonConfig.Visible = true;
            //buttonMenu.Visible = true;
            ValidacionBombaStatus();
            
            
        }
    }

    public class LOGDESPACHOS
    {

        public string codClieChofer = "";
        public string Date = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt").ToString();
        public string CodCompany = "";
        public string CodDriver = "";
        public string NameDriver = "";
        public string IDDepartamentoChofer = "";
        public string IDCentroCostosChofer = "";
        public string NombDepartamento = "";
        public string NomCentroCostos= "";

        public string profileName = "";
        public string Departamentos = "";
        public string ValidacionOdometro = "";


        public string CodVehicle = "";
        public string DesVehicle = "";
        public string Odometer = "";
        public string CodCombustible = "";
        public string NameCombustible = "";
        public string Quantity = "";
        public string Station = ConfigurationManager.AppSettings.Get("Estacion"); //se pregunta en la bbd de control gas
        public string NumPump = ConfigurationManager.AppSettings.Get("NumeroBomba");
        public string Status = "OK";
        public string filepath = "LOGDESPACHOS.csv";

        //para control gas
        public int codgas = 1;
        public int codprd = 0;
        public int nroveh = 0;
        public int tar = 0;
        public int graprd = 0;
        public int nrocho = 0;
        public string nrotrn = "";
        //
        public Despacho ObjDes = new Despacho();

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
                var url = "http://" + ConfigurationManager.AppSettings.Get("IPServidor") + ":85/home/";
                var request = new RestRequest(url  + "wsInsertarLogs");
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
        public void AddLog()
        {
            try
            {

                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filepath, true))
                {
                    if (NameCombustible == "GASOLINE")
                    {
                        CodCombustible = "49";
                        codprd = 1;
                    }
                    else
                    {
                        //DIESEL    
                        CodCombustible = "51";
                        codprd = 3;

                    }
                    AgregaLog("Datos:{" + Date + "," + CodCompany + "," + CodDriver + "," + CodVehicle + "," + DesVehicle + "," + Odometer + "," + CodCombustible + "," + NameCombustible + "," + Quantity + "," + Station + "," + NumPump + "," + "}", "ADDLOG");
                    file.WriteLine("DATE," + "COD COMPANY," + "COD DRIVER," + "COD VEHICLE," + "DESCRIPTION V," + "ODOMETER," + "COD FUEL," + "FUEL," + "QUANTITY," + "STATION," + "NUM PUMP,");

                    file.WriteLine(Date + "," + CodCompany + "," + CodDriver + "," + CodVehicle + "," + DesVehicle + "," + Odometer + "," + CodCombustible + "," + NameCombustible + "," + Quantity + "," + Station + "," + NumPump + ",");
                }
            }
            catch (Exception)
            {

                //throw;
            }
        }
        public async void addDespacho()
        {
            try
            {

                ObjDes.nrotrn = nrotrn + "0";
                //strgroupids = strgroupids.Substring(0, strgroupids.Length - 1);
                ObjDes.nrobom = int.Parse(NumPump);
                if (NameCombustible == "GASOLINE")
                {
                    CodCombustible = "49";

                    ObjDes.codprd = 1;
                }
                else
                {
                    //DIESEL    
                    CodCombustible = "51";
                    ObjDes.codprd = 3;

                }
                ObjDes.can = int.Parse(Quantity);
                ObjDes.mto = int.Parse(Quantity);
                ObjDes.codcli = int.Parse(CodCompany);
                ObjDes.nroveh = nroveh;
                ObjDes.tar = tar;
                ObjDes.graprd = int.Parse(CodCombustible);
                ObjDes.nrocho = nrocho;
                ObjDes.odm = int.Parse(Odometer);

                AddDataDespacho();
                //Task oTask = new Task(AddDataDespacho);
                //oTask.Start();
                //await oTask;
            }
            catch (Exception e)
            {
                AgregaLog("ENTRO AL CATCH AL ACTUALIZAR EL ODOMETRO ERROR:" + e.Message.ToString(), "addDespacho");
                MessageBox.Show("Some text", "Some title", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void AddDataDespacho()
        {
            
            var client = new RestClient();
            var url = "http://" + ConfigurationManager.AppSettings.Get("IPServidor") + ":85/home/";
            var request = new RestRequest(url + "WsUpdateDespachoControlGas");
            request.Method = Method.POST;
            //request.Timeout = 200;
            request.AddHeader("Accept", "application/json");
            request.AddObject(ObjDes);
            //request.AddParameter("tag", textBoxBarCode.Text.Trim());
            //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
            //t.Wait();
            //var restResponse = await t;
            var restResponse = client.Execute(request);
            var data = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
            try
            {


                if (data != null)
                {
                    if (data.Message == "NO DATA FOUND")
                    {
                        AgregaLog(data.ToString(), "AddDataDespacho");
                        AgregaLog("NO ACTUALIZO LOS DATOS DE DESPACHO ", "AddDataDespacho");
                        //PasarAlerta("Vehicle  was not found." + Environment.NewLine + " Please try an existing vehicle!", "Warning", "OK");

                        //return null;
                    }
                    else
                    {
                        //return data.lstVehicles[0];
                        AgregaLog("ACTUALIZO LOS DATOS DE DESPACHO EN EL WS = WsUpdateDespachoControlGas ", "AddDataDespacho");
                        AgregaLog("DATOS DE OBJDES COD CLIENTE: " + ObjDes.codcli + ", MONTO: " + ObjDes.can, "AddDataDespacho");
                    }

                }
                else
                {
                    //SendAlert("There is no connection with the server" + Environment.NewLine + "please notify support" + Environment.NewLine, "WarningNotify", "OK");
                    AgregaLog("REGRESO NULL DATA AL ACTUALIZAR EL DESPACHO ", "AddDataDespacho");
                    AgregaLog("DATOS DE OBJDES COD CLIENTE: " + ObjDes.codcli + ", MONTO: " + ObjDes.can, "AddDataDespacho");
                    AgregaLog("restResponse : " + restResponse.StatusCode + ", restResponse.ErrorMessage: " + restResponse.ErrorMessage, "AddDataDespacho");

                }


            }
            catch (Exception e)
            {
                AgregaLog("ENTRO AL CATCH AL ACTUALIZAR EL DESPACHO ERROR:" + e.Message.ToString(), "AddDataDespacho");
                //PasarAlerta("There is no connection with the server" + Environment.NewLine, "WarningNotify", "OK");
                //return null;
                //throw;
            }

            if (int.Parse(Odometer) > 0)
            {
                request = new RestRequest(ConfigurationManager.AppSettings.Get("URLWS") + "WsUpdateOdometro");
                request.Method = Method.POST;
                //request.Timeout = 200;
                request.AddHeader("Accept", "application/json");
                request.AddParameter("tag", CodVehicle);
                request.AddParameter("odometro", Odometer);
                //Task<IRestResponse> t = client.ExecuteTaskAsync(request);
                //t.Wait();
                //var restResponse = await t;
                restResponse = client.Execute(request);
                var data2 = JsonConvert.DeserializeObject<DataResponse>(restResponse.Content);
                try
                {

                    if (data2 != null)
                    {
                        if (data2.Message == "SUCCESSFUL UPGRADE ODOMETER")
                        {
                            AgregaLog(data2.ToString(), "AddDataDespacho");
                            AgregaLog("ACTUALIZO EL ODOMETRO ", "AddDataDespacho");
                            //PasarAlerta("Vehicle  was not found." + Environment.NewLine + " Please try an existing vehicle!", "Warning", "OK");

                            //return null;
                        }
                        else
                        {
                            //return data.lstVehicles[0];
                            AgregaLog("NO ACTUALIZO EL ODOMETRO = WsUpdateOdometro ", "AddDataDespacho");
                            AgregaLog("CodVehicle: " + CodVehicle + ", odometro: " + Odometer, "AddDataDespacho");
                        }

                    }
                    else
                    {
                        //SendAlert("There is no connection with the server" + Environment.NewLine + "please notify support" + Environment.NewLine, "WarningNotify", "OK");
                        AgregaLog("REGRESO NULL DATA AL ACTUALIZAR EL ODOMETRO ", "AddDataDespacho");
                        AgregaLog("NO ACTUALIZO EL ODOMETRO = WsUpdateOdometro ", "AddDataDespacho");
                        AgregaLog("CodVehicle: " + CodVehicle + ", odometro: " + Odometer, "AddDataDespacho");
                        AgregaLog("restResponse : " + restResponse.StatusCode + ", restResponse.ErrorMessage: " + restResponse.ErrorMessage, "AddDataDespacho");

                    }

                }
                catch (Exception e)
                {
                    AgregaLog("ENTRO AL CATCH AL ACTUALIZAR EL ODOMETRO ERROR:" + e.Message.ToString(), "AddDataDespacho");
                    //PasarAlerta("There is no connection with the server", " Please notify support!", "WarningNotify", "OK");
                    // return null;
                    //throw;
                }
            }


        }




    }
}
