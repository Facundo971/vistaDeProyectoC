namespace vistaDeProyectoC
{
    partial class FInicioSesion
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.LUsuario = new System.Windows.Forms.Label();
            this.LContraseña = new System.Windows.Forms.Label();
            this.BIngresar = new System.Windows.Forms.Button();
            this.BCancelar = new System.Windows.Forms.Button();
            this.TBUsuario = new System.Windows.Forms.TextBox();
            this.TBContraseña = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // LUsuario
            // 
            this.LUsuario.AutoSize = true;
            this.LUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.LUsuario.Location = new System.Drawing.Point(141, 94);
            this.LUsuario.Name = "LUsuario";
            this.LUsuario.Size = new System.Drawing.Size(85, 25);
            this.LUsuario.TabIndex = 0;
            this.LUsuario.Text = "Usuario:";
            this.LUsuario.Click += new System.EventHandler(this.LUsuario_Click);
            // 
            // LContraseña
            // 
            this.LContraseña.AutoSize = true;
            this.LContraseña.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.LContraseña.Location = new System.Drawing.Point(106, 165);
            this.LContraseña.Name = "LContraseña";
            this.LContraseña.Size = new System.Drawing.Size(120, 25);
            this.LContraseña.TabIndex = 1;
            this.LContraseña.Text = "Contraseña:";
            // 
            // BIngresar
            // 
            this.BIngresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BIngresar.Location = new System.Drawing.Point(132, 235);
            this.BIngresar.Name = "BIngresar";
            this.BIngresar.Size = new System.Drawing.Size(120, 40);
            this.BIngresar.TabIndex = 2;
            this.BIngresar.Text = "Ingresar";
            this.BIngresar.UseVisualStyleBackColor = true;
            // 
            // BCancelar
            // 
            this.BCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BCancelar.Location = new System.Drawing.Point(296, 235);
            this.BCancelar.Name = "BCancelar";
            this.BCancelar.Size = new System.Drawing.Size(120, 40);
            this.BCancelar.TabIndex = 3;
            this.BCancelar.Text = "Cancelar";
            this.BCancelar.UseVisualStyleBackColor = true;
            // 
            // TBUsuario
            // 
            this.TBUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.TBUsuario.Location = new System.Drawing.Point(232, 94);
            this.TBUsuario.Name = "TBUsuario";
            this.TBUsuario.Size = new System.Drawing.Size(200, 30);
            this.TBUsuario.TabIndex = 4;
            // 
            // TBContraseña
            // 
            this.TBContraseña.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.TBContraseña.Location = new System.Drawing.Point(232, 165);
            this.TBContraseña.Name = "TBContraseña";
            this.TBContraseña.Size = new System.Drawing.Size(200, 30);
            this.TBContraseña.TabIndex = 5;
            // 
            // FInicioSesion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 353);
            this.Controls.Add(this.TBContraseña);
            this.Controls.Add(this.TBUsuario);
            this.Controls.Add(this.BCancelar);
            this.Controls.Add(this.BIngresar);
            this.Controls.Add(this.LContraseña);
            this.Controls.Add(this.LUsuario);
            this.Name = "FInicioSesion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Iniciar Sesion";
            this.Load += new System.EventHandler(this.FInicioSesion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LUsuario;
        private System.Windows.Forms.Label LContraseña;
        private System.Windows.Forms.Button BIngresar;
        private System.Windows.Forms.Button BCancelar;
        private System.Windows.Forms.TextBox TBUsuario;
        private System.Windows.Forms.TextBox TBContraseña;
    }
}

