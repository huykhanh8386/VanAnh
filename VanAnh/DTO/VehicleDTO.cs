namespace VanAnh.DTO
{
    internal sealed class VehicleDTO
    {
        #region 1. Thông tin định danh

        // ID phương tiện
        public long Id;

        #endregion


        #region 2. Thông tin phương tiện

        // Biển kiểm soát của phương tiện
        public string Plate;

        // Tên hoặc dòng phương tiện
        public string Model;

        #endregion
    }
}