namespace PORTAL_TANK_FARM
{
    partial class Step6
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelCantidadDespachar = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelLecturaLitros = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerLecturaLitros = new System.Windows.Forms.Timer(this.components);
            this.buttonCancelDispach = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelWait = new System.Windows.Forms.Label();
            this.Loader = new System.Windows.Forms.PictureBox();
            this.timerFinal = new System.Windows.Forms.Timer(this.components);
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Segoe UI Light", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(671, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 65);
            this.label2.TabIndex = 24;
            this.label2.Text = "Lts.";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Light", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(235, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(342, 50);
            this.label1.TabIndex = 23;
            this.label1.Text = "Quantity To Dispatch";
            // 
            // labelCantidadDespachar
            // 
            this.labelCantidadDespachar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelCantidadDespachar.AutoSize = true;
            this.labelCantidadDespachar.BackColor = System.Drawing.Color.White;
            this.labelCantidadDespachar.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.labelCantidadDespachar.Font = new System.Drawing.Font("DS-Digital", 99.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCantidadDespachar.Location = new System.Drawing.Point(188, 89);
            this.labelCantidadDespachar.Name = "labelCantidadDespachar";
            this.labelCantidadDespachar.Size = new System.Drawing.Size(440, 132);
            this.labelCantidadDespachar.TabIndex = 25;
            this.labelCantidadDespachar.Text = "-------";
            this.labelCantidadDespachar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Light", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(248, 240);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(329, 48);
            this.label4.TabIndex = 23;
            this.label4.Text = "Progress To Dispatch";
            // 
            // labelLecturaLitros
            // 
            this.labelLecturaLitros.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelLecturaLitros.AutoSize = true;
            this.labelLecturaLitros.BackColor = System.Drawing.Color.White;
            this.labelLecturaLitros.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.labelLecturaLitros.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLecturaLitros.Location = new System.Drawing.Point(1139, 391);
            this.labelLecturaLitros.Name = "labelLecturaLitros";
            this.labelLecturaLitros.Size = new System.Drawing.Size(90, 25);
            this.labelLecturaLitros.TabIndex = 25;
            this.labelLecturaLitros.Text = "9999.99";
            this.labelLecturaLitros.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.labelLecturaLitros.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerLecturaLitros
            // 
            this.timerLecturaLitros.Interval = 3000;
            this.timerLecturaLitros.Tick += new System.EventHandler(this.timerLecturaLitros_Tick);
            // 
            // buttonCancelDispach
            // 
            this.buttonCancelDispach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(56)))), ((int)(((byte)(88)))));
            this.buttonCancelDispach.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancelDispach.ForeColor = System.Drawing.Color.White;
            this.buttonCancelDispach.Location = new System.Drawing.Point(776, 139);
            this.buttonCancelDispach.Name = "buttonCancelDispach";
            this.buttonCancelDispach.Size = new System.Drawing.Size(192, 68);
            this.buttonCancelDispach.TabIndex = 28;
            this.buttonCancelDispach.Text = "CANCEL";
            this.buttonCancelDispach.UseVisualStyleBackColor = false;
            this.buttonCancelDispach.Visible = false;
            this.buttonCancelDispach.Click += new System.EventHandler(this.buttonCancelDispach_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PORTAL_TANK_FARM.Properties.Resources.gas_station;
            this.pictureBox1.Location = new System.Drawing.Point(18, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(164, 145);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // labelWait
            // 
            this.labelWait.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelWait.AutoSize = true;
            this.labelWait.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWait.Location = new System.Drawing.Point(1031, 263);
            this.labelWait.Name = "labelWait";
            this.labelWait.Size = new System.Drawing.Size(181, 40);
            this.labelWait.TabIndex = 30;
            this.labelWait.Text = "Please Wait...";
            // 
            // Loader
            // 
            this.Loader.Image = global::PORTAL_TANK_FARM.Properties.Resources.loader3;
            this.Loader.Location = new System.Drawing.Point(996, 70);
            this.Loader.Name = "Loader";
            this.Loader.Size = new System.Drawing.Size(217, 190);
            this.Loader.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Loader.TabIndex = 29;
            this.Loader.TabStop = false;
            // 
            // timerFinal
            // 
            this.timerFinal.Interval = 1000;
            this.timerFinal.Tick += new System.EventHandler(this.timerFinal_Tick);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(244, 306);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(540, 60);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar1.TabIndex = 31;
            this.progressBar1.UseWaitCursor = true;
            // 
            // Step6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.labelWait);
            this.Controls.Add(this.Loader);
            this.Controls.Add(this.buttonCancelDispach);
            this.Controls.Add(this.labelLecturaLitros);
            this.Controls.Add(this.labelCantidadDespachar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Step6";
            this.Size = new System.Drawing.Size(1258, 431);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Loader)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelCantidadDespachar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelLecturaLitros;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timerLecturaLitros;
        private System.Windows.Forms.Button buttonCancelDispach;
        private System.Windows.Forms.Label labelWait;
        private System.Windows.Forms.PictureBox Loader;
        private System.Windows.Forms.Timer timerFinal;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}
