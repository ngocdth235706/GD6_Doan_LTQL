using DocumentFormat.OpenXml.Spreadsheet;
using Doan_LTQL.Forms;


namespace Doan_LTQL
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new frmLoaiHoa());
            //Application.Run(new frmNhaCungCap());
            //Application.Run(new frmKhachHang());
            //Application.Run(new frmNhanVien());
            //Application.Run(new frmHoa());
            //Application.Run(new frmHoaDon());
            //Application.Run(new frmHoaDon_ChiTiet());
            Application.Run(new frmMain());
        }
    }
}