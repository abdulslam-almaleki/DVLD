using DVLD_PROJECT.Applications.International_License;
using DVLD_PROJECT.Applications.NewLocalDriverLicense;
using DVLD_PROJECT.ApplicationTypes;
using DVLD_PROJECT.Detain___Release_Licenses;
using DVLD_PROJECT.Driver;
using DVLD_PROJECT.License;
using DVLD_PROJECT.People;
using DVLD_PROJECT.People.Controls;
using DVLD_PROJECT.TestTypes;
using DVLD_PROJECT.Users;
using System;
using System.Windows.Forms;

namespace DVLD_PROJECT
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

             Application.Run(new frmLogin());
            //using (frmLogin loginForm = new frmLogin())
            //{
            //    if (loginForm.ShowDialog() == DialogResult.OK)
            //    {
            //        Application.Run(new frmMain());
            //    }
            //    else
            //    {
            //        Application.Exit();
            //    }
            //}
        }
    }
}