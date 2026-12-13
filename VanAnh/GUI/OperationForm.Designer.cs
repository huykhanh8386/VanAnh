using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class OperationForm
    {
        #region 1. Quản lý tài nguyên

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #endregion


        #region 2. Khởi tạo giao diện

        private void InitializeComponent()
        {
            // =====================================
            // KHỞI TẠO CONTROL
            // =====================================

            this.lblTitle = new Label();

            this.btnRefresh = new Button();
            this.btnPeople = new Button();
            this.btnBoard = new Button();
            this.btnClose = new Button();
            this.btnCheck = new Button();

            this.l1 = new Label();
            this.l2 = new Label();

            this.gridTrips = new DataGridView();
            this.gridPeople = new DataGridView();

            this.gridTripsCol0 = new DataGridViewTextBoxColumn();
            this.gridTripsCol1 = new DataGridViewTextBoxColumn();
            this.gridTripsCol2 = new DataGridViewTextBoxColumn();
            this.gridTripsCol3 = new DataGridViewTextBoxColumn();
            this.gridTripsCol4 = new DataGridViewTextBoxColumn();

            this.gridPeopleCol0 = new DataGridViewTextBoxColumn();
            this.gridPeopleCol1 = new DataGridViewTextBoxColumn();
            this.gridPeopleCol2 = new DataGridViewTextBoxColumn();
            this.gridPeopleCol3 = new DataGridViewTextBoxColumn();
            this.gridPeopleCol4 = new DataGridViewTextBoxColumn();
            this.gridPeopleCol5 = new DataGridViewTextBoxColumn();
            this.gridPeopleCol6 = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)
                (this.gridTrips)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.gridPeople)).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(1010, 45);

            this.lblTitle.Text =
                "ĐIỀU HÀNH CHUYẾN & HÀNH KHÁCH";

            this.lblTitle.UseMnemonic = false;

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // NÚT LÀM MỚI
            // =====================================

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Location = new Point(20, 75);
            this.btnRefresh.Size = new Size(160, 38);

            this.btnRefresh.Text = "LÀM MỚI";

            this.btnRefresh.BackColor =
                Color.FromArgb(22, 105, 170);

            this.btnRefresh.ForeColor = Color.White;

            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.TabIndex = 0;

            this.btnRefresh.Click +=
                new System.EventHandler(this.btnRefresh_Click);

            // =====================================
            // NÚT DANH SÁCH KHÁCH
            // =====================================

            this.btnPeople.Name = "btnPeople";
            this.btnPeople.Location = new Point(190, 75);
            this.btnPeople.Size = new Size(190, 38);

            this.btnPeople.Text = "DANH SÁCH KHÁCH";

            this.btnPeople.BackColor =
                Color.FromArgb(22, 105, 170);

            this.btnPeople.ForeColor = Color.White;

            this.btnPeople.FlatStyle = FlatStyle.Flat;
            this.btnPeople.FlatAppearance.BorderSize = 0;
            this.btnPeople.UseVisualStyleBackColor = false;
            this.btnPeople.Cursor = Cursors.Hand;
            this.btnPeople.TabIndex = 1;

            this.btnPeople.Click +=
                new System.EventHandler(this.btnPeople_Click);

            // =====================================
            // NÚT MỞ ĐÓN KHÁCH
            // =====================================

            this.btnBoard.Name = "btnBoard";
            this.btnBoard.Location = new Point(390, 75);
            this.btnBoard.Size = new Size(190, 38);

            this.btnBoard.Text = "MỞ ĐÓN KHÁCH";

            this.btnBoard.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnBoard.ForeColor = Color.White;

            this.btnBoard.FlatStyle = FlatStyle.Flat;
            this.btnBoard.FlatAppearance.BorderSize = 0;
            this.btnBoard.UseVisualStyleBackColor = false;
            this.btnBoard.Cursor = Cursors.Hand;
            this.btnBoard.TabIndex = 2;

            this.btnBoard.Click +=
                new System.EventHandler(this.btnBoard_Click);

            // =====================================
            // NÚT ĐÓNG CHUYẾN
            // =====================================

            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new Point(590, 75);
            this.btnClose.Size = new Size(180, 38);

            this.btnClose.Text = "ĐÓNG CHUYẾN";

            this.btnClose.BackColor =
                Color.FromArgb(170, 48, 55);

            this.btnClose.ForeColor = Color.White;

            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.TabIndex = 3;

            this.btnClose.Click +=
                new System.EventHandler(this.btnClose_Click);

            // =====================================
            // NÚT XÁC NHẬN LÊN XE
            // =====================================

            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Location = new Point(780, 75);
            this.btnCheck.Size = new Size(250, 38);

            this.btnCheck.Text = "XÁC NHẬN LÊN XE";

            this.btnCheck.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnCheck.ForeColor = Color.White;

            this.btnCheck.FlatStyle = FlatStyle.Flat;
            this.btnCheck.FlatAppearance.BorderSize = 0;
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Cursor = Cursors.Hand;
            this.btnCheck.TabIndex = 4;

            this.btnCheck.Click +=
                new System.EventHandler(this.btnCheck_Click);

            // =====================================
            // LABEL DANH SÁCH CHUYẾN
            // =====================================

            this.l1.Name = "l1";
            this.l1.Location = new Point(20, 120);
            this.l1.Size = new Size(600, 25);

            this.l1.Text = "DANH SÁCH CHUYẾN XE";

            this.l1.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            this.l1.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // CỘT TUYẾN ĐƯỜNG
            // =====================================

            this.gridTripsCol0.Name = "gridTripsCol0";
            this.gridTripsCol0.HeaderText = "Tuyến";
            this.gridTripsCol0.DataPropertyName = "Tuyến";
            this.gridTripsCol0.ReadOnly = true;
            this.gridTripsCol0.FillWeight = 160F;

            // =====================================
            // CỘT GIỜ ĐI
            // =====================================

            this.gridTripsCol1.Name = "gridTripsCol1";
            this.gridTripsCol1.HeaderText = "Giờ đi";
            this.gridTripsCol1.DataPropertyName = "Giờ đi";
            this.gridTripsCol1.ReadOnly = true;
            this.gridTripsCol1.FillWeight = 100F;

            this.gridTripsCol1.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            // =====================================
            // CỘT PHƯƠNG TIỆN
            // =====================================

            this.gridTripsCol2.Name = "gridTripsCol2";
            this.gridTripsCol2.HeaderText = "Xe";
            this.gridTripsCol2.DataPropertyName = "Xe";
            this.gridTripsCol2.ReadOnly = true;
            this.gridTripsCol2.FillWeight = 80F;

            // =====================================
            // CỘT TRẠNG THÁI CHUYẾN
            // =====================================

            this.gridTripsCol3.Name = "gridTripsCol3";
            this.gridTripsCol3.HeaderText = "Trạng thái";
            this.gridTripsCol3.DataPropertyName = "Trạng thái";
            this.gridTripsCol3.ReadOnly = true;
            this.gridTripsCol3.FillWeight = 90F;

            // =====================================
            // CỘT SỐ PHÒNG ĐÃ ĐẶT
            // =====================================

            this.gridTripsCol4.Name = "gridTripsCol4";
            this.gridTripsCol4.HeaderText = "Đã đặt";
            this.gridTripsCol4.DataPropertyName = "Đã đặt";
            this.gridTripsCol4.ReadOnly = true;
            this.gridTripsCol4.FillWeight = 65F;

            this.gridTripsCol4.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // BẢNG DANH SÁCH CHUYẾN
            // =====================================

            this.gridTrips.Name = "gridTrips";
            this.gridTrips.Location = new Point(20, 145);
            this.gridTrips.Size = new Size(1010, 185);

            this.gridTrips.AutoGenerateColumns = false;

            this.gridTrips.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.gridTripsCol0,
                    this.gridTripsCol1,
                    this.gridTripsCol2,
                    this.gridTripsCol3,
                    this.gridTripsCol4
                }
            );

            this.gridTrips.ReadOnly = true;
            this.gridTrips.AllowUserToAddRows = false;
            this.gridTrips.AllowUserToDeleteRows = false;
            this.gridTrips.AllowUserToResizeRows = false;
            this.gridTrips.MultiSelect = false;
            this.gridTrips.RowHeadersVisible = false;

            this.gridTrips.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.gridTrips.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.gridTrips.BackgroundColor = Color.White;

            this.gridTrips.EnableHeadersVisualStyles = false;
            this.gridTrips.ColumnHeadersHeight = 36;

            this.gridTrips.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(19, 38, 61);

            this.gridTrips.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.gridTrips.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.gridTrips.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(239, 244, 249);

            this.gridTrips.RowTemplate.Height = 32;

            this.gridTrips.TabIndex = 5;

            this.gridTrips.SelectionChanged +=
                new System.EventHandler(
                    this.gridTrips_SelectionChanged
                );

            // =====================================
            // LABEL DANH SÁCH HÀNH KHÁCH
            // =====================================

            this.l2.Name = "l2";
            this.l2.Location = new Point(20, 345);
            this.l2.Size = new Size(1010, 25);

            this.l2.Text =
                "DANH SÁCH HÀNH KHÁCH CỦA CHUYẾN ĐÃ CHỌN";

            this.l2.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            this.l2.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // CỘT SỐ PHÒNG
            // =====================================

            this.gridPeopleCol0.Name = "gridPeopleCol0";
            this.gridPeopleCol0.HeaderText = "Phòng";
            this.gridPeopleCol0.DataPropertyName = "Phòng";
            this.gridPeopleCol0.ReadOnly = true;
            this.gridPeopleCol0.FillWeight = 55F;

            // =====================================
            // CỘT HỌ TÊN HÀNH KHÁCH
            // =====================================

            this.gridPeopleCol1.Name = "gridPeopleCol1";
            this.gridPeopleCol1.HeaderText = "Hành khách";
            this.gridPeopleCol1.DataPropertyName = "Hành khách";
            this.gridPeopleCol1.ReadOnly = true;
            this.gridPeopleCol1.FillWeight = 125F;

            // =====================================
            // CỘT SỐ ĐIỆN THOẠI
            // =====================================

            this.gridPeopleCol2.Name = "gridPeopleCol2";
            this.gridPeopleCol2.HeaderText = "Điện thoại";
            this.gridPeopleCol2.DataPropertyName = "Điện thoại";
            this.gridPeopleCol2.ReadOnly = true;

            // =====================================
            // CỘT ĐIỂM ĐÓN
            // =====================================

            this.gridPeopleCol3.Name = "gridPeopleCol3";
            this.gridPeopleCol3.HeaderText = "Điểm đón";
            this.gridPeopleCol3.DataPropertyName = "Điểm đón";
            this.gridPeopleCol3.ReadOnly = true;
            this.gridPeopleCol3.FillWeight = 125F;

            // =====================================
            // CỘT ĐIỂM TRẢ
            // =====================================

            this.gridPeopleCol4.Name = "gridPeopleCol4";
            this.gridPeopleCol4.HeaderText = "Điểm trả";
            this.gridPeopleCol4.DataPropertyName = "Điểm trả";
            this.gridPeopleCol4.ReadOnly = true;
            this.gridPeopleCol4.FillWeight = 125F;

            // =====================================
            // CỘT THANH TOÁN
            // =====================================

            this.gridPeopleCol5.Name = "gridPeopleCol5";
            this.gridPeopleCol5.HeaderText = "Thanh toán";
            this.gridPeopleCol5.DataPropertyName = "Thanh toán";
            this.gridPeopleCol5.ReadOnly = true;

            // =====================================
            // CỘT TRẠNG THÁI HÀNH KHÁCH
            // =====================================

            this.gridPeopleCol6.Name = "gridPeopleCol6";
            this.gridPeopleCol6.HeaderText = "Trạng thái";
            this.gridPeopleCol6.DataPropertyName = "Trạng thái";
            this.gridPeopleCol6.ReadOnly = true;

            // =====================================
            // BẢNG DANH SÁCH HÀNH KHÁCH
            // =====================================

            this.gridPeople.Name = "gridPeople";
            this.gridPeople.Location = new Point(20, 375);
            this.gridPeople.Size = new Size(1010, 265);

            this.gridPeople.AutoGenerateColumns = false;

            this.gridPeople.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.gridPeopleCol0,
                    this.gridPeopleCol1,
                    this.gridPeopleCol2,
                    this.gridPeopleCol3,
                    this.gridPeopleCol4,
                    this.gridPeopleCol5,
                    this.gridPeopleCol6
                }
            );

            this.gridPeople.ReadOnly = true;
            this.gridPeople.AllowUserToAddRows = false;
            this.gridPeople.AllowUserToDeleteRows = false;
            this.gridPeople.AllowUserToResizeRows = false;
            this.gridPeople.MultiSelect = false;
            this.gridPeople.RowHeadersVisible = false;

            this.gridPeople.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.gridPeople.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.gridPeople.BackgroundColor = Color.White;

            this.gridPeople.EnableHeadersVisualStyles = false;
            this.gridPeople.ColumnHeadersHeight = 36;

            this.gridPeople.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(19, 38, 61);

            this.gridPeople.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.gridPeople.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.gridPeople.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(239, 244, 249);

            this.gridPeople.RowTemplate.Height = 32;

            this.gridPeople.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.gridPeople.TabIndex = 6;

            // =====================================
            // CẤU HÌNH OPERATIONFORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;

            this.Font = new Font("Segoe UI", 10F);

            this.BackColor =
                Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(1050, 665);

            this.Name = "OperationForm";

            this.Text = "Điều hành chuyến xe";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            // =====================================
            // THÊM CONTROL VÀO FORM
            // =====================================

            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnPeople);
            this.Controls.Add(this.btnBoard);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCheck);

            this.Controls.Add(this.l1);
            this.Controls.Add(this.gridTrips);

            this.Controls.Add(this.l2);
            this.Controls.Add(this.gridPeople);

            this.Load +=
                new System.EventHandler(this.Form_Load);

            ((System.ComponentModel.ISupportInitialize)
                (this.gridTrips)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.gridPeople)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion


        #region 3. Khai báo Label

        private Label lblTitle;
        private Label l1;
        private Label l2;

        #endregion


        #region 4. Khai báo Button

        private Button btnRefresh;
        private Button btnPeople;
        private Button btnBoard;
        private Button btnClose;
        private Button btnCheck;

        #endregion


        #region 5. Khai báo bảng chuyến xe

        private DataGridView gridTrips;

        private DataGridViewTextBoxColumn gridTripsCol0;
        private DataGridViewTextBoxColumn gridTripsCol1;
        private DataGridViewTextBoxColumn gridTripsCol2;
        private DataGridViewTextBoxColumn gridTripsCol3;
        private DataGridViewTextBoxColumn gridTripsCol4;

        #endregion


        #region 6. Khai báo bảng hành khách

        private DataGridView gridPeople;

        private DataGridViewTextBoxColumn gridPeopleCol0;
        private DataGridViewTextBoxColumn gridPeopleCol1;
        private DataGridViewTextBoxColumn gridPeopleCol2;
        private DataGridViewTextBoxColumn gridPeopleCol3;
        private DataGridViewTextBoxColumn gridPeopleCol4;
        private DataGridViewTextBoxColumn gridPeopleCol5;
        private DataGridViewTextBoxColumn gridPeopleCol6;

        #endregion
    }
}