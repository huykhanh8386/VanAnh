using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class RevenueForm : Form
    {
        #region 1. Khai báo biến

        // Phiên đăng nhập hiện tại
        private Session session;

        // Bảng dữ liệu doanh thu
        private DataTable data;

        // Tên cột doanh thu trả về từ DAL
        private const string RevenueColumn =
            "Doanh thu thuần theo vé";

        #endregion


        #region 2. Khởi tạo Form

        public RevenueForm()
        {
            InitializeComponent();
        }

        internal RevenueForm(Session s) : this()
        {
            session = s;
        }

        #endregion


        #region 3. Sự kiện Load Form

        private void Form_Load(object sender, EventArgs e)
        {
            if (session == null)
                return;

            Ui.Safe(() =>
            {
                // Mặc định thống kê trong khoảng 30 ngày trước
                // đến ngày hiện tại
                dtFrom.Value = DateTime.Today.AddDays(-30);

                dtTo.Value = DateTime.Today;

                RefreshData();
            });
        }

        #endregion


        #region 4. Kiểm tra khoảng thời gian

        private void ValidateDate()
        {
            if (dtFrom.Value.Date > dtTo.Value.Date)
            {
                throw new Exception(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc."
                );
            }
        }

        #endregion


        #region 5. Tải dữ liệu doanh thu

        private void RefreshData()
        {
            // Xóa dữ liệu cũ để tránh xuất nhầm báo cáo
            ClearReport();

            // Kiểm tra khoảng thời gian
            ValidateDate();

            DateTime fromDate = dtFrom.Value.Date;

            DateTime toDate = dtTo.Value.Date;

            // Lấy dữ liệu từ tầng BUS
            data = BookingBUS.Revenue(
                session,
                fromDate,
                toDate
            );

            // Sử dụng các cột đã thiết kế trong Designer
            grid.AutoGenerateColumns = false;

            grid.DataSource = data;

            // Tính tổng doanh thu
            CalculateTotal();

            // Chỉ cho phép xuất khi có dữ liệu
            btnExport.Enabled = data.Rows.Count > 0;
        }

        #endregion


        #region 6. Tính tổng doanh thu

        private void CalculateTotal()
        {
            if (data == null || data.Rows.Count == 0)
            {
                lblTotal.Text = "Tổng: 0 đ";

                return;
            }

            // Tính tổng doanh thu thuần theo vé
            decimal total = data.AsEnumerable()
                .Sum(row =>
                    row.IsNull(RevenueColumn)
                        ? 0m
                        : Convert.ToDecimal(row[RevenueColumn])
                );

            // Hiển thị tổng doanh thu
            lblTotal.Text =
                "Tổng: " + total.ToString("N0") + " đ";
        }

        #endregion


        #region 7. Xóa báo cáo cũ

        private void ClearReport()
        {
            data = null;

            grid.DataSource = null;

            lblTotal.Text = "Tổng: 0 đ";

            btnExport.Enabled = false;
        }

        #endregion


        #region 8. Sự kiện thay đổi ngày thống kê

        private void DateFilter_ValueChanged(
            object sender,
            EventArgs e)
        {
            // Không cho xuất dữ liệu của khoảng ngày cũ
            // khi người dùng đã thay đổi bộ lọc
            ClearReport();
        }

        #endregion


        #region 9. Định dạng dữ liệu CSV

        private static string Quote(object value)
        {
            string text;

            if (value == null || value == DBNull.Value)
            {
                text = "";
            }
            else if (value is DateTime)
            {
                text = ((DateTime)value)
                    .ToString("dd/MM/yyyy");
            }
            else if (value is decimal)
            {
                text = ((decimal)value).ToString(
                    System.Globalization.CultureInfo.InvariantCulture
                );
            }
            else
            {
                text = Convert.ToString(value);
            }

            // Xử lý dấu ngoặc kép trong dữ liệu
            text = text.Replace("\"", "\"\"");

            return "\"" + text + "\"";
        }

        #endregion


        #region 10. Xuất báo cáo CSV

        private void ExportCsv()
        {
            if (data == null || data.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu để xuất báo cáo.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                // Cấu hình hộp thoại lưu file
                dialog.Filter = "CSV (*.csv)|*.csv";

                dialog.Title = "Xuất báo cáo doanh thu";

                dialog.DefaultExt = "csv";

                dialog.AddExtension = true;

                dialog.FileName =
                    "DoanhThu_" +
                    dtFrom.Value.ToString("ddMMyyyy") +
                    "_" +
                    dtTo.Value.ToString("ddMMyyyy") +
                    ".csv";

                // Kiểm tra người dùng có chọn lưu không
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                // Tạo dòng tiêu đề CSV
                string header = string.Join(
                    ",",
                    data.Columns
                        .Cast<DataColumn>()
                        .Select(column =>
                            Quote(column.ColumnName))
                );

                // Tạo các dòng dữ liệu CSV
                var rows = data.AsEnumerable()
                    .Select(row =>
                        string.Join(
                            ",",
                            row.ItemArray.Select(Quote)
                        )
                    );

                // Ghép tiêu đề và dữ liệu
                var lines = new[] { header }
                    .Concat(rows);

                // Ghi file UTF-8 BOM để hỗ trợ tiếng Việt
                File.WriteAllLines(
                    dialog.FileName,
                    lines,
                    new UTF8Encoding(true)
                );

                MessageBox.Show(
                    "Xuất báo cáo thành công!\n\n" +
                    "Đường dẫn: " + dialog.FileName,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        #endregion


        #region 11. Nút thống kê

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion


        #region 12. Nút xuất CSV

        private void btnExport_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(ExportCsv);
        }

        #endregion
    }
}