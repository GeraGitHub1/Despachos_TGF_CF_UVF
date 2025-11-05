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

namespace PORTAL_TANK_FARM
{
    public partial class Step4 : UserControl
    {
        public Combustible FuelType;
        public string ValidateFuel = "";
        public Step4()
        {
            InitializeComponent();
            //if (ConfigurationManager.AppSettings.Get("CodCombustible") == "ALL")
            //{
            //    buttonPremium.Visible = true;
            //    buttonDiesel.Visible = true;
            //}
            //if (ConfigurationManager.AppSettings.Get("CodCombustible") == "GASOLINE")
            //{
            //    buttonPremium.Visible = true;
            //    buttonDiesel.Visible = false;
            //}
            //if (ConfigurationManager.AppSettings.Get("CodCombustible") == "DIESEL")
            //{
            //    buttonPremium.Visible = false;
            //    buttonDiesel.Visible = true;
            //}



        }
        public delegate void pasar(string TypeFuel);
        public event pasar pasado;

        public void MostrarBotones()
        {
            if (ValidateFuel == "GASOLINE")
            {
                buttonPremium.Visible = true;
                buttonDiesel.Visible = false;
            }
            if (ValidateFuel == "DIESEL")
            {
                buttonPremium.Visible = false;
                buttonDiesel.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //panelSelectFuel.Visible = false;
            //FuelType = new Combustible();
            string FuelType;
            FuelType = "GASOLINE";
            pasado(FuelType);
        }

        private void buttonDiesel_Click(object sender, EventArgs e)
        {
            //panelSelectFuel.Visible = false;
            string FuelType;
            FuelType = "DIESEL";
            pasado(FuelType);

            //this.Dispose();
        }
    }
}
