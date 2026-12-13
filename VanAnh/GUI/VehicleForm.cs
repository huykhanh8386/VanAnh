using System;
using System.Data;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class VehicleForm : Form
    {
        #region 1. Khai báo biến và khởi tạo

        private Session session;

        // ID phương tiện đang chỉnh sửa
        private long id;

        public VehicleForm()
        {
            InitializeComponent();
        }

        internal VehicleForm(Session s) : this()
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


        #region 3. Tải danh sách phương tiện

        private void RefreshData()
        {
            DataTable data =
                CatalogBUS.Vehicles(session);

            grid.AutoGenerateColumns = false;

            grid.DataSource = data;
        }

        #endregion


        #region 4. Đặt lại thông tin nhập liệu

        private void ResetFields()
        {
            id = 0;

            lblMode.Text = "Chế độ: Thêm mới";

            txtPlate.Clear();

            // Loại xe mặc định
            txtModel.Text = "Limousine 24 phòng";

            // Sức chứa mặc định của phương tiện
            txtCapacity.Text = "24";

            txtPlate.Focus();
        }

        #endregion


        #region 5. Lấy phương tiện đang chọn

        private DataRowView SelectedRow()
        {
            var row =
                grid.CurrentRow?.DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(
                    "Vui lòng chọn phương tiện."
                );
            }

            return row;
        }

        #endregion


        #region 6. Thêm mới phương tiện

        private void btnNew_Click(object sender, EventArgs e)
        {
            Ui.Safe(ResetFields);
        }

        #endregion


        #region 7. Chỉnh sửa phương tiện

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                id = Convert.ToInt64(row["id"]);

                lblMode.Text = "Chế độ: Chỉnh sửa";

                // Hiển thị biển kiểm soát
                txtPlate.Text =
                    Convert.ToString(row["plate"]);

                // Hiển thị loại phương tiện
                txtModel.Text =
                    Convert.ToString(row["model"]);

                // Hiển thị số phòng thực tế
                txtCapacity.Text =
                    Convert.ToString(row["capacity"]);
            });
        }

        #endregion


        #region 8. Lưu thông tin phương tiện

        private void btnSave_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Đóng gói thông tin phương tiện
                var vehicle = new VehicleDTO
                {
                    Id = id,

                    Plate = txtPlate.Text
                        .Trim()
                        .ToUpperInvariant(),

                    Model = txtModel.Text.Trim()
                };

                // Lưu thông tin xuống cơ sở dữ liệu
                CatalogBUS.SaveVehicle(session, vehicle);

                ResetFields();

                RefreshData();

                MessageBox.Show(
                    "Lưu thông tin phương tiện thành công!"
                );
            });
        }

        #endregion


        #region 9. Thay đổi trạng thái phương tiện

        private void btnToggle_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                long vehicleId =
                    Convert.ToInt64(row["id"]);

                bool active =
                    Convert.ToBoolean(row["active"]);

                // Thông báo theo trạng thái hiện tại
                string message = active

                    ? "Bạn có muốn ngừng hoạt động xe này?"

                    : "Bạn có muốn mở lại hoạt động xe này?";

                if (!Ui.Confirm(message))
                    return;

                // Cập nhật trạng thái
                CatalogBUS.ToggleVehicle(
                    session,
                    vehicleId
                );

                ResetFields();

                RefreshData();
            });
        }

        #endregion


        #region 10. Làm mới dữ liệu

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion
    }
}