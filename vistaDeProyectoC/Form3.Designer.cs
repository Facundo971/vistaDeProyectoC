namespace vistaDeProyectoC
{
    partial class FReporteUsuario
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
            this.LReporteDeUsuarios = new System.Windows.Forms.Label();
            this.BGenerarReporte = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LReporteDeUsuarios
            // 
            this.LReporteDeUsuarios.AutoSize = true;
            this.LReporteDeUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.LReporteDeUsuarios.Location = new System.Drawing.Point(308, 39);
            this.LReporteDeUsuarios.Name = "LReporteDeUsuarios";
            this.LReporteDeUsuarios.Size = new System.Drawing.Size(329, 39);
            this.LReporteDeUsuarios.TabIndex = 0;
            this.LReporteDeUsuarios.Text = "Reporte de Usuarios";
            // 
            // BGenerarReporte
            // 
            this.BGenerarReporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BGenerarReporte.Location = new System.Drawing.Point(385, 132);
            this.BGenerarReporte.Name = "BGenerarReporte";
            this.BGenerarReporte.Size = new System.Drawing.Size(200, 40);
            this.BGenerarReporte.TabIndex = 1;
            this.BGenerarReporte.Text = "Generar Reporte";
            this.BGenerarReporte.UseVisualStyleBackColor = true;
            // 
            // FReporteUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.BGenerarReporte);
            this.Controls.Add(this.LReporteDeUsuarios);
            this.Name = "FReporteUsuario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte Usuario";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LReporteDeUsuarios;
        private System.Windows.Forms.Button BGenerarReporte;
    }
}