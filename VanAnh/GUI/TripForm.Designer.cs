using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class TripForm
    {
        #region 1. Quản lý tài nguyên

        private IContainer components = null;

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
            this.lblTitle = new Label();

            this.lblDate = new Label();
            this.dtFilter = new DateTimePicker();
            this.btnRefresh = new Button();

            this.grid = new DataGridView();

            this.gridCol0 = new DataGridViewTextBoxColumn();
            this.gridCol1 = new DataGridViewTextBoxColumn();
            this.gridCol2 = new DataGridViewTextBoxColumn();
            this.gridCol3 = new DataGridViewTextBoxColumn();
            this.gridCol4 = new DataGridViewTextBoxColumn();
            this.gridCol5 = new DataGridViewTextBoxColumn();
            this.gridCol6 = new DataGridViewTextBoxColumn();

            this.label0 = new Label();
            this.cmbRoute = new ComboBox();

            this.label1 = new Label();
            this.cmbVehicle = new ComboBox();

            this.label2 = new Label();
            this.cmbDriver = new ComboBox();

            this.label3 = new Label();
            this.cmbAssistant = new ComboBox();

            this.label4 = new Label();
            this.dtDepart = new DateTimePicker();

            this.label5 = new Label();
            this.nudFare = new NumericUpDown();

            this.lblMode = new Label();

            this.btnNew = new Button();
            this.btnEdit = new Button();
            this.btnSave = new Button();
            this.btnStop = new Button();

            ((ISupportInitialize)this.grid).BeginInit();
            ((ISupportInitialize)this.nudFare).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(900, 45);
            this.lblTitle.Text = "QUẢN LÝ LỊCH CHUYẾN";

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // BỘ LỌC NGÀY
            // =====================================

            this.lblDate.Name = "lblDate";
            this.lblDate.Location = new Point(300, 70);
            this.lblDate.Size = new Size(170, 25);
            this.lblDate.Text = "Ngày cần xem";

            this.lblDate.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.dtFilter.Name = "dtFilter";
            this.dtFilter.Location = new Point(300, 98);
            this.dtFilter.Size = new Size(170, 30);
            this.dtFilter.Format = DateTimePickerFormat.Custom;
            this.dtFilter.CustomFormat = "dd/MM/yyyy";
            this.dtFilter.TabIndex = 10;

            // =====================================
            // NÚT LÀM MỚI DANH SÁCH
            // =====================================

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Location = new Point(485, 93);
            this.btnRefresh.Size = new Size(160, 38);
            this.btnRefresh.Text = "LÀM MỚI";

            this.btnRefresh.BackColor = Color.FromArgb(22, 105, 170);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.TabIndex = 11;

            this.btnRefresh.Click +=
                new EventHandler(this.btnRefresh_Click);

            // =====================================
            // CỘT TUYẾN ĐƯỜNG
            // =====================================

            this.gridCol0.Name = "gridCol0";
            this.gridCol0.HeaderText = "Tuyến";
            this.gridCol0.DataPropertyName = "Tuyến";
            this.gridCol0.ReadOnly = true;
            this.gridCol0.FillWeight = 150F;

            // Cột biển số
            this.gridCol1.Name = "gridCol1";
            this.gridCol1.HeaderText = "Biển số";
            this.gridCol1.DataPropertyName = "Biển số";
            this.gridCol1.ReadOnly = true;
            this.gridCol1.FillWeight = 90F;

            // Cột giờ đi
            this.gridCol2.Name = "gridCol2";
            this.gridCol2.HeaderText = "Giờ đi";
            this.gridCol2.DataPropertyName = "Giờ đi";
            this.gridCol2.ReadOnly = true;
            this.gridCol2.FillWeight = 115F;

            this.gridCol2.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            // Cột giờ đến
            this.gridCol3.Name = "gridCol3";
            this.gridCol3.HeaderText = "Giờ đến";
            this.gridCol3.DataPropertyName = "Giờ đến";
            this.gridCol3.ReadOnly = true;
            this.gridCol3.FillWeight = 115F;

            this.gridCol3.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            // Cột giá vé
            this.gridCol4.Name = "gridCol4";
            this.gridCol4.HeaderText = "Giá vé";
            this.gridCol4.DataPropertyName = "Giá vé";
            this.gridCol4.ReadOnly = true;
            this.gridCol4.FillWeight = 85F;
            this.gridCol4.DefaultCellStyle.Format = "N0";

            this.gridCol4.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Cột trạng thái
            this.gridCol5.Name = "gridCol5";
            this.gridCol5.HeaderText = "Trạng thái";
            this.gridCol5.DataPropertyName = "Trạng thái";
            this.gridCol5.ReadOnly = true;
            this.gridCol5.FillWeight = 100F;

            // Cột số phòng còn trống
            this.gridCol6.Name = "gridCol6";
            this.gridCol6.HeaderText = "Còn trống";
            this.gridCol6.DataPropertyName = "Còn trống";
            this.gridCol6.ReadOnly = true;
            this.gridCol6.FillWeight = 70F;

            this.gridCol6.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =====================================
            // BẢNG DANH SÁCH CHUYẾN XE
            // =====================================

            this.grid.Name = "grid";
            this.grid.Location = new Point(300, 145);
            this.grid.Size = new Size(730, 465);

            this.grid.AutoGenerateColumns = false;

            this.grid.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.gridCol0,
                    this.gridCol1,
                    this.gridCol2,
                    this.gridCol3,
                    this.gridCol4,
                    this.gridCol5,
                    this.gridCol6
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

            this.grid.BackgroundColor = Color.White;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.ColumnHeadersHeight = 42;

            this.grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(19, 38, 61);

            this.grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(239, 244, 249);

            this.grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(22, 105, 170);

            this.grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            this.grid.RowTemplate.Height = 42;

            this.grid.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            this.grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.grid.TabIndex = 12;

            // =====================================
            // CHỌN TUYẾN ĐƯỜNG
            // =====================================

            this.label0.Name = "label0";
            this.label0.Location = new Point(20, 68);
            this.label0.Size = new Size(260, 24);
            this.label0.Text = "Tuyến đường";

            this.cmbRoute.Name = "cmbRoute";
            this.cmbRoute.Location = new Point(20, 93);
            this.cmbRoute.Size = new Size(260, 30);

            this.cmbRoute.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbRoute.DropDownWidth = 350;
            this.cmbRoute.FormattingEnabled = true;
            this.cmbRoute.MaxDropDownItems = 15;
            this.cmbRoute.TabIndex = 0;

            // =====================================
            // CHỌN PHƯƠNG TIỆN
            // =====================================

            this.label1.Name = "label1";
            this.label1.Location = new Point(20, 128);
            this.label1.Size = new Size(260, 24);
            this.label1.Text = "Phương tiện";

            this.cmbVehicle.Name = "cmbVehicle";
            this.cmbVehicle.Location = new Point(20, 153);
            this.cmbVehicle.Size = new Size(260, 30);

            this.cmbVehicle.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbVehicle.DropDownWidth = 350;
            this.cmbVehicle.FormattingEnabled = true;
            this.cmbVehicle.MaxDropDownItems = 15;
            this.cmbVehicle.TabIndex = 1;

            // =====================================
            // CHỌN TÀI XẾ
            // =====================================

            this.label2.Name = "label2";
            this.label2.Location = new Point(20, 188);
            this.label2.Size = new Size(260, 24);
            this.label2.Text = "Tài xế";

            this.cmbDriver.Name = "cmbDriver";
            this.cmbDriver.Location = new Point(20, 213);
            this.cmbDriver.Size = new Size(260, 30);

            this.cmbDriver.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbDriver.FormattingEnabled = true;
            this.cmbDriver.DropDownWidth = 350;
            this.cmbDriver.TabIndex = 2;

            // =====================================
            // CHỌN PHỤ XE
            // =====================================

            this.label3.Name = "label3";
            this.label3.Location = new Point(20, 248);
            this.label3.Size = new Size(260, 24);
            this.label3.Text = "Phụ xe";

            this.cmbAssistant.Name = "cmbAssistant";
            this.cmbAssistant.Location = new Point(20, 273);
            this.cmbAssistant.Size = new Size(260, 30);

            this.cmbAssistant.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbAssistant.FormattingEnabled = true;
            this.cmbAssistant.DropDownWidth = 350;
            this.cmbAssistant.TabIndex = 3;

            // =====================================
            // CHỌN GIỜ KHỞI HÀNH
            // =====================================

            this.label4.Name = "label4";
            this.label4.Location = new Point(20, 308);
            this.label4.Size = new Size(260, 24);
            this.label4.Text = "Giờ khởi hành";

            this.dtDepart.Name = "dtDepart";
            this.dtDepart.Location = new Point(20, 333);
            this.dtDepart.Size = new Size(260, 30);

            this.dtDepart.Format = DateTimePickerFormat.Custom;
            this.dtDepart.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtDepart.TabIndex = 4;

            // =====================================
            // NHẬP GIÁ VÉ
            // =====================================

            this.label5.Name = "label5";
            this.label5.Location = new Point(20, 368);
            this.label5.Size = new Size(260, 24);
            this.label5.Text = "Giá vé (VNĐ)";

            this.nudFare.Name = "nudFare";
            this.nudFare.Location = new Point(20, 393);
            this.nudFare.Size = new Size(260, 30);

            this.nudFare.Minimum = 1000M;
            this.nudFare.Maximum = 999999999M;
            this.nudFare.Value = 300000M;
            this.nudFare.Increment = 10000M;
            this.nudFare.ThousandsSeparator = true;
            this.nudFare.TabIndex = 5;

            // =====================================
            // CHẾ ĐỘ THAO TÁC
            // =====================================

            this.lblMode.Name = "lblMode";
            this.lblMode.Location = new Point(20, 430);
            this.lblMode.Size = new Size(260, 25);
            this.lblMode.Text = "Chế độ: Thêm mới";

            this.lblMode.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.lblMode.ForeColor =
                Color.FromArgb(22, 105, 170);

            // =====================================
            // NÚT THÊM MỚI
            // =====================================

            this.btnNew.Name = "btnNew";
            this.btnNew.Location = new Point(20, 465);
            this.btnNew.Size = new Size(125, 38);
            this.btnNew.Text = "THÊM MỚI";

            this.btnNew.BackColor = Color.FromArgb(22, 105, 170);
            this.btnNew.ForeColor = Color.White;
            this.btnNew.FlatStyle = FlatStyle.Flat;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Cursor = Cursors.Hand;
            this.btnNew.TabIndex = 6;

            this.btnNew.Click +=
                new EventHandler(this.btnNew_Click);

            // =====================================
            // NÚT CHỈNH SỬA
            // =====================================

            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Location = new Point(155, 465);
            this.btnEdit.Size = new Size(125, 38);
            this.btnEdit.Text = "SỬA";

            this.btnEdit.BackColor = Color.FromArgb(22, 105, 170);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Cursor = Cursors.Hand;
            this.btnEdit.TabIndex = 7;

            this.btnEdit.Click +=
                new EventHandler(this.btnEdit_Click);

            // =====================================
            // NÚT LƯU CHUYẾN
            // =====================================

            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new Point(20, 510);
            this.btnSave.Size = new Size(260, 38);
            this.btnSave.Text = "LƯU CHUYẾN";

            this.btnSave.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.TabIndex = 8;

            this.btnSave.Click +=
                new EventHandler(this.btnSave_Click);

            // =====================================
            // NÚT NGỪNG MỞ BÁN
            // =====================================

            this.btnStop.Name = "btnStop";
            this.btnStop.Location = new Point(20, 555);
            this.btnStop.Size = new Size(260, 38);
            this.btnStop.Text = "NGỪNG MỞ BÁN";

            this.btnStop.BackColor = Color.FromArgb(170, 48, 55);
            this.btnStop.ForeColor = Color.White;
            this.btnStop.FlatStyle = FlatStyle.Flat;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Cursor = Cursors.Hand;
            this.btnStop.TabIndex = 9;

            this.btnStop.Click +=
                new EventHandler(this.btnStop_Click);

            // =====================================
            // CẤU HÌNH FORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(1050, 630);
            this.Name = "TripForm";
            this.Text = "Quản lý chuyến";

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Thêm tiêu đề và bộ lọc
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtFilter);
            this.Controls.Add(this.btnRefresh);

            // Thêm bảng danh sách chuyến
            this.Controls.Add(this.grid);

            // Thêm các trường nhập liệu
            this.Controls.Add(this.label0);
            this.Controls.Add(this.cmbRoute);

            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbVehicle);

            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbDriver);

            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbAssistant);

            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtDepart);

            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudFare);

            this.Controls.Add(this.lblMode);

            // Thêm các nút chức năng
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnStop);

            this.Load += new EventHandler(this.Form_Load);

            ((ISupportInitialize)this.grid).EndInit();
            ((ISupportInitialize)this.nudFare).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        #region 3. Khai báo Label

        private Label lblTitle;
        private Label lblDate;
        private Label lblMode;

        private Label label0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;

        #endregion

        #region 4. Khai báo trường nhập liệu

        private ComboBox cmbRoute;
        private ComboBox cmbVehicle;
        private ComboBox cmbDriver;
        private ComboBox cmbAssistant;

        private DateTimePicker dtFilter;
        private DateTimePicker dtDepart;

        private NumericUpDown nudFare;

        #endregion

        #region 5. Khai báo Button

        private Button btnRefresh;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnStop;

        #endregion

        #region 6. Khai báo bảng danh sách chuyến

        private DataGridView grid;

        private DataGridViewTextBoxColumn gridCol0;
        private DataGridViewTextBoxColumn gridCol1;
        private DataGridViewTextBoxColumn gridCol2;
        private DataGridViewTextBoxColumn gridCol3;
        private DataGridViewTextBoxColumn gridCol4;
        private DataGridViewTextBoxColumn gridCol5;
        private DataGridViewTextBoxColumn gridCol6;

        #endregion
    }
}