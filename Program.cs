using Mensajes.Models;
using MongoDB.Driver;

namespace Mensajes
{
     public class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show("Error inesperado:\n" + e.Exception.Message);
            };

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}