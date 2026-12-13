using System;

namespace VanAnh.DTO
{
    internal sealed class Session
    {
        #region 1. Thông tin phiên đăng nhập

        // ID tài khoản đang đăng nhập
        internal long Id;

        // Họ và tên người dùng
        internal string Name;

        // Vai trò của người dùng
        internal string Role;

        #endregion


        #region 2. Kiểm tra vai trò

        // Kiểm tra người dùng có thuộc
        // một trong các vai trò được yêu cầu hay không
        internal bool Is(params string[] roles)
        {
            return Array.IndexOf(roles, Role) >= 0;
        }

        #endregion


        #region 3. Kiểm tra quyền truy cập

        // Yêu cầu người dùng phải có quyền
        // trước khi thực hiện thao tác
        internal void Require(params string[] roles)
        {
            if (!Is(roles))
            {
                throw new InvalidOperationException(
                    "Bạn không có quyền thực hiện thao tác này."
                );
            }
        }

        #endregion
    }
}