using DATALAYER;
using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraWaitForm;
using System;
using System.Windows.Forms;

namespace QLNHANSU
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Login frmLogin = new Login();
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new qlns());
            }
            else
            {

                Application.Exit();
            }
        }
        public static string userName = "";

    }



}
