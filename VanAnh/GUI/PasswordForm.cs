using System;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class PasswordForm : Form
    {
        #region 1. Khai báo biến

        // Phiên đăng nhập hiện tại
        private Session session;

        #endregion


        #region 2. Khởi tạo Form

        public PasswordForm()
        {
            InitializeComponent();
        }

        internal PasswordForm(Session s) : this()
        {
            session = s;
        }

        #endregion


        #region 3. Kiểm tra dữ liệu mật khẩu

        private void ValidatePassword()
        {
            // Kiểm tra phiên đăng nhập
            if (session == null)
            {
                throw new Exception(
                    "Bạn chưa đăng nhập."
                );
            }

            // Kiểm tra mật khẩu hiện tại
            if (string.IsNullOrWhiteSpace(txtOld.Text))
            {
                txtOld.Focus();

                throw new Exception(
                    "Vui lòng nhập mật khẩu hiện tại."
                );
            }

            // Kiểm tra mật khẩu mới
            if (string.IsNullOrWhiteSpace(txtNew.Text))
            {
                txtNew.Focus();

                throw new Exception(
                    "Vui lòng nhập mật khẩu mới."
                );
            }

            // Kiểm tra độ dài mật khẩu mới
            if (txtNew.Text.Length < 8)
            {
                txtNew.Focus();

                throw new Exception(
                    "Mật khẩu mới phải từ 8 ký tự."
                );
            }

            // Không sử dụng lại mật khẩu hiện tại
            if (txtOld.Text == txtNew.Text)
            {
                txtNew.Focus();

                throw new Exception(
                    "Mật khẩu mới phải khác mật khẩu hiện tại."
                );
            }
        }

        #endregion


        #region 4. Xử lý đổi mật khẩu

        private void btnSave_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Kiểm tra dữ liệu đầu vào
                ValidatePassword();

                // Lấy mật khẩu hiện tại và mật khẩu mới
                string oldPassword = txtOld.Text;

                string newPassword = txtNew.Text;

                // Gọi tầng BUS để thay đổi mật khẩu
                CatalogBUS.ChangePassword(
                    session,
                    oldPassword,
                    newPassword
                );

                // Xóa nội dung mật khẩu khỏi giao diện
                txtOld.Clear();
                txtNew.Clear();

                // Thông báo kết quả
                MessageBox.Show(
                    "Đổi mật khẩu thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Đóng Form
                DialogResult = DialogResult.OK;
            });
        }

        #endregion
    }
}