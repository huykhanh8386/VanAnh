using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class RevenueForm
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

            this.l1 = new Label();
            this.dtFrom = new DateTimePicker();

            this.l2 = new Label();
            this.dtTo = new DateTimePicker();

            this.btnSearch = new Button();
            this.btnExport = new Button();

            this.lblTotal = new Label();

            this.grid = new DataGridView();

            this.gridCol0 = new DataGridViewTextBoxColumn();
            this.gridCol1 = new DataGridViewTextBoxColumn();
            this.gridCol2 = new DataGridViewTextBoxColumn();
            this.gridCol3 = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ BÁO CÁO
            // =====================================

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Location = new Point(20, 14);

            this.lblTitle.Size = new Size(1010, 45);

            this.lblTitle.Text =
                "BÁO CÁO DOANH THU THEO NGÀY ĐẶT VÉ";

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // LABEL TỪ NGÀY
            // =====================================

            this.l1.Name = "l1";

            this.l1.Location = new Point(20, 70);

            this.l1.Size = new Size(150, 25);

            this.l1.Text = "Từ ngày";

            this.l1.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            // =====================================
            // CHỌN NGÀY BẮT ĐẦU
            // =====================================

            this.dtFrom.Name = "dtFrom";

            this.dtFrom.Location = new Point(20, 98);

            this.dtFrom.Size = new Size(150, 30);

            this.dtFrom.Font =
                new Font("Segoe UI", 11F);

            this.dtFrom.Format =
                DateTimePickerFormat.Custom;

            this.dtFrom.CustomFormat = "dd/MM/yyyy";

            this.dtFrom.TabIndex = 0;

            // =====================================
            // LABEL ĐẾN NGÀY
            // =====================================

            this.l2.Name = "l2";

            this.l2.Location = new Point(185, 70);

            this.l2.Size = new Size(150, 25);

            this.l2.Text = "Đến ngày";

            this.l2.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            // =====================================
            // CHỌN NGÀY KẾT THÚC
            // =====================================

            this.dtTo.Name = "dtTo";

            this.dtTo.Location = new Point(185, 98);

            this.dtTo.Size = new Size(150, 30);

            this.dtTo.Font =
                new Font("Segoe UI", 11F);

            this.dtTo.Format =
                DateTimePickerFormat.Custom;

            this.dtTo.CustomFormat = "dd/MM/yyyy";

            this.dtTo.TabIndex = 1;

            // =====================================
            // NÚT THỐNG KÊ
            // =====================================

            this.btnSearch.Name = "btnSearch";

            this.btnSearch.Location = new Point(350, 93);

            this.btnSearch.Size = new Size(155, 38);

            this.btnSearch.Text = "THỐNG KÊ";

            this.btnSearch.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.btnSearch.BackColor =
                Color.FromArgb(22, 105, 170);

            this.btnSearch.ForeColor = Color.White;

            this.btnSearch.FlatStyle = FlatStyle.Flat;

            this.btnSearch.FlatAppearance.BorderSize = 0;

            this.btnSearch.UseVisualStyleBackColor = false;

            this.btnSearch.Cursor = Cursors.Hand;

            this.btnSearch.TabIndex = 2;

            this.btnSearch.Click +=
                new System.EventHandler(this.btnSearch_Click);

            // =====================================
            // NÚT XUẤT CSV
            // =====================================

            this.btnExport.Name = "btnExport";

            this.btnExport.Location = new Point(515, 93);

            this.btnExport.Size = new Size(155, 38);

            this.btnExport.Text = "XUẤT CSV";

            this.btnExport.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.btnExport.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnExport.ForeColor = Color.White;

            this.btnExport.FlatStyle = FlatStyle.Flat;

            this.btnExport.FlatAppearance.BorderSize = 0;

            this.btnExport.UseVisualStyleBackColor = false;

            this.btnExport.Cursor = Cursors.Hand;

            this.btnExport.Enabled = false;

            this.btnExport.TabIndex = 3;

            this.btnExport.Click +=
                new System.EventHandler(this.btnExport_Click);

            // =====================================
            // LABEL TỔNG DOANH THU
            // =====================================

            this.lblTotal.Name = "lblTotal";

            this.lblTotal.Location = new Point(685, 93);

            this.lblTotal.Size = new Size(345, 40);

            this.lblTotal.Text = "Tổng: 0 đ";

            this.lblTotal.Font =
                new Font("Segoe UI", 14F, FontStyle.Bold);

            this.lblTotal.ForeColor =
                Color.FromArgb(16, 133, 108);

            this.lblTotal.TextAlign =
                ContentAlignment.MiddleRight;

            // =====================================
            // CỘT NGÀY ĐẶT VÉ
            // =====================================

            this.gridCol0.Name = "gridCol0";

            this.gridCol0.HeaderText = "Ngày đặt";

            this.gridCol0.DataPropertyName = "Ngày đặt";

            this.gridCol0.ReadOnly = true;

            this.gridCol0.FillWeight = 100F;

            this.gridCol0.DefaultCellStyle.Format =
                "dd/MM/yyyy";

            this.gridCol0.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // CỘT SỐ VÉ HIỆU LỰC
            // =====================================

            this.gridCol1.Name = "gridCol1";

            this.gridCol1.HeaderText = "Vé hiệu lực";

            this.gridCol1.DataPropertyName = "Vé hiệu lực";

            this.gridCol1.ReadOnly = true;

            this.gridCol1.FillWeight = 90F;

            this.gridCol1.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // CỘT SỐ VÉ HỦY
            // =====================================

            this.gridCol2.Name = "gridCol2";

            this.gridCol2.HeaderText = "Vé hủy";

            this.gridCol2.DataPropertyName = "Vé hủy";

            this.gridCol2.ReadOnly = true;

            this.gridCol2.FillWeight = 80F;

            this.gridCol2.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // CỘT DOANH THU THUẦN
            // =====================================

            this.gridCol3.Name = "gridCol3";

            this.gridCol3.HeaderText =
                "Doanh thu thuần theo vé (VNĐ)";

            this.gridCol3.DataPropertyName =
                "Doanh thu thuần theo vé";

            this.gridCol3.ReadOnly = true;

            this.gridCol3.FillWeight = 150F;

            this.gridCol3.DefaultCellStyle.Format = "N0";

            this.gridCol3.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // =====================================
            // DATAGRIDVIEW DOANH THU
            // =====================================

            this.grid.Name = "grid";

            this.grid.Location = new Point(20, 155);

            this.grid.Size = new Size(1010, 440);

            this.grid.AutoGenerateColumns = false;

            this.grid.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.gridCol0,
                    this.gridCol1,
                    this.gridCol2,
                    this.gridCol3
                }
            );

            this.grid.ReadOnly = true;

            this.grid.AllowUserToAddRows = false;

            this.grid.AllowUserToDeleteRows = false;

            this.grid.AllowUserToResizeRows = false;

            this.grid.MultiSelect = false;

            this.grid.RowHeadersVisible = false;

            this.grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.grid.BackgroundColor = Color.White;

            this.grid.BorderStyle = BorderStyle.FixedSingle;

            // =====================================
            // ĐỊNH DẠNG TIÊU ĐỀ BẢNG
            // =====================================

            this.grid.EnableHeadersVisualStyles = false;

            this.grid.ColumnHeadersHeight = 42;

            this.grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(19, 38, 61);

            this.grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // ĐỊNH DẠNG CÁC DÒNG DỮ LIỆU
            // =====================================

            this.grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            this.grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(19, 38, 61);

            this.grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(22, 105, 170);

            this.grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            this.grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(239, 244, 249);

            this.grid.RowTemplate.Height = 35;

            this.grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.grid.TabIndex = 4;

            // =====================================
            // CẤU HÌNH REVENUEFORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;

            this.Font = new Font("Segoe UI", 10F);

            this.BackColor =
                Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(1050, 620);

            this.Name = "RevenueForm";

            this.Text = "Báo cáo doanh thu";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.AcceptButton = this.btnSearch;

            // =====================================
            // THÊM CONTROL VÀO FORM
            // =====================================

            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.l1);
            this.Controls.Add(this.dtFrom);

            this.Controls.Add(this.l2);
            this.Controls.Add(this.dtTo);

            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnExport);

            this.Controls.Add(this.lblTotal);

            this.Controls.Add(this.grid);

            // =====================================
            // ĐĂNG KÝ SỰ KIỆN
            // =====================================

            this.Load +=
                new System.EventHandler(this.Form_Load);

            this.dtFrom.ValueChanged +=
                new System.EventHandler(
                    this.DateFilter_ValueChanged
                );

            this.dtTo.ValueChanged +=
                new System.EventHandler(
                    this.DateFilter_ValueChanged
                );

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion


        #region 3. Khai báo Label

        private Label lblTitle;

        private Label l1;

        private Label l2;

        private Label lblTotal;

        #endregion


        #region 4. Khai báo bộ lọc thời gian

        private DateTimePicker dtFrom;

        private DateTimePicker dtTo;

        #endregion


        #region 5. Khai báo Button

        private Button btnSearch;

        private Button btnExport;

        #endregion


        #region 6. Khai báo bảng doanh thu

        private DataGridView grid;

        private DataGridViewTextBoxColumn gridCol0;

        private DataGridViewTextBoxColumn gridCol1;

        private DataGridViewTextBoxColumn gridCol2;

        private DataGridViewTextBoxColumn gridCol3;

        #endregion
    }
}