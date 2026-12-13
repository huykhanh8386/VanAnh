using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class BookingForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();

            this.l1 = new Label();
            this.l2 = new Label();
            this.l3 = new Label();

            this.lblTotal = new Label();

            this.txtOrigin = new ComboBox();
            this.txtDest = new ComboBox();

            this.dtDate = new DateTimePicker();

            this.btnSearch = new Button();
            this.btnSeats = new Button();
            this.btnSwap = new Button();

            this.grid = new DataGridView();

            this.gridCol0 = new DataGridViewTextBoxColumn();
            this.gridCol1 = new DataGridViewTextBoxColumn();
            this.gridCol2 = new DataGridViewTextBoxColumn();
            this.gridCol3 = new DataGridViewTextBoxColumn();
            this.gridCol4 = new DataGridViewTextBoxColumn();
            this.gridCol5 = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Location =
                new Point(20, 14);

            this.lblTitle.Size =
                new Size(1100, 45);

            this.lblTitle.Text =
                "TÌM CHUYẾN && ĐẶT VÉ";

            this.lblTitle.Font =
                new Font(
                    "Segoe UI",
                    21F,
                    FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // LABEL ĐIỂM ĐI
            // =====================================

            this.l1.Name = "l1";

            this.l1.Location =
                new Point(20, 70);

            this.l1.Size =
                new Size(220, 25);

            this.l1.Text = "Điểm đi";

            this.l1.Font =
                new Font("Segoe UI", 11F);

            // =====================================
            // COMBOBOX ĐIỂM ĐI
            // =====================================

            this.txtOrigin.Name = "txtOrigin";

            this.txtOrigin.Location =
                new Point(20, 100);

            this.txtOrigin.Size =
                new Size(220, 32);

            this.txtOrigin.Font =
                new Font("Segoe UI", 11F);

            this.txtOrigin.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.txtOrigin.FormattingEnabled = true;

            this.txtOrigin.DropDownWidth = 280;

            this.txtOrigin.MaxDropDownItems = 15;

            this.txtOrigin.TabIndex = 0;

            this.txtOrigin.Items.AddRange(
                new object[]
                {
                    "Tất cả"
                });

            this.txtOrigin.SelectedIndex = 0;

            this.txtOrigin.SelectedIndexChanged +=
                new System.EventHandler(
                    this.txtOrigin_SelectedIndexChanged);

            // =====================================
            // NÚT ĐỔI CHIỀU
            // =====================================

            this.btnSwap.Name = "btnSwap";

            this.btnSwap.Location =
                new Point(250, 97);

            this.btnSwap.Size =
                new Size(45, 35);

            this.btnSwap.Text = "⇄";

            this.btnSwap.Font =
                new Font(
                    "Segoe UI",
                    14F,
                    FontStyle.Bold);

            this.btnSwap.BackColor =
                Color.FromArgb(19, 38, 61);

            this.btnSwap.ForeColor =
                Color.White;

            this.btnSwap.FlatStyle =
                FlatStyle.Flat;

            this.btnSwap.FlatAppearance.BorderSize = 0;

            this.btnSwap.UseVisualStyleBackColor = false;

            this.btnSwap.Cursor = Cursors.Hand;

            this.btnSwap.TabIndex = 1;

            this.btnSwap.Click +=
                new System.EventHandler(
                    this.btnSwap_Click);

            // =====================================
            // LABEL ĐIỂM ĐẾN
            // =====================================

            this.l2.Name = "l2";

            this.l2.Location =
                new Point(305, 70);

            this.l2.Size =
                new Size(220, 25);

            this.l2.Text = "Điểm đến";

            this.l2.Font =
                new Font("Segoe UI", 11F);

            // =====================================
            // COMBOBOX ĐIỂM ĐẾN
            // =====================================

            this.txtDest.Name = "txtDest";

            this.txtDest.Location =
                new Point(305, 100);

            this.txtDest.Size =
                new Size(220, 32);

            this.txtDest.Font =
                new Font("Segoe UI", 11F);

            this.txtDest.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.txtDest.FormattingEnabled = true;

            this.txtDest.DropDownWidth = 280;

            this.txtDest.MaxDropDownItems = 15;

            this.txtDest.TabIndex = 2;

            this.txtDest.Items.AddRange(
                new object[]
                {
                    "Tất cả"
                });

            this.txtDest.SelectedIndex = 0;

            this.txtDest.SelectedIndexChanged +=
                new System.EventHandler(
                    this.txtDest_SelectedIndexChanged);

            // =====================================
            // LABEL NGÀY ĐI
            // =====================================

            this.l3.Name = "l3";

            this.l3.Location =
                new Point(540, 70);

            this.l3.Size =
                new Size(160, 25);

            this.l3.Text = "Ngày đi";

            this.l3.Font =
                new Font("Segoe UI", 11F);

            // =====================================
            // NGÀY ĐI
            // =====================================

            this.dtDate.Name = "dtDate";

            this.dtDate.Location =
                new Point(540, 100);

            this.dtDate.Size =
                new Size(160, 30);

            this.dtDate.Font =
                new Font("Segoe UI", 11F);

            this.dtDate.Format =
                DateTimePickerFormat.Custom;

            this.dtDate.CustomFormat =
                "dd/MM/yyyy";

            this.dtDate.TabIndex = 3;

            this.dtDate.ValueChanged +=
                new System.EventHandler(
                    this.dtDate_ValueChanged);

            // =====================================
            // NÚT TÌM CHUYẾN
            // =====================================

            this.btnSearch.Name = "btnSearch";

            this.btnSearch.Location =
                new Point(715, 95);

            this.btnSearch.Size =
                new Size(175, 40);

            this.btnSearch.Text =
                "TÌM CHUYẾN";

            this.btnSearch.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold);

            this.btnSearch.BackColor =
                Color.FromArgb(22, 105, 170);

            this.btnSearch.ForeColor =
                Color.White;

            this.btnSearch.FlatStyle =
                FlatStyle.Flat;

            this.btnSearch.FlatAppearance.BorderSize = 0;

            this.btnSearch.UseVisualStyleBackColor = false;

            this.btnSearch.Cursor =
                Cursors.Hand;

            this.btnSearch.TabIndex = 4;

            this.btnSearch.Click +=
                new System.EventHandler(
                    this.btnSearch_Click);

            // =====================================
            // NÚT CHỌN PHÒNG
            // =====================================

            this.btnSeats.Name = "btnSeats";

            this.btnSeats.Location =
                new Point(905, 95);

            this.btnSeats.Size =
                new Size(220, 40);

            this.btnSeats.Text =
                "CHỌN PHÒNG";

            this.btnSeats.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold);

            this.btnSeats.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnSeats.ForeColor =
                Color.White;

            this.btnSeats.FlatStyle =
                FlatStyle.Flat;

            this.btnSeats.FlatAppearance.BorderSize = 0;

            this.btnSeats.UseVisualStyleBackColor = false;

            this.btnSeats.Cursor =
                Cursors.Hand;

            this.btnSeats.TabIndex = 5;

            this.btnSeats.Enabled = false;

            this.btnSeats.Click +=
                new System.EventHandler(
                    this.btnSeats_Click);

            // =====================================
            // CỘT ĐIỂM ĐI
            // =====================================

            this.gridCol0.Name = "gridCol0";

            this.gridCol0.HeaderText =
                "Điểm đi";

            this.gridCol0.DataPropertyName =
                "Điểm đi";

            this.gridCol0.ReadOnly = true;

            this.gridCol0.FillWeight = 115F;

            // =====================================
            // CỘT ĐIỂM ĐẾN
            // =====================================

            this.gridCol1.Name = "gridCol1";

            this.gridCol1.HeaderText =
                "Điểm đến";

            this.gridCol1.DataPropertyName =
                "Điểm đến";

            this.gridCol1.ReadOnly = true;

            this.gridCol1.FillWeight = 125F;

            // =====================================
            // CỘT GIỜ ĐI
            // =====================================

            this.gridCol2.Name = "gridCol2";

            this.gridCol2.HeaderText =
                "Giờ đi";

            this.gridCol2.DataPropertyName =
                "Giờ đi";

            this.gridCol2.ReadOnly = true;

            this.gridCol2.FillWeight = 120F;

            this.gridCol2.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            // =====================================
            // CỘT BIỂN SỐ
            // =====================================

            this.gridCol3.Name = "gridCol3";

            this.gridCol3.HeaderText =
                "Biển số";

            this.gridCol3.DataPropertyName =
                "Biển số";

            this.gridCol3.ReadOnly = true;

            this.gridCol3.FillWeight = 85F;

            // =====================================
            // CỘT GIÁ VÉ
            // =====================================

            this.gridCol4.Name = "gridCol4";

            this.gridCol4.HeaderText =
                "Giá vé (VNĐ)";

            this.gridCol4.DataPropertyName =
                "Giá vé";

            this.gridCol4.ReadOnly = true;

            this.gridCol4.FillWeight = 85F;

            this.gridCol4.DefaultCellStyle.Format =
                "N0";

            this.gridCol4.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // =====================================
            // CỘT PHÒNG TRỐNG
            // =====================================

            this.gridCol5.Name = "gridCol5";

            this.gridCol5.HeaderText =
                "Phòng trống";

            this.gridCol5.DataPropertyName =
                "Phòng trống";

            this.gridCol5.ReadOnly = true;

            this.gridCol5.FillWeight = 80F;

            this.gridCol5.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // DATAGRIDVIEW
            // =====================================

            this.grid.Name = "grid";

            this.grid.Location =
                new Point(20, 155);

            this.grid.Size =
                new Size(1105, 440);

            this.grid.AutoGenerateColumns = false;

            this.grid.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.gridCol0,
                    this.gridCol1,
                    this.gridCol2,
                    this.gridCol3,
                    this.gridCol4,
                    this.gridCol5
                });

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

            this.grid.BackgroundColor =
                Color.White;

            this.grid.BorderStyle =
                BorderStyle.FixedSingle;

            this.grid.EnableHeadersVisualStyles = false;

            this.grid.ColumnHeadersHeight = 42;

            this.grid.ColumnHeadersDefaultCellStyle
                .BackColor =
                    Color.FromArgb(19, 38, 61);

            this.grid.ColumnHeadersDefaultCellStyle
                .ForeColor =
                    Color.White;

            this.grid.ColumnHeadersDefaultCellStyle
                .Font =
                    new Font(
                        "Segoe UI",
                        10F,
                        FontStyle.Bold);

            this.grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            this.grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(19, 38, 61);

            this.grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(22, 105, 170);

            this.grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            this.grid.AlternatingRowsDefaultCellStyle
                .BackColor =
                    Color.FromArgb(239, 244, 249);

            this.grid.RowTemplate.Height = 35;

            this.grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.grid.TabIndex = 6;

            this.grid.CellDoubleClick +=
                new DataGridViewCellEventHandler(
                    this.grid_CellDoubleClick);

            // =====================================
            // TỔNG SỐ CHUYẾN XE
            // =====================================

            this.lblTotal.Name = "lblTotal";

            this.lblTotal.Location =
                new Point(20, 610);

            this.lblTotal.Size =
                new Size(1105, 35);

            this.lblTotal.Text =
                "Tổng số chuyến còn mở bán: 0";

            this.lblTotal.Font =
                new Font(
                    "Segoe UI",
                    12F,
                    FontStyle.Bold);

            this.lblTotal.ForeColor =
                Color.FromArgb(16, 133, 108);

            this.lblTotal.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // =====================================
            // CẤU HÌNH BOOKINGFORM
            // =====================================

            this.AutoScaleMode =
                AutoScaleMode.Font;

            this.Font =
                new Font("Segoe UI", 10F);

            this.BackColor =
                Color.FromArgb(239, 244, 249);

            this.ClientSize =
                new Size(1150, 665);

            this.Name = "BookingForm";

            this.Text =
                "Vân Anh Limousine - Tìm chuyến và đặt vé";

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

            this.Controls.Add(this.txtOrigin);

            this.Controls.Add(this.btnSwap);

            this.Controls.Add(this.l2);

            this.Controls.Add(this.txtDest);

            this.Controls.Add(this.l3);

            this.Controls.Add(this.dtDate);

            this.Controls.Add(this.btnSearch);

            this.Controls.Add(this.btnSeats);

            this.Controls.Add(this.grid);

            this.Controls.Add(this.lblTotal);

            this.Load +=
                new System.EventHandler(
                    this.Form_Load);

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).EndInit();

            this.ResumeLayout(false);

            this.PerformLayout();
        }

        // =====================================
        // KHAI BÁO CÁC CONTROL
        // =====================================

        private Label lblTitle;

        private Label l1;
        private Label l2;
        private Label l3;

        private Label lblTotal;

        private ComboBox txtOrigin;
        private ComboBox txtDest;

        private DateTimePicker dtDate;

        private Button btnSearch;
        private Button btnSeats;
        private Button btnSwap;

        private DataGridView grid;

        private DataGridViewTextBoxColumn gridCol0;
        private DataGridViewTextBoxColumn gridCol1;
        private DataGridViewTextBoxColumn gridCol2;
        private DataGridViewTextBoxColumn gridCol3;
        private DataGridViewTextBoxColumn gridCol4;
        private DataGridViewTextBoxColumn gridCol5;
    }
}