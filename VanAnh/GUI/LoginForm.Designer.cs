using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class LoginForm
    {
        #region 1. Quản lý tài nguyên

        private System.ComponentModel.IContainer
            components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #endregion


        #region 2. Khởi tạo giao diện

        private void InitializeComponent()
        {
            this.lblTitle = new Label();

            this.l1 = new Label();
            this.txtUser = new TextBox();

            this.l2 = new Label();
            this.txtPassword = new TextBox();

            this.chkShow = new CheckBox();
            this.btnLogin = new Button();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ ĐĂNG NHẬP
            // =====================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(400, 50);

            this.lblTitle.Text = "ĐĂNG NHẬP NHÂN VIÊN";

            this.lblTitle.Font = new Font(
                "Segoe UI",
                19F,
                FontStyle.Bold
            );

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            this.lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // =====================================
            // LABEL TÊN ĐĂNG NHẬP
            // =====================================

            this.l1.Name = "l1";
            this.l1.Location = new Point(30, 80);
            this.l1.Size = new Size(380, 25);

            this.l1.Text = "Tên đăng nhập";

            this.l1.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold
            );

            // =====================================
            // TEXTBOX TÊN ĐĂNG NHẬP
            // =====================================

            this.txtUser.Name = "txtUser";
            this.txtUser.Location = new Point(30, 108);
            this.txtUser.Size = new Size(380, 30);

            this.txtUser.Font = new Font(
                "Segoe UI",
                12F
            );

            this.txtUser.TabIndex = 0;

            // =====================================
            // LABEL MẬT KHẨU
            // =====================================

            this.l2.Name = "l2";
            this.l2.Location = new Point(30, 147);
            this.l2.Size = new Size(380, 25);

            this.l2.Text = "Mật khẩu";

            this.l2.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold
            );

            // =====================================
            // TEXTBOX MẬT KHẨU
            // =====================================

            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new Point(30, 175);
            this.txtPassword.Size = new Size(380, 30);

            this.txtPassword.Font = new Font(
                "Segoe UI",
                12F
            );

            this.txtPassword.UseSystemPasswordChar = true;

            this.txtPassword.TabIndex = 1;

            // =====================================
            // CHECKBOX HIỆN MẬT KHẨU
            // =====================================

            this.chkShow.Name = "chkShow";
            this.chkShow.Location = new Point(30, 215);
            this.chkShow.Size = new Size(220, 28);

            this.chkShow.Text = "Hiện mật khẩu";

            this.chkShow.Font = new Font(
                "Segoe UI",
                10F
            );

            this.chkShow.Cursor = Cursors.Hand;

            this.chkShow.TabIndex = 2;

            this.chkShow.CheckedChanged +=
                new System.EventHandler(
                    this.chkShow_Click
                );

            // =====================================
            // NÚT ĐĂNG NHẬP
            // =====================================

            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Location = new Point(30, 260);
            this.btnLogin.Size = new Size(380, 42);

            this.btnLogin.Text = "ĐĂNG NHẬP";

            this.btnLogin.Font = new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold
            );

            this.btnLogin.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnLogin.ForeColor = Color.White;

            this.btnLogin.FlatStyle = FlatStyle.Flat;

            this.btnLogin.FlatAppearance.BorderSize = 0;

            this.btnLogin.UseVisualStyleBackColor = false;

            this.btnLogin.Cursor = Cursors.Hand;

            this.btnLogin.TabIndex = 3;

            this.btnLogin.Click +=
                new System.EventHandler(
                    this.btnLogin_Click
                );

            // =====================================
            // CẤU HÌNH LOGINFORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;

            this.Font = new Font(
                "Segoe UI",
                10F
            );

            this.BackColor =
                Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(440, 330);

            this.Name = "LoginForm";

            this.Text = "Đăng nhập nhân viên";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.AcceptButton = this.btnLogin;

            // =====================================
            // THÊM CONTROL VÀO FORM
            // =====================================

            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.l1);
            this.Controls.Add(this.txtUser);

            this.Controls.Add(this.l2);
            this.Controls.Add(this.txtPassword);

            this.Controls.Add(this.chkShow);
            this.Controls.Add(this.btnLogin);

            this.Load +=
                new System.EventHandler(
                    this.Form_Load
                );

            this.ResumeLayout(false);

            this.PerformLayout();
        }

        #endregion


        #region 3. Khai báo các Control

        private Label lblTitle;

        private Label l1;
        private TextBox txtUser;

        private Label l2;
        private TextBox txtPassword;

        private CheckBox chkShow;

        private Button btnLogin;

        #endregion
    }
}