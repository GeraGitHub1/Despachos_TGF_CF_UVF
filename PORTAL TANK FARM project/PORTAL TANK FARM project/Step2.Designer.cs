namespace PORTAL_TANK_FARM
{
    partial class Step2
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
            this.textBoxBarCode = new System.Windows.Forms.TextBox();
            this.labelPlacas = new System.Windows.Forms.Label();
            this.labelCarName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelWait = new System.Windows.Forms.Label();
            this.Loader = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.buttonCancelDispach = new System.Windows.Forms.Button();
            this.labelBandProduction = new System.Windows.Forms.Label();
            this.buttonFullDispach = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxBarCode
            // 
            this.textBoxBarCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBarCode.Location = new System.Drawing.Point(72, 305);
            this.textBoxBarCode.Name = "textBoxBarCode";
            this.textBoxBarCode.Size = new System.Drawing.Size(173, 31);
            this.textBoxBarCode.TabIndex = 11;
            this.textBoxBarCode.EnabledChanged += new System.EventHandler(this.textBoxBarCode_EnabledChanged);
            this.textBoxBarCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxBarCode_KeyPress);
            // 
            // labelPlacas
            // 
            this.labelPlacas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelPlacas.AutoSize = true;
            this.labelPlacas.Font = new System.Drawing.Font("Segoe UI Semilight", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlacas.Location = new System.Drawing.Point(465, 199);
            this.labelPlacas.Name = "labelPlacas";
            this.labelPlacas.Size = new System.Drawing.Size(50, 37);
            this.labelPlacas.TabIndex = 10;
            this.labelPlacas.Text = "---";
            this.labelPlacas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelCarName
            // 
            this.labelCarName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelCarName.AutoSize = true;
            this.labelCarName.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCarName.Location = new System.Drawing.Point(461, 113);
            this.labelCarName.Name = "labelCarName";
            this.labelCarName.Size = new System.Drawing.Size(85, 65);
            this.labelCarName.TabIndex = 8;
            this.labelCarName.Text = "---";
            this.labelCarName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PORTAL_TANK_FARM.Properties.Resources.barcode_scan2;
            this.pictureBox1.Location = new System.Drawing.Point(72, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // labelWait
            // 
            this.labelWait.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelWait.AutoSize = true;
            this.labelWait.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWait.Location = new System.Drawing.Point(1071, 386);
            this.labelWait.Name = "labelWait";
            this.labelWait.Size = new System.Drawing.Size(181, 40);
            this.labelWait.TabIndex = 13;
            this.labelWait.Text = "Please Wait...";
            // 
            // Loader
            // 
            this.Loader.Image = global::PORTAL_TANK_FARM.Properties.Resources.loader3;
            this.Loader.Location = new System.Drawing.Point(1038, 199);
            this.Loader.Name = "Loader";
            this.Loader.Size = new System.Drawing.Size(217, 190);
            this.Loader.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Loader.TabIndex = 12;
            this.Loader.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Light", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(451, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(377, 50);
            this.label1.TabIndex = 19;
            this.label1.Text = "Enter Barcode Number";
            // 
            // buttonCancelDispach
            // 
            this.buttonCancelDispach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(56)))), ((int)(((byte)(88)))));
            this.buttonCancelDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancelDispach.ForeColor = System.Drawing.Color.White;
            this.buttonCancelDispach.Location = new System.Drawing.Point(693, 320);
            this.buttonCancelDispach.Name = "buttonCancelDispach";
            this.buttonCancelDispach.Size = new System.Drawing.Size(192, 68);
            this.buttonCancelDispach.TabIndex = 23;
            this.buttonCancelDispach.Text = "CANCEL";
            this.buttonCancelDispach.UseVisualStyleBackColor = false;
            this.buttonCancelDispach.Click += new System.EventHandler(this.buttonCancelDispach_Click);
            // 
            // labelBandProduction
            // 
            this.labelBandProduction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelBandProduction.AutoSize = true;
            this.labelBandProduction.Font = new System.Drawing.Font("Segoe UI Semilight", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBandProduction.Location = new System.Drawing.Point(45, 386);
            this.labelBandProduction.Name = "labelBandProduction";
            this.labelBandProduction.Size = new System.Drawing.Size(244, 37);
            this.labelBandProduction.TabIndex = 24;
            this.labelBandProduction.Text = "Vehicle - Production";
            this.labelBandProduction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelBandProduction.Visible = false;
            // 
            // buttonFullDispach
            // 
            this.buttonFullDispach.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonFullDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonFullDispach.ForeColor = System.Drawing.Color.White;
            this.buttonFullDispach.Location = new System.Drawing.Point(460, 321);
            this.buttonFullDispach.Name = "buttonFullDispach";
            this.buttonFullDispach.Size = new System.Drawing.Size(227, 68);
            this.buttonFullDispach.TabIndex = 25;
            this.buttonFullDispach.Text = "SCAN ";
            this.buttonFullDispach.UseVisualStyleBackColor = false;
            this.buttonFullDispach.Click += new System.EventHandler(this.buttonFullDispach_Click);
            // 
            // Step2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.buttonFullDispach);
            this.Controls.Add(this.labelBandProduction);
            this.Controls.Add(this.buttonCancelDispach);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelWait);
            this.Controls.Add(this.Loader);
            this.Controls.Add(this.textBoxBarCode);
            this.Controls.Add(this.labelPlacas);
            this.Controls.Add(this.labelCarName);
            this.Name = "Step2";
            this.Size = new System.Drawing.Size(1258, 431);
            this.Load += new System.EventHandler(this.Step2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox textBoxBarCode;
        private System.Windows.Forms.Label labelPlacas;
        private System.Windows.Forms.Label labelCarName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelWait;
        private System.Windows.Forms.PictureBox Loader;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCancelDispach;
        private System.Windows.Forms.Label labelBandProduction;
        private System.Windows.Forms.Button buttonFullDispach;
    }
}
