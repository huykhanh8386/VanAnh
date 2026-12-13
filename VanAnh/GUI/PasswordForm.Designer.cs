using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class PasswordForm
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
            this.txtOld = new TextBox();

            this.l2 = new Label();
            this.txtNew = new TextBox();

            this.btnSave = new Button();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Location = new Point(20, 14);

            this.lblTitle.Size = new Size(400, 45);

            this.lblTitle.Text = "ĐỔI MẬT KHẨU";

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            this.lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // =====================================
            // LABEL MẬT KHẨU HIỆN TẠI
            // =====================================

            this.l1.Name = "l1";

            this.l1.Location = new Point(30, 75);

            this.l1.Size = new Size(380, 25);

            this.l1.Text = "Mật khẩu hiện tại";

            this.l1.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            // =====================================
            // TEXTBOX MẬT KHẨU HIỆN TẠI
            // =====================================

            this.txtOld.Name = "txtOld";

            this.txtOld.Location = new Point(30, 105);

            this.txtOld.Size = new Size(380, 30);

            this.txtOld.Font =
                new Font("Segoe UI", 12F);

            this.txtOld.UseSystemPasswordChar = true;

            this.txtOld.TabIndex = 0;

            // =====================================
            // LABEL MẬT KHẨU MỚI
            // =====================================

            this.l2.Name = "l2";

            this.l2.Location = new Point(30, 150);

            this.l2.Size = new Size(380, 25);

            this.l2.Text =
                "Mật khẩu mới (ít nhất 8 ký tự)";

            this.l2.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            // =====================================
            // TEXTBOX MẬT KHẨU MỚI
            // =====================================

            this.txtNew.Name = "txtNew";

            this.txtNew.Location = new Point(30, 180);

            this.txtNew.Size = new Size(380, 30);

            this.txtNew.Font =
                new Font("Segoe UI", 12F);

            this.txtNew.UseSystemPasswordChar = true;

            this.txtNew.TabIndex = 1;

            // =====================================
            // NÚT LƯU MẬT KHẨU
            // =====================================

            this.btnSave.Name = "btnSave";

            this.btnSave.Location = new Point(30, 240);

            this.btnSave.Size = new Size(380, 42);

            this.btnSave.Text = "LƯU MẬT KHẨU";

            this.btnSave.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);

            this.btnSave.BackColor =
                Color.FromArgb(16, 133, 108);

            this.btnSave.ForeColor = Color.White;

            this.btnSave.FlatStyle = FlatStyle.Flat;

            this.btnSave.FlatAppearance.BorderSize = 0;

            this.btnSave.UseVisualStyleBackColor = false;

            this.btnSave.Cursor = Cursors.Hand;

            this.btnSave.TabIndex = 2;

            this.btnSave.Click +=
                new System.EventHandler(this.btnSave_Click);

            // =====================================
            // CẤU HÌNH PASSWORDFORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;

            this.Font = new Font("Segoe UI", 10F);

            this.BackColor =
                Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(440, 320);

            this.Name = "PasswordForm";

            this.Text = "Đổi mật khẩu";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            // Nhấn Enter để lưu mật khẩu
            this.AcceptButton = this.btnSave;

            // =====================================
            // THÊM CONTROL VÀO FORM
            // =====================================

            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.l1);
            this.Controls.Add(this.txtOld);

            this.Controls.Add(this.l2);
            this.Controls.Add(this.txtNew);

            this.Controls.Add(this.btnSave);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion


        #region 3. Khai báo Control

        private Label lblTitle;

        private Label l1;
        private TextBox txtOld;

        private Label l2;
        private TextBox txtNew;

        private Button btnSave;

        #endregion
    }
}