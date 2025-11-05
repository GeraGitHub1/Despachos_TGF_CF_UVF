namespace PORTAL_TANK_FARM
{
    partial class Step1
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
            this.components = new System.ComponentModel.Container();
            this.labelDriverName = new System.Windows.Forms.Label();
            this.labelUserName = new System.Windows.Forms.Label();
            this.labelDeparment = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.textBoxRFID = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Loader = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelWait = new System.Windows.Forms.Label();
            this.buttonFullDispach = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelDriverName
            // 
            this.labelDriverName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelDriverName.AutoSize = true;
            this.labelDriverName.Font = new System.Drawing.Font("Segoe UI", 51.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDriverName.Location = new System.Drawing.Point(511, 47);
            this.labelDriverName.Name = "labelDriverName";
            this.labelDriverName.Size = new System.Drawing.Size(320, 92);
            this.labelDriverName.TabIndex = 2;
            this.labelDriverName.Text = "Welcome";
            // 
            // labelUserName
            // 
            this.labelUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelUserName.AutoSize = true;
            this.labelUserName.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUserName.Location = new System.Drawing.Point(516, 139);
            this.labelUserName.Name = "labelUserName";
            this.labelUserName.Size = new System.Drawing.Size(123, 65);
            this.labelUserName.TabIndex = 3;
            this.labelUserName.Text = "-----";
            this.labelUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelDeparment
            // 
            this.labelDeparment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelDeparment.AutoSize = true;
            this.labelDeparment.Font = new System.Drawing.Font("Segoe UI Semilight", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDeparment.Location = new System.Drawing.Point(520, 204);
            this.labelDeparment.Name = "labelDeparment";
            this.labelDeparment.Size = new System.Drawing.Size(72, 37);
            this.labelDeparment.TabIndex = 4;
            this.labelDeparment.Text = "-----";
            this.labelDeparment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelEmail
            // 
            this.labelEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Segoe UI Semilight", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.Location = new System.Drawing.Point(520, 241);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(72, 37);
            this.labelEmail.TabIndex = 4;
            this.labelEmail.Text = "-----";
            this.labelEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxRFID
            // 
            this.textBoxRFID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxRFID.Location = new System.Drawing.Point(526, 298);
            this.textBoxRFID.Name = "textBoxRFID";
            this.textBoxRFID.PasswordChar = '*';
            this.textBoxRFID.Size = new System.Drawing.Size(260, 31);
            this.textBoxRFID.TabIndex = 0;
            this.textBoxRFID.EnabledChanged += new System.EventHandler(this.textBoxRFID_EnabledChanged);
            this.textBoxRFID.TextChanged += new System.EventHandler(this.textBoxRFID_TextChanged);
            this.textBoxRFID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxRFID_KeyPress);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Loader
            // 
            this.Loader.Image = global::PORTAL_TANK_FARM.Properties.Resources.loader3;
            this.Loader.Location = new System.Drawing.Point(1041, 204);
            this.Loader.Name = "Loader";
            this.Loader.Size = new System.Drawing.Size(217, 190);
            this.Loader.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Loader.TabIndex = 6;
            this.Loader.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PORTAL_TANK_FARM.Properties.Resources.rfid34;
            this.pictureBox1.Location = new System.Drawing.Point(44, 47);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(325, 331);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // labelWait
            // 
            this.labelWait.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelWait.AutoSize = true;
            this.labelWait.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWait.Location = new System.Drawing.Point(1074, 391);
            this.labelWait.Name = "labelWait";
            this.labelWait.Size = new System.Drawing.Size(181, 40);
            this.labelWait.TabIndex = 7;
            this.labelWait.Text = "Please Wait...";
            // 
            // buttonFullDispach
            // 
            this.buttonFullDispach.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonFullDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonFullDispach.ForeColor = System.Drawing.Color.White;
            this.buttonFullDispach.Location = new System.Drawing.Point(485, 342);
            this.buttonFullDispach.Name = "buttonFullDispach";
            this.buttonFullDispach.Size = new System.Drawing.Size(402, 68);
            this.buttonFullDispach.TabIndex = 24;
            this.buttonFullDispach.Text = "SCAN YOUR BADGE";
            this.buttonFullDispach.UseVisualStyleBackColor = false;
            this.buttonFullDispach.Click += new System.EventHandler(this.buttonFullDispach_Click);
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 500;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // Step1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.buttonFullDispach);
            this.Controls.Add(this.labelWait);
            this.Controls.Add(this.Loader);
            this.Controls.Add(this.textBoxRFID);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.labelDeparment);
            this.Controls.Add(this.labelUserName);
            this.Controls.Add(this.labelDriverName);
            this.Name = "Step1";
            this.Size = new System.Drawing.Size(1258, 431);
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelDriverName;
        private System.Windows.Forms.Label labelUserName;
        private System.Windows.Forms.Label labelDeparment;
        private System.Windows.Forms.Label labelEmail;
        public System.Windows.Forms.TextBox textBoxRFID;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox Loader;
        private System.Windows.Forms.Label labelWait;
        private System.Windows.Forms.Button buttonFullDispach;
        private System.Windows.Forms.Timer timer2;
    }
}
