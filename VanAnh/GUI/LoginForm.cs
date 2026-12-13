using System;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class LoginForm : Form
    {
        #region 1. Khởi tạo Form

        public LoginForm()
        {
            InitializeComponent();
        }

        #endregion


        #region 2. Thông tin phiên đăng nhập

        // Lưu thông tin tài khoản đăng nhập thành công
        internal Session Result { get; private set; }

        #endregion


        #region 3. Sự kiện Load Form

        private void Form_Load(object sender, EventArgs e)
        {
            // Cho phép nhấn Enter để đăng nhập
            AcceptButton = btnLogin;

            // Mặc định ẩn mật khẩu
            txtPassword.UseSystemPasswordChar = true;

            chkShow.Checked = false;
        }

        #endregion


        #region 4. Hiện và ẩn mật khẩu

        private void chkShow_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                txtPassword.UseSystemPasswordChar =
                    !chkShow.Checked;
            });
        }

        #endregion


        #region 5. Xử lý đăng nhập

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Lấy thông tin người dùng nhập
                string username = txtUser.Text.Trim();

                string password = txtPassword.Text;

                // Kiểm tra tên đăng nhập
                if (string.IsNullOrWhiteSpace(username))
                {
                    txtUser.Focus();

                    throw new Exception(
                        "Vui lòng nhập tên đăng nhập."
                    );
                }

                // Kiểm tra mật khẩu
                if (string.IsNullOrWhiteSpace(password))
                {
                    txtPassword.Focus();

                    throw new Exception(
                        "Vui lòng nhập mật khẩu."
                    );
                }

                // Gọi tầng BUS để xác thực tài khoản
                Result = BookingBUS.Login(
                    username,
                    password
                );

                // Kiểm tra kết quả đăng nhập
                if (Result == null)
                {
                    txtPassword.Clear();

                    txtPassword.Focus();

                    throw new Exception(
                        "Sai tài khoản hoặc mật khẩu."
                    );
                }

                // Đăng nhập thành công
                DialogResult = DialogResult.OK;
            });
        }

        #endregion
    }
}