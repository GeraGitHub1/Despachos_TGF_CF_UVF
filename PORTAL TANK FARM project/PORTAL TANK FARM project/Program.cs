using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PORTAL_TANK_FARM
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FormMain2());

                //Application.Restart
            }
            catch (Exception ex)
            {
                var error = ex.Message.ToString();
                SendAlert("A serious error occurred in the system, " + Environment.NewLine + "Please notify to System Manager", "", "ERROR", "OK");
            }
            
        }
        public static void SendAlert(string mensaje1, string mensaje2, string tipoAlerta, string Botones)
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
                    //formBackground2.BackColor = Color.Black;
                    formBackground2.WindowState = FormWindowState.Maximized;
                    formBackground2.TopMost = true;
                    //formBackground2.Location = this.Location;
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


    public class DataResponse
    {
        public List<Cliente> lstClients { get; set; }
        public List<Vehiculo> lstVehicles { get; set; }
        public List<Choferes> lstChoferes { get; set; }
       
        public List<Languague> lstLanguague { get; set; }
        public List<Configuracion> lstConfiguracion { get; set; }
       

        public string ID { get; set; } = "";
        public string Status { get; set; } = "";
        public string Message { get; set; } = "";
    }
    public class Languague
    {
        public object ID { get; set; }
        public object Idioma { get; set; } = "";
        public object Status { get; set; } = "0";


    }
    public class Cliente
    {
        public string cod { get; set; }
        public string den { get; set; }
        public string dom { get; set; }
        public string col { get; set; }
        public string del { get; set; }
        public string ciu { get; set; }
        public string est { get; set; }
        public string tel { get; set; }
        public string fax { get; set; }
        public string rfc { get; set; }
        public double tipval { get; set; } = 0;
        public double mtoasg { get; set; } = 0;
        public double mtodis { get; set; } = 0;
        public double mtorep { get; set; } = 0;
        public double cndpag { get; set; } = 0;
        public double diarev { get; set; } = 0;
        public string horrev { get; set; }
        public double diapag { get; set; } = 0;
        public string horpag { get; set; }
        public string cto { get; set; }
        public string obs { get; set; }
        public string codext { get; set; }
        public double datcon { get; set; } = 0;
        public string codpos { get; set; }
        public double pto { get; set; } = 0;
        public double ptosdo { get; set; } = 0;
        public double debsdo { get; set; } = 0;
        public double cresdo { get; set; } = 0;
        public double fmtexp { get; set; } = 0;
        public string arcexp { get; set; }
        public double polcor { get; set; } = 0;
        public double ultcor { get; set; } = 0;
        public double debnro { get; set; } = 0;
        public double crenro { get; set; } = 0;
        public double debglo { get; set; } = 0;
        public double codtip { get; set; } = 0;
        public double codzon { get; set; } = 0;
        public double codgrp { get; set; } = 0;
        public double codest { get; set; } = 0;
        public double logusu { get; set; } = 0;
        public string logfch { get; set; }
        public string lognew { get; set; }
        public string pai { get; set; }
        public string correo { get; set; }
        public double dattik { get; set; } = 0;
        public double ptodebacu { get; set; } = 0;
        public double ptodebfch { get; set; } = 0;
        public double ptocreacu { get; set; } = 0;
        public double ptocrefch { get; set; } = 0;
        public double ptovenacu { get; set; } = 0;
        public double ptovenfch { get; set; } = 0;
        public string domnroext { get; set; }
        public string domnroint { get; set; }
        public double datvar { get; set; } = 0;
        public string nroctapag { get; set; }
        public double tipopepag { get; set; } = 0;
        public string cveest { get; set; }
        public string cvetra { get; set; }
        public string geodat { get; set; }
        public double geolat { get; set; } = 0;
        public double geolng { get; set; } = 0;
        public double taxext { get; set; } = 0;
        public string taxextid { get; set; }
        public double bcomn1cod { get; set; } = 0;
        public string bcomn1den { get; set; }
        public string bcomn1cta { get; set; }
        public double bcomn2cod { get; set; } = 0;
        public string bcomn2den { get; set; }
        public double bcomn2cta { get; set; } = 0;
        public double bcome1cod { get; set; } = 0;
        public string bcome1den { get; set; }
        public string bcome1cta { get; set; }
        public double bcome2cod { get; set; } = 0;
        public string bcome2den { get; set; }
        public string bcome2cta { get; set; }
        public double perfis { get; set; } = 0;
        public string perfisnom { get; set; }
        public string perfisapp { get; set; }
        public string perfisapm { get; set; }
        public string curp { get; set; }
        public double codrefban { get; set; } = 0;
        public string paisat { get; set; }
        public string satuso { get; set; }



        public string mensaje { get; set; }
    }


    public class Vehiculo
    {
        public object codcli { get; set; }
        public object nroveh { get; set; }
        public object tar { get; set; }
        public object plc { get; set; }
        public object den { get; set; }
        public object rsp { get; set; }
        public object grp { get; set; }
        public object diacar { get; set; }
        public object hraini { get; set; }
        public object hrafin { get; set; }
        public object carmax { get; set; }
        public object candia { get; set; }
        public object cansem { get; set; }
        public object canmes { get; set; }
        public object acudia { get; set; }
        public object acusem { get; set; }
        public object acumes { get; set; }
        public object ultcar { get; set; }
        public object ultodm { get; set; }
        public object codgas { get; set; }
        public object codprd { get; set; }
        public object debsdo { get; set; }
        public object debfch { get; set; }
        public object debnro { get; set; }
        public object debcan { get; set; }
        public object nip { get; set; }
        public object ptosdo { get; set; }
        public object ptofch { get; set; }
        public object ptocan { get; set; }
        public object premto { get; set; }
        public object prepgo { get; set; }
        public object prefid { get; set; }
        public object cnvemp { get; set; }
        public object cnvobs { get; set; }
        public object cnvfch { get; set; }
        public object manobs { get; set; }
        public object manper { get; set; }
        public object manult { get; set; }
        public object rut { get; set; }
        public object tag { get; set; }
        public object vto { get; set; }
        public object limtur { get; set; }
        public object ulttur { get; set; }
        public object acutur { get; set; }
        public object limprd { get; set; }
        public object acuprd { get; set; }
        public object crefch { get; set; }
        public object crenro { get; set; }
        public object crecan { get; set; }
        public object crefch2 { get; set; }
        public object crenro2 { get; set; }
        public object crecan2 { get; set; }
        public object debfch2 { get; set; }
        public object debnro2 { get; set; }
        public object debcan2 { get; set; }
        public object est { get; set; }
        public object niplog { get; set; }
        public object logusu { get; set; }
        public object logfch { get; set; }
        public object lognew { get; set; }
        public object tagadi { get; set; }
        public object ctapre { get; set; }
        public object nropat { get; set; }
        public object nroeco { get; set; }
        public object hraini2 { get; set; }
        public object hrafin2 { get; set; }
        public object hraini3 { get; set; }
        public object hrafin3 { get; set; }
        public object aju { get; set; }
        public object ptodebacu { get; set; }
        public object ptodebfch { get; set; }
        public object ptocreacu { get; set; }
        public object ptocrefch { get; set; }
        public object ptovenacu { get; set; }
        public object ptovenfch { get; set; }
        public object tagex1 { get; set; }
        public object tagex2 { get; set; }
        public object tagex3 { get; set; }
        public object ultcan { get; set; }
        public object datvar { get; set; }
        public object catprd { get; set; }
        public object catuni { get; set; }
        public object dialim { get; set; }

        public object profileName { get; set; }
        public object Departamentos { get; set; }
        public object ValidacionOdometro { get; set; }
    }
    public class Choferes
    {
        public object Nombre { get; set; }
        public object Telefono { get; set; }
        public object IdIdioma { get; set; }
        public object Gerente { get; set; }
        public object Correo { get; set; }
        public object codcli { get; set; }
        public object nrocho { get; set; }
        public object den { get; set; }
        public object diacar { get; set; }
        public object hraini { get; set; }
        public object hrafin { get; set; }
        public object tag { get; set; }
        public object codest { get; set; }
        public object logusu { get; set; }
        public object logfch { get; set; }

        public string Departamento { get; set; }
        public string CentroCostos { get; set; }
        public string DepartamentoName { get; set; }
        public string CentroCostosName { get; set; }

    }





    public class Configuracion
    {
        public object ID { get; set; }
        public object IPSERVIDOR { get; set; }
        public object IPCONTROLGAS1 { get; set; }
        public object IPCONTROLGAS2 { get; set; }
        public object IPPLC { get; set; }
        public object REPORTESPOR { get; set; }
        public object FECHA { get; set; }
        public object MANAGER { get; set; }
        public object TELEFONO { get; set; }
        public object CORREO { get; set; }

    }


    public class Valores
    {
        public Int32 valor { get; set; }
        public string nombre { get; set; }
    }
    public class Combustible { public int GasolinaPremium = 50; public int GasolinaMagna = 49; public int GasolinaDiesel = 51; }
    public class ControlGasLib
    {
        //SIMEMPRE TIENE QUE ESTAR CORRIENDO LOS PROCESOS EN EL SERVIDOR:
        //PROCESO SGPM GATEWAY
        //SGPM ES EL CONTROLADOR DE LAS BOMBAS 
        public List<Valores> ListStatus = new List<Valores>();
        public List<Valores> ListCombustible = new List<Valores>();

        /*  **TIPOS DE STATUS**
            48 ⇒ SGPM_S_OFFLINE(Fuera de Línea)
            49 ⇒ SGPM_S_IDLE(En Espera)
            50 ⇒ SGPM_S_BUSY(Despachando)
            51 ⇒ SGPM_S_USED(Registrando el Despacho)
            53 ⇒ SGPM_S_CALL(Pide Autorización)
            54 ⇒ SGPM_S_CLOSE(Bomba inhabilitada)
            55 ⇒ SGPM_S_ERROR
            56 ⇒ SGPM_S_STOP(Bomba detenida)
            57 ⇒ SGPM_S_AUTHORIZED(Al mandar un Preset)

            **Grado**
            0  Cualquier Combustible y se tomará a UMedida siempre como 1.
            49  PREMIUM.
            50  MAGNA.
            51  DIESEL.
            52  DIESEL MARINO.

            **CANTIDAD/IMPORTE **
            Si Grado=0  se debe mandar la cantidad de Económica.
            Si Grado=(49,50,51,52)  se debe mandar la cantidad de Litros.
            

            **UNIDAD DE MEDIDA**
           
            1  Monto en pesos
            0  Litros
             
             */
        public ControlGasLib()
        {   //GetInfo / GetStatus
            ListStatus.Add(new Valores { valor = 0, nombre = "ERROR CONEXION SGPM" });
            ListStatus.Add(new Valores { valor =320, nombre = "ERROR CONEXION SGPM" });
            ListStatus.Add(new Valores { valor = 46, nombre = "ERROR SGPM" });
            ListStatus.Add(new Valores { valor = 47, nombre = "AUTHORIZED" });
            ListStatus.Add(new Valores { valor = 48, nombre = "OUT OF SERVICE" });
            ListStatus.Add(new Valores { valor = 49, nombre = "AVAILABLE" });
            ListStatus.Add(new Valores { valor = 50, nombre = "DISPATCHING" });
            ListStatus.Add(new Valores { valor = 51, nombre = "REGISTERING DISPATCH" });
            ListStatus.Add(new Valores { valor = 53, nombre = "WAITING AUTHORIZATION" });
            ListStatus.Add(new Valores { valor = 54, nombre = "UNABLED BOMB" });
            ListStatus.Add(new Valores { valor = 55, nombre = "ERROR" });
            ListStatus.Add(new Valores { valor = 56, nombre = "STOPPED BOMB" });
            ListStatus.Add(new Valores { valor = 57, nombre = "SGPM_S_AUTHORIZED" });



            ListCombustible.Add(new Valores { valor = 50, nombre = "PREMIUM GASOLINE" });
            ListCombustible.Add(new Valores { valor = 49, nombre = "MAGNA GASOLINE" });
            ListCombustible.Add(new Valores { valor = 51, nombre = "DIESEL" });

        }



        public int Empresa { get; set; } = 5; //5 para pruebas
        public int NumeroBomba { get; set; } = 1; //1 para pruebas
        public object Combustible { get; set; }
        // Si Grado=0  se debe mandar la cantidad de Económica.
        // Si Grado=(49,50,51,52)  se debe mandar la cantidad de Litros.
        // Grado es el id del combustible
        public object CantidaImporte = new { Cantidad = 0, Grado = 0 };
        public object UnidadMedida { get; set; } = new { Monto = 1, Litros = 0 };
        //public string IPServidorControlGas { get; set; } = "";
        //siempre debe de ser  9770 solo que el proveedor "ControlGas" lo cambie
        public string PuertoServidorControlGas { get; } = "9770";
        public int TiempoEspera = 10;
        // ej: getInfo|[Bomba]|<Empresa>
        // public object Parametros = new { getNumB = "getNumB", GasolinaMagna = 49, GasolinaDiesel = 51 };
        public string getNumB(int Empresa)
        {

            return "getNumB|" + Empresa;
        }
        public string getInfo(int Empresa, int Bomba)
        {
            return "getInfo|" + Bomba + "|" + Empresa;
        }
        public string getInfoQR(int Empresa, int Bomba)
        {
            return "getInfoQR|" + Bomba + "|" + Empresa;
        }
        public string getStatus(int Empresa, int Bomba)
        {
            return "getStatus|" + Bomba + "|" + Empresa;
        }
        public string getGrado(int Empresa, int Bomba)
        {
            return "getStatus|" + Bomba + "|" + Empresa;
        }
        //combustible en grado
        //preset es para asignar el despachado a una bomba
        public string preset(int Empresa, int Bomba, int Combustible, int Cantidad, int UMedida = 0)
        {
            return "preset|" + Bomba + "|" + Combustible + "|" + Cantidad + "|" + Empresa + "|" + UMedida;
        }
        //parar el despachado
        public string stop(int Empresa, int Bomba)
        {
            return "stop|" + Bomba + "|" + Empresa;
        }
        public string Conexion(string IPServidorControlGas,string Parametro)
        {
            try
            {
                string returnData = "";
                int timeout = TiempoEspera;
                // int.TryParse(TiempoEspera, out timeout);
                timeout = timeout * 1000;
                if (!string.IsNullOrEmpty(IPServidorControlGas) && timeout > 0)
                {
                    //String str = Console.ReadLine();
                    TcpClient mahdi = new TcpClient(); // define new tcp clinet
                    ///////////////////////////////////////////////

                    mahdi.Connect(IPServidorControlGas.Trim(), 9770); // connecting to server and wating for respone

                    // Use the same ip address and port in server and client **server ip*****
                    //Console.WriteLine("we are connecting now");
                    mahdi.ReceiveTimeout = 5000;
                    System.IO.Stream stm = mahdi.GetStream();
                    mahdi.ReceiveTimeout = timeout;
                    byte[] ba = Encoding.UTF8.GetBytes(Parametro.Trim());
                    stm.Write(ba, 0, ba.Length);
                    stm.Flush();

                    byte[] bytes = new byte[mahdi.ReceiveBufferSize];
                    int bytesRead = stm.Read(bytes, 0, mahdi.ReceiveBufferSize);

                    if (bytesRead == 0)
                        return "Error";
                        //MessageBox.Show("Error");
                    else
                    {
                        byte[] d = new byte[bytesRead];
                        for (int i = 0; i < bytesRead; i++)
                        {
                            d[i] = bytes[i];
                        }
                        returnData = Encoding.UTF8.GetString(d);

                        //MessageBox.Show(returnData);
                    }
                    mahdi.Close();

                }
                return returnData;
            }
            catch (SocketException ex)
            {
                //MessageBox.Show("Error Socket..." + ex.Message + "\n" + ex.Source);
                return "info|46";

            }
            catch (Exception ex)
            {
                var socketError = ex.InnerException as SocketException;
                //MessageBox.Show("Error..." + ex.Message + "\n" + ex.Source);

                //if (socketError != null)
                //{
                //    if (socketError.SocketErrorCode == SocketError.OperationAborted)
                //    {

                //    }
                //}
                //return "Error Socket..." + ex.Message + "\n" + ex.Source;
                return "info|46";
            }
        }
    }
    public class Despacho
    {
        
        public string nrotrn { get; set; } = "";
        //codigo de gasolinera puede ser numero de estacion
        public int codgas { get; set; } = 1;
        //numero de bomba
        public int nrobom { get; set; } = 0;

        // //premium1  magna 2 diesel 3
        public int codprd { get; set; } = 0;
        public double can { get; set; } = 0;
        public double mto { get; set; } = 0;
        public int codcli { get; set; } = 0;
        public int nroveh { get; set; } = 0;
        public int tar { get; set; } = 0;
        public int odm { get; set; } = 0;
       
       //grado del la gasolina
        public int graprd { get; set; } = 0;
        
        public int nrocho { get; set; } = 0;

        



    }
}
