using System;

namespace QuanLyPhongTro_KhoiNe
{
    // TIÊU CHÍ 5: Interface để tính tiền
    public interface IThanhToan
    {
        double TinhTongTien();
    }

    // TIÊU CHÍ 4: Lớp Cha (Abstract Class)
    public abstract class Nguoi
    {
        public string HoTen { get; set; }
        public string CCCD { get; set; }

        public Nguoi(string hoTen, string cccd)
        {
            HoTen = hoTen;
            CCCD = cccd;
        }
    }

    // Lớp Con thực thi Interface
    public class KhachThue : Nguoi, IThanhToan
    {
        public string SoPhong { get; set; }
        public double GiaPhong { get; set; }
        public double TienDienNuoc { get; set; }

        // Thuộc tính này giúp DataGrid hiển thị kết quả tính toán
        public double TongTien => TinhTongTien();

        public KhachThue(string hoTen, string cccd, string soPhong, double giaPhong, double tienDienNuoc)
            : base(hoTen, cccd)
        {
            SoPhong = soPhong;
            GiaPhong = giaPhong;
            TienDienNuoc = tienDienNuoc;
        }

        public double TinhTongTien()
        {
            return GiaPhong + TienDienNuoc;
        }
    }
}