using System;
using System.Data;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class TicketForm : Form
    {
        #region 1. Khai báo biến và khởi tạo

        private Session session;

        public TicketForm()
        {
            InitializeComponent();
        }

        internal TicketForm(Session s) : this()
        {
            session = s;
        }

        #endregion


        #region 2. Sự kiện Load Form

        private void Form_Load(object sender, EventArgs e)
        {
            if (session == null)
                return;

            Ui.Safe(() =>
            {
                ApplyRole();

                RefreshData();
            });
        }

        #endregion


        #region 3. Phân quyền quản lý vé

        private void ApplyRole()
        {
            // Chỉ Admin và nhân viên bán vé
            // được xác nhận thanh toán hoặc hủy vé
            bool canManage =
                session.Is("ADMIN", "SELLER");

            btnCash.Enabled = canManage;

            btnTransfer.Enabled = canManage;

            btnCancel.Enabled = canManage;
        }

        #endregion


        #region 4. Tải danh sách vé

        private void RefreshData()
        {
            string keyword = txtSearch.Text.Trim();

            DataTable data =
                BookingBUS.Tickets(session, keyword);

            // Giữ nguyên các cột trong Designer
            grid.AutoGenerateColumns = false;

            grid.DataSource = data;
        }

        #endregion


        #region 5. Lấy vé đang chọn

        private DataRowView SelectedRow()
        {
            var row =
                grid.CurrentRow?.DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(
                    "Vui lòng chọn vé xe."
                );
            }

            return row;
        }

        #endregion


        #region 6. Tìm kiếm vé

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion


        #region 7. Xử lý thanh toán dùng chung

        private void PayTicket(
            string method,
            string message)
        {
            DataRowView row = SelectedRow();

            // Lấy ID vé cần thanh toán
            long ticketId =
                Convert.ToInt64(row["id"]);

            // Kiểm tra trạng thái vé
            string status =
                Convert.ToString(row["Trạng thái"]);

            string payment =
                Convert.ToString(row["Thanh toán"]);

            if (status == "CANCELLED")
            {
                throw new Exception(
                    "Vé đã bị hủy."
                );
            }

            if (payment != "UNPAID")
            {
                throw new Exception(
                    "Vé không còn chờ thanh toán."
                );
            }

            // Xác nhận đã nhận tiền thực tế
            if (!Ui.Confirm(message))
                return;

            // Cập nhật phương thức thanh toán
            BookingBUS.Pay(
                session,
                ticketId,
                method
            );

            RefreshData();

            MessageBox.Show(
                "Xác nhận thanh toán thành công!"
            );
        }

        #endregion


        #region 8. Thanh toán tiền mặt

        private void btnCash_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                PayTicket(
                    "CASH",
                    "Đã nhận tiền mặt?"
                );
            });
        }

        #endregion


        #region 9. Thanh toán chuyển khoản

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                PayTicket(
                    "TRANSFER",
                    "Đã nhận chuyển khoản?"
                );
            });
        }

        #endregion


        #region 10. Hủy vé và hoàn tiền

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Ui.Safe(() =>
            {
                DataRowView row = SelectedRow();

                long ticketId =
                    Convert.ToInt64(row["id"]);

                string status =
                    Convert.ToString(row["Trạng thái"]);

                string payment =
                    Convert.ToString(row["Thanh toán"]);

                // Chỉ được hủy vé chưa lên xe
                if (status != "BOOKED")
                {
                    throw new Exception(
                        "Chỉ được hủy vé chưa lên xe."
                    );
                }

                // Hiển thị thông báo theo trạng thái thanh toán
                string message =
                    payment == "CASH" ||
                    payment == "TRANSFER"

                    ? "Hủy vé? Chỉ xác nhận sau khi " +
                      "đã hoàn tiền thực tế."

                    : "Bạn có chắc chắn muốn hủy vé này?";

                if (!Ui.Confirm(message))
                    return;

                // Thực hiện hủy vé
                BookingBUS.Cancel(session, ticketId);

                RefreshData();

                MessageBox.Show("Đã hủy vé.");
            });
        }

        #endregion
    }
}