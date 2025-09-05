using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistaDeProyectoC
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new FInicioSesion());
            //Application.Run(new FBackUp());
            //Application.Run(new FReporteUsuario());
            Application.Run(new FRegistrarCliente());
        }
    }
}
