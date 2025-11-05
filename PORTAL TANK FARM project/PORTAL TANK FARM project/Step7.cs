using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace PORTAL_TANK_FARM
{
    public partial class Step7 : UserControl
    {
        public delegate void pasar(string dato, string Action, string Comando);
        public event pasar pasado;
        public int cont = 0;
        public Step7()
        {
            InitializeComponent();
            timer1.Enabled = true;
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
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            cont++;
            if (cont == 2)
            {
                //agregar aqui la actualizacion del despachado
                AgregaLog("ENTRO AL TIMER FINAL cont:" + cont.ToString(), "timer1_Tick");
                timer1.Enabled = false;
                pasado("", "ReiniciarAPP", "comando para liberar la bomba");

            }
        }
    }
}
