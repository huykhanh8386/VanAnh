using System;
using System.Configuration;
using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace VanAnh.DAL
{
    internal static class Db
    {
        #region 1. Cấu hình kết nối cơ sở dữ liệu

        // Tên Connection String trong App.config
        private const string ConnectionName = "VanAnhDb";

        #endregion


        #region 2. Mở kết nối PostgreSQL

        internal static NpgsqlConnection Open()
        {
            // Lấy chuỗi kết nối từ App.config
            var config = ConfigurationManager
                .ConnectionStrings[ConnectionName];

            // Kiểm tra cấu hình kết nối
            if (config == null)
            {
                throw new InvalidOperationException(
                    "Thiếu cấu hình VanAnhDb trong App.config."
                );
            }

            // Kiểm tra chuỗi kết nối
            if (string.IsNullOrWhiteSpace(
                config.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Chuỗi kết nối PostgreSQL không được để trống."
                );
            }

            // Khởi tạo đối tượng kết nối PostgreSQL
            var connection = new NpgsqlConnection(
                config.ConnectionString
            );

            try
            {
                // Mở kết nối
                connection.Open();

                return connection;
            }
            catch
            {
                // Giải phóng kết nối nếu xảy ra lỗi
                connection.Dispose();

                throw;
            }
        }

        #endregion


        #region 3. Khởi tạo câu lệnh SQL

        internal static NpgsqlCommand Command(
            NpgsqlConnection c,
            NpgsqlTransaction tx,
            string sql,
            params object[] args)
        {
            // Kiểm tra đối tượng kết nối
            if (c == null)
            {
                throw new ArgumentNullException(
                    nameof(c)
                );
            }

            // Kiểm tra nội dung câu lệnh SQL
            if (string.IsNullOrWhiteSpace(sql))
            {
                throw new ArgumentException(
                    "Câu lệnh SQL không được để trống."
                );
            }

            // Tham số phải gồm các cặp tên và giá trị
            if (args == null || args.Length % 2 != 0)
            {
                throw new ArgumentException(
                    "Tham số SQL phải gồm các cặp tên và giá trị."
                );
            }

            // Khởi tạo câu lệnh PostgreSQL
            var command = new NpgsqlCommand(
                sql,
                c,
                tx
            );

            try
            {
                // Duyệt danh sách tham số
                for (int i = 0; i < args.Length; i += 2)
                {
                    string name = args[i] as string;

                    object value = args[i + 1];

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        throw new ArgumentException(
                            "Tên tham số SQL không hợp lệ."
                        );
                    }

                    // Thêm tham số vào câu lệnh
                    AddParameter(
                        command,
                        name,
                        value
                    );
                }

                return command;
            }
            catch
            {
                command.Dispose();

                throw;
            }
        }

        #endregion


        #region 4. Xử lý tham số SQL

        private static void AddParameter(
            NpgsqlCommand command,
            string name,
            object value)
        {
            // =====================================
            // TRƯỜNG HỢP 1. GIÁ TRỊ NULL
            // =====================================

            if (value == null || value == DBNull.Value)
            {
                // Giữ quy ước hiện tại:
                // u là seller_id kiểu BIGINT khi nhận NULL;
                // các tham số NULL còn lại sử dụng TEXT.

                NpgsqlDbType dataType =
                    name == "u"

                    ? NpgsqlDbType.Bigint

                    : NpgsqlDbType.Text;

                var parameter = new NpgsqlParameter(
                    name,
                    dataType
                );

                parameter.Value = DBNull.Value;

                command.Parameters.Add(parameter);
            }

            // =====================================
            // TRƯỜNG HỢP 2. KIỂU DATETIME
            // =====================================

            else if (value is DateTime)
            {
                // Chuyển DateTime về dạng Unspecified
                // để tương thích với TIMESTAMP PostgreSQL

                DateTime date = DateTime.SpecifyKind(
                    (DateTime)value,
                    DateTimeKind.Unspecified
                );

                command.Parameters.AddWithValue(
                    name,
                    NpgsqlDbType.Timestamp,
                    date
                );
            }

            // =====================================
            // TRƯỜNG HỢP 3. CÁC KIỂU DỮ LIỆU KHÁC
            // =====================================

            else
            {
                command.Parameters.AddWithValue(
                    name,
                    value
                );
            }
        }

        #endregion


        #region 5. Truy vấn danh sách dữ liệu

        // Sử dụng cho các câu lệnh SELECT
        // Trả về DataTable để hiển thị trên DataGridView

        internal static DataTable Query(
            string sql,
            params object[] args)
        {
            using (var connection = Open())

            using (var command = Command(
                connection,
                null,
                sql,
                args))

            using (var adapter = new NpgsqlDataAdapter(
                command))
            {
                // Khởi tạo bảng dữ liệu
                DataTable table = new DataTable();

                // Đổ dữ liệu từ PostgreSQL vào DataTable
                adapter.Fill(table);

                return table;
            }
        }

        #endregion


        #region 6. Truy vấn một giá trị duy nhất

        // Sử dụng cho các câu lệnh:
        // SELECT COUNT(*)
        // SELECT SUM(...)
        // SELECT fare
        // SELECT current_database()

        internal static object Scalar(
            string sql,
            params object[] args)
        {
            using (var connection = Open())

            using (var command = Command(
                connection,
                null,
                sql,
                args))
            {
                // Lấy giá trị cột đầu tiên của dòng đầu tiên
                return command.ExecuteScalar();
            }
        }

        #endregion


        #region 7. Thêm, sửa, xóa dữ liệu

        // Sử dụng cho các câu lệnh:
        // INSERT
        // UPDATE
        // DELETE
        //
        // Trả về số dòng dữ liệu bị tác động.

        internal static int Exec(
            string sql,
            params object[] args)
        {
            using (var connection = Open())

            using (var command = Command(
                connection,
                null,
                sql,
                args))
            {
                // Thực hiện câu lệnh SQL
                int affectedRows =
                    command.ExecuteNonQuery();

                return affectedRows;
            }
        }

        #endregion
    }
}