using System;

namespace VanAnh.DTO
{
    internal sealed class TripDTO
    {
        #region 1. Thông tin định danh

        // ID chuyến xe
        public long Id;

        #endregion


        #region 2. Thông tin tuyến đường và phương tiện

        // ID tuyến đường
        public long RouteId;

        // ID phương tiện được sử dụng
        public long VehicleId;

        #endregion


        #region 3. Thông tin nhân sự

        // ID tài xế được phân công
        public long DriverId;

        // ID phụ xe được phân công
        public long AssistantId;

        #endregion


        #region 4. Thông tin lịch trình

        // Ngày và giờ khởi hành
        public DateTime DepartAt;

        #endregion


        #region 5. Thông tin giá vé

        // Giá vé của chuyến xe
        public decimal Fare;

        #endregion
    }
}