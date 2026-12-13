using System;
using System.Data;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class RouteForm : Form
    {
        #region 1. Khai báo biến và khởi tạo

        private Session session;

        // ID = 0: thêm mới
        // ID > 0: chỉnh sửa
        private long id;

        public RouteForm()
        {
            InitializeComponent();
        }

        internal RouteForm(Session s) : this()
        {
            session = s;
        }

        #endregion


        #region 2. Sự kiện Load Form

        private void Form_Load(object sender, EventArgs e)
        {
            if (session == null)
                return;

            Ui.Safe(() =>
            {
                ResetFields();
                RefreshData();
            });
        }

        #endregion


        #region 3. Tải danh sách tuyến đường

        private void RefreshData()
        {
            DataTable data = CatalogBUS.Routes(session);

            // Sử dụng các cột đã tạo trong Designer
            grid.AutoGenerateColumns = false;
            grid.DataSource = data;
        }

        #endregion


        #region 4. Đặt lại thông tin nhập liệu

        private void ResetFields()
        {
            id = 0;

            lblMode.Text = "Chế độ: Thêm mới";

            txtOrigin.Clear();
            txtDest.Clear();

            // Giá vé và thời gian mặc định
            nudFare.Value = 300000;
            nudDuration.Value = 240;

            txtOrigin.Focus();
        }

        #endregion


        #region 5. Lấy tuyến đường đang chọn

        private DataRowView SelectedRow()
        {
            var row = grid.CurrentRow?.DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(
                    "Vui lòng chọn tuyến đường."
                );
            }

            return row;
        }

        #endregion


        #region 6. Thêm mới tuyến đường

        private void btnNew_Click(object sender, EventArgs e)
        {
            Ui.Safe(ResetFields);
        }

        #endregion


        #region 7. Chỉnh sửa tuyến đường

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                id = Convert.ToInt64(row["id"]);

                lblMode.Text = "Chế độ: Chỉnh sửa";

                txtOrigin.Text =
                    Convert.ToString(row["origin"]);

                txtDest.Text =
                    Convert.ToString(row["destination"]);

                nudFare.Value = Ui.Clamp(
                    nudFare,
                    Convert.ToDecimal(row["fare"])
                );

                nudDuration.Value = Ui.Clamp(
                    nudDuration,
                    Convert.ToDecimal(row["duration_min"])
                );
            });
        }

        #endregion


        #region 8. Lưu thông tin tuyến đường

        private void btnSave_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Đóng gói dữ liệu vào DTO
                var route = new RouteDTO
                {
                    Id = id,

                    Origin = txtOrigin.Text.Trim(),

                    Destination = txtDest.Text.Trim(),

                    Fare = nudFare.Value,

                    DurationMin = (int)nudDuration.Value
                };

                // Gọi tầng BUS kiểm tra và lưu dữ liệu
                CatalogBUS.SaveRoute(session, route);

                ResetFields();
                RefreshData();

                MessageBox.Show(
                    "Lưu thông tin tuyến đường thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        #endregion


        #region 9. Thay đổi trạng thái tuyến đường

        private void btnToggle_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                long routeId = Convert.ToInt64(row["id"]);

                bool active = Convert.ToBoolean(row["active"]);

                string message = active
                    ? "Bạn có muốn ngừng hoạt động tuyến này?"
                    : "Bạn có muốn mở lại tuyến này?";

                if (!Ui.Confirm(message))
                    return;

                CatalogBUS.ToggleRoute(session, routeId);

                ResetFields();
                RefreshData();
            });
        }

        #endregion


        #region 10. Làm mới dữ liệu

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion
    }
}