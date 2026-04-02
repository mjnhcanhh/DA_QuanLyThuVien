using System;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    internal static class Program
    {
        /// <summary>
        ///  Điểm bắt đầu của ứng dụng.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin());
        }
    }
}
