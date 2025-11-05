namespace PORTAL_TANK_FARM
{
    partial class Step4
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSelectFuel = new System.Windows.Forms.Panel();
            this.buttonPremium = new System.Windows.Forms.Button();
            this.buttonDiesel = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelSelectFuel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSelectFuel
            // 
            this.panelSelectFuel.Controls.Add(this.buttonPremium);
            this.panelSelectFuel.Controls.Add(this.buttonDiesel);
            this.panelSelectFuel.Controls.Add(this.label3);
            this.panelSelectFuel.Location = new System.Drawing.Point(273, 27);
            this.panelSelectFuel.Name = "panelSelectFuel";
            this.panelSelectFuel.Size = new System.Drawing.Size(929, 376);
            this.panelSelectFuel.TabIndex = 16;
            // 
            // buttonPremium
            // 
            this.buttonPremium.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(56)))), ((int)(((byte)(88)))));
            this.buttonPremium.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPremium.ForeColor = System.Drawing.Color.White;
            this.buttonPremium.Location = new System.Drawing.Point(97, 159);
            this.buttonPremium.Name = "buttonPremium";
            this.buttonPremium.Size = new System.Drawing.Size(283, 76);
            this.buttonPremium.TabIndex = 16;
            this.buttonPremium.Text = "GASOLINE";
            this.buttonPremium.UseVisualStyleBackColor = false;
            this.buttonPremium.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonDiesel
            // 
            this.buttonDiesel.BackColor = System.Drawing.Color.Black;
            this.buttonDiesel.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDiesel.ForeColor = System.Drawing.Color.White;
            this.buttonDiesel.Location = new System.Drawing.Point(533, 159);
            this.buttonDiesel.Name = "buttonDiesel";
            this.buttonDiesel.Size = new System.Drawing.Size(283, 76);
            this.buttonDiesel.TabIndex = 17;
            this.buttonDiesel.Text = "DIESEL";
            this.buttonDiesel.UseVisualStyleBackColor = false;
            this.buttonDiesel.Click += new System.EventHandler(this.buttonDiesel_Click);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Light", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(314, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(280, 50);
            this.label3.TabIndex = 12;
            this.label3.Text = "Select  Fuel Type";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PORTAL_TANK_FARM.Properties.Resources.gas_station;
            this.pictureBox1.Location = new System.Drawing.Point(48, 96);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(195, 182);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // Step4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelSelectFuel);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Step4";
            this.Size = new System.Drawing.Size(1258, 431);
            this.panelSelectFuel.ResumeLayout(false);
            this.panelSelectFuel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelSelectFuel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonPremium;
        private System.Windows.Forms.Button buttonDiesel;
    }
}
