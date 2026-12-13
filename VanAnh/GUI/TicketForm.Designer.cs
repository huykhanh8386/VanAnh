using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class TicketForm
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
            this.l1 = new Label();
            this.txtSearch = new TextBox();

            this.btnSearch = new Button();
            this.btnCash = new Button();
            this.btnTransfer = new Button();
            this.btnCancel = new Button();

            this.grid = new DataGridView();

            this.gridCol0 = new DataGridViewTextBoxColumn();
            this.gridCol1 = new DataGridViewTextBoxColumn();
            this.gridCol2 = new DataGridViewTextBoxColumn();
            this.gridCol3 = new DataGridViewTextBoxColumn();
            this.gridCol4 = new DataGridViewTextBoxColumn();
            this.gridCol5 = new DataGridViewTextBoxColumn();
            this.gridCol6 = new DataGridViewTextBoxColumn();
            this.gridCol7 = new DataGridViewTextBoxColumn();
            this.gridCol8 = new DataGridViewTextBoxColumn();

            ((ISupportInitialize)this.grid).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(1010, 45);
            this.lblTitle.Text = "QUẢN LÝ VÉ & THANH TOÁN";
            this.lblTitle.UseMnemonic = false;

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // TÌM KIẾM VÉ
            // =====================================

            this.l1.Name = "l1";
            this.l1.Location = new Point(20, 70);
            this.l1.Size = new Size(275, 25);
            this.l1.Text = "Tìm mã vé / họ tên / số điện thoại";

            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Location = new Point(20, 98);
            this.txtSearch.Size = new Size(260, 30);
            this.txtSearch.TabIndex = 0;

            // =====================================
            // NÚT TÌM KIẾM
            // =====================================

            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Location = new Point(290, 93);
            this.btnSearch.Size = new Size(145, 38);
            this.btnSearch.Text = "TÌM KIẾM";

            this.btnSearch.BackColor = Color.FromArgb(22, 105, 170);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Cursor = Cursors.Hand;
            this.btnSearch.TabIndex = 1;

            this.btnSearch.Click +=
                new EventHandler(this.btnSearch_Click);

            // =====================================
            // NÚT THANH TOÁN TIỀN MẶT
            // =====================================

            this.btnCash.Name = "btnCash";
            this.btnCash.Location = new Point(445, 93);
            this.btnCash.Size = new Size(180, 38);
            this.btnCash.Text = "THU TIỀN MẶT";

            this.btnCash.BackColor = Color.FromArgb(16, 133, 108);
            this.btnCash.ForeColor = Color.White;
            this.btnCash.FlatStyle = FlatStyle.Flat;
            this.btnCash.FlatAppearance.BorderSize = 0;
            this.btnCash.UseVisualStyleBackColor = false;
            this.btnCash.Cursor = Cursors.Hand;
            this.btnCash.TabIndex = 2;

            this.btnCash.Click +=
                new EventHandler(this.btnCash_Click);

            // =====================================
            // NÚT THANH TOÁN CHUYỂN KHOẢN
            // =====================================

            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Location = new Point(635, 93);
            this.btnTransfer.Size = new Size(180, 38);
            this.btnTransfer.Text = "CHUYỂN KHOẢN";

            this.btnTransfer.BackColor = Color.FromArgb(16, 133, 108);
            this.btnTransfer.ForeColor = Color.White;
            this.btnTransfer.FlatStyle = FlatStyle.Flat;
            this.btnTransfer.FlatAppearance.BorderSize = 0;
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Cursor = Cursors.Hand;
            this.btnTransfer.TabIndex = 3;

            this.btnTransfer.Click +=
                new EventHandler(this.btnTransfer_Click);

            // =====================================
            // NÚT HỦY / HOÀN VÉ
            // =====================================

            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Location = new Point(825, 93);
            this.btnCancel.Size = new Size(205, 38);
            this.btnCancel.Text = "HỦY / HOÀN VÉ";

            this.btnCancel.BackColor = Color.FromArgb(170, 48, 55);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.TabIndex = 4;

            this.btnCancel.Click +=
                new EventHandler(this.btnCancel_Click);

            // =====================================
            // CỘT MÃ VÉ
            // =====================================

            this.gridCol0.Name = "gridCol0";
            this.gridCol0.HeaderText = "Mã vé";
            this.gridCol0.DataPropertyName = "Mã vé";
            this.gridCol0.ReadOnly = true;
            this.gridCol0.FillWeight = 110F;

            // Cột hành khách
            this.gridCol1.Name = "gridCol1";
            this.gridCol1.HeaderText = "Hành khách";
            this.gridCol1.DataPropertyName = "Hành khách";
            this.gridCol1.ReadOnly = true;
            this.gridCol1.FillWeight = 115F;

            // Cột điện thoại
            this.gridCol2.Name = "gridCol2";
            this.gridCol2.HeaderText = "Điện thoại";
            this.gridCol2.DataPropertyName = "Điện thoại";
            this.gridCol2.ReadOnly = true;
            this.gridCol2.FillWeight = 90F;

            // Cột tuyến đường
            this.gridCol3.Name = "gridCol3";
            this.gridCol3.HeaderText = "Tuyến";
            this.gridCol3.DataPropertyName = "Tuyến";
            this.gridCol3.ReadOnly = true;
            this.gridCol3.FillWeight = 145F;

            // Cột giờ khởi hành
            this.gridCol4.Name = "gridCol4";
            this.gridCol4.HeaderText = "Giờ đi";
            this.gridCol4.DataPropertyName = "Giờ đi";
            this.gridCol4.ReadOnly = true;
            this.gridCol4.FillWeight = 120F;

            this.gridCol4.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            // Cột số phòng
            this.gridCol5.Name = "gridCol5";
            this.gridCol5.HeaderText = "Phòng";
            this.gridCol5.DataPropertyName = "Phòng";
            this.gridCol5.ReadOnly = true;
            this.gridCol5.FillWeight = 55F;

            this.gridCol5.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Cột tiền vé
            this.gridCol6.Name = "gridCol6";
            this.gridCol6.HeaderText = "Tiền vé";
            this.gridCol6.DataPropertyName = "Tiền vé";
            this.gridCol6.ReadOnly = true;
            this.gridCol6.FillWeight = 85F;

            this.gridCol6.DefaultCellStyle.Format = "N0";

            this.gridCol6.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Cột thanh toán
            this.gridCol7.Name = "gridCol7";
            this.gridCol7.HeaderText = "Thanh toán";
            this.gridCol7.DataPropertyName = "Thanh toán";
            this.gridCol7.ReadOnly = true;
            this.gridCol7.FillWeight = 90F;

            // Cột trạng thái vé
            this.gridCol8.Name = "gridCol8";
            this.gridCol8.HeaderText = "Trạng thái";
            this.gridCol8.DataPropertyName = "Trạng thái";
            this.gridCol8.ReadOnly = true;
            this.gridCol8.FillWeight = 90F;

            // =====================================
            // BẢNG DANH SÁCH VÉ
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
                    this.gridCol3,
                    this.gridCol4,
                    this.gridCol5,
                    this.gridCol6,
                    this.gridCol7,
                    this.gridCol8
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

            this.grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(19, 38, 61);

            this.grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(22, 105, 170);

            this.grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            this.grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(239, 244, 249);

            this.grid.RowTemplate.Height = 40;

            this.gridCol0.MinimumWidth = 100;
            this.gridCol1.MinimumWidth = 110;
            this.gridCol2.MinimumWidth = 95;
            this.gridCol3.MinimumWidth = 150;
            this.gridCol4.MinimumWidth = 125;
            this.gridCol5.MinimumWidth = 50;
            this.gridCol6.MinimumWidth = 85;
            this.gridCol7.MinimumWidth = 90;
            this.gridCol8.MinimumWidth = 90;

            this.gridCol0.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            this.gridCol3.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            this.grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.grid.TabIndex = 5;

            // =====================================
            // CẤU HÌNH FORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(1050, 620);
            this.Name = "TicketForm";
            this.Text = "Quản lý vé";

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.AcceptButton = this.btnSearch;

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.l1);
            this.Controls.Add(this.txtSearch);

            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnCash);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.btnCancel);

            this.Controls.Add(this.grid);

            this.Load += new EventHandler(this.Form_Load);

            ((ISupportInitialize)this.grid).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        #region 3. Khai báo Control

        private Label lblTitle;
        private Label l1;

        private TextBox txtSearch;

        private Button btnSearch;
        private Button btnCash;
        private Button btnTransfer;
        private Button btnCancel;

        private DataGridView grid;

        private DataGridViewTextBoxColumn gridCol0;
        private DataGridViewTextBoxColumn gridCol1;
        private DataGridViewTextBoxColumn gridCol2;
        private DataGridViewTextBoxColumn gridCol3;
        private DataGridViewTextBoxColumn gridCol4;
        private DataGridViewTextBoxColumn gridCol5;
        private DataGridViewTextBoxColumn gridCol6;
        private DataGridViewTextBoxColumn gridCol7;
        private DataGridViewTextBoxColumn gridCol8;

        #endregion
    }
}