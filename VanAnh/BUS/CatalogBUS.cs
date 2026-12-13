using System;
using System.Data;
using System.Linq;
using VanAnh.DTO;
using VanAnh.DAL;

namespace VanAnh.BUS
{
    internal static class CatalogBUS
    {
        #region 1. Kiểm tra kết nối cơ sở dữ liệu

        internal static void TestConnection()
        {
            CatalogDAL.TestConnection();
        }

        #endregion


        #region 2. Kiểm tra dữ liệu và phân quyền

        // Kiểm tra các trường thông tin bắt buộc
        private static void Required(params string[] values)
        {
            if (values.Any(string.IsNullOrWhiteSpace))
            {
                throw new Exception(
                    "Hãy điền đủ thông tin bắt buộc."
                );
            }
        }

        // Kiểm tra quyền quản trị và điều phối
        private static void Dispatch(Session s)
        {
            if (s == null)
            {
                throw new Exception(
                    "Bạn chưa đăng nhập."
                );
            }

            s.Require("ADMIN", "DISPATCH");
        }

        #endregion


        #region 3. Quản lý phương tiện

        // Lấy danh sách phương tiện
        internal static DataTable Vehicles(Session s)
        {
            Dispatch(s);

            return CatalogDAL.Vehicles();
        }

        // Thêm mới hoặc cập nhật phương tiện
        internal static void SaveVehicle(
            Session s,
            VehicleDTO v)
        {
            Dispatch(s);

            if (v == null)
            {
                throw new Exception(
                    "Thông tin phương tiện không hợp lệ."
                );
            }

            Required(v.Plate, v.Model);

            // Chuẩn hóa biển số và tên phương tiện
            v.Plate = v.Plate.Trim().ToUpperInvariant();
            v.Model = v.Model.Trim();

            CatalogDAL.SaveVehicle(v);
        }

        // Thay đổi trạng thái hoạt động của phương tiện
        internal static void ToggleVehicle(
            Session s,
            long id)
        {
            Dispatch(s);

            CatalogDAL.ToggleVehicle(id);
        }

        // Lấy danh sách phương tiện cho ComboBox
        internal static DataTable VehicleOptions(Session s)
        {
            Dispatch(s);

            return CatalogDAL.VehicleOptions();
        }

        #endregion


        #region 4. Quản lý tuyến đường

        // Lấy danh sách tuyến đường
        internal static DataTable Routes(Session s)
        {
            Dispatch(s);

            return CatalogDAL.Routes();
        }

        // Thêm mới hoặc cập nhật tuyến đường
        internal static void SaveRoute(
            Session s,
            RouteDTO r)
        {
            Dispatch(s);

            if (r == null)
            {
                throw new Exception(
                    "Thông tin tuyến đường không hợp lệ."
                );
            }

            Required(r.Origin, r.Destination);

            // Chuẩn hóa dữ liệu
            r.Origin = r.Origin.Trim();
            r.Destination = r.Destination.Trim();

            // Kiểm tra điểm đi và điểm đến
            if (string.Equals(
                r.Origin,
                r.Destination,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Điểm đi và điểm đến không được trùng nhau."
                );
            }

            // Kiểm tra giá vé
            if (r.Fare <= 0)
            {
                throw new Exception(
                    "Giá vé phải lớn hơn 0."
                );
            }

            // Kiểm tra thời gian di chuyển
            if (r.DurationMin <= 0)
            {
                throw new Exception(
                    "Thời gian di chuyển phải lớn hơn 0."
                );
            }

            CatalogDAL.SaveRoute(r);
        }

        // Thay đổi trạng thái hoạt động của tuyến đường
        internal static void ToggleRoute(
            Session s,
            long id)
        {
            Dispatch(s);

            CatalogDAL.ToggleRoute(id);
        }

        // Lấy danh sách tuyến đường cho ComboBox
        internal static DataTable RouteOptions(Session s)
        {
            Dispatch(s);

            return CatalogDAL.RouteOptions();
        }

        // Lấy giá vé mặc định của tuyến đường
        internal static decimal RouteFare(
            Session s,
            long id)
        {
            Dispatch(s);

            return CatalogDAL.RouteFare(id);
        }

        #endregion


        #region 5. Quản lý nhân viên

        // Lấy danh sách nhân viên
        internal static DataTable Staff(Session s)
        {
            s.Require("ADMIN");

            return CatalogDAL.Staff();
        }

        // Thêm mới hoặc cập nhật nhân viên
        internal static void SaveStaff(
            Session s,
            StaffDTO u)
        {
            s.Require("ADMIN");

            if (u == null)
            {
                throw new Exception(
                    "Thông tin nhân viên không hợp lệ."
                );
            }

            Required(
                u.Username,
                u.FullName,
                u.Role
            );

            // Danh sách vai trò hợp lệ
            string[] validRoles =
            {
                "ADMIN",
                "SELLER",
                "DISPATCH",
                "DRIVER",
                "ASSISTANT"
            };

            // Kiểm tra vai trò nhân viên
            if (!validRoles.Contains(u.Role))
            {
                throw new Exception(
                    "Vai trò không hợp lệ."
                );
            }

            // Không cho phép Admin tự bỏ quyền
            if (u.Id == s.Id && u.Role != "ADMIN")
            {
                throw new Exception(
                    "Không được tự bỏ quyền ADMIN."
                );
            }

            // Kiểm tra mật khẩu khi tạo tài khoản
            // hoặc cập nhật mật khẩu mới
            bool requirePassword =
                u.Id == 0 ||
                !string.IsNullOrEmpty(u.Password);

            if (requirePassword &&
                (u.Password ?? "").Length < 8)
            {
                throw new Exception(
                    "Mật khẩu phải từ 8 ký tự."
                );
            }

            // Chuẩn hóa thông tin nhân viên
            u.Username = u.Username
                .Trim()
                .ToLowerInvariant();

            u.FullName = u.FullName.Trim();

            // Mã hóa băm mật khẩu trước khi lưu
            u.Password =
                string.IsNullOrEmpty(u.Password)
                    ? null
                    : Passwords.Hash(u.Password);

            CatalogDAL.SaveStaff(u);
        }

        // Khóa hoặc mở khóa tài khoản nhân viên
        internal static void ToggleStaff(
            Session s,
            long id)
        {
            s.Require("ADMIN");

            if (id == s.Id)
            {
                throw new Exception(
                    "Không được khóa tài khoản đang đăng nhập."
                );
            }

            CatalogDAL.ToggleStaff(id);
        }

        // Lấy danh sách nhân viên theo vai trò
        // Sử dụng cho ComboBox tài xế và phụ xe
        internal static DataTable StaffOptions(
            Session s,
            string role)
        {
            Dispatch(s);

            return CatalogDAL.StaffOptions(role);
        }

        #endregion


        #region 6. Quản lý chuyến xe

        // Lấy danh sách chuyến xe theo ngày
        internal static DataTable Trips(
            Session s,
            DateTime d)
        {
            Dispatch(s);

            return CatalogDAL.Trips(d);
        }

        // Thêm mới hoặc cập nhật chuyến xe
        internal static void SaveTrip(
            Session s,
            TripDTO t)
        {
            Dispatch(s);

            if (t == null)
            {
                throw new Exception(
                    "Thông tin chuyến xe không hợp lệ."
                );
            }

            // Kiểm tra tuyến đường
            if (t.RouteId <= 0)
            {
                throw new Exception(
                    "Vui lòng chọn tuyến đường."
                );
            }

            // Kiểm tra phương tiện
            if (t.VehicleId <= 0)
            {
                throw new Exception(
                    "Vui lòng chọn phương tiện."
                );
            }

            // Kiểm tra giá vé
            if (t.Fare <= 0)
            {
                throw new Exception(
                    "Giá vé phải lớn hơn 0."
                );
            }

            // Lưu chuyến xe xuống cơ sở dữ liệu
            CatalogDAL.SaveTrip(t);
        }

        // Ngừng mở bán chuyến xe
        internal static void StopTrip(
            Session s,
            long id)
        {
            Dispatch(s);

            int result = CatalogDAL.StopTrip(id);

            if (result != 1)
            {
                throw new Exception(
                    "Chỉ ngừng bán chuyến chưa đón khách."
                );
            }
        }

        #endregion


        #region 7. Quản lý mật khẩu

        // Thay đổi mật khẩu tài khoản đang đăng nhập
        internal static void ChangePassword(
            Session s,
            string old,
            string next)
        {
            if (s == null)
            {
                throw new Exception(
                    "Bạn chưa đăng nhập."
                );
            }

            // Kiểm tra mật khẩu mới
            if (string.IsNullOrEmpty(next) ||
                next.Length < 8)
            {
                throw new Exception(
                    "Mật khẩu mới phải từ 8 ký tự."
                );
            }

            // Lấy mật khẩu băm hiện tại
            string hash = CatalogDAL.PasswordHash(s.Id);

            // Xác thực mật khẩu cũ
            if (hash == null ||
                !Passwords.Verify(old, hash))
            {
                throw new Exception(
                    "Mật khẩu hiện tại không đúng."
                );
            }

            // Băm mật khẩu mới
            string newHash = Passwords.Hash(next);

            // Cập nhật mật khẩu xuống PostgreSQL
            int result = CatalogDAL.ChangePassword(
                s.Id,
                hash,
                newHash
            );

            if (result != 1)
            {
                throw new Exception(
                    "Tài khoản đã thay đổi."
                );
            }
        }

        #endregion


        #region 8. Thống kê tổng quan hệ thống

        // Lấy số liệu tổng quan cho Dashboard
        internal static int[] Dashboard(Session s)
        {
            Dispatch(s);

            return CatalogDAL.Dashboard();
        }

        #endregion
    }
}