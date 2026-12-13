namespace VanAnh.DTO
{
    internal sealed class RouteDTO
    {
        #region 1. Thông tin định danh

        // ID tuyến đường
        public long Id;

        #endregion


        #region 2. Thông tin tuyến đường

        // Địa điểm khởi hành
        public string Origin;

        // Địa điểm đến
        public string Destination;

        #endregion


        #region 3. Thông tin giá vé

        // Giá vé mặc định của tuyến đường
        public decimal Fare;

        #endregion


        #region 4. Thông tin thời gian di chuyển

        // Thời gian di chuyển dự kiến
        // Đơn vị tính: phút
        public int DurationMin;

        #endregion
    }
}