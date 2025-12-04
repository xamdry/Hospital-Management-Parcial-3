namespace HospitalManagment
{
    partial class FormReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dateTimePickerFin = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerInicio = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnEstadisticasPacientes = new System.Windows.Forms.Button();
            this.btnEstadisticasCitas = new System.Windows.Forms.Button();
            this.btnReporteFinanciero = new System.Windows.Forms.Button();
            this.btnExportarHoy = new System.Windows.Forms.Button();
            this.btnExportarCitasCSV = new System.Windows.Forms.Button();
            this.richTextBoxReporte = new System.Windows.Forms.RichTextBox();
            this.btnGuardarReporte = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.panelTop.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(900, 70);
            this.panelTop.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(315, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "📊 Reportes y Análisis";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dateTimePickerFin);
            this.groupBox1.Controls.Add(this.dateTimePickerInicio);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBox1.Location = new System.Drawing.Point(20, 90);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(400, 120);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Período del Reporte";
            // 
            // dateTimePickerFin
            // 
            this.dateTimePickerFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerFin.Location = new System.Drawing.Point(120, 75);
            this.dateTimePickerFin.Name = "dateTimePickerFin";
            this.dateTimePickerFin.Size = new System.Drawing.Size(250, 25);
            this.dateTimePickerFin.TabIndex = 3;
            // 
            // dateTimePickerInicio
            // 
            this.dateTimePickerInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerInicio.Location = new System.Drawing.Point(120, 35);
            this.dateTimePickerInicio.Name = "dateTimePickerInicio";
            this.dateTimePickerInicio.Size = new System.Drawing.Size(250, 25);
            this.dateTimePickerInicio.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Fecha Fin:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "Fecha Inicio:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnEstadisticasPacientes);
            this.groupBox2.Controls.Add(this.btnEstadisticasCitas);
            this.groupBox2.Controls.Add(this.btnReporteFinanciero);
            this.groupBox2.Controls.Add(this.btnExportarHoy);
            this.groupBox2.Controls.Add(this.btnExportarCitasCSV);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBox2.Location = new System.Drawing.Point(20, 230);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(400, 280);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opciones de Reporte";
            // 
            // btnEstadisticasPacientes
            // 
            this.btnEstadisticasPacientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnEstadisticasPacientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEstadisticasPacientes.ForeColor = System.Drawing.Color.White;
            this.btnEstadisticasPacientes.Location = new System.Drawing.Point(20, 220);
            this.btnEstadisticasPacientes.Name = "btnEstadisticasPacientes";
            this.btnEstadisticasPacientes.Size = new System.Drawing.Size(350, 40);
            this.btnEstadisticasPacientes.TabIndex = 4;
            this.btnEstadisticasPacientes.Text = "👥 Estadísticas de Pacientes";
            this.btnEstadisticasPacientes.UseVisualStyleBackColor = false;
            this.btnEstadisticasPacientes.Click += new System.EventHandler(this.btnEstadisticasPacientes_Click);
            // 
            // btnEstadisticasCitas
            // 
            this.btnEstadisticasCitas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnEstadisticasCitas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEstadisticasCitas.ForeColor = System.Drawing.Color.White;
            this.btnEstadisticasCitas.Location = new System.Drawing.Point(20, 170);
            this.btnEstadisticasCitas.Name = "btnEstadisticasCitas";
            this.btnEstadisticasCitas.Size = new System.Drawing.Size(350, 40);
            this.btnEstadisticasCitas.TabIndex = 3;
            this.btnEstadisticasCitas.Text = "📊 Estadísticas de Citas";
            this.btnEstadisticasCitas.UseVisualStyleBackColor = false;
            this.btnEstadisticasCitas.Click += new System.EventHandler(this.btnEstadisticasCitas_Click);
            // 
            // btnReporteFinanciero
            // 
            this.btnReporteFinanciero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnReporteFinanciero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporteFinanciero.ForeColor = System.Drawing.Color.White;
            this.btnReporteFinanciero.Location = new System.Drawing.Point(20, 120);
            this.btnReporteFinanciero.Name = "btnReporteFinanciero";
            this.btnReporteFinanciero.Size = new System.Drawing.Size(350, 40);
            this.btnReporteFinanciero.TabIndex = 2;
            this.btnReporteFinanciero.Text = "💰 Reporte Financiero";
            this.btnReporteFinanciero.UseVisualStyleBackColor = false;
            this.btnReporteFinanciero.Click += new System.EventHandler(this.btnReporteFinanciero_Click);
            // 
            // btnExportarHoy
            // 
            this.btnExportarHoy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnExportarHoy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarHoy.ForeColor = System.Drawing.Color.White;
            this.btnExportarHoy.Location = new System.Drawing.Point(20, 70);
            this.btnExportarHoy.Name = "btnExportarHoy";
            this.btnExportarHoy.Size = new System.Drawing.Size(350, 40);
            this.btnExportarHoy.TabIndex = 1;
            this.btnExportarHoy.Text = "📅 Exportar Citas de Hoy";
            this.btnExportarHoy.UseVisualStyleBackColor = false;
            this.btnExportarHoy.Click += new System.EventHandler(this.btnExportarHoy_Click);
            // 
            // btnExportarCitasCSV
            // 
            this.btnExportarCitasCSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnExportarCitasCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarCitasCSV.ForeColor = System.Drawing.Color.White;
            this.btnExportarCitasCSV.Location = new System.Drawing.Point(20, 30);
            this.btnExportarCitasCSV.Name = "btnExportarCitasCSV";
            this.btnExportarCitasCSV.Size = new System.Drawing.Size(350, 40);
            this.btnExportarCitasCSV.TabIndex = 0;
            this.btnExportarCitasCSV.Text = "📄 Exportar Citas a CSV";
            this.btnExportarCitasCSV.UseVisualStyleBackColor = false;
            this.btnExportarCitasCSV.Click += new System.EventHandler(this.btnExportarCitasCSV_Click);
            // 
            // richTextBoxReporte
            // 
            this.richTextBoxReporte.Font = new System.Drawing.Font("Consolas", 10F);
            this.richTextBoxReporte.Location = new System.Drawing.Point(440, 90);
            this.richTextBoxReporte.Name = "richTextBoxReporte";
            this.richTextBoxReporte.Size = new System.Drawing.Size(440, 370);
            this.richTextBoxReporte.TabIndex = 3;
            this.richTextBoxReporte.Text = "";
            // 
            // btnGuardarReporte
            // 
            this.btnGuardarReporte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnGuardarReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarReporte.ForeColor = System.Drawing.Color.White;
            this.btnGuardarReporte.Location = new System.Drawing.Point(440, 470);
            this.btnGuardarReporte.Name = "btnGuardarReporte";
            this.btnGuardarReporte.Size = new System.Drawing.Size(440, 40);
            this.btnGuardarReporte.TabIndex = 4;
            this.btnGuardarReporte.Text = "💾 Guardar Reporte como TXT";
            this.btnGuardarReporte.UseVisualStyleBackColor = false;
            this.btnGuardarReporte.Click += new System.EventHandler(this.btnGuardarReporte_Click);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEstado.Location = new System.Drawing.Point(20, 525);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(50, 19);
            this.lblEstado.TabIndex = 5;
            this.lblEstado.Text = "Listo...";
            this.lblEstado.Visible = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(20, 550);
            this.progressBar1.MarqueeAnimationSpeed = 30;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(860, 23);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar1.TabIndex = 6;
            this.progressBar1.Visible = false;
            // 
            // FormReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.btnGuardarReporte);
            this.Controls.Add(this.richTextBoxReporte);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reportes y Estadísticas";
            this.Load += new System.EventHandler(this.FormReportes_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dateTimePickerFin;
        private System.Windows.Forms.DateTimePicker dateTimePickerInicio;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExportarCitasCSV;
        private System.Windows.Forms.Button btnExportarHoy;
        private System.Windows.Forms.Button btnReporteFinanciero;
        private System.Windows.Forms.Button btnEstadisticasCitas;
        private System.Windows.Forms.Button btnEstadisticasPacientes;
        private System.Windows.Forms.RichTextBox richTextBoxReporte;
        private System.Windows.Forms.Button btnGuardarReporte;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}