using System;
using System.Data;
using VanAnh.DTO;

namespace VanAnh.DAL
{
    internal static class CatalogDAL
    {
        #region 1. Kiểm tra kết nối cơ sở dữ liệu

        internal static void TestConnection()
        {
            // Kiểm tra tên cơ sở dữ liệu đang kết nối
            string db = Convert.ToString(
                Db.Scalar("SELECT current_database()")
            );

            if (db != "vananh")
            {
                throw new Exception(
                    "Đang kết nối database " + db +
                    "; cần vananh."
                );
            }

            // Danh sách bảng và View bắt buộc
            string[] requiredTables =
            {
                "staff",
                "vehicles",
                "routes",
                "trips",
                "tickets",
                "trip_view"
            };

            // Kiểm tra sự tồn tại của từng bảng
            foreach (string name in requiredTables)
            {
                var exists = Db.Scalar(
                    "SELECT to_regclass(@n)::text",
                    "n", "public." + name
                );

                if (exists == null || exists == DBNull.Value)
                {
                    throw new Exception(
                        "Thiếu " + name +
                        ". Chạy ScriptDB.sql trong database vananh."
                    );
                }
            }
        }

        #endregion


        #region 2. Quản lý phương tiện

        // Lấy danh sách toàn bộ phương tiện
        internal static DataTable Vehicles()
        {
            string sql = @"
                SELECT
                    id,
                    plate,
                    model,
                    capacity,
                    active

                FROM vehicles

                ORDER BY plate";

            return Db.Query(sql);
        }

        // Thêm mới hoặc cập nhật phương tiện
        internal static void SaveVehicle(VehicleDTO v)
        {
            if (v.Id == 0)
            {
                // Thêm phương tiện mới
                string sql = @"
                    INSERT INTO vehicles
                    (
                        plate,
                        model
                    )
                    VALUES
                    (
                        @p,
                        @m
                    )";

                Db.Exec(
                    sql,
                    "p", v.Plate,
                    "m", v.Model
                );
            }
            else
            {
                // Cập nhật phương tiện hiện có
                string sql = @"
                    UPDATE vehicles

                    SET
                        plate = @p,
                        model = @m

                    WHERE id = @i";

                Db.Exec(
                    sql,
                    "p", v.Plate,
                    "m", v.Model,
                    "i", v.Id
                );
            }
        }

        // Thay đổi trạng thái hoạt động của xe
        internal static void ToggleVehicle(long id)
        {
            string sql = @"
                UPDATE vehicles

                SET active = NOT active

                WHERE id = @i";

            Db.Exec(sql, "i", id);
        }

        // Lấy danh sách phương tiện đang hoạt động
        // Sử dụng cho ComboBox khi lập chuyến xe
        internal static DataTable VehicleOptions()
        {
            string sql = @"
                SELECT
                    id,
                    plate || ' - ' || model AS label

                FROM vehicles

                WHERE active = TRUE

                ORDER BY plate";

            return Db.Query(sql);
        }

        #endregion


        #region 3. Quản lý tuyến đường

        // Lấy danh sách toàn bộ tuyến đường
        internal static DataTable Routes()
        {
            string sql = @"
                SELECT
                    id,
                    origin,
                    destination,
                    fare,
                    duration_min,
                    active

                FROM routes

                ORDER BY origin, destination";

            return Db.Query(sql);
        }

        // Thêm mới hoặc cập nhật tuyến đường
        internal static void SaveRoute(RouteDTO r)
        {
            if (r.Id == 0)
            {
                // Thêm tuyến đường mới
                string sql = @"
                    INSERT INTO routes
                    (
                        origin,
                        destination,
                        fare,
                        duration_min
                    )
                    VALUES
                    (
                        @o,
                        @e,
                        @p,
                        @m
                    )";

                Db.Exec(
                    sql,
                    "o", r.Origin,
                    "e", r.Destination,
                    "p", r.Fare,
                    "m", r.DurationMin
                );
            }
            else
            {
                // Cập nhật thông tin tuyến đường
                string sql = @"
                    UPDATE routes

                    SET
                        origin = @o,
                        destination = @e,
                        fare = @p,
                        duration_min = @m

                    WHERE id = @i";

                Db.Exec(
                    sql,
                    "o", r.Origin,
                    "e", r.Destination,
                    "p", r.Fare,
                    "m", r.DurationMin,
                    "i", r.Id
                );
            }
        }

        // Thay đổi trạng thái hoạt động của tuyến
        internal static void ToggleRoute(long id)
        {
            string sql = @"
                UPDATE routes

                SET active = NOT active

                WHERE id = @i";

            Db.Exec(sql, "i", id);
        }

        // Lấy danh sách tuyến đang hoạt động
        // Sử dụng cho ComboBox quản lý chuyến xe
        internal static DataTable RouteOptions()
        {
            string sql = @"
                SELECT
                    id,
                    origin || ' → ' || destination AS label

                FROM routes

                WHERE active = TRUE

                ORDER BY origin";

            return Db.Query(sql);
        }

        // Lấy giá vé mặc định theo ID tuyến đường
        internal static decimal RouteFare(long id)
        {
            string sql = @"
                SELECT fare

                FROM routes

                WHERE id = @i";

            object result = Db.Scalar(
                sql,
                "i", id
            );

            if (result == null || result == DBNull.Value)
            {
                throw new Exception(
                    "Không tìm thấy giá vé của tuyến đường."
                );
            }

            return Convert.ToDecimal(result);
        }

        #endregion


        #region 4. Quản lý nhân viên

        // Lấy danh sách toàn bộ nhân viên
        internal static DataTable Staff()
        {
            string sql = @"
                SELECT
                    id,
                    username,
                    full_name,
                    role,
                    active

                FROM staff

                ORDER BY username";

            return Db.Query(sql);
        }

        // Thêm mới hoặc cập nhật nhân viên
        internal static void SaveStaff(StaffDTO u)
        {
            if (u.Id == 0)
            {
                // Tạo tài khoản nhân viên mới
                string sql = @"
                    INSERT INTO staff
                    (
                        username,
                        full_name,
                        role,
                        password_hash
                    )
                    VALUES
                    (
                        @u,
                        @n,
                        @r,
                        @p
                    )";

                Db.Exec(
                    sql,
                    "u", u.Username,
                    "n", u.FullName,
                    "r", u.Role,
                    "p", u.Password
                );
            }
            else
            {
                // Cập nhật tài khoản nhân viên
                // Giữ nguyên mật khẩu nếu không nhập mật khẩu mới
                string sql = @"
                    UPDATE staff

                    SET
                        username = @u,
                        full_name = @n,
                        role = @r,

                        password_hash = COALESCE(
                            CAST(@p AS text),
                            password_hash
                        )

                    WHERE id = @i";

                Db.Exec(
                    sql,
                    "u", u.Username,
                    "n", u.FullName,
                    "r", u.Role,
                    "p", (object)u.Password ?? DBNull.Value,
                    "i", u.Id
                );
            }
        }

        // Khóa hoặc mở khóa tài khoản nhân viên
        internal static void ToggleStaff(long id)
        {
            string sql = @"
                UPDATE staff

                SET active = NOT active

                WHERE id = @i";

            Db.Exec(sql, "i", id);
        }

        // Lấy danh sách nhân viên theo vai trò
        // Dùng để phân công tài xế và phụ xe
        internal static DataTable StaffOptions(string role)
        {
            string sql = @"
                SELECT
                    CAST(0 AS bigint) AS id,
                    '-- Chưa phân công --' AS label

                UNION ALL

                SELECT
                    id,
                    full_name || ' (' || username || ')'

                FROM staff

                WHERE active = TRUE
                AND role = @r

                ORDER BY id";

            return Db.Query(
                sql,
                "r", role
            );
        }

        #endregion


        #region 5. Quản lý chuyến xe

        // Lấy danh sách chuyến xe theo ngày
        internal static DataTable Trips(DateTime date)
        {
            string sql = @"
                SELECT
                    id,

                    origin || ' → ' ||
                    destination AS ""Tuyến"",

                    plate AS ""Biển số"",

                    depart_at AS ""Giờ đi"",

                    arrive_at AS ""Giờ đến"",

                    fare AS ""Giá vé"",

                    effective_status AS ""Trạng thái"",

                    available AS ""Còn trống""

                FROM trip_view

                WHERE depart_at >= @d

                AND depart_at <
                    (@d + INTERVAL '1 day')

                ORDER BY depart_at";

            return Db.Query(
                sql,
                "d", date.Date
            );
        }

        // Ngừng mở bán chuyến xe
        internal static int StopTrip(long id)
        {
            string sql = @"
                UPDATE trips

                SET status = 'CLOSED'

                WHERE id = @i
                AND status = 'SCHEDULED'";

            return Db.Exec(
                sql,
                "i", id
            );
        }

        // Thêm mới hoặc cập nhật chuyến xe
        internal static void SaveTrip(TripDTO t)
        {
            using (var connection = Db.Open())

            using (var transaction = connection.BeginTransaction(
                IsolationLevel.ReadCommitted))
            {
                // =====================================
                // BƯỚC 1. KHÓA NGHIỆP VỤ LẬP LỊCH
                // =====================================

                // Ngăn nhiều thao tác SaveTrip lập lịch
                // trùng phương tiện hoặc nhân sự cùng lúc
                using (var lockCmd = Db.Command(
                    connection,
                    transaction,
                    "SELECT pg_advisory_xact_lock(5600148::bigint)"))
                {
                    lockCmd.ExecuteScalar();
                }

                // =====================================
                // BƯỚC 2. KHÓA CHUYẾN ĐANG CHỈNH SỬA
                // =====================================

                if (t.Id != 0)
                {
                    string lockSql = @"
                        SELECT id

                        FROM trips

                        WHERE id = @i

                        FOR UPDATE";

                    using (var rowLock = Db.Command(
                        connection,
                        transaction,
                        lockSql,
                        "i", t.Id))
                    {
                        rowLock.ExecuteScalar();
                    }
                }

                // =====================================
                // BƯỚC 3. KIỂM TRA DỮ LIỆU ĐẦU VÀO
                // =====================================

                string sql = @"

                    WITH input AS
                    (
                        SELECT
                            r.id AS route_id,

                            v.id AS vehicle_id,

                            CAST(@d AS timestamp) AS dep,

                            (
                                @d + r.duration_min
                                * INTERVAL '1 minute'
                            ) AS arr

                        FROM routes r

                        CROSS JOIN vehicles v

                        WHERE r.id = @r
                        AND v.id = @v

                        AND r.active = TRUE
                        AND v.active = TRUE

                        AND @d > " + BookingDAL.Now + @"

                        AND
                        (
                            @driver = 0

                            OR EXISTS
                            (
                                SELECT 1

                                FROM staff

                                WHERE id = @driver
                                AND active = TRUE
                                AND role = 'DRIVER'
                            )
                        )

                        AND
                        (
                            @assistant = 0

                            OR EXISTS
                            (
                                SELECT 1

                                FROM staff

                                WHERE id = @assistant
                                AND active = TRUE
                                AND role = 'ASSISTANT'
                            )
                        )
                    ),

                    ok AS
                    (
                        SELECT *

                        FROM input x

                        WHERE NOT EXISTS
                        (
                            SELECT 1

                            FROM trips t

                            WHERE t.id <> @i

                            AND t.depart_at < x.arr
                            AND t.arrive_at > x.dep

                            AND
                            (
                                t.vehicle_id = x.vehicle_id

                                OR
                                (
                                    @driver <> 0
                                    AND t.driver_id = @driver
                                )

                                OR
                                (
                                    @assistant <> 0
                                    AND t.assistant_id = @assistant
                                )
                            )
                        )
                    ) ";

                // =====================================
                // BƯỚC 4. THÊM MỚI CHUYẾN XE
                // =====================================

                if (t.Id == 0)
                {
                    sql += @"

                        INSERT INTO trips
                        (
                            route_id,
                            vehicle_id,
                            driver_id,
                            assistant_id,
                            depart_at,
                            arrive_at,
                            fare
                        )

                        SELECT
                            route_id,

                            vehicle_id,

                            NULLIF(@driver, 0),

                            NULLIF(@assistant, 0),

                            dep,

                            arr,

                            @f

                        FROM ok";
                }

                // =====================================
                // BƯỚC 5. CẬP NHẬT CHUYẾN XE
                // =====================================

                else
                {
                    sql += @"

                        UPDATE trips t

                        SET
                            route_id = ok.route_id,

                            vehicle_id = ok.vehicle_id,

                            driver_id = NULLIF(@driver, 0),

                            assistant_id = NULLIF(@assistant, 0),

                            depart_at = ok.dep,

                            arrive_at = ok.arr,

                            fare = @f

                        FROM ok

                        WHERE t.id = @i

                        AND t.status = 'SCHEDULED'

                        AND t.depart_at > " + BookingDAL.Now + @"

                        AND NOT EXISTS
                        (
                            SELECT 1

                            FROM tickets

                            WHERE trip_id = t.id
                        )";
                }

                // =====================================
                // BƯỚC 6. THỰC THI CÂU LỆNH SQL
                // =====================================

                using (var command = Db.Command(
                    connection,
                    transaction,
                    sql,

                    "i", t.Id,
                    "r", t.RouteId,
                    "v", t.VehicleId,
                    "driver", t.DriverId,
                    "assistant", t.AssistantId,
                    "d", t.DepartAt,
                    "f", t.Fare))
                {
                    int result = command.ExecuteNonQuery();

                    if (result != 1)
                    {
                        throw new Exception(
                            "Không thể lưu chuyến xe.\n\n" +

                            "Vui lòng kiểm tra:\n" +

                            "- Giờ khởi hành đã hợp lệ chưa.\n" +

                            "- Phương tiện có bị trùng lịch không.\n" +

                            "- Tài xế hoặc phụ xe có bị trùng lịch không.\n" +

                            "- Tuyến đường và xe còn hoạt động không.\n" +

                            "- Chuyến xe đã có vé được đặt chưa."
                        );
                    }
                }

                // =====================================
                // BƯỚC 7. XÁC NHẬN GIAO DỊCH
                // =====================================

                transaction.Commit();
            }
        }

        #endregion


        #region 6. Quản lý mật khẩu

        // Lấy mật khẩu đã băm của tài khoản
        internal static string PasswordHash(long id)
        {
            string sql = @"
                SELECT password_hash

                FROM staff

                WHERE id = @i
                AND active = TRUE";

            return Db.Scalar(
                sql,
                "i", id
            ) as string;
        }

        // Cập nhật mật khẩu mới
        internal static int ChangePassword(
            long id,
            string oldHash,
            string newHash)
        {
            string sql = @"
                UPDATE staff

                SET password_hash = @p

                WHERE id = @i
                AND password_hash = @h
                AND active = TRUE";

            return Db.Exec(
                sql,
                "p", newHash,
                "i", id,
                "h", oldHash
            );
        }

        #endregion


        #region 7. Thống kê tổng quan hệ thống

        internal static int[] Dashboard()
        {
            // =====================================
            // 1. TỔNG SỐ XE ĐANG HOẠT ĐỘNG
            // =====================================

            string vehicleSql = @"
                SELECT COUNT(*)

                FROM vehicles

                WHERE active = TRUE";

            int totalVehicles = Convert.ToInt32(
                Db.Scalar(vehicleSql)
            );

            // =====================================
            // 2. TỔNG SỐ CHUYẾN XE HÔM NAY
            // =====================================

            string tripSql = @"
                SELECT COUNT(*)

                FROM trips

                WHERE CAST(depart_at AS date)
                    = CAST(" + BookingDAL.Now + @" AS date)";

            int totalTrips = Convert.ToInt32(
                Db.Scalar(tripSql)
            );

            // =====================================
            // 3. TỔNG SỐ VÉ HÔM NAY
            // =====================================

            string ticketSql = @"
                SELECT COUNT(*)

                FROM tickets

                WHERE status <> 'CANCELLED'

                AND CAST(created_at AS date)
                    = CAST(" + BookingDAL.Now + @" AS date)";

            int totalTickets = Convert.ToInt32(
                Db.Scalar(ticketSql)
            );

            // Trả về mảng số liệu cho giao diện
            return new int[]
            {
                totalVehicles,
                totalTrips,
                totalTickets
            };
        }

        #endregion
    }
}