using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class MainForm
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
            // =====================================
            // KHỞI TẠO CÁC CONTROL
            // =====================================

            this.lblBrand = new Label();
            this.lblWho = new Label();

            this.picBanner = new PictureBox();
            this.lblBanner = new Label();

            this.lblHero = new Label();
            this.lblStats = new Label();
            this.lblHelp = new Label();

            this.btnLogin = new Button();
            this.btnBook = new Button();
            this.btnTickets = new Button();

            this.btnVehicles = new Button();
            this.btnRoutes = new Button();
            this.btnTrips = new Button();

            this.btnStaff = new Button();
            this.btnOps = new Button();
            this.btnRevenue = new Button();

            this.btnPassword = new Button();
            this.btnLogout = new Button();

            ((System.ComponentModel.ISupportInitialize)
                (this.picBanner)).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TÊN THƯƠNG HIỆU
            // =====================================

            this.lblBrand.Name = "lblBrand";

            this.lblBrand.Location =
                new Point(20, 15);

            this.lblBrand.Size =
                new Size(1050, 44);

            this.lblBrand.Text =
                "VÂN ANH LIMOUSINE  |  HỆ THỐNG QUẢN LÝ";

            this.lblBrand.Font = new Font(
                "Segoe UI",
                22F,
                FontStyle.Bold
            );

            this.lblBrand.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // THÔNG TIN NGƯỜI ĐĂNG NHẬP
            // =====================================

            this.lblWho.Name = "lblWho";

            this.lblWho.Location =
                new Point(245, 72);

            this.lblWho.Size =
                new Size(820, 28);

            this.lblWho.Text =
                "Khách hàng • Không cần tài khoản";

            this.lblWho.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold
            );

            this.lblWho.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // BANNER MẶC ĐỊNH
            // =====================================

            this.lblBanner.Name = "lblBanner";

            this.lblBanner.Location =
                new Point(245, 110);

            this.lblBanner.Size =
                new Size(820, 250);

            this.lblBanner.BackColor =
                Color.FromArgb(19, 38, 61);

            this.lblBanner.ForeColor =
                Color.White;

            this.lblBanner.Font = new Font(
                "Segoe UI",
                25F,
                FontStyle.Bold
            );

            this.lblBanner.TextAlign =
                ContentAlignment.MiddleCenter;

            this.lblBanner.Text =
                "VÂN ANH LIMOUSINE\n" +
                "THANH HÓA – HÀ NỘI\n" +
                "LIMOUSINE VIP 24 PHÒNG";

            // =====================================
            // PICTUREBOX HIỂN THỊ ẢNH BANNER
            // =====================================

            this.picBanner.Name = "picBanner";

            this.picBanner.Location =
                new Point(245, 110);

            this.picBanner.Size =
                new Size(820, 250);

            this.picBanner.BackColor =
                Color.FromArgb(19, 38, 61);

            this.picBanner.SizeMode =
                PictureBoxSizeMode.Zoom;

            this.picBanner.TabStop = false;

            // =====================================
            // KHẨU HIỆU NHÀ XE
            // =====================================

            this.lblHero.Name = "lblHero";

            this.lblHero.Location =
                new Point(245, 375);

            this.lblHero.Size =
                new Size(820, 60);

            this.lblHero.Text =
                "HÀNH TRÌNH AN TOÀN – TIỆN NGHI";

            this.lblHero.Font = new Font(
                "Segoe UI",
                19F,
                FontStyle.Bold
            );

            this.lblHero.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // THỐNG KÊ TỔNG QUAN
            // =====================================

            this.lblStats.Name = "lblStats";

            this.lblStats.Location =
                new Point(245, 445);

            this.lblStats.Size =
                new Size(820, 55);

            this.lblStats.Text =
                "24 phòng | Thanh Hóa – Hà Nội";

            this.lblStats.Font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold
            );

            this.lblStats.ForeColor =
                Color.FromArgb(16, 133, 108);

            // =====================================
            // HƯỚNG DẪN SỬ DỤNG
            // =====================================

            this.lblHelp.Name = "lblHelp";

            this.lblHelp.Location =
                new Point(245, 510);

            this.lblHelp.Size =
                new Size(820, 70);

            this.lblHelp.Text =
                "Chọn chức năng ở menu bên trái để bắt đầu.";

            this.lblHelp.Font = new Font(
                "Segoe UI",
                11F
            );

            this.lblHelp.ForeColor =
                Color.FromArgb(85, 99, 115);

            // =====================================
            // NÚT ĐĂNG NHẬP NHÂN VIÊN
            // =====================================

            this.btnLogin.Name = "btnLogin";

            this.btnLogin.Location =
                new Point(20, 75);

            this.btnLogin.Size =
                new Size(205, 38);

            this.btnLogin.Text =
                "NHÂN VIÊN ĐĂNG NHẬP";

            this.btnLogin.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnLogin.ForeColor = Color.White;

            this.btnLogin.FlatStyle = FlatStyle.Flat;

            this.btnLogin.FlatAppearance.BorderSize = 0;

            this.btnLogin.UseVisualStyleBackColor = false;

            this.btnLogin.Cursor = Cursors.Hand;

            this.btnLogin.TabIndex = 0;

            this.btnLogin.Click +=
                new System.EventHandler(
                    this.btnLogin_Click
                );

            // =====================================
            // NÚT ĐẶT VÉ
            // =====================================

            this.btnBook.Name = "btnBook";

            this.btnBook.Location =
                new Point(20, 122);

            this.btnBook.Size =
                new Size(205, 38);

            this.btnBook.Text = "ĐẶT VÉ";

            this.btnBook.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnBook.ForeColor = Color.White;

            this.btnBook.FlatStyle = FlatStyle.Flat;

            this.btnBook.FlatAppearance.BorderSize = 0;

            this.btnBook.UseVisualStyleBackColor = false;

            this.btnBook.Cursor = Cursors.Hand;

            this.btnBook.TabIndex = 1;

            this.btnBook.Click +=
                new System.EventHandler(
                    this.btnBook_Click
                );

            // =====================================
            // NÚT QUẢN LÝ VÉ
            // =====================================

            this.btnTickets.Name = "btnTickets";

            this.btnTickets.Location =
                new Point(20, 167);

            this.btnTickets.Size =
                new Size(205, 38);

            this.btnTickets.Text = "QUẢN LÝ VÉ";

            this.btnTickets.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnTickets.ForeColor = Color.White;

            this.btnTickets.FlatStyle = FlatStyle.Flat;

            this.btnTickets.FlatAppearance.BorderSize = 0;

            this.btnTickets.UseVisualStyleBackColor = false;

            this.btnTickets.Cursor = Cursors.Hand;

            this.btnTickets.TabIndex = 2;

            this.btnTickets.Click +=
                new System.EventHandler(
                    this.btnTickets_Click
                );

            // =====================================
            // NÚT QUẢN LÝ PHƯƠNG TIỆN
            // =====================================

            this.btnVehicles.Name = "btnVehicles";

            this.btnVehicles.Location =
                new Point(20, 212);

            this.btnVehicles.Size =
                new Size(205, 38);

            this.btnVehicles.Text = "QUẢN LÝ XE";

            this.btnVehicles.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnVehicles.ForeColor = Color.White;

            this.btnVehicles.FlatStyle = FlatStyle.Flat;

            this.btnVehicles.FlatAppearance.BorderSize = 0;

            this.btnVehicles.UseVisualStyleBackColor = false;

            this.btnVehicles.Cursor = Cursors.Hand;

            this.btnVehicles.TabIndex = 3;

            this.btnVehicles.Click +=
                new System.EventHandler(
                    this.btnVehicles_Click
                );

            // =====================================
            // NÚT QUẢN LÝ TUYẾN ĐƯỜNG
            // =====================================

            this.btnRoutes.Name = "btnRoutes";

            this.btnRoutes.Location =
                new Point(20, 257);

            this.btnRoutes.Size =
                new Size(205, 38);

            this.btnRoutes.Text = "QUẢN LÝ TUYẾN";

            this.btnRoutes.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnRoutes.ForeColor = Color.White;

            this.btnRoutes.FlatStyle = FlatStyle.Flat;

            this.btnRoutes.FlatAppearance.BorderSize = 0;

            this.btnRoutes.UseVisualStyleBackColor = false;

            this.btnRoutes.Cursor = Cursors.Hand;

            this.btnRoutes.TabIndex = 4;

            this.btnRoutes.Click +=
                new System.EventHandler(
                    this.btnRoutes_Click
                );

            // =====================================
            // NÚT QUẢN LÝ CHUYẾN XE
            // =====================================

            this.btnTrips.Name = "btnTrips";

            this.btnTrips.Location =
                new Point(20, 302);

            this.btnTrips.Size =
                new Size(205, 38);

            this.btnTrips.Text = "QUẢN LÝ CHUYẾN";

            this.btnTrips.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnTrips.ForeColor = Color.White;

            this.btnTrips.FlatStyle = FlatStyle.Flat;

            this.btnTrips.FlatAppearance.BorderSize = 0;

            this.btnTrips.UseVisualStyleBackColor = false;

            this.btnTrips.Cursor = Cursors.Hand;

            this.btnTrips.TabIndex = 5;

            this.btnTrips.Click +=
                new System.EventHandler(
                    this.btnTrips_Click
                );

            // =====================================
            // NÚT QUẢN LÝ NHÂN VIÊN
            // =====================================

            this.btnStaff.Name = "btnStaff";

            this.btnStaff.Location =
                new Point(20, 347);

            this.btnStaff.Size =
                new Size(205, 38);

            this.btnStaff.Text = "NHÂN VIÊN";

            this.btnStaff.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnStaff.ForeColor = Color.White;

            this.btnStaff.FlatStyle = FlatStyle.Flat;

            this.btnStaff.FlatAppearance.BorderSize = 0;

            this.btnStaff.UseVisualStyleBackColor = false;

            this.btnStaff.Cursor = Cursors.Hand;

            this.btnStaff.TabIndex = 6;

            this.btnStaff.Click +=
                new System.EventHandler(
                    this.btnStaff_Click
                );

            // =====================================
            // NÚT ĐIỀU HÀNH CHUYẾN XE
            // =====================================

            this.btnOps.Name = "btnOps";

            this.btnOps.Location =
                new Point(20, 392);

            this.btnOps.Size =
                new Size(205, 38);

            this.btnOps.Text = "ĐIỀU HÀNH";

            this.btnOps.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnOps.ForeColor = Color.White;

            this.btnOps.FlatStyle = FlatStyle.Flat;

            this.btnOps.FlatAppearance.BorderSize = 0;

            this.btnOps.UseVisualStyleBackColor = false;

            this.btnOps.Cursor = Cursors.Hand;

            this.btnOps.TabIndex = 7;

            this.btnOps.Click +=
                new System.EventHandler(
                    this.btnOps_Click
                );

            // =====================================
            // NÚT THỐNG KÊ DOANH THU
            // =====================================

            this.btnRevenue.Name = "btnRevenue";

            this.btnRevenue.Location =
                new Point(20, 437);

            this.btnRevenue.Size =
                new Size(205, 38);

            this.btnRevenue.Text = "DOANH THU";

            this.btnRevenue.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnRevenue.ForeColor = Color.White;

            this.btnRevenue.FlatStyle = FlatStyle.Flat;

            this.btnRevenue.FlatAppearance.BorderSize = 0;

            this.btnRevenue.UseVisualStyleBackColor = false;

            this.btnRevenue.Cursor = Cursors.Hand;

            this.btnRevenue.TabIndex = 8;

            this.btnRevenue.Click +=
                new System.EventHandler(
                    this.btnRevenue_Click
                );

            // =====================================
            // NÚT ĐỔI MẬT KHẨU
            // =====================================

            this.btnPassword.Name = "btnPassword";

            this.btnPassword.Location =
                new Point(20, 482);

            this.btnPassword.Size =
                new Size(205, 38);

            this.btnPassword.Text = "ĐỔI MẬT KHẨU";

            this.btnPassword.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnPassword.ForeColor = Color.White;

            this.btnPassword.FlatStyle = FlatStyle.Flat;

            this.btnPassword.FlatAppearance.BorderSize = 0;

            this.btnPassword.UseVisualStyleBackColor = false;

            this.btnPassword.Cursor = Cursors.Hand;

            this.btnPassword.TabIndex = 9;

            this.btnPassword.Click +=
                new System.EventHandler(
                    this.btnPassword_Click
                );

            // =====================================
            // NÚT ĐĂNG XUẤT
            // =====================================

            this.btnLogout.Name = "btnLogout";

            this.btnLogout.Location =
                new Point(20, 540);

            this.btnLogout.Size =
                new Size(205, 38);

            this.btnLogout.Text = "ĐĂNG XUẤT";

            this.btnLogout.BackColor =
                Color.FromArgb(170, 48, 55);

            this.btnLogout.ForeColor = Color.White;

            this.btnLogout.FlatStyle = FlatStyle.Flat;

            this.btnLogout.FlatAppearance.BorderSize = 0;

            this.btnLogout.UseVisualStyleBackColor = false;

            this.btnLogout.Cursor = Cursors.Hand;

            this.btnLogout.TabIndex = 10;

            this.btnLogout.Click +=
                new System.EventHandler(
                    this.btnLogout_Click
                );

            // =====================================
            // CẤU HÌNH MAINFORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;

            this.Font = new Font(
                "Segoe UI",
                10F
            );

            this.BackColor =
                Color.FromArgb(239, 244, 249);

            this.ClientSize =
                new Size(1090, 600);

            this.Name = "MainForm";

            this.Text = "Vân Anh Limousine";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            // =====================================
            // THÊM CÁC LABEL VÀ BANNER
            // =====================================

            this.Controls.Add(this.lblBrand);

            this.Controls.Add(this.lblWho);

            this.Controls.Add(this.lblBanner);

            this.Controls.Add(this.picBanner);

            this.Controls.Add(this.lblHero);

            this.Controls.Add(this.lblStats);

            this.Controls.Add(this.lblHelp);

            // =====================================
            // THÊM CÁC NÚT CHỨC NĂNG
            // =====================================

            this.Controls.Add(this.btnLogin);

            this.Controls.Add(this.btnBook);

            this.Controls.Add(this.btnTickets);

            this.Controls.Add(this.btnVehicles);

            this.Controls.Add(this.btnRoutes);

            this.Controls.Add(this.btnTrips);

            this.Controls.Add(this.btnStaff);

            this.Controls.Add(this.btnOps);

            this.Controls.Add(this.btnRevenue);

            this.Controls.Add(this.btnPassword);

            this.Controls.Add(this.btnLogout);

            // =====================================
            // ĐĂNG KÝ SỰ KIỆN LOAD FORM
            // =====================================

            this.Load +=
                new System.EventHandler(
                    this.Form_Load
                );

            ((System.ComponentModel.ISupportInitialize)
                (this.picBanner)).EndInit();

            this.ResumeLayout(false);

            this.PerformLayout();
        }

        #endregion


        #region 3. Khai báo các Label

        private Label lblBrand;

        private Label lblWho;

        private Label lblBanner;

        private Label lblHero;

        private Label lblStats;

        private Label lblHelp;

        #endregion


        #region 4. Khai báo PictureBox

        private PictureBox picBanner;

        #endregion


        #region 5. Khai báo các Button

        private Button btnLogin;

        private Button btnBook;

        private Button btnTickets;

        private Button btnVehicles;

        private Button btnRoutes;

        private Button btnTrips;

        private Button btnStaff;

        private Button btnOps;

        private Button btnRevenue;

        private Button btnPassword;

        private Button btnLogout;

        #endregion
    }
}