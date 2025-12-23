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
    public class MonHoc_DAL : Connect
    {
        public DataTable Load()
        {
            return loadData("SELECT MaMH_HieuDT_3725, TenMH_HieuDT_3725, SoTiet_HieuDT_3725\r\nFROM     MonHoc_HieuDT_3725");
        }

        public void InsertMonHoc(MonHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO MonHoc_HieuDT_3725
                  (MaMH_HieuDT_3725, TenMH_HieuDT_3725, SoTiet_HieuDT_3725)
                VALUES (@MaMH_HieuDT_3725,@TenMH_HieuDT_3725,@SoTiet_HieuDT_3725)
            ");

            cmd.Parameters.AddWithValue("@MaMH_HieuDT_3725", ob.MaMonHoc);
            cmd.Parameters.AddWithValue("@TenMH_HieuDT_3725", ob.TenMonHoc);
            cmd.Parameters.AddWithValue("@SoTiet_HieuDT_3725", ob.SoTiet);

            ExcuteNonQuery(cmd);

        }
        public void DeleteMonHoc(string maMH)
        {
            SqlCommand cmd = new SqlCommand(@"
                DELETE FROM MonHoc_HieuDT_3725
                WHERE  (MaMH_HieuDT_3725 = @Original_MaMH_HieuDT_3725)
            ");
            cmd.Parameters.AddWithValue("@Original_MaMH_HieuDT_3725", maMH);
            ExcuteNonQuery(cmd);
        }

        public void UpdateMonHoc(MonHoc_DTO ob, string maMH)
        {
            SqlCommand cmd = new SqlCommand(@"
                UPDATE MonHoc_HieuDT_3725
                SET TenMH_HieuDT_3725 = @TenMH_HieuDT_3725, SoTiet_HieuDT_3725 = @SoTiet_HieuDT_3725
                WHERE  (MaMH_HieuDT_3725 = @Original_MaMH_HieuDT_3725)
            ");
            cmd.Parameters.AddWithValue("@TenMH_HieuDT_3725", ob.TenMonHoc);
            cmd.Parameters.AddWithValue("@SoTiet_HieuDT_3725", ob.SoTiet);
            cmd.Parameters.AddWithValue("@Original_MaMH_HieuDT_3725", maMH);
            ExcuteNonQuery(cmd);
        }
    }
}
