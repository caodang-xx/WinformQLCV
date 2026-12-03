using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Linq; 

namespace btll
{
    public partial class FormUsercs : Form
    {

        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";

        public FormUsercs()
        {
            InitializeComponent();

            cbLoaiTaiKhoan.Items.Add("Admin");
            cbLoaiTaiKhoan.Items.Add("NhanVien");
            cbLoaiTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiTaiKhoan.SelectedIndex = 0;

            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
        }

        private void FormUsercs_Load(object sender, EventArgs e)
        {
            LoadDataTaiKhoan();
        }

       

        private void LoadDataTaiKhoan()
        {
            string query = "SELECT T.TenDangNhap, T.MatKhau, T.MaNV, N.HoTen, T.Quyen " +
                           "FROM TaiKhoan T JOIN NhanVien N ON T.MaNV = N.MaNV";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTaiKhoan.DataSource = dt;

                   
                    dgvTaiKhoan.Columns["MatKhau"].Visible = true;
                    dgvTaiKhoan.Columns["MaNV"].HeaderText = "Mã NV";
                    dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ Tên";
                    dgvTaiKhoan.Columns["Quyen"].HeaderText = "Quyền";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearControls()
        {
            txtTenTaiKhoan.Clear();
            txtMatKhau.Clear();
            txtMaNV.Clear();
            cbLoaiTaiKhoan.SelectedIndex = 0;
            txtTenTaiKhoan.ReadOnly = false;
        }

       
        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string maNVText = txtMaNV.Text.Trim();
            string quyen = cbLoaiTaiKhoan.SelectedItem?.ToString();

           
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Tên tài khoản không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTaiKhoan.Focus();
                return;
            }
            
            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Mật khẩu không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }
           
            if (!int.TryParse(maNVText, out int maNV))
            {
                MessageBox.Show("Mã Nhân viên phải là số nguyên hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }
           
            if (string.IsNullOrEmpty(quyen))
            {
                MessageBox.Show("Vui lòng chọn Loại tài khoản.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiTaiKhoan.Focus();
                return;
            }
            if (txtTenTaiKhoan.ReadOnly)
            {
                MessageBox.Show("Không thể thêm tài khoản khi đang ở chế độ Sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, Quyen) VALUES (@user, @pass, @manv, @quyen)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user", tenDangNhap);
                    command.Parameters.AddWithValue("@pass", matKhau);
                    command.Parameters.AddWithValue("@manv", maNV);
                    command.Parameters.AddWithValue("@quyen", quyen);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataTaiKhoan();
                        ClearControls();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại hoặc Mã NV này đã có tài khoản.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (ex.Number == 547)
                        {
                            MessageBox.Show("Mã Nhân viên không tồn tại.", "Lỗi khóa ngoại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

     

        private void btnSua_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string quyen = cbLoaiTaiKhoan.SelectedItem?.ToString();

            if (!txtTenTaiKhoan.ReadOnly || string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE TaiKhoan SET MatKhau = @pass, Quyen = @quyen WHERE TenDangNhap = @user";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@pass", matKhau);
                    command.Parameters.AddWithValue("@quyen", quyen);
                    command.Parameters.AddWithValue("@user", tenDangNhap);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataTaiKhoan();
                            ClearControls(); 
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

      

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenTaiKhoan.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản {tenDangNhap}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM TaiKhoan WHERE TenDangNhap = @user";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@user", tenDangNhap);

                        try
                        {
                            connection.Open();
                            command.ExecuteNonQuery();
                            MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataTaiKhoan();
                            ClearControls(); 
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string tenDangNhapSearch = txtTenTaiKhoan.Text.Trim();
            string maNVSearch = txtMaNV.Text.Trim();

            if (!string.IsNullOrEmpty(maNVSearch) && !int.TryParse(maNVSearch, out int tempMaNV))
            {
                MessageBox.Show("Mã Nhân viên tìm kiếm phải là số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (string.IsNullOrEmpty(tenDangNhapSearch) && string.IsNullOrEmpty(maNVSearch))
            {
                LoadDataTaiKhoan();
                return;
            }

            string query = "SELECT T.TenDangNhap, T.MatKhau, T.MaNV, N.HoTen, T.Quyen " +
                           "FROM TaiKhoan T JOIN NhanVien N ON T.MaNV = N.MaNV " +
                           "WHERE 1=1 ";

            List<SqlParameter> parameters = new List<SqlParameter>();

           
            if (!string.IsNullOrEmpty(tenDangNhapSearch))
            {
                query += " AND T.TenDangNhap LIKE @userSearch ";
                parameters.Add(new SqlParameter("@userSearch", "%" + tenDangNhapSearch + "%"));
            }

          
            if (!string.IsNullOrEmpty(maNVSearch))
            {
                int maNVValue;
                if (int.TryParse(maNVSearch, out maNVValue))
                {
                    query += " AND T.MaNV = @maNVSearch ";
                    parameters.Add(new SqlParameter("@maNVSearch", maNVValue));
                }
            }

           
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters.ToArray());

                    try
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvTaiKhoan.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy tài khoản nào phù hợp.", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi truy vấn tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvTaiKhoan.Rows.Count - 1) 
            {
                DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

                txtTenTaiKhoan.Text = row.Cells["TenDangNhap"].Value?.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString();
                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();

                string quyenValue = row.Cells["Quyen"].Value?.ToString();
                if (!string.IsNullOrEmpty(quyenValue))
                {
                    cbLoaiTaiKhoan.SelectedItem = quyenValue;
                }

                txtTenTaiKhoan.ReadOnly = true;
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void label6_Click(object sender, EventArgs e) { }
        private void cbLoaiTaiKhoan_SelectedIndexChanged(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dgvTaiKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenTaiKhoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            
            XuatExcel.Export(dgvTaiKhoan, "TaiKhoanHeThong", "DANH SÁCH TÀI KHOẢN");
        }
    }
}