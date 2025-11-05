using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PORTAL_TANK_FARM
{
    public partial class VentanaAvisos : Form
    {
        public Color ColorOK = Color.FromArgb(94, 209, 173);
        public Color ColorError = Color.FromArgb(222, 56, 88);
        public Color ColorAlerta = Color.FromArgb(0, 161, 209);
        public Color ColorWarning = Color.FromArgb(234, 206, 33);
        public bool res = false;
        public Configuracion DataConfig;
        public VentanaAvisos(string TipoAlerta = "Alerta", string Titulo = "Alert", string Mensaje = "", string Botones = "", Configuracion localDataConfig = null)
        {

            InitializeComponent();
            buttonOK.Visible = false;
            buttonCancel.Visible = false;
            if (TipoAlerta == "Error")
            {
                panelTitulo.BackColor = ColorError;
                icono.Image = Properties.Resources.cancel2;

            }
            if (TipoAlerta == "Alerta")
            {

                panelTitulo.BackColor = ColorAlerta;

            }
            if (TipoAlerta == "Info")
            {

                panelTitulo.BackColor = ColorAlerta;
                icono.Image = Properties.Resources.information_96px;
            }
            if (TipoAlerta == "Warning")
            {
                panelTitulo.BackColor = ColorWarning;
                icono.Image = Properties.Resources.warning_96px;

            }
            if (TipoAlerta == "WarningNotify")
            {
                panelTitulo.BackColor = ColorWarning;
                icono.Image = Properties.Resources.warning_96px;
                if (localDataConfig != null)
                {
                    DataConfig = localDataConfig;
                    var mensaje = "Please notify system manager." + Environment.NewLine + DataConfig.MANAGER + " " + DataConfig.TELEFONO + Environment.NewLine + DataConfig.CORREO;
                    labelInfoManager.Text = mensaje.ToUpper();

                    //DataConfig.
                }

            }

            char delimitador = ',';
            string[] btns = Botones.Split(delimitador);
            foreach (var item in btns)
            {
                if (item == "OK")
                {
                    buttonOK.Visible = true;
                }
                if (item == "CANCEL")
                {
                    buttonCancel.Visible = true;
                }
            }
            if (Botones == "Warning")
            {
                panelTitulo.BackColor = ColorWarning;
                icono.Image = Properties.Resources.warning_96px;

            }
            labelTitulo.Text = Titulo.ToUpper();
            labelMensaje.Text = Mensaje.ToUpper();
            //labelMensaje2.Text = Mensaje2;
            try
            {
                using (var soundPlayer = new SoundPlayer(Properties.Resources.Windows_Error))
                {
                    soundPlayer.Play(); // can also use soundPlayer.PlaySync()
                }
            }
            catch (Exception)
            {

                throw;
            }

        }



        private void buttonOK_Click(object sender, EventArgs e)
        {
            res = true;
            this.Close();
        }

        private void buttonCancel_Click_1(object sender, EventArgs e)
        {
            res = false;
            this.Close();
        }
    }
}
