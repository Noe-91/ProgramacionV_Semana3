using System;
using System.Windows.Forms;

namespace Semana3_NoeliaRamos
{
    internal static class Program
    {


        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}

