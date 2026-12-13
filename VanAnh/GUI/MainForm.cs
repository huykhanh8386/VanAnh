using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class MainForm : Form
    {
        #region 1. Khai báo biến

        // Lưu thông tin người dùng đang đăng nhập
        private Session session;

        // Timer tự động kiểm tra chuyến quá giờ
        private Timer expiryTimer;

        // Thời gian kiểm tra: 30 giây
        private const int ExpiryInterval = 30000;

        #endregion


        #region 2. Khởi tạo Form

        public MainForm()
        {
            InitializeComponent();

            // Sự kiện khi Form được hiển thị
            Shown += MainForm_Shown;

            // Sự kiện khi đóng Form
            FormClosed += MainForm_FormClosed;
        }

        #endregion


        #region 3. Sự kiện Load Form

        private void Form_Load(object sender, EventArgs e)
        {
            // Không chạy nghiệp vụ trong Designer
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
            {
                return;
            }

            // Tải ảnh banner
            Ui.Safe(LoadBanner);

            // Khởi tạo Timer
            InitializeTimer();
        }

        private void MainForm_Shown(
            object sender,
            EventArgs e)
        {
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
            {
                return;
            }

            // Cập nhật giao diện theo quyền
            Ui.Safe(ApplyRole);
        }

        #endregion


        #region 4. Hiển thị banner nhà xe

        private void LoadBanner()
        {
            // Đường dẫn ảnh banner
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "home-banner.jpg"
            );

            // Hiển thị banner mặc định
            lblBanner.Visible = true;

            lblBanner.BringToFront();

            // Kiểm tra ảnh có tồn tại không
            if (!File.Exists(path))
            {
                return;
            }

            // Tạo bản sao ảnh để tránh khóa file
            using (var image = Image.FromFile(path))
            {
                var newImage = new Bitmap(image);

                if (picBanner.Image != null)
                {
                    picBanner.Image.Dispose();
                }

                picBanner.Image = newImage;
            }

            // Hiển thị banner
            lblBanner.Visible = false;

            picBanner.Visible = true;

            picBanner.BringToFront();
        }

        #endregion


        #region 5. Tự động đóng chuyến quá giờ

        private void InitializeTimer()
        {
            if (expiryTimer != null)
            {
                return;
            }

            expiryTimer = new Timer();

            expiryTimer.Interval = ExpiryInterval;

            expiryTimer.Tick += ExpiryTimer_Tick;

            expiryTimer.Start();
        }

        private void ExpiryTimer_Tick(
            object sender,
            EventArgs e)
        {
            // Chỉ Admin và điều phối
            // được cập nhật trạng thái chuyến
            if (session == null ||
                !session.Is("ADMIN", "DISPATCH"))
            {
                return;
            }

            try
            {
                // Đóng các chuyến đã quá giờ
                BookingBUS.CloseExpired();
            }
            catch (Exception ex)
            {
                // Ghi lỗi vào Output của Visual Studio
                System.Diagnostics.Debug.WriteLine(
                    "Lỗi cập nhật chuyến xe: " +
                    ex.Message
                );
            }
        }

        #endregion


        #region 6. Phân quyền người dùng

        private void ApplyRole()
        {
            bool isLoggedIn = session != null;

            // =====================================
            // THÔNG TIN NGƯỜI ĐĂNG NHẬP
            // =====================================

            lblWho.Text = !isLoggedIn

                ? "Khách hàng • Không cần tài khoản"

                : session.Name + " | " + session.Role;

            // =====================================
            // ĐĂNG NHẬP VÀ ĐĂNG XUẤT
            // =====================================

            btnLogin.Visible = !isLoggedIn;

            btnLogout.Visible = isLoggedIn;

            btnPassword.Visible = isLoggedIn;

            // =====================================
            // ĐẶT VÉ
            // =====================================

            btnBook.Visible =
                !isLoggedIn ||
                session.Is("ADMIN", "SELLER");

            // =====================================
            // QUẢN LÝ VÉ
            // =====================================

            btnTickets.Visible =
                isLoggedIn &&
                session.Is(
                    "ADMIN",
                    "SELLER",
                    "DISPATCH"
                );

            // =====================================
            // QUẢN LÝ PHƯƠNG TIỆN
            // =====================================

            btnVehicles.Visible =
                isLoggedIn &&
                session.Is("ADMIN", "DISPATCH");

            // =====================================
            // QUẢN LÝ TUYẾN ĐƯỜNG
            // =====================================

            btnRoutes.Visible =
                isLoggedIn &&
                session.Is("ADMIN", "DISPATCH");

            // =====================================
            // QUẢN LÝ CHUYẾN XE
            // =====================================

            btnTrips.Visible =
                isLoggedIn &&
                session.Is("ADMIN", "DISPATCH");

            // =====================================
            // QUẢN LÝ NHÂN VIÊN
            // =====================================

            btnStaff.Visible =
                isLoggedIn &&
                session.Is("ADMIN");

            // =====================================
            // THỐNG KÊ DOANH THU
            // =====================================

            btnRevenue.Visible =
                isLoggedIn &&
                session.Is("ADMIN");

            // =====================================
            // ĐIỀU HÀNH CHUYẾN XE
            // =====================================

            btnOps.Visible =
                isLoggedIn &&
                session.Is(
                    "ADMIN",
                    "DISPATCH",
                    "DRIVER",
                    "ASSISTANT"
                );

            // Sắp xếp lại menu
            ArrangeMenu();

            // Cập nhật số liệu thống kê
            LoadStatistics();
        }

        #endregion


        #region 7. Sắp xếp Menu

        private void ArrangeMenu()
        {
            int menuY = 75;

            // Danh sách nút theo thứ tự hiển thị
            Button[] buttons =
            {
                btnLogin,
                btnBook,
                btnTickets,
                btnVehicles,
                btnRoutes,
                btnTrips,
                btnStaff,
                btnOps,
                btnRevenue,
                btnPassword,
                btnLogout
            };

            foreach (Button button in buttons)
            {
                // Bỏ qua nút không có quyền truy cập
                if (!button.Visible)
                {
                    continue;
                }

                // Cập nhật vị trí nút
                button.Top = menuY;

                // Khoảng cách giữa các nút
                menuY += 45;
            }
        }

        #endregion


        #region 8. Thống kê tổng quan

        private void LoadStatistics()
        {
            // Nội dung mặc định của khách hàng
            lblStats.Text =
                "24 phòng | Thanh Hóa – Hà Nội";

            // Chỉ Admin và điều phối
            // được xem thống kê tổng quan
            if (session == null ||
                !session.Is("ADMIN", "DISPATCH"))
            {
                return;
            }

            // Lấy số liệu thống kê
            int[] statistics =
                CatalogBUS.Dashboard(session);

            // Kiểm tra dữ liệu trả về
            if (statistics == null ||
                statistics.Length < 3)
            {
                lblStats.Text =
                    "Chưa có dữ liệu thống kê.";

                return;
            }

            int totalVehicles = statistics[0];

            int totalTrips = statistics[1];

            int totalTickets = statistics[2];

            // Hiển thị số liệu lên giao diện
            lblStats.Text =
                "Xe hoạt động: " + totalVehicles +

                "   |   Chuyến hôm nay: " + totalTrips +

                "   |   Vé hôm nay: " + totalTickets;
        }

        #endregion


        #region 9. Mở Form chức năng và quay lại

        private void OpenPage(Form form)
        {
            if (form == null)
            {
                throw new ArgumentNullException(
                    nameof(form)
                );
            }

            using (form)
            {
                // =====================================
                // BỔ SUNG NÚT QUAY LẠI CHO FORM
                // =====================================

                Ui.AddBackButton(form);

                // Hiển thị Form chức năng
                form.ShowDialog(this);
            }

            // Sau khi người dùng bấm QUAY LẠI
            // cập nhật giao diện chính
            ApplyRole();
        }

        #endregion


        #region 10. Đăng nhập và đăng xuất

        // Đăng nhập nhân viên
        private void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                using (var form = new LoginForm())
                {
                    // =====================================
                    // THÊM NÚT QUAY LẠI CHO LOGINFORM
                    // =====================================

                    Ui.AddBackButton(form);

                    // Hiển thị giao diện đăng nhập
                    DialogResult result =
                        form.ShowDialog(this);

                    // Kiểm tra đăng nhập thành công
                    if (result == DialogResult.OK &&
                        form.Result != null)
                    {
                        // Nhận thông tin phiên đăng nhập
                        session = form.Result;

                        // Cập nhật quyền truy cập
                        ApplyRole();
                    }
                }
            });
        }

        // Đăng xuất tài khoản
        private void btnLogout_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Xác nhận trước khi đăng xuất
                if (!Ui.Confirm(
                    "Bạn có chắc chắn muốn đăng xuất?"))
                {
                    return;
                }

                // Xóa phiên đăng nhập
                session = null;

                // Trở về giao diện khách hàng
                ApplyRole();
            });
        }

        #endregion


        #region 11. Đặt vé và quản lý vé

        // Mở giao diện tìm chuyến và đặt vé
        private void btnBook_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new BookingForm(session)
                );
            });
        }

        // Mở giao diện quản lý vé
        private void btnTickets_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new TicketForm(session)
                );
            });
        }

        #endregion


        #region 12. Quản lý danh mục

        // Quản lý phương tiện
        private void btnVehicles_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new VehicleForm(session)
                );
            });
        }

        // Quản lý tuyến đường
        private void btnRoutes_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new RouteForm(session)
                );
            });
        }

        // Quản lý chuyến xe
        private void btnTrips_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new TripForm(session)
                );
            });
        }

        // Quản lý nhân viên
        private void btnStaff_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new StaffForm(session)
                );
            });
        }

        #endregion


        #region 13. Điều hành và doanh thu

        // Điều hành chuyến xe
        private void btnOps_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new OperationForm(session)
                );
            });
        }

        // Thống kê doanh thu
        private void btnRevenue_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new RevenueForm(session)
                );
            });
        }

        #endregion


        #region 14. Đổi mật khẩu

        private void btnPassword_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                OpenPage(
                    new PasswordForm(session)
                );
            });
        }

        #endregion


        #region 15. Giải phóng tài nguyên

        private void MainForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            // Dừng và giải phóng Timer
            if (expiryTimer != null)
            {
                expiryTimer.Stop();

                expiryTimer.Tick -= ExpiryTimer_Tick;

                expiryTimer.Dispose();

                expiryTimer = null;
            }

            // Giải phóng ảnh banner
            if (picBanner.Image != null)
            {
                Image image = picBanner.Image;

                picBanner.Image = null;

                image.Dispose();
            }

            // Xóa phiên đăng nhập
            session = null;
        }

        #endregion
    }
}