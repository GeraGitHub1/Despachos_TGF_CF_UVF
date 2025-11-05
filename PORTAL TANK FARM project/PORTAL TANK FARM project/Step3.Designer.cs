namespace PORTAL_TANK_FARM
{
    partial class Step3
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
            this.textBoxOdometer = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.labelIndicacion = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labelWait = new System.Windows.Forms.Label();
            this.Loader = new System.Windows.Forms.PictureBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonEnterDispach = new System.Windows.Forms.Button();
            this.buttonOK2 = new System.Windows.Forms.Button();
            this.textBoxOdometer2 = new System.Windows.Forms.TextBox();
            this.buttonCancelDispach = new System.Windows.Forms.Button();
            this.labelError = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxOdometer
            // 
            this.textBoxOdometer.BackColor = System.Drawing.Color.White;
            this.textBoxOdometer.Font = new System.Drawing.Font("DS-Digital", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxOdometer.ForeColor = System.Drawing.Color.Black;
            this.textBoxOdometer.Location = new System.Drawing.Point(426, 68);
            this.textBoxOdometer.MaxLength = 7;
            this.textBoxOdometer.Name = "textBoxOdometer";
            this.textBoxOdometer.ReadOnly = true;
            this.textBoxOdometer.Size = new System.Drawing.Size(465, 71);
            this.textBoxOdometer.TabIndex = 7;
            this.textBoxOdometer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBoxOdometer.Click += new System.EventHandler(this.textBoxOdometer_Click);
            this.textBoxOdometer.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxOdometer_KeyPress);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PORTAL_TANK_FARM.Properties.Resources.ODOMETRO;
            this.pictureBox1.Location = new System.Drawing.Point(55, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(325, 331);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Light", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(417, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(412, 50);
            this.label2.TabIndex = 19;
            this.label2.Text = "Enter Odometer Reading";
            // 
            // labelIndicacion
            // 
            this.labelIndicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelIndicacion.AutoSize = true;
            this.labelIndicacion.Font = new System.Drawing.Font("Segoe UI Light", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIndicacion.Location = new System.Drawing.Point(15, 350);
            this.labelIndicacion.Name = "labelIndicacion";
            this.labelIndicacion.Size = new System.Drawing.Size(282, 41);
            this.labelIndicacion.TabIndex = 20;
            this.labelIndicacion.Text = "Last registered value ";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // labelWait
            // 
            this.labelWait.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelWait.AutoSize = true;
            this.labelWait.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWait.Location = new System.Drawing.Point(1071, 388);
            this.labelWait.Name = "labelWait";
            this.labelWait.Size = new System.Drawing.Size(182, 40);
            this.labelWait.TabIndex = 22;
            this.labelWait.Text = "Please Wait...";
            // 
            // Loader
            // 
            this.Loader.Image = global::PORTAL_TANK_FARM.Properties.Resources.loader3;
            this.Loader.Location = new System.Drawing.Point(1038, 201);
            this.Loader.Name = "Loader";
            this.Loader.Size = new System.Drawing.Size(217, 190);
            this.Loader.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Loader.TabIndex = 21;
            this.Loader.TabStop = false;
            // 
            // buttonOK
            // 
            this.buttonOK.BackColor = System.Drawing.Color.Transparent;
            this.buttonOK.Enabled = false;
            this.buttonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOK.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonOK.ForeColor = System.Drawing.Color.Transparent;
            this.buttonOK.Image = global::PORTAL_TANK_FARM.Properties.Resources.cancel;
            this.buttonOK.Location = new System.Drawing.Point(906, 70);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(70, 69);
            this.buttonOK.TabIndex = 24;
            this.buttonOK.UseVisualStyleBackColor = false;
            // 
            // buttonEnterDispach
            // 
            this.buttonEnterDispach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(209)))), ((int)(((byte)(172)))));
            this.buttonEnterDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonEnterDispach.ForeColor = System.Drawing.Color.White;
            this.buttonEnterDispach.Location = new System.Drawing.Point(426, 323);
            this.buttonEnterDispach.Name = "buttonEnterDispach";
            this.buttonEnterDispach.Size = new System.Drawing.Size(192, 68);
            this.buttonEnterDispach.TabIndex = 25;
            this.buttonEnterDispach.Text = "CONFIRM";
            this.buttonEnterDispach.UseVisualStyleBackColor = false;
            this.buttonEnterDispach.Click += new System.EventHandler(this.buttonEnterDispach_Click);
            // 
            // buttonOK2
            // 
            this.buttonOK2.BackColor = System.Drawing.Color.Transparent;
            this.buttonOK2.Enabled = false;
            this.buttonOK2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOK2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonOK2.ForeColor = System.Drawing.Color.Transparent;
            this.buttonOK2.Image = global::PORTAL_TANK_FARM.Properties.Resources.cancel;
            this.buttonOK2.Location = new System.Drawing.Point(906, 177);
            this.buttonOK2.Name = "buttonOK2";
            this.buttonOK2.Size = new System.Drawing.Size(70, 69);
            this.buttonOK2.TabIndex = 26;
            this.buttonOK2.UseVisualStyleBackColor = false;
            // 
            // textBoxOdometer2
            // 
            this.textBoxOdometer2.BackColor = System.Drawing.Color.White;
            this.textBoxOdometer2.Font = new System.Drawing.Font("DS-Digital", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxOdometer2.ForeColor = System.Drawing.Color.Black;
            this.textBoxOdometer2.Location = new System.Drawing.Point(426, 177);
            this.textBoxOdometer2.MaxLength = 7;
            this.textBoxOdometer2.Name = "textBoxOdometer2";
            this.textBoxOdometer2.ReadOnly = true;
            this.textBoxOdometer2.Size = new System.Drawing.Size(465, 71);
            this.textBoxOdometer2.TabIndex = 27;
            this.textBoxOdometer2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBoxOdometer2.Click += new System.EventHandler(this.textBoxOdometer2_Click);
            this.textBoxOdometer2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxOdometer2_KeyPress);
            // 
            // buttonCancelDispach
            // 
            this.buttonCancelDispach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(56)))), ((int)(((byte)(88)))));
            this.buttonCancelDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancelDispach.ForeColor = System.Drawing.Color.White;
            this.buttonCancelDispach.Location = new System.Drawing.Point(699, 323);
            this.buttonCancelDispach.Name = "buttonCancelDispach";
            this.buttonCancelDispach.Size = new System.Drawing.Size(192, 68);
            this.buttonCancelDispach.TabIndex = 28;
            this.buttonCancelDispach.Text = "CANCEL";
            this.buttonCancelDispach.UseVisualStyleBackColor = false;
            this.buttonCancelDispach.Click += new System.EventHandler(this.buttonCancelDispach_Click);
            // 
            // labelError
            // 
            this.labelError.AutoSize = true;
            this.labelError.BackColor = System.Drawing.Color.Transparent;
            this.labelError.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelError.ForeColor = System.Drawing.Color.Red;
            this.labelError.Location = new System.Drawing.Point(422, 268);
            this.labelError.Name = "labelError";
            this.labelError.Size = new System.Drawing.Size(456, 21);
            this.labelError.TabIndex = 35;
            this.labelError.Text = "Error: Some fields are incorrect, please enter correct values";
            this.labelError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelError.Visible = false;
            // 
            // Step3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.labelError);
            this.Controls.Add(this.buttonCancelDispach);
            this.Controls.Add(this.textBoxOdometer2);
            this.Controls.Add(this.buttonOK2);
            this.Controls.Add(this.buttonEnterDispach);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.labelWait);
            this.Controls.Add(this.Loader);
            this.Controls.Add(this.labelIndicacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxOdometer);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Step3";
            this.Size = new System.Drawing.Size(1258, 431);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox textBoxOdometer;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelIndicacion;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labelWait;
        private System.Windows.Forms.PictureBox Loader;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonEnterDispach;
        private System.Windows.Forms.Button buttonOK2;
        public System.Windows.Forms.TextBox textBoxOdometer2;
        private System.Windows.Forms.Button buttonCancelDispach;
        private System.Windows.Forms.Label labelError;
    }
}
