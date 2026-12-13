using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VanAnh.GUI
{
    partial class SeatForm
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
            this.lblTrip = new Label();
            this.lblFloor1 = new Label();
            this.lblFloor2 = new Label();
            this.lblLegend = new Label();

            // Tầng dưới
            this.btnSeat1 = new Button();
            this.btnSeat2 = new Button();
            this.btnSeat3 = new Button();
            this.btnSeat4 = new Button();
            this.btnSeat5 = new Button();
            this.btnSeat6 = new Button();
            this.btnSeat7 = new Button();
            this.btnSeat8 = new Button();
            this.btnSeat9 = new Button();
            this.btnSeat10 = new Button();
            this.btnSeat11 = new Button();
            this.btnSeat12 = new Button();

            // Tầng trên
            this.btnSeat13 = new Button();
            this.btnSeat14 = new Button();
            this.btnSeat15 = new Button();
            this.btnSeat16 = new Button();
            this.btnSeat17 = new Button();
            this.btnSeat18 = new Button();
            this.btnSeat19 = new Button();
            this.btnSeat20 = new Button();
            this.btnSeat21 = new Button();
            this.btnSeat22 = new Button();
            this.btnSeat23 = new Button();
            this.btnSeat24 = new Button();

            // Thông tin hành khách
            this.l1 = new Label();
            this.txtName = new TextBox();

            this.l2 = new Label();
            this.txtPhone = new TextBox();

            this.l3 = new Label();
            this.txtPickup = new TextBox();

            this.l4 = new Label();
            this.txtDropoff = new TextBox();

            this.l5 = new Label();
            this.cmbPayment = new ComboBox();

            this.lblChosen = new Label();
            this.btnBook = new Button();

            this.SuspendLayout();

            // =====================================
            // TIÊU ĐỀ
            // =====================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Size = new Size(900, 45);
            this.lblTitle.Text = "CHỌN PHÒNG LIMOUSINE";

            this.lblTitle.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            this.lblTitle.ForeColor =
                Color.FromArgb(19, 38, 61);

            // =====================================
            // THÔNG TIN CHUYẾN XE
            // =====================================

            this.lblTrip.Name = "lblTrip";
            this.lblTrip.Location = new Point(20, 65);
            this.lblTrip.Size = new Size(910, 28);
            this.lblTrip.Text = "Tuyến đường • Giờ đi • Giá vé";

            this.lblTrip.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            this.lblTrip.ForeColor =
                Color.FromArgb(22, 105, 170);

            // =====================================
            // TIÊU ĐỀ TẦNG DƯỚI
            // =====================================

            this.lblFloor1.Name = "lblFloor1";
            this.lblFloor1.Location = new Point(20, 98);
            this.lblFloor1.Size = new Size(430, 25);
            this.lblFloor1.Text = "TẦNG DƯỚI";

            this.lblFloor1.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            // =====================================
            // TIÊU ĐỀ TẦNG TRÊN
            // =====================================

            this.lblFloor2.Name = "lblFloor2";
            this.lblFloor2.Location = new Point(20, 303);
            this.lblFloor2.Size = new Size(430, 25);
            this.lblFloor2.Text = "TẦNG TRÊN";

            this.lblFloor2.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            // =====================================
            // CHÚ THÍCH MÀU PHÒNG
            // =====================================

            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Location = new Point(20, 480);
            this.lblLegend.Size = new Size(445, 50);

            this.lblLegend.Text =
                "Xanh lá: trống | Xám: đã đặt / đóng bán\n" +
                "Xanh dương: đang chọn";

            this.lblLegend.Font =
                new Font("Segoe UI", 10F);

            // =====================================
            // TẦNG DƯỚI - PHÒNG P01
            // =====================================

            this.btnSeat1.Name = "btnSeat1";
            this.btnSeat1.Location = new Point(20, 125);
            this.btnSeat1.Size = new Size(96, 38);
            this.btnSeat1.Text = "P01";
            this.btnSeat1.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat1.ForeColor = Color.White;
            this.btnSeat1.FlatStyle = FlatStyle.Flat;
            this.btnSeat1.FlatAppearance.BorderSize = 0;
            this.btnSeat1.UseVisualStyleBackColor = false;
            this.btnSeat1.Cursor = Cursors.Hand;
            this.btnSeat1.TabIndex = 0;
            this.btnSeat1.Click += new EventHandler(this.btnSeat1_Click);

            // Phòng P02
            this.btnSeat2.Name = "btnSeat2";
            this.btnSeat2.Location = new Point(128, 125);
            this.btnSeat2.Size = new Size(96, 38);
            this.btnSeat2.Text = "P02";
            this.btnSeat2.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat2.ForeColor = Color.White;
            this.btnSeat2.FlatStyle = FlatStyle.Flat;
            this.btnSeat2.FlatAppearance.BorderSize = 0;
            this.btnSeat2.UseVisualStyleBackColor = false;
            this.btnSeat2.Cursor = Cursors.Hand;
            this.btnSeat2.TabIndex = 1;
            this.btnSeat2.Click += new EventHandler(this.btnSeat2_Click);

            // Phòng P03
            this.btnSeat3.Name = "btnSeat3";
            this.btnSeat3.Location = new Point(236, 125);
            this.btnSeat3.Size = new Size(96, 38);
            this.btnSeat3.Text = "P03";
            this.btnSeat3.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat3.ForeColor = Color.White;
            this.btnSeat3.FlatStyle = FlatStyle.Flat;
            this.btnSeat3.FlatAppearance.BorderSize = 0;
            this.btnSeat3.UseVisualStyleBackColor = false;
            this.btnSeat3.Cursor = Cursors.Hand;
            this.btnSeat3.TabIndex = 2;
            this.btnSeat3.Click += new EventHandler(this.btnSeat3_Click);

            // Phòng P04
            this.btnSeat4.Name = "btnSeat4";
            this.btnSeat4.Location = new Point(344, 125);
            this.btnSeat4.Size = new Size(96, 38);
            this.btnSeat4.Text = "P04";
            this.btnSeat4.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat4.ForeColor = Color.White;
            this.btnSeat4.FlatStyle = FlatStyle.Flat;
            this.btnSeat4.FlatAppearance.BorderSize = 0;
            this.btnSeat4.UseVisualStyleBackColor = false;
            this.btnSeat4.Cursor = Cursors.Hand;
            this.btnSeat4.TabIndex = 3;
            this.btnSeat4.Click += new EventHandler(this.btnSeat4_Click);

            // Phòng P05
            this.btnSeat5.Name = "btnSeat5";
            this.btnSeat5.Location = new Point(20, 173);
            this.btnSeat5.Size = new Size(96, 38);
            this.btnSeat5.Text = "P05";
            this.btnSeat5.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat5.ForeColor = Color.White;
            this.btnSeat5.FlatStyle = FlatStyle.Flat;
            this.btnSeat5.FlatAppearance.BorderSize = 0;
            this.btnSeat5.UseVisualStyleBackColor = false;
            this.btnSeat5.Cursor = Cursors.Hand;
            this.btnSeat5.TabIndex = 4;
            this.btnSeat5.Click += new EventHandler(this.btnSeat5_Click);

            // Phòng P06
            this.btnSeat6.Name = "btnSeat6";
            this.btnSeat6.Location = new Point(128, 173);
            this.btnSeat6.Size = new Size(96, 38);
            this.btnSeat6.Text = "P06";
            this.btnSeat6.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat6.ForeColor = Color.White;
            this.btnSeat6.FlatStyle = FlatStyle.Flat;
            this.btnSeat6.FlatAppearance.BorderSize = 0;
            this.btnSeat6.UseVisualStyleBackColor = false;
            this.btnSeat6.Cursor = Cursors.Hand;
            this.btnSeat6.TabIndex = 5;
            this.btnSeat6.Click += new EventHandler(this.btnSeat6_Click);

            // Phòng P07
            this.btnSeat7.Name = "btnSeat7";
            this.btnSeat7.Location = new Point(236, 173);
            this.btnSeat7.Size = new Size(96, 38);
            this.btnSeat7.Text = "P07";
            this.btnSeat7.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat7.ForeColor = Color.White;
            this.btnSeat7.FlatStyle = FlatStyle.Flat;
            this.btnSeat7.FlatAppearance.BorderSize = 0;
            this.btnSeat7.UseVisualStyleBackColor = false;
            this.btnSeat7.Cursor = Cursors.Hand;
            this.btnSeat7.TabIndex = 6;
            this.btnSeat7.Click += new EventHandler(this.btnSeat7_Click);

            // Phòng P08
            this.btnSeat8.Name = "btnSeat8";
            this.btnSeat8.Location = new Point(344, 173);
            this.btnSeat8.Size = new Size(96, 38);
            this.btnSeat8.Text = "P08";
            this.btnSeat8.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat8.ForeColor = Color.White;
            this.btnSeat8.FlatStyle = FlatStyle.Flat;
            this.btnSeat8.FlatAppearance.BorderSize = 0;
            this.btnSeat8.UseVisualStyleBackColor = false;
            this.btnSeat8.Cursor = Cursors.Hand;
            this.btnSeat8.TabIndex = 7;
            this.btnSeat8.Click += new EventHandler(this.btnSeat8_Click);

            // Phòng P09
            this.btnSeat9.Name = "btnSeat9";
            this.btnSeat9.Location = new Point(20, 221);
            this.btnSeat9.Size = new Size(96, 38);
            this.btnSeat9.Text = "P09";
            this.btnSeat9.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat9.ForeColor = Color.White;
            this.btnSeat9.FlatStyle = FlatStyle.Flat;
            this.btnSeat9.FlatAppearance.BorderSize = 0;
            this.btnSeat9.UseVisualStyleBackColor = false;
            this.btnSeat9.Cursor = Cursors.Hand;
            this.btnSeat9.TabIndex = 8;
            this.btnSeat9.Click += new EventHandler(this.btnSeat9_Click);

            // Phòng P10
            this.btnSeat10.Name = "btnSeat10";
            this.btnSeat10.Location = new Point(128, 221);
            this.btnSeat10.Size = new Size(96, 38);
            this.btnSeat10.Text = "P10";
            this.btnSeat10.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat10.ForeColor = Color.White;
            this.btnSeat10.FlatStyle = FlatStyle.Flat;
            this.btnSeat10.FlatAppearance.BorderSize = 0;
            this.btnSeat10.UseVisualStyleBackColor = false;
            this.btnSeat10.Cursor = Cursors.Hand;
            this.btnSeat10.TabIndex = 9;
            this.btnSeat10.Click += new EventHandler(this.btnSeat10_Click);

            // Phòng P11
            this.btnSeat11.Name = "btnSeat11";
            this.btnSeat11.Location = new Point(236, 221);
            this.btnSeat11.Size = new Size(96, 38);
            this.btnSeat11.Text = "P11";
            this.btnSeat11.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat11.ForeColor = Color.White;
            this.btnSeat11.FlatStyle = FlatStyle.Flat;
            this.btnSeat11.FlatAppearance.BorderSize = 0;
            this.btnSeat11.UseVisualStyleBackColor = false;
            this.btnSeat11.Cursor = Cursors.Hand;
            this.btnSeat11.TabIndex = 10;
            this.btnSeat11.Click += new EventHandler(this.btnSeat11_Click);

            // Phòng P12
            this.btnSeat12.Name = "btnSeat12";
            this.btnSeat12.Location = new Point(344, 221);
            this.btnSeat12.Size = new Size(96, 38);
            this.btnSeat12.Text = "P12";
            this.btnSeat12.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat12.ForeColor = Color.White;
            this.btnSeat12.FlatStyle = FlatStyle.Flat;
            this.btnSeat12.FlatAppearance.BorderSize = 0;
            this.btnSeat12.UseVisualStyleBackColor = false;
            this.btnSeat12.Cursor = Cursors.Hand;
            this.btnSeat12.TabIndex = 11;
            this.btnSeat12.Click += new EventHandler(this.btnSeat12_Click);

            // =====================================
            // TẦNG TRÊN - PHÒNG P13
            // =====================================

            this.btnSeat13.Name = "btnSeat13";
            this.btnSeat13.Location = new Point(20, 330);
            this.btnSeat13.Size = new Size(96, 38);
            this.btnSeat13.Text = "P13";
            this.btnSeat13.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat13.ForeColor = Color.White;
            this.btnSeat13.FlatStyle = FlatStyle.Flat;
            this.btnSeat13.FlatAppearance.BorderSize = 0;
            this.btnSeat13.UseVisualStyleBackColor = false;
            this.btnSeat13.Cursor = Cursors.Hand;
            this.btnSeat13.TabIndex = 12;
            this.btnSeat13.Click += new EventHandler(this.btnSeat13_Click);

            // Phòng P14
            this.btnSeat14.Name = "btnSeat14";
            this.btnSeat14.Location = new Point(128, 330);
            this.btnSeat14.Size = new Size(96, 38);
            this.btnSeat14.Text = "P14";
            this.btnSeat14.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat14.ForeColor = Color.White;
            this.btnSeat14.FlatStyle = FlatStyle.Flat;
            this.btnSeat14.FlatAppearance.BorderSize = 0;
            this.btnSeat14.UseVisualStyleBackColor = false;
            this.btnSeat14.Cursor = Cursors.Hand;
            this.btnSeat14.TabIndex = 13;
            this.btnSeat14.Click += new EventHandler(this.btnSeat14_Click);

            // Phòng P15
            this.btnSeat15.Name = "btnSeat15";
            this.btnSeat15.Location = new Point(236, 330);
            this.btnSeat15.Size = new Size(96, 38);
            this.btnSeat15.Text = "P15";
            this.btnSeat15.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat15.ForeColor = Color.White;
            this.btnSeat15.FlatStyle = FlatStyle.Flat;
            this.btnSeat15.FlatAppearance.BorderSize = 0;
            this.btnSeat15.UseVisualStyleBackColor = false;
            this.btnSeat15.Cursor = Cursors.Hand;
            this.btnSeat15.TabIndex = 14;
            this.btnSeat15.Click += new EventHandler(this.btnSeat15_Click);

            // Phòng P16
            this.btnSeat16.Name = "btnSeat16";
            this.btnSeat16.Location = new Point(344, 330);
            this.btnSeat16.Size = new Size(96, 38);
            this.btnSeat16.Text = "P16";
            this.btnSeat16.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat16.ForeColor = Color.White;
            this.btnSeat16.FlatStyle = FlatStyle.Flat;
            this.btnSeat16.FlatAppearance.BorderSize = 0;
            this.btnSeat16.UseVisualStyleBackColor = false;
            this.btnSeat16.Cursor = Cursors.Hand;
            this.btnSeat16.TabIndex = 15;
            this.btnSeat16.Click += new EventHandler(this.btnSeat16_Click);

            // Phòng P17
            this.btnSeat17.Name = "btnSeat17";
            this.btnSeat17.Location = new Point(20, 378);
            this.btnSeat17.Size = new Size(96, 38);
            this.btnSeat17.Text = "P17";
            this.btnSeat17.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat17.ForeColor = Color.White;
            this.btnSeat17.FlatStyle = FlatStyle.Flat;
            this.btnSeat17.FlatAppearance.BorderSize = 0;
            this.btnSeat17.UseVisualStyleBackColor = false;
            this.btnSeat17.Cursor = Cursors.Hand;
            this.btnSeat17.TabIndex = 16;
            this.btnSeat17.Click += new EventHandler(this.btnSeat17_Click);

            // Phòng P18
            this.btnSeat18.Name = "btnSeat18";
            this.btnSeat18.Location = new Point(128, 378);
            this.btnSeat18.Size = new Size(96, 38);
            this.btnSeat18.Text = "P18";
            this.btnSeat18.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat18.ForeColor = Color.White;
            this.btnSeat18.FlatStyle = FlatStyle.Flat;
            this.btnSeat18.FlatAppearance.BorderSize = 0;
            this.btnSeat18.UseVisualStyleBackColor = false;
            this.btnSeat18.Cursor = Cursors.Hand;
            this.btnSeat18.TabIndex = 17;
            this.btnSeat18.Click += new EventHandler(this.btnSeat18_Click);

            // Phòng P19
            this.btnSeat19.Name = "btnSeat19";
            this.btnSeat19.Location = new Point(236, 378);
            this.btnSeat19.Size = new Size(96, 38);
            this.btnSeat19.Text = "P19";
            this.btnSeat19.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat19.ForeColor = Color.White;
            this.btnSeat19.FlatStyle = FlatStyle.Flat;
            this.btnSeat19.FlatAppearance.BorderSize = 0;
            this.btnSeat19.UseVisualStyleBackColor = false;
            this.btnSeat19.Cursor = Cursors.Hand;
            this.btnSeat19.TabIndex = 18;
            this.btnSeat19.Click += new EventHandler(this.btnSeat19_Click);

            // Phòng P20
            this.btnSeat20.Name = "btnSeat20";
            this.btnSeat20.Location = new Point(344, 378);
            this.btnSeat20.Size = new Size(96, 38);
            this.btnSeat20.Text = "P20";
            this.btnSeat20.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat20.ForeColor = Color.White;
            this.btnSeat20.FlatStyle = FlatStyle.Flat;
            this.btnSeat20.FlatAppearance.BorderSize = 0;
            this.btnSeat20.UseVisualStyleBackColor = false;
            this.btnSeat20.Cursor = Cursors.Hand;
            this.btnSeat20.TabIndex = 19;
            this.btnSeat20.Click += new EventHandler(this.btnSeat20_Click);

            // Phòng P21
            this.btnSeat21.Name = "btnSeat21";
            this.btnSeat21.Location = new Point(20, 426);
            this.btnSeat21.Size = new Size(96, 38);
            this.btnSeat21.Text = "P21";
            this.btnSeat21.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat21.ForeColor = Color.White;
            this.btnSeat21.FlatStyle = FlatStyle.Flat;
            this.btnSeat21.FlatAppearance.BorderSize = 0;
            this.btnSeat21.UseVisualStyleBackColor = false;
            this.btnSeat21.Cursor = Cursors.Hand;
            this.btnSeat21.TabIndex = 20;
            this.btnSeat21.Click += new EventHandler(this.btnSeat21_Click);

            // Phòng P22
            this.btnSeat22.Name = "btnSeat22";
            this.btnSeat22.Location = new Point(128, 426);
            this.btnSeat22.Size = new Size(96, 38);
            this.btnSeat22.Text = "P22";
            this.btnSeat22.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat22.ForeColor = Color.White;
            this.btnSeat22.FlatStyle = FlatStyle.Flat;
            this.btnSeat22.FlatAppearance.BorderSize = 0;
            this.btnSeat22.UseVisualStyleBackColor = false;
            this.btnSeat22.Cursor = Cursors.Hand;
            this.btnSeat22.TabIndex = 21;
            this.btnSeat22.Click += new EventHandler(this.btnSeat22_Click);

            // Phòng P23
            this.btnSeat23.Name = "btnSeat23";
            this.btnSeat23.Location = new Point(236, 426);
            this.btnSeat23.Size = new Size(96, 38);
            this.btnSeat23.Text = "P23";
            this.btnSeat23.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat23.ForeColor = Color.White;
            this.btnSeat23.FlatStyle = FlatStyle.Flat;
            this.btnSeat23.FlatAppearance.BorderSize = 0;
            this.btnSeat23.UseVisualStyleBackColor = false;
            this.btnSeat23.Cursor = Cursors.Hand;
            this.btnSeat23.TabIndex = 22;
            this.btnSeat23.Click += new EventHandler(this.btnSeat23_Click);

            // Phòng P24
            this.btnSeat24.Name = "btnSeat24";
            this.btnSeat24.Location = new Point(344, 426);
            this.btnSeat24.Size = new Size(96, 38);
            this.btnSeat24.Text = "P24";
            this.btnSeat24.BackColor = Color.FromArgb(16, 133, 108);
            this.btnSeat24.ForeColor = Color.White;
            this.btnSeat24.FlatStyle = FlatStyle.Flat;
            this.btnSeat24.FlatAppearance.BorderSize = 0;
            this.btnSeat24.UseVisualStyleBackColor = false;
            this.btnSeat24.Cursor = Cursors.Hand;
            this.btnSeat24.TabIndex = 23;
            this.btnSeat24.Click += new EventHandler(this.btnSeat24_Click);

            // =====================================
            // HỌ VÀ TÊN HÀNH KHÁCH
            // =====================================

            this.l1.Name = "l1";
            this.l1.Location = new Point(510, 105);
            this.l1.Size = new Size(400, 24);
            this.l1.Text = "Họ và tên";

            this.txtName.Name = "txtName";
            this.txtName.Location = new Point(510, 132);
            this.txtName.Size = new Size(400, 30);
            this.txtName.MaxLength = 100;
            this.txtName.TabIndex = 24;

            // =====================================
            // SỐ ĐIỆN THOẠI
            // =====================================

            this.l2.Name = "l2";
            this.l2.Location = new Point(510, 172);
            this.l2.Size = new Size(400, 24);
            this.l2.Text = "Số điện thoại";

            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Location = new Point(510, 199);
            this.txtPhone.Size = new Size(400, 30);
            this.txtPhone.MaxLength = 10;
            this.txtPhone.TabIndex = 25;

            // =====================================
            // ĐIỂM ĐÓN KHÁCH
            // =====================================

            this.l3.Name = "l3";
            this.l3.Location = new Point(510, 239);
            this.l3.Size = new Size(400, 24);
            this.l3.Text = "Điểm đón";

            this.txtPickup.Name = "txtPickup";
            this.txtPickup.Location = new Point(510, 266);
            this.txtPickup.Size = new Size(400, 30);
            this.txtPickup.MaxLength = 250;
            this.txtPickup.TabIndex = 26;

            // =====================================
            // ĐIỂM TRẢ KHÁCH
            // =====================================

            this.l4.Name = "l4";
            this.l4.Location = new Point(510, 306);
            this.l4.Size = new Size(400, 24);
            this.l4.Text = "Điểm trả";

            this.txtDropoff.Name = "txtDropoff";
            this.txtDropoff.Location = new Point(510, 333);
            this.txtDropoff.Size = new Size(400, 30);
            this.txtDropoff.MaxLength = 250;
            this.txtDropoff.TabIndex = 27;

            // =====================================
            // PHƯƠNG THỨC THANH TOÁN
            // =====================================

            this.l5.Name = "l5";
            this.l5.Location = new Point(510, 373);
            this.l5.Size = new Size(400, 24);
            this.l5.Text = "Thanh toán";

            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Location = new Point(510, 400);
            this.cmbPayment.Size = new Size(400, 30);

            this.cmbPayment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cmbPayment.FormattingEnabled = true;

            this.cmbPayment.Items.AddRange(
                new object[]
                {
                    "UNPAID",
                    "CASH",
                    "TRANSFER"
                });

            this.cmbPayment.TabIndex = 28;

            // =====================================
            // THÔNG TIN PHÒNG ĐÃ CHỌN
            // =====================================

            this.lblChosen.Name = "lblChosen";
            this.lblChosen.Location = new Point(510, 445);
            this.lblChosen.Size = new Size(400, 35);
            this.lblChosen.Text = "Chưa chọn phòng";

            this.lblChosen.Font =
                new Font("Segoe UI", 13F, FontStyle.Bold);

            this.lblChosen.ForeColor =
                Color.FromArgb(16, 133, 108);

            // =====================================
            // NÚT XÁC NHẬN ĐẶT VÉ
            // =====================================

            this.btnBook.Name = "btnBook";
            this.btnBook.Location = new Point(510, 490);
            this.btnBook.Size = new Size(400, 38);
            this.btnBook.Text = "XÁC NHẬN ĐẶT VÉ";

            this.btnBook.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            this.btnBook.BackColor = Color.FromArgb(16, 133, 108);
            this.btnBook.ForeColor = Color.White;
            this.btnBook.FlatStyle = FlatStyle.Flat;
            this.btnBook.FlatAppearance.BorderSize = 0;
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Cursor = Cursors.Hand;
            this.btnBook.Enabled = false;
            this.btnBook.TabIndex = 29;

            this.btnBook.Click += new EventHandler(this.btnBook_Click);

            // =====================================
            // CẤU HÌNH FORM
            // =====================================

            this.AutoScaleMode = AutoScaleMode.Font;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(239, 244, 249);

            this.ClientSize = new Size(950, 560);
            this.Name = "SeatForm";
            this.Text = "Chọn phòng";

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Thêm các Label
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTrip);
            this.Controls.Add(this.lblFloor1);
            this.Controls.Add(this.lblFloor2);
            this.Controls.Add(this.lblLegend);

            // Thêm 12 phòng tầng dưới
            this.Controls.Add(this.btnSeat1);
            this.Controls.Add(this.btnSeat2);
            this.Controls.Add(this.btnSeat3);
            this.Controls.Add(this.btnSeat4);
            this.Controls.Add(this.btnSeat5);
            this.Controls.Add(this.btnSeat6);
            this.Controls.Add(this.btnSeat7);
            this.Controls.Add(this.btnSeat8);
            this.Controls.Add(this.btnSeat9);
            this.Controls.Add(this.btnSeat10);
            this.Controls.Add(this.btnSeat11);
            this.Controls.Add(this.btnSeat12);

            // Thêm 12 phòng tầng trên
            this.Controls.Add(this.btnSeat13);
            this.Controls.Add(this.btnSeat14);
            this.Controls.Add(this.btnSeat15);
            this.Controls.Add(this.btnSeat16);
            this.Controls.Add(this.btnSeat17);
            this.Controls.Add(this.btnSeat18);
            this.Controls.Add(this.btnSeat19);
            this.Controls.Add(this.btnSeat20);
            this.Controls.Add(this.btnSeat21);
            this.Controls.Add(this.btnSeat22);
            this.Controls.Add(this.btnSeat23);
            this.Controls.Add(this.btnSeat24);

            // Thêm phần thông tin hành khách
            this.Controls.Add(this.l1);
            this.Controls.Add(this.txtName);

            this.Controls.Add(this.l2);
            this.Controls.Add(this.txtPhone);

            this.Controls.Add(this.l3);
            this.Controls.Add(this.txtPickup);

            this.Controls.Add(this.l4);
            this.Controls.Add(this.txtDropoff);

            this.Controls.Add(this.l5);
            this.Controls.Add(this.cmbPayment);

            this.Controls.Add(this.lblChosen);
            this.Controls.Add(this.btnBook);

            this.Load += new EventHandler(this.Form_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        #region 3. Khai báo Label

        private Label lblTitle;
        private Label lblTrip;
        private Label lblFloor1;
        private Label lblFloor2;
        private Label lblLegend;
        private Label lblChosen;

        private Label l1;
        private Label l2;
        private Label l3;
        private Label l4;
        private Label l5;

        #endregion

        #region 4. Khai báo 12 phòng tầng dưới

        private Button btnSeat1;
        private Button btnSeat2;
        private Button btnSeat3;
        private Button btnSeat4;
        private Button btnSeat5;
        private Button btnSeat6;
        private Button btnSeat7;
        private Button btnSeat8;
        private Button btnSeat9;
        private Button btnSeat10;
        private Button btnSeat11;
        private Button btnSeat12;

        #endregion

        #region 5. Khai báo 12 phòng tầng trên

        private Button btnSeat13;
        private Button btnSeat14;
        private Button btnSeat15;
        private Button btnSeat16;
        private Button btnSeat17;
        private Button btnSeat18;
        private Button btnSeat19;
        private Button btnSeat20;
        private Button btnSeat21;
        private Button btnSeat22;
        private Button btnSeat23;
        private Button btnSeat24;

        #endregion

        #region 6. Khai báo thông tin hành khách

        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtPickup;
        private TextBox txtDropoff;

        private ComboBox cmbPayment;

        private Button btnBook;

        #endregion
    }
}