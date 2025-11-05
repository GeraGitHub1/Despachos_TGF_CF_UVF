namespace PORTAL_TANK_FARM
{
    partial class Step5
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonCancelDispach = new System.Windows.Forms.Button();
            this.buttonFullDispach = new System.Windows.Forms.Button();
            this.buttonEnterDispach = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxFuelLitersDispach = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PORTAL_TANK_FARM.Properties.Resources.gas_station;
            this.pictureBox1.Location = new System.Drawing.Point(50, 80);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(195, 182);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::PORTAL_TANK_FARM.Properties.Resources.cuadroCantidadDespachar;
            this.pictureBox2.Location = new System.Drawing.Point(398, 76);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(493, 323);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 19;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Light", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(402, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(359, 50);
            this.label1.TabIndex = 18;
            this.label1.Text = "Enter Amount To Ship";
            // 
            // buttonCancelDispach
            // 
            this.buttonCancelDispach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(56)))), ((int)(((byte)(88)))));
            this.buttonCancelDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancelDispach.ForeColor = System.Drawing.Color.White;
            this.buttonCancelDispach.Location = new System.Drawing.Point(645, 223);
            this.buttonCancelDispach.Name = "buttonCancelDispach";
            this.buttonCancelDispach.Size = new System.Drawing.Size(192, 68);
            this.buttonCancelDispach.TabIndex = 22;
            this.buttonCancelDispach.Text = "CANCEL";
            this.buttonCancelDispach.UseVisualStyleBackColor = false;
            this.buttonCancelDispach.Click += new System.EventHandler(this.buttonCancelDispach_Click);
            // 
            // buttonFullDispach
            // 
            this.buttonFullDispach.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonFullDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonFullDispach.ForeColor = System.Drawing.Color.White;
            this.buttonFullDispach.Location = new System.Drawing.Point(435, 297);
            this.buttonFullDispach.Name = "buttonFullDispach";
            this.buttonFullDispach.Size = new System.Drawing.Size(402, 68);
            this.buttonFullDispach.TabIndex = 23;
            this.buttonFullDispach.Text = "FULL";
            this.buttonFullDispach.UseVisualStyleBackColor = false;
            this.buttonFullDispach.Click += new System.EventHandler(this.buttonFullDispach_Click);
            // 
            // buttonEnterDispach
            // 
            this.buttonEnterDispach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(209)))), ((int)(((byte)(172)))));
            this.buttonEnterDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonEnterDispach.ForeColor = System.Drawing.Color.White;
            this.buttonEnterDispach.Location = new System.Drawing.Point(435, 223);
            this.buttonEnterDispach.Name = "buttonEnterDispach";
            this.buttonEnterDispach.Size = new System.Drawing.Size(192, 68);
            this.buttonEnterDispach.TabIndex = 24;
            this.buttonEnterDispach.Text = "ENTER";
            this.buttonEnterDispach.UseVisualStyleBackColor = false;
            this.buttonEnterDispach.Click += new System.EventHandler(this.buttonEnterDispach_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Segoe UI Light", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(764, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 65);
            this.label2.TabIndex = 21;
            this.label2.Text = "Lts.";
            // 
            // textBoxFuelLitersDispach
            // 
            this.textBoxFuelLitersDispach.BackColor = System.Drawing.Color.White;
            this.textBoxFuelLitersDispach.Font = new System.Drawing.Font("DS-Digital", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFuelLitersDispach.ForeColor = System.Drawing.Color.Black;
            this.textBoxFuelLitersDispach.Location = new System.Drawing.Point(426, 115);
            this.textBoxFuelLitersDispach.MaxLength = 4;
            this.textBoxFuelLitersDispach.Name = "textBoxFuelLitersDispach";
            this.textBoxFuelLitersDispach.ReadOnly = true;
            this.textBoxFuelLitersDispach.Size = new System.Drawing.Size(332, 71);
            this.textBoxFuelLitersDispach.TabIndex = 20;
            this.textBoxFuelLitersDispach.Text = "0";
            this.textBoxFuelLitersDispach.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBoxFuelLitersDispach.Click += new System.EventHandler(this.textBoxFuelLitersDispach_Click);
            // 
            // Step5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonCancelDispach);
            this.Controls.Add(this.buttonFullDispach);
            this.Controls.Add(this.buttonEnterDispach);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxFuelLitersDispach);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Step5";
            this.Size = new System.Drawing.Size(1258, 431);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCancelDispach;
        private System.Windows.Forms.Button buttonFullDispach;
        private System.Windows.Forms.Button buttonEnterDispach;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox textBoxFuelLitersDispach;
    }
}
