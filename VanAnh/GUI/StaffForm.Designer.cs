using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class StaffForm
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

            this.grid = new DataGridView();

            this.gridCol0 = new DataGridViewTextBoxColumn();
            this.gridCol1 = new DataGridViewTextBoxColumn();
            this.gridCol2 = new DataGridViewTextBoxColumn();
            this.gridCol3 = new DataGridViewTextBoxColumn();

            this.label0 = new Label();
            this.txtUser = new TextBox();

            this.label1 = new Label();
            this.txtName = new TextBox();

            this.label2 = new Label();
            this.cmbRole = new ComboBox();

            this.label3 = new Label();
            this.txtPassword = new TextBox();

            this.lblMode = new Label();

            this.btnNew = new Button();
            this.btnEdit = new Button();
            this.btnSave = new Button();
            this.btnToggle = new Button();
            this.btnRefresh = new Button();

            ((ISupportInitialize)this.grid).BeginInit();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(900, 45);
            this.lblTitle.Text = "QUẢN LÝ NHÂN VIÊN";

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // CỘT TÀI KHOẢN
            // =====================================

            this.gridCol0.Name = "gridCol0";
            this.gridCol0.HeaderText = "Tài khoản";
            this.gridCol0.DataPropertyName = "username";
            this.gridCol0.ReadOnly = true;
            this.gridCol0.FillWeight = 100F;

            // Cột họ và tên
            this.gridCol1.Name = "gridCol1";
            this.gridCol1.HeaderText = "Họ và tên";
            this.gridCol1.DataPropertyName = "full_name";
            this.gridCol1.ReadOnly = true;
            this.gridCol1.FillWeight = 145F;

            // Cột vai trò
            this.gridCol2.Name = "gridCol2";
            this.gridCol2.HeaderText = "Vai trò";
            this.gridCol2.DataPropertyName = "role";
            this.gridCol2.ReadOnly = true;
            this.gridCol2.FillWeight = 100F;

            // Cột trạng thái
            this.gridCol3.Name = "gridCol3";
            this.gridCol3.HeaderText = "Hoạt động";
            this.gridCol3.DataPropertyName = "active";
            this.gridCol3.ReadOnly = true;
            this.gridCol3.FillWeight = 75F;

            // =====================================
            // BẢNG DANH SÁCH NHÂN VIÊN
            // =====================================

            this.grid.Name = "grid";
            this.grid.Location = new Point(285, 75);
            this.grid.Size = new Size(745, 495);

            this.grid.AutoGenerateColumns = false;

            this.grid.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    this.gridCol0,
                    this.gridCol1,
                    this.gridCol2,
                    this.gridCol3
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
            this.grid.ColumnHeadersHeight = 38;

            this.grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(19, 38, 61);

            this.grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            this.grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(239, 244, 249);

            this.grid.RowTemplate.Height = 32;

            this.grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            this.grid.TabIndex = 9;

            // =====================================
            // TÊN ĐĂNG NHẬP
            // =====================================

            this.label0.Name = "label0";
            this.label0.Location = new Point(20, 75);
            this.label0.Size = new Size(250, 25);
            this.label0.Text = "Tên đăng nhập";

            this.txtUser.Name = "txtUser";
            this.txtUser.Location = new Point(20, 102);
            this.txtUser.Size = new Size(240, 30);
            this.txtUser.TabIndex = 0;

            // =====================================
            // HỌ VÀ TÊN
            // =====================================

            this.label1.Name = "label1";
            this.label1.Location = new Point(20, 142);
            this.label1.Size = new Size(250, 25);
            this.label1.Text = "Họ và tên";

            this.txtName.Name = "txtName";
            this.txtName.Location = new Point(20, 169);
            this.txtName.Size = new Size(240, 30);
            this.txtName.TabIndex = 1;

            // =====================================
            // CHỌN VAI TRÒ
            // =====================================

            this.label2.Name = "label2";
            this.label2.Location = new Point(20, 209);
            this.label2.Size = new Size(250, 25);
            this.label2.Text = "Vai trò";

            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Location = new Point(20, 236);
            this.cmbRole.Size = new Size(240, 30);

            this.cmbRole.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbRole.FormattingEnabled = true;

            this.cmbRole.Items.AddRange(
                new object[]
                {
                    "ADMIN",
                    "SELLER",
                    "DISPATCH",
                    "DRIVER",
                    "ASSISTANT"
                });

            this.cmbRole.TabIndex = 2;

            // =====================================
            // MẬT KHẨU
            // =====================================

            this.label3.Name = "label3";
            this.label3.Location = new Point(20, 276);
            this.label3.Size = new Size(250, 25);
            this.label3.Text = "Mật khẩu mới (khi cần)";

            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new Point(20, 303);
            this.txtPassword.Size = new Size(240, 30);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TabIndex = 3;

            // =====================================
            // CHẾ ĐỘ THAO TÁC
            // =====================================

            this.lblMode.Name = "lblMode";
            this.lblMode.Location = new Point(20, 350);
            this.lblMode.Size = new Size(250, 28);
            this.lblMode.Text = "Chế độ: Thêm mới";

            this.lblMode.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            this.lblMode.ForeColor =
                Color.FromArgb(22, 105, 170);

            // =====================================
            // NÚT THÊM MỚI
            // =====================================

            this.btnNew.Name = "btnNew";
            this.btnNew.Location = new Point(20, 385);
            this.btnNew.Size = new Size(115, 38);
            this.btnNew.Text = "THÊM MỚI";

            this.btnNew.BackColor = Color.FromArgb(22, 105, 170);
            this.btnNew.ForeColor = Color.White;
            this.btnNew.FlatStyle = FlatStyle.Flat;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Cursor = Cursors.Hand;
            this.btnNew.TabIndex = 4;

            this.btnNew.Click +=
                new EventHandler(this.btnNew_Click);

            // =====================================
            // NÚT CHỈNH SỬA
            // =====================================

            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Location = new Point(145, 385);
            this.btnEdit.Size = new Size(115, 38);
            this.btnEdit.Text = "SỬA";

            this.btnEdit.BackColor = Color.FromArgb(22, 105, 170);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Cursor = Cursors.Hand;
            this.btnEdit.TabIndex = 5;

            this.btnEdit.Click +=
                new EventHandler(this.btnEdit_Click);

            // =====================================
            // NÚT LƯU
            // =====================================

            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new Point(20, 432);
            this.btnSave.Size = new Size(240, 38);
            this.btnSave.Text = "LƯU";

            this.btnSave.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.TabIndex = 6;

            this.btnSave.Click +=
                new EventHandler(this.btnSave_Click);

            // =====================================
            // NÚT KHÓA / MỞ KHÓA
            // =====================================

            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Location = new Point(20, 480);
            this.btnToggle.Size = new Size(240, 38);
            this.btnToggle.Text = "ĐỔI TRẠNG THÁI";

            this.btnToggle.BackColor = Color.FromArgb(170, 48, 55);
            this.btnToggle.ForeColor = Color.White;
            this.btnToggle.FlatStyle = FlatStyle.Flat;
            this.btnToggle.FlatAppearance.BorderSize = 0;
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.Cursor = Cursors.Hand;
            this.btnToggle.TabIndex = 7;

            this.btnToggle.Click +=
                new EventHandler(this.btnToggle_Click);

            // =====================================
            // NÚT LÀM MỚI
            // =====================================

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Location = new Point(20, 528);
            this.btnRefresh.Size = new Size(240, 38);
            this.btnRefresh.Text = "LÀM MỚI";

            this.btnRefresh.BackColor = Color.FromArgb(22, 105, 170);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.TabIndex = 8;

            this.btnRefresh.Click +=
                new EventHandler(this.btnRefresh_Click);

            // =====================================
            // CẤU HÌNH FORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(1050, 590);
            this.Name = "StaffForm";
            this.Text = "QUẢN LÝ NHÂN VIÊN";

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grid);

            this.Controls.Add(this.label0);
            this.Controls.Add(this.txtUser);

            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);

            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbRole);

            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtPassword);

            this.Controls.Add(this.lblMode);

            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnToggle);
            this.Controls.Add(this.btnRefresh);

            this.Load += new EventHandler(this.Form_Load);

            ((ISupportInitialize)this.grid).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        #region 3. Khai báo Control

        private Label lblTitle;
        private Label lblMode;

        private Label label0;
        private Label label1;
        private Label label2;
        private Label label3;

        private TextBox txtUser;
        private TextBox txtName;
        private TextBox txtPassword;

        private ComboBox cmbRole;

        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnToggle;
        private Button btnRefresh;

        private DataGridView grid;

        private DataGridViewTextBoxColumn gridCol0;
        private DataGridViewTextBoxColumn gridCol1;
        private DataGridViewTextBoxColumn gridCol2;
        private DataGridViewTextBoxColumn gridCol3;

        #endregion
    }
}