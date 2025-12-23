using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class SinhVien_DAL : Connect
    {
        public DataTable Load()
        {
            return loadData("SELECT MaSV_HieuDT_3725, HoTen_HieuDT_3725, NgaySinh_HieuDT_3725, GioiTinh_HieuDT_3725, DiaChi_HieuDT_3725, DienThoai_HieuDT_3725, MaKhoa_HieuDT_3725\r\nFROM     SinhVien_HieuDT_3725");

        }

        public void InsertSinhVien(SinhVien_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO SinhVien_HieuDT_3725
                  (MaSV_HieuDT_3725, HoTen_HieuDT_3725, NgaySinh_HieuDT_3725, GioiTinh_HieuDT_3725, DiaChi_HieuDT_3725, DienThoai_HieuDT_3725, MaKhoa_HieuDT_3725)
                VALUES (@MaSV_HieuDT_3725,@HoTen_HieuDT_3725,@NgaySinh_HieuDT_3725,@GioiTinh_HieuDT_3725,@DiaChi_HieuDT_3725,@DienThoai_HieuDT_3725,@MaKhoa_HieuDT_3725)
            ");
            cmd.Parameters.AddWithValue("@MaSV_HieuDT_3725", ob.MaSV);
            cmd.Parameters.AddWithValue("@HoTen_HieuDT_3725", ob.TenSV);
            cmd.Parameters.AddWithValue("@NgaySinh_HieuDT_3725", ob.NgaySinh);
            cmd.Parameters.AddWithValue("@GioiTinh_HieuDT_3725", ob.GioiTinh);
            cmd.Parameters.AddWithValue("@DienThoai_HieuDT_3725", ob.DienThoai);
            cmd.Parameters.AddWithValue("@MaKhoa_HieuDT_3725", ob.MaKhoa);
            ExcuteNonQuery(cmd);
        }

        public void DeleteSinhVien(string maSV)
        {
            SqlCommand cmd = new SqlCommand(@"
                DELETE FROM SinhVien_HieuDT_3725
                WHERE (MaSV_HieuDT_3725 = @Original_MaSV_HieuDT_3725)
            ");
            cmd.Parameters.AddWithValue("@Original_MaSV_HieuDT_3725", maSV);
            ExcuteNonQuery(cmd);
        }

        public void UpdateSinhVien(SinhVien_DTO ob, string maSV)
        {
            SqlCommand cmd = new SqlCommand(@"
                            UPDATE SinhVien_HieuDT_3725
            SET  HoTen_HieuDT_3725 = @HoTen_HieuDT_3725, NgaySinh_HieuDT_3725 = @NgaySinh_HieuDT_3725, GioiTinh_HieuDT_3725 = @GioiTinh_HieuDT_3725, DiaChi_HieuDT_3725 = @DiaChi_HieuDT_3725, 
                              DienThoai_HieuDT_3725 = @DienThoai_HieuDT_3725, MaKhoa_HieuDT_3725 = @MaKhoa_HieuDT_3725
            WHERE (MaSV_HieuDT_3725 = @Original_MaSV_HieuDT_3725)
            ");
            cmd.Parameters.AddWithValue("@HoTen_HieuDT_3725", ob.TenSV);
            cmd.Parameters.AddWithValue("@NgaySinh_HieuDT_3725", ob.NgaySinh);
            cmd.Parameters.AddWithValue("@GioiTinh_HieuDT_3725", ob.GioiTinh);
            cmd.Parameters.AddWithValue("@DiaChi_HieuDT_3725", ob.GioiTinh);
            cmd.Parameters.AddWithValue("@DienThoai_HieuDT_3725", ob.DienThoai);
            cmd.Parameters.AddWithValue("@MaKhoa_HieuDT_3725", ob.MaKhoa);

        }
    }
}
