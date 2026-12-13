using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    internal static class Ui
    {
        #region 1. Xử lý ngoại lệ

        // Thực hiện thao tác và xử lý lỗi tập trung
        internal static void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Vân Anh Limousine",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        #endregion


        #region 2. Hộp thoại xác nhận

        // Hiển thị hộp thoại xác nhận thao tác
        internal static bool Confirm(string text)
        {
            DialogResult result = MessageBox.Show(
                text,
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            return result == DialogResult.Yes;
        }

        #endregion


        #region 3. Hiển thị dữ liệu DataGridView

        internal static void Bind(
            DataGridView g,
            DataTable t)
        {
            // Gán nguồn dữ liệu
            g.DataSource = t;

            // Ẩn cột ID khỏi giao diện
            if (g.Columns.Contains("id"))
            {
                g.Columns["id"].Visible = false;
            }

            // Định dạng các cột dữ liệu
            foreach (DataGridViewColumn column in g.Columns)
            {
                // Định dạng số tiền
                if (column.ValueType == typeof(decimal))
                {
                    column.DefaultCellStyle.Format = "N0";
                }

                // Định dạng ngày giờ
                if (column.ValueType == typeof(DateTime))
                {
                    column.DefaultCellStyle.Format =
                        "dd/MM/yyyy HH:mm";
                }
            }
        }

        #endregion


        #region 4. Lấy dòng dữ liệu đang chọn

        internal static DataRow Row(DataGridView g)
        {
            var row = g.CurrentRow == null

                ? null

                : g.CurrentRow.DataBoundItem as DataRowView;

            // Kiểm tra người dùng đã chọn dòng chưa
            if (row == null)
            {
                throw new Exception(
                    "Hãy chọn một dòng."
                );
            }

            return row.Row;
        }

        #endregion


        #region 5. Lấy ID của dòng đang chọn

        internal static long Id(DataGridView g)
        {
            DataRow row = Row(g);

            return Convert.ToInt64(row["id"]);
        }

        #endregion


        #region 6. Hiển thị dữ liệu ComboBox

        internal static void Lookup(
            ComboBox c,
            DataTable t)
        {
            // Tên hiển thị trên ComboBox
            c.DisplayMember = "label";

            // Giá trị ID tương ứng
            c.ValueMember = "id";

            // Gán nguồn dữ liệu
            c.DataSource = t;
        }

        #endregion


        #region 7. Lấy giá trị ComboBox

        internal static long Value(ComboBox c)
        {
            if (c.SelectedValue == null ||
                c.SelectedIndex < 0)
            {
                throw new Exception(
                    "Hãy chọn danh mục."
                );
            }

            return Convert.ToInt64(
                c.SelectedValue
            );
        }

        #endregion


        #region 8. Giới hạn giá trị NumericUpDown

        internal static decimal Clamp(
            NumericUpDown c,
            decimal v)
        {
            // Đảm bảo giá trị nằm trong khoảng cho phép
            return Math.Max(
                c.Minimum,
                Math.Min(c.Maximum, v)
            );
        }

        #endregion


        #region 9. Thêm nút quay lại dùng chung

        internal static void AddBackButton(Form form)
        {
            // Kiểm tra Form hợp lệ
            if (form == null)
            {
                throw new ArgumentNullException(
                    nameof(form)
                );
            }

            // Không thêm trùng nút quay lại
            if (form.Controls.Find("btnBack", true).Length > 0)
            {
                return;
            }

            // =====================================
            // KHỞI TẠO NÚT QUAY LẠI
            // =====================================

            Button btnBack = new Button();

            btnBack.Name = "btnBack";

            btnBack.Text = "← QUAY LẠI";

            btnBack.Size = new Size(140, 38);

            btnBack.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold
            );

            btnBack.BackColor =
                Color.FromArgb(19, 38, 61);

            btnBack.ForeColor = Color.White;

            btnBack.FlatStyle = FlatStyle.Flat;

            btnBack.FlatAppearance.BorderSize = 0;

            btnBack.UseVisualStyleBackColor = false;

            btnBack.Cursor = Cursors.Hand;

            btnBack.DialogResult = DialogResult.Cancel;

            // =====================================
            // TẠO KHU VỰC RIÊNG CHO NÚT QUAY LẠI
            // =====================================

            int oldHeight = form.ClientSize.Height;

            int oldWidth = form.ClientSize.Width;

            // Lưu lại Anchor của các Control hiện tại
            // để tránh bảng dữ liệu giãn xuống đè lên nút
            Control[] controls =
                new Control[form.Controls.Count];

            AnchorStyles[] anchors =
                new AnchorStyles[form.Controls.Count];

            for (int i = 0; i < form.Controls.Count; i++)
            {
                controls[i] = form.Controls[i];

                anchors[i] = controls[i].Anchor;

                controls[i].Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left;
            }

            // Tăng chiều cao Form để có chỗ đặt nút
            form.ClientSize = new Size(
                oldWidth,
                oldHeight + 60
            );

            // Khôi phục Anchor của các Control
            for (int i = 0; i < controls.Length; i++)
            {
                controls[i].Anchor = anchors[i];
            }

            // Đặt nút ở góc dưới bên phải
            btnBack.Location = new Point(
                oldWidth - 160,
                oldHeight + 10
            );

            btnBack.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;

            // =====================================
            // XỬ LÝ SỰ KIỆN QUAY LẠI
            // =====================================

            btnBack.Click += (sender, e) =>
            {
                form.DialogResult = DialogResult.Cancel;

                form.Close();
            };

            // =====================================
            // HIỂN THỊ NÚT TRÊN FORM
            // =====================================

            form.Controls.Add(btnBack);

            btnBack.BringToFront();

            // Cho phép nhấn ESC để quay lại
            form.CancelButton = btnBack;
        }

        #endregion
    }
}