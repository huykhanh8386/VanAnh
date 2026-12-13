using System;
using System.Security.Cryptography;

namespace VanAnh.BUS
{
    internal static class Passwords
    {
        #region 1. Cấu hình thuật toán băm mật khẩu

        // Số vòng lặp của thuật toán PBKDF2
        private const int Iterations = 100000;

        // Kích thước Salt: 16 byte
        private const int SaltSize = 16;

        // Kích thước Hash: 32 byte
        private const int HashSize = 32;

        #endregion


        #region 2. Băm mật khẩu

        internal static string Hash(string password)
        {
            // Kiểm tra mật khẩu đầu vào
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException(
                    "Mật khẩu không được để trống."
                );
            }

            // Khởi tạo Salt
            byte[] salt = new byte[SaltSize];

            // Sinh Salt ngẫu nhiên
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Băm mật khẩu bằng PBKDF2-SHA256
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                // Chuyển Salt và Hash sang Base64
                string saltBase64 =
                    Convert.ToBase64String(salt);

                string hashBase64 =
                    Convert.ToBase64String(hash);

                // Định dạng lưu trong PostgreSQL:
                // Iterations:Salt:Hash
                return Iterations + ":" +
                       saltBase64 + ":" +
                       hashBase64;
            }
        }

        #endregion


        #region 3. Xác thực mật khẩu

        internal static bool Verify(
            string password,
            string hash)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(hash))
            {
                return false;
            }

            try
            {
                // Tách chuỗi mật khẩu đã băm
                string[] parts = hash.Split(':');

                // Chuỗi hợp lệ phải gồm 3 thành phần
                if (parts.Length != 3)
                {
                    return false;
                }

                // Lấy số vòng lặp
                int iterations;

                if (!int.TryParse(parts[0], out iterations))
                {
                    return false;
                }

                if (iterations <= 0 ||
                    iterations > 2000000)
                {
                    return false;
                }

                // Giải mã Salt từ Base64
                byte[] salt =
                    Convert.FromBase64String(parts[1]);

                // Giải mã Hash từ Base64
                byte[] expectedHash =
                    Convert.FromBase64String(parts[2]);

                // Kiểm tra kích thước dữ liệu
                if (salt.Length != SaltSize ||
                    expectedHash.Length != HashSize)
                {
                    return false;
                }

                // Băm lại mật khẩu người dùng nhập
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256))
                {
                    byte[] actualHash =
                        pbkdf2.GetBytes(expectedHash.Length);

                    // So sánh hai giá trị Hash
                    return CompareHashes(
                        actualHash,
                        expectedHash
                    );
                }
            }
            catch
            {
                // Mật khẩu hoặc dữ liệu Hash không hợp lệ
                return false;
            }
        }

        #endregion


        #region 4. So sánh giá trị Hash

        private static bool CompareHashes(
            byte[] actualHash,
            byte[] expectedHash)
        {
            if (actualHash == null ||
                expectedHash == null)
            {
                return false;
            }

            if (actualHash.Length != expectedHash.Length)
            {
                return false;
            }

            int difference = 0;

            // So sánh toàn bộ byte,
            // không dừng ngay khi gặp byte khác nhau
            for (int i = 0; i < actualHash.Length; i++)
            {
                difference |=
                    actualHash[i] ^ expectedHash[i];
            }

            return difference == 0;
        }

        #endregion
    }
}