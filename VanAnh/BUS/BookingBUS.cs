using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using VanAnh.DTO;
using VanAnh.DAL;

namespace VanAnh.BUS
{
    internal static class BookingBUS
    {
        // ĐĂNG NHẬP
        internal static Session Login(
            string user,
            string pass)
        {
            var r = BookingDAL.FindUser(
                user.Trim().ToLowerInvariant());

            if (r == null ||
                !Passwords.Verify(
                    pass,
                    (string)r["password_hash"]))
            {
                return null;
            }

            return new Session
            {
                Id = (long)r["id"],
                Name = (string)r["full_name"],
                Role = (string)r["role"]
            };
        }

        // TỰ ĐỘNG ĐÓNG CHUYẾN
        internal static void CloseExpired()
        {
            BookingDAL.CloseExpired();
        }

        // LẤY DANH SÁCH ĐỊA ĐIỂM
        internal static DataTable Locations()
        {
            return BookingDAL.Locations();
        }

        // TÌM KIẾM CHUYẾN
        internal static DataTable Search(
            DateTime date,
            string origin,
            string dest)
        {
            return BookingDAL.Search(
                date,
                origin,
                dest);
        }

        // CHI TIẾT CHUYẾN
        internal static DataRow Trip(long id)
        {
            return BookingDAL.Trip(id);
        }

        // PHÒNG ĐÃ ĐẶT
        internal static int[] Occupied(long id)
        {
            return BookingDAL.Occupied(id);
        }

        // QUẢN LÝ VÉ
        internal static DataTable Tickets(
            Session s,
            string search)
        {
            s.Require("ADMIN", "SELLER", "DISPATCH");

            return BookingDAL.Tickets(s, search);
        }

        // THANH TOÁN
        internal static void Pay(
            Session s,
            long id,
            string method)
        {
            s.Require("ADMIN", "SELLER");

            if (method != "CASH" &&
                method != "TRANSFER")
            {
                throw new Exception(
                    "Phương thức không hợp lệ.");
            }

            BookingDAL.Pay(s, id, method);
        }

        // HỦY VÉ
        internal static void Cancel(Session s, long id)
        {
            s.Require("ADMIN", "SELLER");

            BookingDAL.Cancel(s, id);
        }

        // ĐIỀU HÀNH CHUYẾN XE
        internal static DataTable Operations(Session s)
        {
            s.Require(
                "ADMIN",
                "DISPATCH",
                "DRIVER",
                "ASSISTANT");

            return BookingDAL.Operations(s);
        }

        // DANH SÁCH HÀNH KHÁCH
        internal static DataTable Manifest(
            Session s,
            long trip)
        {
            s.Require(
                "ADMIN",
                "DISPATCH",
                "DRIVER",
                "ASSISTANT");

            return BookingDAL.Manifest(s, trip);
        }

        // MỞ ĐÓN KHÁCH
        internal static void Boarding(
            Session s,
            long trip)
        {
            s.Require(
                "ADMIN",
                "DISPATCH",
                "DRIVER");

            BookingDAL.Boarding(s, trip);
        }

        // XÁC NHẬN LÊN XE
        internal static void CheckIn(
            Session s,
            long id)
        {
            s.Require(
                "ADMIN",
                "DISPATCH",
                "DRIVER",
                "ASSISTANT");

            BookingDAL.CheckIn(s, id);
        }

        // ĐÓNG CHUYẾN
        internal static void Close(Session s, long id)
        {
            s.Require(
                "ADMIN",
                "DISPATCH",
                "DRIVER");

            BookingDAL.Close(s, id);
        }

        // DOANH THU
        internal static DataTable Revenue(
            Session s,
            DateTime from,
            DateTime to)
        {
            s.Require("ADMIN");

            if (from.Date > to.Date)
            {
                throw new Exception(
                    "Khoảng ngày không hợp lệ.");
            }

            return BookingDAL.Revenue(s, from, to);
        }

        // ĐẶT VÉ
        internal static string Book(
            Session s,
            TicketDTO t)
        {
            if (s != null)
            {
                s.Require("ADMIN", "SELLER");
            }
            else
            {
                t.Payment = "UNPAID";
            }

            if (string.IsNullOrWhiteSpace(t.CustomerName)
                || t.CustomerName.Trim().Length > 100
                || !Regex.IsMatch(
                    (t.Phone ?? "").Trim(),
                    @"^0[0-9]{9}$"))
            {
                throw new Exception(
                    "Nhập họ tên và số điện thoại " +
                    "Việt Nam gồm 10 chữ số.");
            }

            if (t.Seat < 1 || t.Seat > 24)
            {
                throw new Exception("Hãy chọn phòng.");
            }

            if (!new[]
                {
                    "UNPAID",
                    "CASH",
                    "TRANSFER"
                }.Contains(t.Payment))
            {
                throw new Exception(
                    "Thanh toán không hợp lệ.");
            }

            t.Pickup = t.Pickup ?? "";
            t.Dropoff = t.Dropoff ?? "";

            if (t.Pickup.Length > 250 ||
                t.Dropoff.Length > 250)
            {
                throw new Exception(
                    "Điểm đón/trả không quá 250 ký tự.");
            }

            return BookingDAL.Book(
                s,
                t.TripId,
                t.Seat,
                t.CustomerName,
                t.Phone,
                t.Pickup,
                t.Dropoff,
                t.Payment,
                t.Fare);
        }
    }
}