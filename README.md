# VÂN ANH LIMOUSINE — Full project WinForms

C# Windows Forms App (.NET Framework 4.8) · Visual Studio 2022 · PostgreSQL 13+ · pgAdmin 4 · ADO.NET/Npgsql 8.0.9 · kiến trúc 3-Tier (GUI → BUS → DAL, DTO truyền dữ liệu).

## Chạy từ đầu

1. Giải nén ZIP vào thư mục riêng. Không chép đè lên project đang làm. Cài Visual Studio với workload **.NET desktop development** và .NET Framework 4.8 Developer Pack. Cài PostgreSQL và pgAdmin 4.
2. Mở pgAdmin, kết nối server PostgreSQL. Nếu chưa có database **vananh**, chuột phải Databases → Create → Database, nhập `vananh`, owner postgres, Save. Hoặc chạy `Database/00_CreateDatabase.sql` một lần từ Query Tool của postgres (không chạy nếu đã tồn tại).
3. Chuột phải database **vananh** → Query Tool. Mở toàn bộ `Database/ScriptDB.sql`, nhấn F5. Chạy tiếp `Database/CheckDB.sql` để kiểm tra. Database mới có 5 bảng, 1 view, 200 xe mẫu, 6 tuyến, 238 chuyến trong 7 ngày và 5 tài khoản. Script không xóa dữ liệu; nếu database cũ có schema khác, sao lưu trước và xử lý lỗi cấu trúc thay vì xóa bảng.
4. Mở `VanAnh.sln`. Chuột phải Solution → Restore NuGet Packages (nguồn nuget.org). Project đã khai báo Npgsql 8.0.9, System.Configuration, System.Data.DataSetExtensions; không cần tự thêm lại. Nếu NuGet lỗi, kiểm tra mạng và nguồn package.
5. Mở `VanAnh/App.config`, thay `CHANGE_ME` bằng mật khẩu PostgreSQL trên máy; Host, Port, Username nếu khác. Tên database giữ `vananh`, tên connection string giữ `VanAnhDb`. Ký tự đặc biệt XML cần escape (ví dụ & thành &amp;). Không đưa mật khẩu thật lên GitHub.
6. Build → Rebuild Solution. Chọn `VanAnh` làm Startup Project nếu cần. F5 để chạy. Khách đặt vé không cần đăng nhập; nhân viên dùng các tài khoản bên dưới.
7. Xem giao diện trong Designer: mở `GUI/MainForm.cs` → Shift+F7. Các form đều có `.Designer.cs` và `.resx`. Dữ liệu PostgreSQL chỉ nạp lúc chạy. Các bảng đã có tiêu đề cột trong Designer, riêng dữ liệu dòng được nạp khi chạy.
8. Ảnh banner tùy chọn: đặt ảnh có quyền sử dụng ở `VanAnh/Assets/home-banner.jpg`, Build lại. Không có ảnh, ứng dụng dùng banner chữ mặc định. Nếu thêm ảnh khi project đã mở, reload project nếu cần; Build Action Content, Copy if newer.

## Tài khoản đồ án

| Vai trò | User | Password |
|---|---|---|
| Admin | admin | Admin@123 |
| Bán vé | banve | Demo@123 |
| Điều phối | dieuphoi | Demo@123 |
| Tài xế | taixe | Demo@123 |
| Phụ xe | phuxe | Demo@123 |

Đây là tài khoản mẫu, không phải mật khẩu PostgreSQL. Nếu database đã có tài khoản và mật khẩu khác, script không ghi đè. Chỉ khi cần khôi phục admin đồ án, chạy `Database/ResetDemoAdmin.sql`. Đổi mật khẩu mẫu trước khi sử dụng ngoài môi trường thử nghiệm.

## Chức năng / Form

MainForm (trang chủ, menu phân quyền); LoginForm; BookingForm; SeatForm (24 phòng, kiểm tra trùng); VehicleForm; RouteForm; TripForm (lập lịch, phân công trước khi có vé); StaffForm; TicketForm (thu tiền, hủy); OperationForm (mở đón khách, xác nhận lên xe, đóng chuyến); RevenueForm (doanh thu theo ngày đặt, CSV); PasswordForm.

## Lỗi thường gặp

- 42P01 / thiếu staff: kiểm tra đúng database vananh, chạy ScriptDB.sql trong Query Tool của vananh.
- 28P01: kiểm tra username/password PostgreSQL.
- 3D000: tạo database vananh.
- Connection refused: kiểm tra PostgreSQL service, host và port.
- ConfigurationManager hoặc AsEnumerable báo đỏ: kiểm tra References trong csproj, mở đúng Solution.
- Npgsql báo đỏ: Restore NuGet Packages, kiểm tra nguồn https://api.nuget.org/v3/index.json.
- Không thấy chuyến: chọn ngày trong 7 ngày từ ngày chạy SQL, bỏ trống điểm đi/đến nếu muốn xem mọi chuyến. Chạy lại ScriptDB.sql để bổ sung lịch mẫu, không xóa vé cũ.
- Designer trống: mở đúng GUI/MainForm.cs của Solution mới bằng Shift+F7, Build trước; không mở Form1 cũ.

## Kiểm thử

Xem `KIEM_THU.md` để kiểm tra từng nghiệp vụ. Các mật khẩu mẫu được đối chiếu PBKDF2-SHA256. Đã kiểm tra tĩnh file dự án, tài nguyên XML, liên kết sự kiện và nội dung ZIP. Chưa biên dịch trên Windows, chưa mở Designer thực tế hoặc chạy SQL trên PostgreSQL trong môi trường này.

Đây là ứng dụng đồ án nội bộ: biển số, lịch, giá vé là mẫu; chuyển khoản/tiền mặt chỉ xác nhận thủ công; không tích hợp GPS, SMS, thanh toán trực tuyến. Mô hình desktop kết nối trực tiếp DB không phù hợp phát hành ra Internet cho khách hàng thật; cần API, phân quyền DB, bảo mật, kiểm thử đồng thời và vận hành trước khi sử dụng thật.
