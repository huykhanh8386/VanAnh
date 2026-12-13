using System;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.GUI;

namespace VanAnh
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { CatalogBUS.TestConnection(); }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo cơ sở dữ liệu!\n\n" + ex.Message +
                    "\n\nKiểm tra App.config và chạy ScriptDB.sql trong database vananh.",
                    "Vân Anh Limousine", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new MainForm());
        }
    }
}
