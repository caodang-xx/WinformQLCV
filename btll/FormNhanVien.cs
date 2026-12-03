using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace btll
{
    public partial class FormNhanVien : Form
    {
       
        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";
        private bool isAdding = false;

        public FormNhanVien()
        {
            InitializeComponent();
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            LoadComboBoxPhongBan();
            LoadDanhSachNhanVien();
            ClearInputControls();
            SetControlsState(true);

           
            ApplyModernStyle();
        }

       
        private void ApplyModernStyle()
        {
           
            this.BackColor = Color.LightSkyBlue; 
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

           
            StyleButton(button1, Color.FromArgb(52, 152, 219));  
            StyleButton(button2, Color.FromArgb(243, 156, 18)); 
            StyleButton(button4, Color.FromArgb(231, 76, 60));   
            StyleButton(button3, Color.FromArgb(46, 204, 113));  
            StyleButton(button5, Color.FromArgb(149, 165, 166)); 
            StyleButton(button6, Color.FromArgb(52, 73, 94));    

           
            dgvNhanVien.BackgroundColor = Color.GreenYellow;
            dgvNhanVien.BorderStyle = BorderStyle.None;
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249); 
            dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhanVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219); 
            dgvNhanVien.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;

       
            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; 
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhanVien.ColumnHeadersHeight = 40;
        }

        
        private void StyleButton(Button btn, Color color)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(100, 35); 
        }


        private void LoadComboBoxPhongBan()
        {
            string query = "SELECT MIN(MaPhongBan) as MaPhongBan, TenPhongBan FROM PhongBan GROUP BY TenPhongBan";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cboPhongBan.DataSource = dt;
                    cboPhongBan.DisplayMember = "TenPhongBan";
                    cboPhongBan.ValueMember = "MaPhongBan";
                    cboPhongBan.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void LoadDanhSachNhanVien()
        {
            string query = @"
                SELECT NV.MaNV, NV.HoTen, NV.NgaySinh, NV.GioiTinh, 
                       NV.DienThoai, NV.Email, NV.MaPhongBan, PB.TenPhongBan
                FROM NhanVien NV 
                LEFT JOIN PhongBan PB ON NV.MaPhongBan = PB.MaPhongBan
                WHERE NV.TrangThai = 1";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvNhanVien.DataSource = dt;

                    dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                    dgvNhanVien.Columns["HoTen"].HeaderText = "Họ Tên";
                    dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới Tính";
                    dgvNhanVien.Columns["DienThoai"].HeaderText = "SĐT";
                    dgvNhanVien.Columns["Email"].HeaderText = "Email";
                    dgvNhanVien.Columns["TenPhongBan"].HeaderText = "Phòng Ban";

                 
                    dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    if (dgvNhanVien.Columns.Contains("MaPhongBan"))
                        dgvNhanVien.Columns["MaPhongBan"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void ClearInputControls()
        {
            textBox4.Text = "";
            textBox3.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            dtpNgaySinh.Value = DateTime.Now.AddYears(-18);
            radNam.Checked = true;
            cboPhongBan.SelectedIndex = -1;
        }

        private void SetControlsState(bool isViewMode)
        {
            textBox3.Enabled = true; 

            dtpNgaySinh.Enabled = !isViewMode;
            radNam.Enabled = !isViewMode;
            radNu.Enabled = !isViewMode;
            textBox1.Enabled = !isViewMode;
            textBox2.Enabled = !isViewMode;
            cboPhongBan.Enabled = !isViewMode;

            
            button1.Enabled = isViewMode;
            button1.BackColor = isViewMode ? Color.FromArgb(52, 152, 219) : Color.Gray;

            bool hasSelected = !string.IsNullOrEmpty(textBox4.Text);

            button2.Enabled = isViewMode && hasSelected;
            button2.BackColor = (isViewMode && hasSelected) ? Color.FromArgb(243, 156, 18) : Color.Gray;

            button4.Enabled = isViewMode && hasSelected;
            button4.BackColor = (isViewMode && hasSelected) ? Color.FromArgb(231, 76, 60) : Color.Gray;

            button3.Enabled = !isViewMode;
            button3.BackColor = !isViewMode ? Color.FromArgb(46, 204, 113) : Color.Gray;

            button5.Enabled = !isViewMode;
            button5.BackColor = !isViewMode ? Color.FromArgb(149, 165, 166) : Color.Gray;

            button6.Enabled = true;
            dgvNhanVien.Enabled = isViewMode;
        }

        
        private void button1_Click(object sender, EventArgs e) 
        {
            isAdding = true;
            ClearInputControls();
            SetControlsState(false);
            textBox3.Focus();
        }

        private void button2_Click(object sender, EventArgs e) 
        {
            if (string.IsNullOrEmpty(textBox4.Text)) return;
            isAdding = false;
            SetControlsState(false);
            textBox4.Enabled = false;
            textBox3.Focus();
        }

        private void button4_Click(object sender, EventArgs e) 
        {
            if (string.IsNullOrEmpty(textBox4.Text)) return;
            if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string query = "UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @manv";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@manv", int.Parse(textBox4.Text));
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        LoadDanhSachNhanVien();
                        ClearInputControls();
                        SetControlsState(true);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e) 
        {
            
            if (string.IsNullOrWhiteSpace(textBox3.Text)) { MessageBox.Show("Nhập họ tên!"); return; }
            if (cboPhongBan.SelectedIndex < 0) { MessageBox.Show("Chọn phòng ban!"); return; }

            string sdt = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(sdt) || !Regex.IsMatch(sdt, @"^0\d{9}$")) { MessageBox.Show("SĐT phải 10 số, bắt đầu bằng 0!"); return; }

            string email = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { MessageBox.Show("Email sai!"); return; }

            // SQL Execute
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = isAdding
                    ? "INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, DienThoai, Email, MaPhongBan, TrangThai) VALUES (@hoten, @ngaysinh, @gioitinh, @dienthoai, @email, @maphongban, 1)"
                    : "UPDATE NhanVien SET HoTen=@hoten, NgaySinh=@ngaysinh, GioiTinh=@gioitinh, DienThoai=@dienthoai, Email=@email, MaPhongBan=@maphongban WHERE MaNV=@manv";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@hoten", textBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngaysinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@gioitinh", radNam.Checked);
                    cmd.Parameters.AddWithValue("@dienthoai", sdt);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@maphongban", cboPhongBan.SelectedValue);
                    if (!isAdding) cmd.Parameters.AddWithValue("@manv", int.Parse(textBox4.Text));

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show(isAdding ? "Thêm thành công!" : "Cập nhật thành công!");
                        LoadDanhSachNhanVien();
                        ClearInputControls();
                        SetControlsState(true);
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e) 
        {
            ClearInputControls();
            SetControlsState(true);
        }
        private void btnExcel_Click(object sender, EventArgs e)
        {
            
            XuatExcel.Export(dgvNhanVien, "DanhSachNV", "DANH SÁCH NHÂN VIÊN");
        }
        private void button6_Click(object sender, EventArgs e) 
        {
            string tuKhoa = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa)) { LoadDanhSachNhanVien(); return; }

            string query = @"SELECT NV.MaNV, NV.HoTen, NV.NgaySinh, NV.GioiTinh, 
                                    NV.DienThoai, NV.Email, NV.MaPhongBan, PB.TenPhongBan
                             FROM NhanVien NV LEFT JOIN PhongBan PB ON NV.MaPhongBan = PB.MaPhongBan
                             WHERE NV.TrangThai = 1 
                             AND (NV.HoTen LIKE @tukhoa OR NV.DienThoai LIKE @tukhoa OR NV.Email LIKE @tukhoa)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tukhoa", "%" + tuKhoa + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvNhanVien.DataSource = dt;
                    if (dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy!");
                }
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !button1.Enabled) return;
            try
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                textBox4.Text = row.Cells["MaNV"].Value?.ToString();
                textBox3.Text = row.Cells["HoTen"].Value?.ToString();
                textBox1.Text = row.Cells["Email"].Value?.ToString();
                textBox2.Text = row.Cells["DienThoai"].Value?.ToString();
                if (row.Cells["NgaySinh"].Value != DBNull.Value) dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                if (row.Cells["GioiTinh"].Value != DBNull.Value)
                {
                    bool nam = Convert.ToBoolean(row.Cells["GioiTinh"].Value);
                    radNam.Checked = nam; radNu.Checked = !nam;
                }
                if (row.Cells["MaPhongBan"].Value != DBNull.Value) cboPhongBan.SelectedValue = row.Cells["MaPhongBan"].Value;
                SetControlsState(true);
            }
            catch { }
        }

        
        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvNhanVien_CellClick(sender, e); }
        private void button3_Click_1(object sender, EventArgs e) { button3_Click(sender, e); }
       
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void cboPhongBan_SelectedIndexChanged(object sender, EventArgs e) { }
        private void radNam_CheckedChanged(object sender, EventArgs e) { }
        private void radNu_CheckedChanged(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}