namespace VanAnh.DTO
{
    internal sealed class TicketDTO
    {
        #region 1. Thông tin chuyến xe

        // ID chuyến xe được đặt
        public long TripId;

        // Số phòng hành khách lựa chọn
        // Giá trị từ 1 đến 24
        public int Seat;

        #endregion


        #region 2. Thông tin hành khách

        // Họ và tên hành khách
        public string CustomerName;

        // Số điện thoại hành khách
        public string Phone;

        #endregion


        #region 3. Thông tin đón và trả khách

        // Địa điểm đón hành khách
        public string Pickup;

        // Địa điểm trả hành khách
        public string Dropoff;

        #endregion


        #region 4. Thông tin thanh toán

        // Phương thức hoặc trạng thái thanh toán
        public string Payment;

        // Giá tiền vé
        public decimal Fare;

        #endregion
    }
}