using System;
using System.Data;
using System.Data.SqlClient;

namespace btll
{
    // Lớp này chịu trách nhiệm kết nối và thực hiện truy vấn CSDL
    public class DBHelper
    {
        // 🚨 QUAN TRỌNG: THAY THẾ CHUỖI KẾT NỐI CỦA BẠN VÀO ĐÂY!
        // Ví dụ: Data Source=TEN_SERVER;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;
        private readonly string connectionString = "Data Source=DESKTOP-41MOUIP\\SQLEXPRESS;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";

        // Hàm chung để thực thi truy vấn trả về DataTable (SELECT)
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Hàm chung để thực thi truy vấn không trả về dữ liệu (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected;
        }

        // --- CÁC HÀM CRUD CỤ THỂ CHO NHÂN VIÊN VÀ PHÒNG BAN ---

        public DataTable GetDanhSachNhanVien()
        {
            string query = @"
                SELECT 
                    NV.MaNV, NV.HoTen, NV.NgaySinh, NV.GioiTinh, NV.Email,
                    NV.DienThoai, PB.TenPhongBan, NV.MaPhongBan
                FROM NhanVien NV 
                LEFT JOIN PhongBan PB ON NV.MaPhongBan = PB.MaPhongBan
                WHERE NV.TrangThai = 1 
                ORDER BY NV.MaNV DESC";
            return ExecuteQuery(query);
        }

        public DataTable GetDanhSachPhongBan()
        {
            string query = "SELECT MaPhongBan, TenPhongBan FROM PhongBan";
            return ExecuteQuery(query);
        }

        public int InsertNhanVien(string hoTen, DateTime ngaySinh, bool gioiTinh, string email, int maPhongBan)
        {
            string query = @"
                INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, Email, MaPhongBan, TrangThai)
                VALUES (@HoTen, @NgaySinh, @GioiTinh, @Email, @MaPhongBan, 1)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@GioiTinh", gioiTinh),
                new SqlParameter("@Email", (object)email ?? DBNull.Value),
                new SqlParameter("@MaPhongBan", maPhongBan)
            };
            return ExecuteNonQuery(query, parameters);
        }

        public int UpdateNhanVien(int maNV, string hoTen, DateTime ngaySinh, bool gioiTinh, string email, int maPhongBan)
        {
            string query = @"
                UPDATE NhanVien
                SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh,
                    Email = @Email, MaPhongBan = @MaPhongBan
                WHERE MaNV = @MaNV";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@GioiTinh", gioiTinh),
                new SqlParameter("@Email", (object)email ?? DBNull.Value),
                new SqlParameter("@MaPhongBan", maPhongBan)
            };
            return ExecuteNonQuery(query, parameters);
        }

        public int DeleteNhanVien(int maNV)
        {
            string query = "UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @MaNV";
            SqlParameter[] parameters = { new SqlParameter("@MaNV", maNV) };
            return ExecuteNonQuery(query, parameters);
        }

        public DataTable SearchNhanVien(string keyword)
        {
            string query = @"
                SELECT 
                    NV.MaNV, NV.HoTen, NV.NgaySinh, NV.GioiTinh, NV.Email,
                    NV.DienThoai, PB.TenPhongBan, NV.MaPhongBan
                FROM NhanVien NV 
                LEFT JOIN PhongBan PB ON NV.MaPhongBan = PB.MaPhongBan
                WHERE NV.TrangThai = 1
                AND (NV.HoTen LIKE @Keyword OR NV.Email LIKE @Keyword OR PB.TenPhongBan LIKE @Keyword)";

            SqlParameter[] parameters = { new SqlParameter("@Keyword", "%" + keyword + "%") };
            return ExecuteQuery(query, parameters);
        }
    }
}