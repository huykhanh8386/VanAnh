using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class SeatForm : Form
    {
        #region 1. Khai báo biến và khởi tạo

        private const int Capacity = 24;

        private Session session;

        // ID chuyến xe
        private long trip;

        // Phòng đang được lựa chọn
        private int selected;

        // Giá vé hiện tại
        private decimal fare;

        public SeatForm()
        {
            InitializeComponent();
        }

        internal SeatForm(Session s, long id) : this()
        {
            session = s;
            trip = id;
        }

        #endregion


        #region 2. Sự kiện Load Form

        private void Form_Load(object sender, EventArgs e)
        {
            // Mặc định chưa thanh toán
            cmbPayment.SelectedItem = "UNPAID";

            // Chỉ Admin và nhân viên bán vé
            // được xác nhận phương thức thanh toán
            cmbPayment.Enabled = session != null &&
                session.Is("ADMIN", "SELLER");

            if (trip > 0)
            {
                Ui.Safe(RefreshSeats);
            }
        }

        #endregion


        #region 3. Quản lý các nút chọn phòng

        private Button GetSeatButton(int number)
        {
            return (Button)Controls["btnSeat" + number];
        }

        private void DisableBooking()
        {
            btnBook.Enabled = false;

            for (int i = 1; i <= Capacity; i++)
            {
                GetSeatButton(i).Enabled = false;
            }
        }

        #endregion


        #region 4. Tải thông tin chuyến và phòng

        private void RefreshSeats()
        {
            // Khóa thao tác trong quá trình tải dữ liệu
            DisableBooking();

            // Lấy thông tin chuyến xe
            var row = BookingBUS.Trip(trip);

            fare = Convert.ToDecimal(row["fare"]);

            DateTime departure =
                (DateTime)row["depart_at"];

            // Hiển thị thông tin tuyến đường
            lblTrip.Text =
                row["origin"] + " → " +
                row["destination"] + " | " +
                departure.ToString("dd/MM/yyyy HH:mm") +
                " | " + fare.ToString("N0") + " đ";

            // Lấy danh sách phòng đã đặt
            int[] busy = BookingBUS.Occupied(trip);

            // Kiểm tra trạng thái chuyến
            string status =
                Convert.ToString(row["effective_status"]);

            bool open =
                status == "SCHEDULED" ||
                status == "BOARDING";

            // Bỏ lựa chọn nếu phòng vừa được người khác đặt
            // hoặc chuyến không còn mở bán
            if (!open || busy.Contains(selected))
            {
                selected = 0;
            }

            // Cập nhật trạng thái của toàn bộ 24 phòng
            for (int i = 1; i <= Capacity; i++)
            {
                Button button = GetSeatButton(i);

                bool taken = busy.Contains(i);

                // Chỉ cho chọn phòng còn trống
                button.Enabled = open && !taken;

                // Định dạng màu sắc theo trạng thái
                if (!open || taken)
                {
                    button.BackColor = Color.Gray;
                }
                else if (selected == i)
                {
                    button.BackColor = Color.SteelBlue;
                }
                else
                {
                    button.BackColor = Color.SeaGreen;
                }
            }

            // Hiển thị thông tin phòng đang chọn
            if (!open)
            {
                lblChosen.Text =
                    "Chuyến không còn mở bán";
            }
            else if (selected == 0)
            {
                lblChosen.Text = "Chưa chọn phòng";
            }
            else
            {
                lblChosen.Text =
                    "P" + selected.ToString("00") +
                    " • " + fare.ToString("N0") + " đ";
            }

            // Chỉ cho phép đặt khi phòng hợp lệ
            btnBook.Enabled =
                open &&
                selected > 0 &&
                (session == null ||
                 session.Is("ADMIN", "SELLER"));
        }

        #endregion


        #region 5. Phương thức chọn phòng dùng chung

        private void SelectSeat(int number)
        {
            Ui.Safe(() =>
            {
                if (number < 1 || number > Capacity)
                    return;

                selected = number;

                RefreshSeats();
            });
        }

        #endregion


        #region 6. Sự kiện chọn phòng tầng dưới

        private void btnSeat1_Click(object sender, EventArgs e)
            => SelectSeat(1);

        private void btnSeat2_Click(object sender, EventArgs e)
            => SelectSeat(2);

        private void btnSeat3_Click(object sender, EventArgs e)
            => SelectSeat(3);

        private void btnSeat4_Click(object sender, EventArgs e)
            => SelectSeat(4);

        private void btnSeat5_Click(object sender, EventArgs e)
            => SelectSeat(5);

        private void btnSeat6_Click(object sender, EventArgs e)
            => SelectSeat(6);

        private void btnSeat7_Click(object sender, EventArgs e)
            => SelectSeat(7);

        private void btnSeat8_Click(object sender, EventArgs e)
            => SelectSeat(8);

        private void btnSeat9_Click(object sender, EventArgs e)
            => SelectSeat(9);

        private void btnSeat10_Click(object sender, EventArgs e)
            => SelectSeat(10);

        private void btnSeat11_Click(object sender, EventArgs e)
            => SelectSeat(11);

        private void btnSeat12_Click(object sender, EventArgs e)
            => SelectSeat(12);

        #endregion


        #region 7. Sự kiện chọn phòng tầng trên

        private void btnSeat13_Click(object sender, EventArgs e)
            => SelectSeat(13);

        private void btnSeat14_Click(object sender, EventArgs e)
            => SelectSeat(14);

        private void btnSeat15_Click(object sender, EventArgs e)
            => SelectSeat(15);

        private void btnSeat16_Click(object sender, EventArgs e)
            => SelectSeat(16);

        private void btnSeat17_Click(object sender, EventArgs e)
            => SelectSeat(17);

        private void btnSeat18_Click(object sender, EventArgs e)
            => SelectSeat(18);

        private void btnSeat19_Click(object sender, EventArgs e)
            => SelectSeat(19);

        private void btnSeat20_Click(object sender, EventArgs e)
            => SelectSeat(20);

        private void btnSeat21_Click(object sender, EventArgs e)
            => SelectSeat(21);

        private void btnSeat22_Click(object sender, EventArgs e)
            => SelectSeat(22);

        private void btnSeat23_Click(object sender, EventArgs e)
            => SelectSeat(23);

        private void btnSeat24_Click(object sender, EventArgs e)
            => SelectSeat(24);

        #endregion


        #region 8. Xác nhận đặt vé

        private void btnBook_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                // Kiểm tra phòng đã được chọn
                if (selected == 0)
                {
                    throw new Exception("Hãy chọn phòng.");
                }

                // Đóng gói thông tin vé
                var ticket = new TicketDTO
                {
                    TripId = trip,

                    Seat = selected,

                    CustomerName = txtName.Text,

                    Phone = txtPhone.Text,

                    Pickup = txtPickup.Text,

                    Dropoff = txtDropoff.Text,

                    Payment = cmbPayment.Text,

                    Fare = fare
                };

                // Yêu cầu xác nhận trước khi đặt
                string message =
                    "Xác nhận đặt phòng P" +
                    ticket.Seat.ToString("00") +
                    " với giá " +
                    ticket.Fare.ToString("N0") + " đ?";

                if (!Ui.Confirm(message))
                    return;

                string code;

                try
                {
                    // Gọi tầng BUS để thực hiện đặt vé
                    code = BookingBUS.Book(session, ticket);
                }
                catch
                {
                    // Cập nhật lại sơ đồ phòng khi đặt vé lỗi
                    try
                    {
                        RefreshSeats();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            ex.Message
                        );
                    }

                    // Giữ lại lỗi đặt vé ban đầu
                    throw;
                }

                // Thông báo đặt vé thành công
                MessageBox.Show(
                    "Đặt vé thành công!\n\n" +

                    "Mã vé: " + code + "\n" +

                    "Phòng: P" +
                    ticket.Seat.ToString("00") + "\n" +

                    "Hành khách: " +
                    ticket.CustomerName + "\n" +

                    "Tiền vé: " +
                    ticket.Fare.ToString("N0") + " đ",

                    "Thông báo",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
            });
        }

        #endregion
    }
}