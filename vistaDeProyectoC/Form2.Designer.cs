namespace vistaDeProyectoC
{
    partial class FBackUp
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
            this.LBackUp = new System.Windows.Forms.Label();
            this.LBaseDeDatos = new System.Windows.Forms.Label();
            this.LGuardarRuta = new System.Windows.Forms.Label();
            this.TBBaseDeDatos = new System.Windows.Forms.TextBox();
            this.TBGuardarRuta = new System.Windows.Forms.TextBox();
            this.BConectar = new System.Windows.Forms.Button();
            this.BGuardarRuta = new System.Windows.Forms.Button();
            this.BBackUp = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LBackUp
            // 
            this.LBackUp.AutoSize = true;
            this.LBackUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.LBackUp.Location = new System.Drawing.Point(402, 39);
            this.LBackUp.Name = "LBackUp";
            this.LBackUp.Size = new System.Drawing.Size(146, 39);
            this.LBackUp.TabIndex = 0;
            this.LBackUp.Text = "Back Up";
            // 
            // LBaseDeDatos
            // 
            this.LBaseDeDatos.AutoSize = true;
            this.LBaseDeDatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.LBaseDeDatos.Location = new System.Drawing.Point(134, 130);
            this.LBaseDeDatos.Name = "LBaseDeDatos";
            this.LBaseDeDatos.Size = new System.Drawing.Size(146, 25);
            this.LBaseDeDatos.TabIndex = 1;
            this.LBaseDeDatos.Text = "Base de Datos:";
            // 
            // LGuardarRuta
            // 
            this.LGuardarRuta.AutoSize = true;
            this.LGuardarRuta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.LGuardarRuta.Location = new System.Drawing.Point(222, 201);
            this.LGuardarRuta.Name = "LGuardarRuta";
            this.LGuardarRuta.Size = new System.Drawing.Size(58, 25);
            this.LGuardarRuta.TabIndex = 2;
            this.LGuardarRuta.Text = "Ruta:";
            // 
            // TBBaseDeDatos
            // 
            this.TBBaseDeDatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.TBBaseDeDatos.Location = new System.Drawing.Point(304, 125);
            this.TBBaseDeDatos.Multiline = true;
            this.TBBaseDeDatos.Name = "TBBaseDeDatos";
            this.TBBaseDeDatos.Size = new System.Drawing.Size(400, 30);
            this.TBBaseDeDatos.TabIndex = 3;
            // 
            // TBGuardarRuta
            // 
            this.TBGuardarRuta.Location = new System.Drawing.Point(304, 201);
            this.TBGuardarRuta.Multiline = true;
            this.TBGuardarRuta.Name = "TBGuardarRuta";
            this.TBGuardarRuta.Size = new System.Drawing.Size(400, 30);
            this.TBGuardarRuta.TabIndex = 4;
            // 
            // BConectar
            // 
            this.BConectar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BConectar.Location = new System.Drawing.Point(737, 121);
            this.BConectar.Name = "BConectar";
            this.BConectar.Size = new System.Drawing.Size(120, 40);
            this.BConectar.TabIndex = 5;
            this.BConectar.Text = "Conectar";
            this.BConectar.UseVisualStyleBackColor = true;
            // 
            // BGuardarRuta
            // 
            this.BGuardarRuta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BGuardarRuta.Location = new System.Drawing.Point(737, 197);
            this.BGuardarRuta.Name = "BGuardarRuta";
            this.BGuardarRuta.Size = new System.Drawing.Size(120, 40);
            this.BGuardarRuta.TabIndex = 6;
            this.BGuardarRuta.Text = "Guardar";
            this.BGuardarRuta.UseVisualStyleBackColor = true;
            // 
            // BBackUp
            // 
            this.BBackUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BBackUp.Location = new System.Drawing.Point(413, 320);
            this.BBackUp.Name = "BBackUp";
            this.BBackUp.Size = new System.Drawing.Size(120, 40);
            this.BBackUp.TabIndex = 7;
            this.BBackUp.Text = "Back Up";
            this.BBackUp.UseVisualStyleBackColor = true;
            // 
            // FBackUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.BBackUp);
            this.Controls.Add(this.BGuardarRuta);
            this.Controls.Add(this.BConectar);
            this.Controls.Add(this.TBGuardarRuta);
            this.Controls.Add(this.TBBaseDeDatos);
            this.Controls.Add(this.LGuardarRuta);
            this.Controls.Add(this.LBaseDeDatos);
            this.Controls.Add(this.LBackUp);
            this.Name = "FBackUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Back Up";
            this.Load += new System.EventHandler(this.FBackUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LBackUp;
        private System.Windows.Forms.Label LBaseDeDatos;
        private System.Windows.Forms.Label LGuardarRuta;
        private System.Windows.Forms.TextBox TBBaseDeDatos;
        private System.Windows.Forms.TextBox TBGuardarRuta;
        private System.Windows.Forms.Button BConectar;
        private System.Windows.Forms.Button BGuardarRuta;
        private System.Windows.Forms.Button BBackUp;
    }
}