# Kịch bản kiểm thử (kết quả mong đợi, chưa chạy thực tế)

| Mã | Thao tác | Kết quả mong đợi |
|---|---|---|
| 01 | Build Solution, mở MainForm Designer | Hiện menu, banner, nút chức năng |
| 02 | Khởi động với App.config đúng | Mở MainForm |
| 03 | Đăng nhập admin / Admin@123 | Hiện menu quản trị |
| 04 | Đăng nhập sai mật khẩu | Từ chối |
| 05 | Đăng nhập từng vai trò | Menu đúng quyền |
| 06 | Tìm chuyến ngày mai, chọn phòng | Hiện phòng P01–P24 |
| 07 | Đặt phòng trống, tên và SĐT hợp lệ | Tạo mã vé, trạng thái BOOKED |
| 08 | Hai ứng dụng đặt cùng phòng | Tối đa một vé còn hiệu lực |
| 09 | SĐT sai định dạng | Từ chối |
| 10 | Thu tiền mặt hoặc chuyển khoản | Cập nhật CASH/TRANSFER |
| 11 | Hủy vé trước giờ đi, chưa lên xe | CANCELLED, phòng trống lại |
| 12 | Thêm/sửa phương tiện và tuyến | Lưu dữ liệu |
| 13 | Lập chuyến trùng lịch xe/nhân sự | Từ chối |
| 14 | Tài xế/phụ xe xem chuyến được phân công | Không hiện chuyến người khác |
| 15 | Mở đón khách, xác nhận lên xe | BOARDING, BOARDED |
| 16 | Đóng chuyến hoặc quá giờ | Không được đặt phòng |
| 17 | Doanh thu và xuất CSV | Tổng tiền vé hiệu lực đã thu |
| 18 | Đổi mật khẩu | Mật khẩu mới đăng nhập được |

Lưu ý: chuyến mẫu đã lập nhưng chưa có vé mới sửa được thông tin lịch và phân công; thanh toán/hoàn tiền chỉ ghi nhận sau giao dịch thực tế.
