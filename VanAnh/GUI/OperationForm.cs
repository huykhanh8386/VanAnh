using System;
using System.Data;
using System.Windows.Forms;
using VanAnh.BUS;
using VanAnh.DTO;

namespace VanAnh.GUI
{
    public partial class OperationForm : Form
    {
        #region 1. Khai báo biến

        // Phiên đăng nhập hiện tại
        private Session session;

        // Ngăn sự kiện chạy trong quá trình tải dữ liệu
        private bool loading;

        #endregion


        #region 2. Khởi tạo Form

        public OperationForm()
        {
            InitializeComponent();
        }

        internal OperationForm(Session s) : this()
        {
            session = s;
        }

        #endregion


        #region 3. Sự kiện Load Form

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


        #region 4. Phân quyền điều hành

        private void ApplyRole()
        {
            // Admin, điều phối và tài xế
            // được mở đón khách và đóng chuyến
            bool canOperate = session.Is(
                "ADMIN",
                "DISPATCH",
                "DRIVER"
            );

            btnBoard.Enabled = canOperate;
            btnClose.Enabled = canOperate;

            // Phụ xe cũng được xác nhận hành khách lên xe
            btnCheck.Enabled = session.Is(
                "ADMIN",
                "DISPATCH",
                "DRIVER",
                "ASSISTANT"
            );
        }

        #endregion


        #region 5. Lấy ID từ DataGridView

        private long GetSelectedId(
            DataGridView dataGrid,
            string message)
        {
            if (dataGrid.CurrentRow == null)
            {
                throw new Exception(message);
            }

            var row = dataGrid.CurrentRow
                .DataBoundItem as DataRowView;

            if (row == null)
            {
                throw new Exception(message);
            }

            return Convert.ToInt64(row["id"]);
        }

        #endregion


        #region 6. Tải danh sách chuyến xe

        private void RefreshData()
        {
            loading = true;

            try
            {
                // Xóa dữ liệu cũ
                gridPeople.DataSource = null;
                gridTrips.DataSource = null;

                // Lấy danh sách chuyến từ tầng BUS
                DataTable trips =
                    BookingBUS.Operations(session);

                // Giữ nguyên các cột trong Designer
                gridTrips.AutoGenerateColumns = false;

                gridTrips.DataSource = trips;
            }
            finally
            {
                loading = false;
            }

            // Tải hành khách của chuyến đang chọn
            People();
        }

        #endregion


        #region 7. Tải danh sách hành khách

        private void People()
        {
            gridPeople.DataSource = null;

            if (gridTrips.CurrentRow == null ||
                !(gridTrips.CurrentRow.DataBoundItem
                    is DataRowView))
            {
                return;
            }

            // Lấy ID chuyến xe đang chọn
            long tripId = GetSelectedId(
                gridTrips,
                "Vui lòng chọn chuyến xe."
            );

            // Lấy danh sách hành khách
            DataTable people = BookingBUS.Manifest(
                session,
                tripId
            );

            gridPeople.AutoGenerateColumns = false;

            gridPeople.DataSource = people;
        }

        #endregion


        #region 8. Sự kiện chọn chuyến xe

        private void gridTrips_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (session == null || loading)
            {
                return;
            }

            Ui.Safe(People);
        }

        #endregion


        #region 9. Làm mới dữ liệu

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        #endregion


        #region 10. Xem danh sách hành khách

        private void btnPeople_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(People);
        }

        #endregion


        #region 11. Mở đón khách

        private void btnBoard_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                long tripId = GetSelectedId(
                    gridTrips,
                    "Vui lòng chọn chuyến cần mở đón khách."
                );

                // Chuyển trạng thái sang BOARDING
                BookingBUS.Boarding(session, tripId);

                RefreshData();

                MessageBox.Show(
                    "Đã mở đón khách cho chuyến xe.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        #endregion


        #region 12. Xác nhận hành khách lên xe

        private void btnCheck_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                long ticketId = GetSelectedId(
                    gridPeople,
                    "Vui lòng chọn hành khách cần xác nhận."
                );

                // Chuyển trạng thái vé sang BOARDED
                BookingBUS.CheckIn(session, ticketId);

                People();

                MessageBox.Show(
                    "Đã xác nhận hành khách lên xe.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        #endregion


        #region 13. Đóng chuyến xe

        private void btnClose_Click(
            object sender,
            EventArgs e)
        {
            Ui.Safe(() =>
            {
                long tripId = GetSelectedId(
                    gridTrips,
                    "Vui lòng chọn chuyến cần đóng."
                );

                if (!Ui.Confirm(
                    "Bạn có chắc chắn muốn đóng chuyến xe?"))
                {
                    return;
                }

                // Chuyển trạng thái sang CLOSED
                BookingBUS.Close(session, tripId);

                RefreshData();

                MessageBox.Show(
                    "Đã đóng chuyến xe.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        #endregion
    }
}