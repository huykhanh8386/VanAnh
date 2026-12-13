using System;
using System.Data;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class StaffForm : Form
    {
        #region 1. Khai báo biến và khởi tạo

        private Session session;
        private long id;

        public StaffForm()
        {
            InitializeComponent();
        }

        internal StaffForm(Session s) : this()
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


        #region 3. Tải danh sách nhân viên

        private void RefreshData()
        {
            grid.AutoGenerateColumns = false;

            grid.DataSource =
                CatalogBUS.Staff(session);
        }

        #endregion


        #region 4. Đặt lại thông tin nhập liệu

        private void ResetFields()
        {
            id = 0;

            lblMode.Text = "Chế độ: Thêm mới";

            txtUser.Clear();

            txtName.Clear();

            txtPassword.Clear();

            // Vai trò mặc định là nhân viên bán vé
            cmbRole.SelectedItem = "SELLER";

            txtUser.Focus();
        }

        #endregion


        #region 5. Lấy nhân viên đang chọn

        private DataRowView SelectedRow()
        {
            var row =
                grid.CurrentRow?.DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(
                    "Vui lòng chọn nhân viên."
                );
            }

            return row;
        }

        #endregion


        #region 6. Thêm mới nhân viên

        private void btnNew_Click(object sender, EventArgs e)
        {
            Ui.Safe(ResetFields);
        }

        #endregion


        #region 7. Chỉnh sửa nhân viên

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                // Lấy ID nhân viên
                id = Convert.ToInt64(row["id"]);

                lblMode.Text = "Chế độ: Chỉnh sửa";

                // Hiển thị thông tin nhân viên
                txtUser.Text =
                    Convert.ToString(row["username"]);

                txtName.Text =
                    Convert.ToString(row["full_name"]);

                cmbRole.SelectedItem =
                    Convert.ToString(row["role"]);

                // Bỏ trống để giữ nguyên mật khẩu cũ
                txtPassword.Clear();
            });
        }

        #endregion


        #region 8. Lưu thông tin nhân viên

        private void btnSave_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Đóng gói thông tin nhân viên
                var staff = new StaffDTO
                {
                    Id = id,

                    Username = txtUser.Text.Trim(),

                    FullName = txtName.Text.Trim(),

                    Role = cmbRole.Text,

                    Password = txtPassword.Text
                };

                // Kiểm tra và lưu tại tầng BUS
                CatalogBUS.SaveStaff(session, staff);

                ResetFields();

                RefreshData();

                MessageBox.Show(
                    "Lưu thông tin nhân viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        #endregion


        #region 9. Khóa và mở khóa tài khoản

        private void btnToggle_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                long staffId =
                    Convert.ToInt64(row["id"]);

                bool active =
                    Convert.ToBoolean(row["active"]);

                // Không cho phép tự khóa tài khoản
                if (staffId == session.Id)
                {
                    throw new Exception(
                        "Không được khóa tài khoản đang đăng nhập."
                    );
                }

                string message = active
                    ? "Bạn có muốn khóa tài khoản này?"
                    : "Bạn có muốn mở khóa tài khoản này?";

                if (!Ui.Confirm(message))
                    return;

                CatalogBUS.ToggleStaff(session, staffId);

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