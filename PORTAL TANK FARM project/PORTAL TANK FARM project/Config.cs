using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PORTAL_TANK_FARM
{
    public partial class Config : Form
    {
        
        public Config()
        {
            InitializeComponent();
            


            textBoxIPServer.Text = ConfigurationManager.AppSettings.Get("IPServidor");
            textBoxNumBomba.Text = ConfigurationManager.AppSettings.Get("NumeroBomba");
            textBoxServerWS.Text = ConfigurationManager.AppSettings.Get("URLWS");
            textBoxAdmin.Text = ConfigurationManager.AppSettings.Get("User");
            textBoxPass.Text = ConfigurationManager.AppSettings.Get("Pass");
            var CodCombustible = ConfigurationManager.AppSettings.Get("CodCombustible");
            var CodStation = ConfigurationManager.AppSettings.Get("Estacion");
            var ValidationDepartment = ConfigurationManager.AppSettings.Get("ValidacionButtonCancel");
            var windowMAx1 = ConfigurationManager.AppSettings.Get("WindowMax");
            var ValidacionControlGas = ConfigurationManager.AppSettings.Get("ValidacionControlGas");
            textBoxCompanyNum.Text =ConfigurationManager.AppSettings.Get("NumeroEmpresa");
            //textBoxHorario.Text = DateTime.Now.ToString();
            textBoxHorario.Text =ConfigurationManager.AppSettings.Get("ReiniciarA");

            

            //COMBO COMBUSTIBLE
            var dataSource = new List<ListData>();
            dataSource.Add(new ListData() { Name = "ALL", Value = "ALL" });
            dataSource.Add(new ListData() { Name = "GASOLINE", Value = "GASOLINE" });
            dataSource.Add(new ListData() { Name = "DIESEL", Value = "DIESEL" });

            //Setup data binding
            comboCodFuel.DataSource = dataSource;
            comboCodFuel.DisplayMember = "Name";
            comboCodFuel.ValueMember = "Value";

            // make it readonly
            comboCodFuel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCodFuel.SelectedValue = CodCombustible;

            //COMBO STACIONES
            var dataSource2 = new List<ListData>();
            dataSource2.Add(new ListData() { Name = "TGF", Value = "TGF" });
            dataSource2.Add(new ListData() { Name = "TANK FARM", Value = "TANK FARM" });
            dataSource2.Add(new ListData() { Name = "LOCALHOST", Value = "LOCALHOST" });

            //COMBO VALIDACION DEPARTAMENTO
            var dataSource3 = new List<ListData>();
            dataSource3.Add(new ListData() { Name = "YES", Value = "YES" });
            dataSource3.Add(new ListData() { Name = "NO", Value = "NO" });

            //COMBO VALIDACION WINDOW MAX
            var dataSource4 = new List<ListData>();
            dataSource4.Add(new ListData() { Name = "YES", Value = "YES" });
            dataSource4.Add(new ListData() { Name = "NO", Value = "NO" });

            //COMBO VALIDACION CON CONTROL GAS
            var dataSource5 = new List<ListData>();
            dataSource5.Add(new ListData() { Name = "YES", Value = "YES" });
            dataSource5.Add(new ListData() { Name = "NO", Value = "NO" });



            //Setup data window maximezed
            comboBoxWindowMax.DataSource = dataSource4;
            comboBoxWindowMax.DisplayMember = "Name";
            comboBoxWindowMax.ValueMember = "Value";
            comboBoxWindowMax.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxWindowMax.SelectedValue = windowMAx1;

            //Setup data DEPARTAMENTP
            comboBoxValidationDepartment.DataSource = dataSource3;
            comboBoxValidationDepartment.DisplayMember = "Name";
            comboBoxValidationDepartment.ValueMember = "Value";
            comboBoxValidationDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxValidationDepartment.SelectedValue = ValidationDepartment;


            //Setup data  validacion control gas
            comboBoxValidacionControlGas.DataSource = dataSource5;
            comboBoxValidacionControlGas.DisplayMember = "Name";
            comboBoxValidacionControlGas.ValueMember = "Value";
            comboBoxValidacionControlGas.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxValidacionControlGas.SelectedValue = ValidacionControlGas;



            // make it readonly
            comboNumStation.DataSource = dataSource2;
            comboNumStation.DisplayMember = "Name";
            comboNumStation.ValueMember = "Value";
            comboNumStation.DropDownStyle = ComboBoxStyle.DropDownList;
            comboNumStation.SelectedValue = CodStation;



            if (comboNumStation.SelectedValue.ToString() == "TGF")
            {
                textBoxIPServer.Text = "10.70.100.137";
                textBoxNumBomba.Text = "1";
                textBoxServerWS.Text = ConfigurationManager.AppSettings.Get("URLWS");
                comboCodFuel.SelectedValue = "ALL";
            }
            else
            {
                if (comboNumStation.SelectedValue.ToString() == "LOCALHOST")
                {
                    textBoxIPServer.Text = "127.0.0.1";
                    textBoxNumBomba.Text = "1";
                    textBoxServerWS.Text = "http://localhost:85/home/";
                    comboCodFuel.SelectedValue = "ALL";
                }
                else
                {
                    //TANK FARM
                    textBoxIPServer.Text = "10.70.42.23";
                    textBoxNumBomba.Text = "1";
                    textBoxServerWS.Text = ConfigurationManager.AppSettings.Get("URLWS"); ;
                    comboCodFuel.SelectedValue = "DIESEL";
                }
                
            }

            textBoxFechaActual.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to save this data....?", "ALERT TO CLOSE", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {

                AddUpdateAppSettings("IPServidor", textBoxIPServer.Text.Trim());
                AddUpdateAppSettings("NumeroBomba", textBoxNumBomba.Text.Trim());
                AddUpdateAppSettings("URLWS", textBoxServerWS.Text.Trim());
                AddUpdateAppSettings("User", textBoxAdmin.Text.Trim());
                AddUpdateAppSettings("Pass", textBoxPass.Text.Trim());
                AddUpdateAppSettings("CodCombustible", comboCodFuel.SelectedValue.ToString());
                AddUpdateAppSettings("Estacion", comboNumStation.SelectedValue.ToString());
                AddUpdateAppSettings("NumeroEmpresa", textBoxCompanyNum.Text.ToString());
                AddUpdateAppSettings("ReiniciarA", textBoxHorario.Text.ToString());
                AddUpdateAppSettings("ValidacionButtonCancel", comboBoxValidationDepartment.SelectedValue.ToString());
                AddUpdateAppSettings("WindowMax", comboBoxWindowMax.SelectedValue.ToString());
                AddUpdateAppSettings("ValidacionControlGas", comboBoxValidacionControlGas.SelectedValue.ToString());
                
                Application.Restart();
                //this.Close();
            }
            else
            {

            }
            
        }
        public  void AddUpdateAppSettings(string key, string value)
        {
            try
            {
                var configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var settings = configFile.AppSettings.Settings;
                if (settings[key] == null)
                {
                    settings.Add(key, value);
                }
                else
                {
                    settings[key].Value = value;
                }
                configFile.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
            }
            catch (ConfigurationErrorsException)
            {
                Console.WriteLine("Error writing app settings");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to close this app....?","ALERT TO CLOSE",MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {

            }
        }

        private void comboNumStation_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (comboNumStation.SelectedValue.ToString() == "TGF")
            {
                textBoxIPServer.Text = "10.70.100.137";
                textBoxNumBomba.Text = "1";
                textBoxServerWS.Text = ConfigurationManager.AppSettings.Get("URLWS");
                comboCodFuel.SelectedValue = "ALL";
            }
            else
            {
                if (comboNumStation.SelectedValue.ToString() == "LOCALHOST")
                {
                    textBoxIPServer.Text = "127.0.0.1";
                    textBoxNumBomba.Text = "1";
                    textBoxServerWS.Text = "http://localhost:85/home/";
                    comboCodFuel.SelectedValue = "ALL";
                }
                else
                {
                    //TANK FARM
                    textBoxIPServer.Text = "10.70.42.23";
                    textBoxNumBomba.Text = "1";
                    textBoxServerWS.Text = ConfigurationManager.AppSettings.Get("URLWS");
                    comboCodFuel.SelectedValue = "DIESEL";
                }

            }
            ////ConfigurationManager.AppSettings.Get("Estacion");
            //if (comboNumStation.SelectedValue.ToString() == "TGF")
            //{
            //    textBoxIPServer.Text = "10.70.100.137";
            //    textBoxNumBomba.Text = "1";
            //    // 170.34.216.21
            //    textBoxServerWS.Text = "http://170.34.216.21:85/home/";
            //    //textBoxServerWS.Text = "http://10.70.100.137:85/home/";
            //    comboCodFuel.SelectedValue = "ALL"; 
            //}
            //else
            //{
            //    //TANK FARM
            //    textBoxIPServer.Text = "10.70.42.23";
            //    textBoxNumBomba.Text = "1";
            //    textBoxServerWS.Text = "http://170.34.216.21:85/home/";
            //    //textBoxServerWS.Text = "http://10.70.42.23:85/home/";
            //    comboCodFuel.SelectedValue = "DIESEL";
            //}
        }

        private void buttonReiniciar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to restart this app....?", "ALERT TO CLOSE", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                
                Application.Restart();
            }
            else
            {

            }
        }
    }
    public class ListData
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
