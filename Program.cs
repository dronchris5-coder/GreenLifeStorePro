using System;
using System.Windows.Forms;

namespace GreenLifeStore
{
    /// <summary>
    /// Application entry point for GreenLife Organic Store Management System.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.LoginForm());
        }
    }
}
