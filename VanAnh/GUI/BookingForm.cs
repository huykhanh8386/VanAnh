using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class BookingForm : Form
    {
        #region 1. Khai báo biến

        // Phiên đăng nhập hiện tại
        private Session session;

        // Kiểm tra Form đang chạy thực tế
        private bool runtime;

        // Ngăn sự kiện chạy khi đang tải dữ liệu
        private bool loading;

        // Bảng dữ liệu điểm đi và điểm đến
        private DataTable locations;

        // Lựa chọn hiển thị tất cả địa điểm
        private const string All = "Tất cả";

        #endregion


        #region 2. Khởi tạo Form

        public BookingForm()
        {
            InitializeComponent();
        }

        internal BookingForm(Session s) : this()
        {
            session = s;

            runtime = true;
        }

        #endregion


        #region 3. Sự kiện Load Form

        private void Form_Load(
            object sender,
            EventArgs e)
        {
            // Không chạy nghiệp vụ trong Designer
            if (!runtime)
            {
                return;
            }

            Ui.Safe(() =>
            {
                // Không cho phép tìm chuyến trong quá khứ
                dtDate.MinDate = DateTime.Today;

                // Ngày khởi hành mặc định
                dtDate.Value = DateTime.Today;

                // Tải danh sách điểm đi và điểm đến
                LoadLocations();

                // Hiển thị danh sách chuyến xe
                RefreshData();
            });
        }

        #endregion


        #region 4. Tải danh sách điểm đi

        private void LoadLocations()
        {
            loading = true;

            try
            {
                // Lấy danh sách tuyến từ tầng BUS
                locations = BookingBUS.Locations();

                // Xóa danh sách điểm đi cũ
                txtOrigin.Items.Clear();

                // Thêm lựa chọn tất cả
                txtOrigin.Items.Add(All);

                // Lấy danh sách điểm đi không trùng lặp
                var origins = locations.AsEnumerable()

                    .Select(row =>
                        row.Field<string>("origin"))

                    .Distinct()

                    .OrderBy(origin => origin)

                    .ToArray();

                // Thêm từng địa điểm vào ComboBox
                foreach (string origin in origins)
                {
                    txtOrigin.Items.Add(origin);
                }

                // Mặc định chọn tất cả
                txtOrigin.SelectedIndex = 0;

                // Tải danh sách điểm đến tương ứng
                LoadDestinations();
            }
            finally
            {
                loading = false;
            }
        }

        #endregion


        #region 5. Tải danh sách điểm đến

        private void LoadDestinations()
        {
            if (locations == null)
            {
                return;
            }

            // Lấy điểm đi hiện tại
            string origin = txtOrigin.Text;

            // Xóa danh sách điểm đến cũ
            txtDest.Items.Clear();

            txtDest.Items.Add(All);

            // Lọc điểm đến theo điểm đi
            var destinations = locations.AsEnumerable()

                .Where(row =>
                    origin == All ||
                    row.Field<string>("origin") == origin)

                .Select(row =>
                    row.Field<string>("destination"))

                .Distinct()

                .OrderBy(destination => destination)

                .ToArray();

            // Thêm các điểm đến hợp lệ
            foreach (string destination in destinations)
            {
                txtDest.Items.Add(destination);
            }

            // Nếu chỉ có một điểm đến
            // thì tự động lựa chọn điểm đó
            if (destinations.Length == 1)
            {
                txtDest.SelectedIndex = 1;
            }
            else
            {
                txtDest.SelectedIndex = 0;
            }
        }

        #endregion


        #region 6. Sự kiện thay đổi điểm đi

        private void txtOrigin_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // Bỏ qua khi Form chưa sẵn sàng
            if (!runtime ||
                loading ||
                locations == null)
            {
                return;
            }

            Ui.Safe(() =>
            {
                loading = true;

                try
                {
                    // Cập nhật danh sách điểm đến
                    LoadDestinations();
                }
                finally
                {
                    loading = false;
                }

                // Tự động tìm lại chuyến xe
                RefreshData();
            });
        }

        #endregion


        #region 7. Sự kiện thay đổi điểm đến

        private void txtDest_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (!runtime ||
                loading ||
                locations == null)
            {
                return;
            }

            // Tự động cập nhật danh sách chuyến
            Ui.Safe(RefreshData);
        }

        #endregion


        #region 8. Sự kiện thay đổi ngày đi

        private void dtDate_ValueChanged(
            object sender,
            EventArgs e)
        {
            if (!runtime ||
                loading ||
                locations == null)
            {
                return;
            }

            // Tìm chuyến theo ngày vừa lựa chọn
            Ui.Safe(RefreshData);
        }

        #endregion


        #region 9. Lấy giá trị ComboBox

        private string GetLocation(ComboBox combo)
        {
            // Trả về chuỗi rỗng khi chọn tất cả
            if (combo.Text == All ||
                string.IsNullOrWhiteSpace(combo.Text))
            {
                return "";
            }

            // Chuẩn hóa tên địa điểm
            return combo.Text.Trim();
        }

        #endregion


        #region 10. Hiển thị danh sách chuyến xe

        private void RefreshData()
        {
            // Tạm khóa nút chọn phòng
            btnSeats.Enabled = false;

            // Xóa danh sách chuyến cũ
            grid.DataSource = null;

            lblTotal.Text =
                "Đang tải danh sách chuyến...";

            // Lấy các điều kiện tìm kiếm
            string origin = GetLocation(txtOrigin);

            string destination = GetLocation(txtDest);

            DateTime date = dtDate.Value.Date;

            try
            {
                // Gọi tầng BUS để tìm kiếm chuyến xe
                DataTable data = BookingBUS.Search(
                    date,
                    origin,
                    destination
                );

                // Giữ nguyên các cột trong Designer
                grid.AutoGenerateColumns = false;

                // Hiển thị dữ liệu lên bảng
                grid.DataSource = data;

                // Hiển thị tổng số chuyến
                lblTotal.Text =
                    "Tổng số chuyến còn mở bán: " +
                    data.Rows.Count;

                // Chỉ cho chọn phòng khi có chuyến
                btnSeats.Enabled =
                    data.Rows.Count > 0;

                // Thông báo khi không tìm thấy chuyến
                if (data.Rows.Count == 0)
                {
                    lblTotal.Text =
                        "Không có chuyến xe phù hợp. " +
                        "Vui lòng chọn ngày hoặc tuyến khác.";
                }
            }
            catch
            {
                lblTotal.Text =
                    "Không tải được danh sách chuyến.";

                throw;
            }
        }

        #endregion


        #region 11. Nút tìm kiếm chuyến xe

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion


        #region 12. Lấy ID chuyến xe đang chọn

        private long GetSelectedTripId()
        {
            // Kiểm tra người dùng đã chọn chuyến chưa
            if (grid.CurrentRow == null)
            {
                throw new Exception(
                    "Vui lòng chọn chuyến xe."
                );
            }

            // Lấy dòng dữ liệu đang được chọn
            var row = grid.CurrentRow
                .DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(
                    "Không tìm thấy thông tin chuyến."
                );
            }

            // Lấy ID trực tiếp từ dữ liệu
            // Không cần hiển thị cột ID trên giao diện
            return Convert.ToInt64(row["id"]);
        }

        #endregion


        #region 13. Mở Form chọn phòng và quay lại

        private void btnSeats_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Lấy ID chuyến xe được chọn
                long tripId = GetSelectedTripId();

                // Khởi tạo giao diện chọn phòng
                using (var form = new SeatForm(
                    session,
                    tripId))
                {
                    // =====================================
                    // BỔ SUNG NÚT QUAY LẠI CHO SEATFORM
                    // =====================================

                    Ui.AddBackButton(form);

                    // Mở giao diện chọn phòng
                    form.ShowDialog(this);
                }

                // =====================================
                // SAU KHI ĐÓNG SEATFORM
                // =====================================

                // Cập nhật lại số phòng trống
                // và danh sách chuyến còn mở bán
                RefreshData();
            });
        }

        #endregion


        #region 14. Nhấn đúp vào chuyến xe

        private void grid_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // Kiểm tra dòng được chọn hợp lệ
            if (e.RowIndex >= 0 &&
                btnSeats.Enabled)
            {
                // Mở giao diện chọn phòng
                btnSeats_Click(sender, e);
            }
        }

        #endregion


        #region 15. Đảo chiều tuyến đường

        private void btnSwap_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Lấy điểm đi và điểm đến hiện tại
                string origin = GetLocation(txtOrigin);

                string destination =
                    GetLocation(txtDest);

                // Kiểm tra địa điểm đã được lựa chọn
                if (origin == "" ||
                    destination == "")
                {
                    MessageBox.Show(
                        "Hãy chọn điểm đi và điểm đến cụ thể.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Kiểm tra tuyến xe chiều ngược lại
                bool exists =
                    locations != null &&

                    locations.AsEnumerable().Any(row =>

                        row.Field<string>("origin")
                            == destination

                        && row.Field<string>("destination")
                            == origin
                    );

                // Không đảo chiều nếu tuyến chưa tồn tại
                if (!exists)
                {
                    MessageBox.Show(
                        "Chưa có tuyến xe chiều ngược lại.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Ngăn sự kiện tự động tìm kiếm
                // trong quá trình thay đổi ComboBox
                loading = true;

                try
                {
                    // Điểm đến cũ thành điểm đi mới
                    txtOrigin.SelectedItem = destination;

                    // Cập nhật danh sách điểm đến
                    LoadDestinations();

                    // Điểm đi cũ thành điểm đến mới
                    txtDest.SelectedItem = origin;
                }
                finally
                {
                    loading = false;
                }

                // Tìm kiếm chuyến theo chiều mới
                RefreshData();
            });
        }

        #endregion
    }
}