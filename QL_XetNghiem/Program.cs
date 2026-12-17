using System;
using System.Windows.Forms;
using QL_XetNghiem.Forms;
using QL_XetNghiem.Models;

namespace QL_XetNghiem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var login = new frmDangNhap())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                try
                {
                    using (var main = new frmMain())
                    {
                        main.ShowDialog();
                        if (!main.IsLogoutRequested)
                            return;
                    }
                }
                finally
                {
                    UserSession.Current = null;
                }
            }
        }
    }
}
