namespace CayCanhWeb.Models
{
    public class BaiVietTongHop
    {
        public int CayCanhID { get; set; }
        public string? TenCay { get; set; }

        public ThongTinKhoaHoc? ThongTinKhoaHoc { get; set; }

        public List<MoTaChiTiet> MoTaChiTiet { get; set; } = new();

        public List<DacDiemNoiBat> DacDiemNoiBat { get; set; } = new();

        public List<CachChamSoc> CachChamSoc { get; set; } = new();
    }
}
