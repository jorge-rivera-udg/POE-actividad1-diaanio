namespace DiaAno
{
    partial class Form1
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.llblDia = new System.Windows.Forms.Label();
            this.txtDia = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblEstacion = new System.Windows.Forms.Label();
            this.lblFestivo = new System.Windows.Forms.Label();
            this.btnCalcularDatos = new System.Windows.Forms.Button();
            this.lblZodiaco = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // llblDia
            // 
            this.llblDia.AutoSize = true;
            this.llblDia.Location = new System.Drawing.Point(50, 40);
            this.llblDia.Name = "llblDia";
            this.llblDia.Size = new System.Drawing.Size(61, 13);
            this.llblDia.TabIndex = 0;
            this.llblDia.Text = "Dia del ano";
            // 
            // txtDia
            // 
            this.txtDia.Location = new System.Drawing.Point(138, 32);
            this.txtDia.Name = "txtDia";
            this.txtDia.Size = new System.Drawing.Size(165, 20);
            this.txtDia.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(53, 142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Fecha";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(53, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Estacion";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(53, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Zodiaco";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(53, 251);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Feestivo";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(135, 142);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(0, 13);
            this.lblFecha.TabIndex = 6;
            // 
            // lblEstacion
            // 
            this.lblEstacion.AutoSize = true;
            this.lblEstacion.Location = new System.Drawing.Point(135, 174);
            this.lblEstacion.Name = "lblEstacion";
            this.lblEstacion.Size = new System.Drawing.Size(0, 13);
            this.lblEstacion.TabIndex = 7;
            // 
            // lblFestivo
            // 
            this.lblFestivo.AutoSize = true;
            this.lblFestivo.Location = new System.Drawing.Point(135, 251);
            this.lblFestivo.Name = "lblFestivo";
            this.lblFestivo.Size = new System.Drawing.Size(0, 13);
            this.lblFestivo.TabIndex = 9;
            // 
            // btnCalcularDatos
            // 
            this.btnCalcularDatos.Location = new System.Drawing.Point(56, 85);
            this.btnCalcularDatos.Name = "btnCalcularDatos";
            this.btnCalcularDatos.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCalcularDatos.Size = new System.Drawing.Size(247, 23);
            this.btnCalcularDatos.TabIndex = 10;
            this.btnCalcularDatos.Text = "Calcular datos";
            this.btnCalcularDatos.UseVisualStyleBackColor = true;
            this.btnCalcularDatos.Click += new System.EventHandler(this.btnCalcularDatos_Click);
            // 
            // lblZodiaco
            // 
            this.lblZodiaco.AutoSize = true;
            this.lblZodiaco.Location = new System.Drawing.Point(135, 210);
            this.lblZodiaco.Name = "lblZodiaco";
            this.lblZodiaco.Size = new System.Drawing.Size(0, 13);
            this.lblZodiaco.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(356, 309);
            this.Controls.Add(this.lblZodiaco);
            this.Controls.Add(this.btnCalcularDatos);
            this.Controls.Add(this.lblFestivo);
            this.Controls.Add(this.lblEstacion);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDia);
            this.Controls.Add(this.llblDia);
            this.Name = "Form1";
            this.Text = "Dia del anio";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label llblDia;
        private System.Windows.Forms.TextBox txtDia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblEstacion;
        private System.Windows.Forms.Label lblFestivo;
        private System.Windows.Forms.Button btnCalcularDatos;
        private System.Windows.Forms.Label lblZodiaco;
    }
}

