using System;
using System.Data;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class TripForm : Form
    {
        #region 1. Khai báo biến và khởi tạo

        private Session session;

        // ID chuyến đang chỉnh sửa
        private long id;

        public TripForm()
        {
            InitializeComponent();
        }

        internal TripForm(Session s) : this()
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
                // Tải các danh mục cần thiết
                LoadOptions();

                // Đăng ký sự kiện khi chọn tuyến
                cmbRoute.SelectionChangeCommitted +=
                    cmbRoute_SelectionChangeCommitted;

                ResetFields();

                RefreshData();
            });
        }

        #endregion


        #region 3. Tải danh sách ComboBox

        private void LoadOptions()
        {
            // Danh sách tuyến đường
            Ui.Lookup(
                cmbRoute,
                CatalogBUS.RouteOptions(session)
            );

            // Danh sách phương tiện
            Ui.Lookup(
                cmbVehicle,
                CatalogBUS.VehicleOptions(session)
            );

            // Danh sách tài xế
            Ui.Lookup(
                cmbDriver,
                CatalogBUS.StaffOptions(session, "DRIVER")
            );

            // Danh sách phụ xe
            Ui.Lookup(
                cmbAssistant,
                CatalogBUS.StaffOptions(session, "ASSISTANT")
            );
        }

        #endregion


        #region 4. Tải danh sách chuyến xe

        private void RefreshData()
        {
            DateTime date = dtFilter.Value.Date;

            DataTable data =
                CatalogBUS.Trips(session, date);

            grid.AutoGenerateColumns = false;

            grid.DataSource = data;
        }

        #endregion


        #region 5. Đặt lại thông tin nhập liệu

        private void ResetFields()
        {
            id = 0;

            lblMode.Text = "Chế độ: Thêm mới";

            // Mặc định khởi hành sau 2 giờ
            dtDepart.Value =
                DateTime.Now.AddHours(2);

            // Danh sách các ComboBox cần đặt lại
            ComboBox[] combos =
            {
                cmbRoute,

                cmbVehicle,

                cmbDriver,

                cmbAssistant
            };

            foreach (ComboBox combo in combos)
            {
                combo.SelectedIndex =
                    combo.Items.Count > 0 ? 0 : -1;
            }

            // Cập nhật giá vé theo tuyến mặc định
            UpdateFare();
        }

        #endregion


        #region 6. Tự động cập nhật giá vé

        private void UpdateFare()
        {
            // Kiểm tra đã có tuyến được chọn chưa
            if (cmbRoute.SelectedIndex < 0)
            {
                nudFare.Value =
                    Ui.Clamp(nudFare, 300000M);

                return;
            }

            // Lấy ID tuyến đường
            long routeId = Ui.Value(cmbRoute);

            // Lấy giá vé mặc định của tuyến
            decimal fare =
                CatalogBUS.RouteFare(session, routeId);

            // Hiển thị giá vé
            nudFare.Value =
                Ui.Clamp(nudFare, fare);
        }

        private void cmbRoute_SelectionChangeCommitted(
            object sender,
            EventArgs e)
        {
            Ui.Safe(UpdateFare);
        }

        #endregion


        #region 7. Lấy ID chuyến đang chọn

        private long SelectedTripId()
        {
            var row =
                grid.CurrentRow?.DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(
                    "Vui lòng chọn chuyến xe."
                );
            }

            return Convert.ToInt64(row["id"]);
        }

        #endregion


        #region 8. Lấy giá trị ComboBox

        private long SelectedValue(
            ComboBox combo,
            string message)
        {
            if (combo.SelectedIndex < 0 ||
                combo.SelectedValue == null)
            {
                throw new Exception(message);
            }

            return Ui.Value(combo);
        }

        #endregion


        #region 9. Thêm mới chuyến xe

        private void btnNew_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Tải lại danh mục để cập nhật xe và nhân sự mới
                LoadOptions();

                ResetFields();
            });
        }

        #endregion


        #region 10. Chỉnh sửa chuyến xe

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                long tripId = SelectedTripId();

                // Lấy thông tin chi tiết chuyến xe
                DataRow row = BookingBUS.Trip(tripId);

                // Cập nhật danh sách lựa chọn
                LoadOptions();

                id = Convert.ToInt64(row["id"]);

                lblMode.Text = "Chế độ: Chỉnh sửa";

                // Hiển thị tuyến đường
                cmbRoute.SelectedValue =
                    Convert.ToInt64(row["route_id"]);

                // Hiển thị phương tiện
                cmbVehicle.SelectedValue =
                    Convert.ToInt64(row["vehicle_id"]);

                // Hiển thị tài xế được phân công
                cmbDriver.SelectedValue =
                    row.IsNull("driver_id")

                    ? 0L

                    : Convert.ToInt64(row["driver_id"]);

                // Hiển thị phụ xe được phân công
                cmbAssistant.SelectedValue =
                    row.IsNull("assistant_id")

                    ? 0L

                    : Convert.ToInt64(row["assistant_id"]);

                // Hiển thị giờ khởi hành
                dtDepart.Value =
                    (DateTime)row["depart_at"];

                // Hiển thị giá vé
                nudFare.Value = Ui.Clamp(
                    nudFare,
                    Convert.ToDecimal(row["fare"])
                );
            });
        }

        #endregion


        #region 11. Lưu chuyến xe

        private void btnSave_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Đóng gói thông tin chuyến vào DTO
                var trip = new TripDTO
                {
                    Id = id,

                    RouteId = SelectedValue(
                        cmbRoute,
                        "Vui lòng chọn tuyến đường."
                    ),

                    VehicleId = SelectedValue(
                        cmbVehicle,
                        "Vui lòng chọn phương tiện."
                    ),

                    DriverId = SelectedValue(
                        cmbDriver,
                        "Hãy chọn tài xế hoặc chưa phân công."
                    ),

                    AssistantId = SelectedValue(
                        cmbAssistant,
                        "Hãy chọn phụ xe hoặc chưa phân công."
                    ),

                    DepartAt = dtDepart.Value,

                    Fare = nudFare.Value
                };

                // Lưu chuyến xe
                // BUS và DAL kiểm tra các điều kiện nghiệp vụ
                CatalogBUS.SaveTrip(session, trip);

                // Chuyển bộ lọc đến ngày vừa lập chuyến
                dtFilter.Value = trip.DepartAt;

                ResetFields();

                RefreshData();

                MessageBox.Show(
                    "Lưu chuyến xe thành công!"
                );
            });
        }

        #endregion


        #region 12. Ngừng mở bán chuyến xe

        private void btnStop_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                long tripId = SelectedTripId();

                if (!Ui.Confirm(
                    "Ngừng mở bán chuyến xe này?"))
                {
                    return;
                }

                CatalogBUS.StopTrip(
                    session,
                    tripId
                );

                ResetFields();

                RefreshData();
            });
        }

        #endregion


        #region 13. Làm mới danh sách chuyến

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion
    }
}