using System;
using System.Data;
using System.Linq;
using Npgsql;
using VanAnh.DTO;

namespace VanAnh.DAL
{
    internal static class BookingDAL
    {
        internal const string Now =
            "(clock_timestamp() AT TIME ZONE 'Asia/Ho_Chi_Minh')";

        // ĐĂNG NHẬP
        internal static DataRow FindUser(string user)
        {
            var t = Db.Query(
                "SELECT * FROM staff WHERE username=@u AND active=TRUE",
                "u", user);

            return t.Rows.Count == 0 ? null : t.Rows[0];
        }

        // TỰ ĐỘNG ĐÓNG CHUYẾN
        internal static void CloseExpired()
        {
            Db.Exec(
                "UPDATE trips SET status='CLOSED' " +
                "WHERE status<>'CLOSED' AND depart_at<=" + Now);
        }

        // LẤY DANH SÁCH ĐIỂM ĐI VÀ ĐIỂM ĐẾN
        internal static DataTable Locations()
        {
            return Db.Query(
                @"SELECT DISTINCT origin, destination
                  FROM public.routes
                  WHERE active = TRUE
                  ORDER BY origin, destination");
        }

        // TÌM KIẾM CHUYẾN XE
        internal static DataTable Search(
            DateTime date,
            string origin,
            string dest)
        {
            return Db.Query(
                @"SELECT
                    id,
                    origin AS ""Điểm đi"",
                    destination AS ""Điểm đến"",
                    depart_at AS ""Giờ đi"",
                    plate AS ""Biển số"",
                    fare AS ""Giá vé"",
                    available AS ""Phòng trống""

                  FROM public.trip_view

                  WHERE depart_at >= @d
                  AND depart_at < (@d + INTERVAL '1 day')

                  AND effective_status IN
                      ('SCHEDULED','BOARDING')

                  AND available > 0

                  AND (@o = '' OR origin = @o)
                  AND (@e = '' OR destination = @e)

                  ORDER BY depart_at, origin, destination",

                "d", date.Date,
                "o", (origin ?? "").Trim(),
                "e", (dest ?? "").Trim());
        }

        // CHI TIẾT CHUYẾN XE
        internal static DataRow Trip(long id)
        {
            var t = Db.Query(
                "SELECT * FROM trip_view WHERE id=@id",
                "id", id);

            if (t.Rows.Count == 0)
                throw new Exception("Không tìm thấy chuyến.");

            return t.Rows[0];
        }

        // DANH SÁCH PHÒNG ĐÃ ĐẶT
        internal static int[] Occupied(long id)
        {
            return Db.Query(
                @"SELECT seat
                  FROM tickets
                  WHERE trip_id=@id
                  AND status<>'CANCELLED'",

                "id", id)

                .AsEnumerable()
                .Select(r => r.Field<int>("seat"))
                .ToArray();
        }

        // ĐẶT VÉ
        internal static string Book(
            Session s,
            long trip,
            int seat,
            string name,
            string phone,
            string pickup,
            string dropoff,
            string payment,
            decimal expectedFare)
        {
            string code = "VA" +
                Guid.NewGuid()
                    .ToString("N")
                    .Substring(0, 12)
                    .ToUpperInvariant();

            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction())
                {
                    using (var check = Db.Command(
                        c,
                        tx,

                        @"SELECT fare
                          FROM trips
                          WHERE id=@i
                          AND status IN
                              ('SCHEDULED','BOARDING')
                          AND depart_at>" + Now +

                        " FOR UPDATE",

                        "i", trip))
                    {
                        var actual = check.ExecuteScalar();

                        if (actual == null)
                        {
                            throw new Exception(
                                "Chuyến không còn mở bán.");
                        }

                        if (Convert.ToDecimal(actual)
                            != expectedFare)
                        {
                            throw new Exception(
                                "Giá vé đã thay đổi. " +
                                "Kiểm tra lại giá trước khi đặt.");
                        }
                    }

                    using (var cmd = Db.Command(
                        c,
                        tx,

                        @"INSERT INTO tickets
                        (
                            code,
                            trip_id,
                            seat,
                            customer_name,
                            phone,
                            pickup,
                            dropoff,
                            amount,
                            payment,
                            seller_id
                        )
                        VALUES
                        (
                            @c,@t,@s,@n,@p,@a,@b,
                            @fare,@m,CAST(@u AS bigint)
                        )",

                        "c", code,
                        "t", trip,
                        "s", seat,
                        "n", name.Trim(),
                        "p", phone.Trim(),
                        "a", (pickup ?? "").Trim(),
                        "b", (dropoff ?? "").Trim(),
                        "m", payment,
                        "fare", expectedFare,
                        "u", s == null
                            ? (object)DBNull.Value
                            : s.Id))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
            catch (PostgresException e)
                when (e.SqlState == "23505" &&
                      e.ConstraintName == "uq_active_seat")
            {
                throw new Exception(
                    "Phòng vừa được đặt. " +
                    "Vui lòng chọn phòng khác.");
            }

            return code;
        }

        // QUẢN LÝ VÉ
        internal static DataTable Tickets(
            Session s,
            string search)
        {
            return Db.Query(
                @"SELECT
                    k.id,
                    k.code AS ""Mã vé"",
                    k.customer_name AS ""Hành khách"",
                    k.phone AS ""Điện thoại"",

                    t.origin || ' → ' ||
                    t.destination AS ""Tuyến"",

                    t.depart_at AS ""Giờ đi"",
                    k.seat AS ""Phòng"",
                    k.amount AS ""Tiền vé"",
                    k.payment AS ""Thanh toán"",
                    k.status AS ""Trạng thái""

                  FROM tickets k

                  JOIN trip_view t
                  ON t.id = k.trip_id

                  WHERE @q = ''
                  OR k.code ILIKE '%' || @q || '%'
                  OR k.phone ILIKE '%' || @q || '%'
                  OR k.customer_name ILIKE '%' || @q || '%'

                  ORDER BY k.created_at DESC

                  LIMIT 2000",

                "q", (search ?? "").Trim());
        }

        // THANH TOÁN
        internal static void Pay(
            Session s,
            long id,
            string method)
        {
            if (method != "CASH" &&
                method != "TRANSFER")
            {
                throw new Exception(
                    "Phương thức không hợp lệ.");
            }

            int result = Db.Exec(
                @"UPDATE tickets
                  SET payment=@m
                  WHERE id=@i
                  AND status<>'CANCELLED'
                  AND payment='UNPAID'",

                "m", method,
                "i", id);

            if (result != 1)
            {
                throw new Exception(
                    "Vé không còn chờ thanh toán.");
            }
        }

        // HỦY VÉ
        internal static void Cancel(Session s, long id)
        {
            int result = Db.Exec(
                @"UPDATE tickets k

                  SET status='CANCELLED',

                  payment=CASE
                      WHEN payment IN ('CASH','TRANSFER')
                      THEN 'REFUNDED'
                      ELSE payment
                  END

                  FROM trips t

                  WHERE k.trip_id=t.id
                  AND k.id=@i
                  AND k.status='BOOKED'
                  AND t.depart_at>" + Now,

                "i", id);

            if (result != 1)
            {
                throw new Exception(
                    "Chỉ được hủy vé chưa lên xe, " +
                    "trước giờ khởi hành.");
            }
        }

        // ĐIỀU HÀNH CHUYẾN XE
        internal static DataTable Operations(Session s)
        {
            return Db.Query(
                @"SELECT
                    id,

                    origin || ' → ' ||
                    destination AS ""Tuyến"",

                    depart_at AS ""Giờ đi"",
                    plate AS ""Xe"",
                    effective_status AS ""Trạng thái"",
                    24-available AS ""Đã đặt""

                  FROM trip_view

                  WHERE CAST(depart_at AS date)

                  BETWEEN CAST(" + Now + @" AS date)

                  AND (CAST(" + Now + @" AS date) + 6)

                  AND
                  (
                      @r IN ('ADMIN','DISPATCH')

                      OR (@r='DRIVER'
                          AND driver_id=@u)

                      OR (@r='ASSISTANT'
                          AND assistant_id=@u)
                  )

                  ORDER BY depart_at",

                "r", s.Role,
                "u", s.Id);
        }

        // DANH SÁCH HÀNH KHÁCH
        internal static DataTable Manifest(
            Session s,
            long trip)
        {
            return Db.Query(
                @"SELECT
                    k.id,
                    k.seat AS ""Phòng"",
                    k.customer_name AS ""Hành khách"",
                    k.phone AS ""Điện thoại"",
                    k.pickup AS ""Điểm đón"",
                    k.dropoff AS ""Điểm trả"",
                    k.payment AS ""Thanh toán"",
                    k.status AS ""Trạng thái""

                  FROM tickets k

                  JOIN trips t ON t.id=k.trip_id

                  WHERE t.id=@t
                  AND k.status<>'CANCELLED'

                  AND
                  (
                      @r IN ('ADMIN','DISPATCH')

                      OR (@r='DRIVER'
                          AND t.driver_id=@u)

                      OR (@r='ASSISTANT'
                          AND t.assistant_id=@u)
                  )

                  ORDER BY k.seat",

                "t", trip,
                "r", s.Role,
                "u", s.Id);
        }

        // MỞ ĐÓN KHÁCH
        internal static void Boarding(
            Session s,
            long trip)
        {
            int result = Db.Exec(
                @"UPDATE trips

                  SET status='BOARDING'

                  WHERE id=@t
                  AND status='SCHEDULED'
                  AND depart_at>" + Now + @"

                  AND
                  (
                      @r IN ('ADMIN','DISPATCH')
                      OR driver_id=@u
                  )",

                "t", trip,
                "r", s.Role,
                "u", s.Id);

            if (result != 1)
            {
                throw new Exception(
                    "Không thể mở đón khách cho chuyến này.");
            }
        }

        // XÁC NHẬN KHÁCH LÊN XE
        internal static void CheckIn(
            Session s,
            long id)
        {
            int result = Db.Exec(
                @"UPDATE tickets k

                  SET status='BOARDED'

                  FROM trips t

                  WHERE k.trip_id=t.id
                  AND k.id=@i
                  AND k.status='BOOKED'
                  AND t.status='BOARDING'
                  AND t.depart_at>" + Now + @"

                  AND
                  (
                      @r IN ('ADMIN','DISPATCH')

                      OR (@r='DRIVER'
                          AND t.driver_id=@u)

                      OR (@r='ASSISTANT'
                          AND t.assistant_id=@u)
                  )",

                "i", id,
                "r", s.Role,
                "u", s.Id);

            if (result != 1)
            {
                throw new Exception(
                    "Chuyến chưa mở đón khách, " +
                    "đã quá giờ hoặc vé đã được xác nhận.");
            }
        }

        // ĐÓNG CHUYẾN
        internal static void Close(Session s, long id)
        {
            int result = Db.Exec(
                @"UPDATE trips

                  SET status='CLOSED'

                  WHERE id=@i
                  AND status='BOARDING'

                  AND
                  (
                      @r IN ('ADMIN','DISPATCH')
                      OR driver_id=@u
                  )",

                "i", id,
                "r", s.Role,
                "u", s.Id);

            if (result != 1)
            {
                throw new Exception(
                    "Chỉ đóng chuyến đang đón khách.");
            }
        }

        // THỐNG KÊ DOANH THU
        internal static DataTable Revenue(
            Session s,
            DateTime from,
            DateTime to)
        {
            return Db.Query(
                @"SELECT

                    CAST(created_at AS date)
                        AS ""Ngày đặt"",

                    SUM(
                        CASE
                            WHEN status<>'CANCELLED'
                            THEN 1 ELSE 0
                        END
                    ) AS ""Vé hiệu lực"",

                    SUM(
                        CASE
                            WHEN status='CANCELLED'
                            THEN 1 ELSE 0
                        END
                    ) AS ""Vé hủy"",

                    COALESCE(
                        SUM(
                            CASE
                                WHEN payment IN
                                    ('CASH','TRANSFER')
                                AND status<>'CANCELLED'
                                THEN amount
                                ELSE 0
                            END
                        ),0
                    ) AS ""Doanh thu thuần theo vé""

                  FROM tickets

                  WHERE created_at >= @f

                  AND created_at <
                      (@t + INTERVAL '1 day')

                  GROUP BY CAST(created_at AS date)

                  ORDER BY CAST(created_at AS date)",

                "f", from.Date,
                "t", to.Date);
        }
    }
}