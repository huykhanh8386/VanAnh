namespace VanAnh.DTO
{
    internal sealed class StaffDTO
    {
        #region 1. Thông tin định danh

        // ID nhân viên
        public long Id;

        #endregion


        #region 2. Thông tin nhân viên

        // Tên đăng nhập
        public string Username;

        // Họ và tên nhân viên
        public string FullName;

        #endregion


        #region 3. Thông tin tài khoản

        // Vai trò của nhân viên trong hệ thống
        public string Role;

        // Mật khẩu nhân viên
        // Được băm tại tầng BUS trước khi lưu xuống database
        public string Password;

        #endregion
    }
}