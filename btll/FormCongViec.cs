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

namespace btll
{
    public partial class FormCongViec : Form
    {
      
        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";
        private bool isAdding = false;

        public FormCongViec()
        {
            InitializeComponent();
            dgvCongViec.CellClick += dgvCongViec_CellClick;

          
            LoadComboBoxDuAn();
            LoadComboBoxNhanVien();
            LoadComboBoxTrangThai();
            LoadDanhSachCongViec();

            ClearInputControls();
            ApplyModernStyle();     
            SetControlsState(true); 
        }

       

        private void LoadComboBoxDuAn()
        {
            string query = "SELECT MaDA, TenDA FROM DuAn";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboDuAn.DataSource = dt;
                    cboDuAn.DisplayMember = "TenDA";
                    cboDuAn.ValueMember = "MaDA";
                    cboDuAn.SelectedIndex = -1;
                }
                catch { }
            }
        }

        private void LoadComboBoxNhanVien()
        {
           
            string query = "SELECT MaNV, HoTen FROM NhanVien WHERE TrangThai = 1";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboNhanVien.DataSource = dt;
                    cboNhanVien.DisplayMember = "HoTen";
                    cboNhanVien.ValueMember = "MaNV";
                    cboNhanVien.SelectedIndex = -1;
                }
                catch { }
            }
        }

        private void LoadComboBoxTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Chưa bắt đầu");
            cboTrangThai.Items.Add("Đang thực hiện");
            cboTrangThai.Items.Add("Đang chờ duyệt");
            cboTrangThai.Items.Add("Hoàn thành");
            cboTrangThai.Items.Add("Đã hủy");
            cboTrangThai.SelectedIndex = -1;
        }

        private void LoadDanhSachCongViec()
        {
            
            string query = @"
                SELECT CV.MaCV, CV.TenCV, CV.MoTa, 
                       CV.MaDA, DA.TenDA, 
                       CV.MaNVPhuTrach, NV.HoTen as TenNguoiLam,
                       CV.NgayBatDau, CV.Deadline, CV.TienDo, CV.TrangThai
                FROM CongViec CV
                LEFT JOIN DuAn DA ON CV.MaDA = DA.MaDA
                LEFT JOIN NhanVien NV ON CV.MaNVPhuTrach = NV.MaNV";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCongViec.DataSource = dt;

                    
                    dgvCongViec.Columns["MaCV"].HeaderText = "Mã CV";
                    dgvCongViec.Columns["TenCV"].HeaderText = "Tên Công Việc";
                    dgvCongViec.Columns["MoTa"].HeaderText = "Mô Tả";
                    dgvCongViec.Columns["TenDA"].HeaderText = "Dự Án";
                    dgvCongViec.Columns["TenNguoiLam"].HeaderText = "Người Làm";
                    dgvCongViec.Columns["NgayBatDau"].HeaderText = "Ngày BĐ";
                    dgvCongViec.Columns["Deadline"].HeaderText = "Deadline";
                    dgvCongViec.Columns["TienDo"].HeaderText = "Tiến Độ (%)";
                    dgvCongViec.Columns["TrangThai"].HeaderText = "Trạng Thái";

                    // Ẩn cột Mã phụ
                    if (dgvCongViec.Columns.Contains("MaDA")) dgvCongViec.Columns["MaDA"].Visible = false;
                    if (dgvCongViec.Columns.Contains("MaNVPhuTrach")) dgvCongViec.Columns["MaNVPhuTrach"].Visible = false;

                    dgvCongViec.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
            }
        }

      

        private void ClearInputControls()
        {
            txtMaCV.Clear();
            txtTenCV.Clear();
            txtMoTa.Clear();
            txtTienDo.Text = "0";
            cboDuAn.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpDeadline.Value = DateTime.Now.AddDays(7);
        }

        private void SetControlsState(bool isView)
        {
            // Khóa/Mở nhập liệu
            txtTenCV.Enabled = !isView;
            txtMoTa.Enabled = !isView;
            txtTienDo.Enabled = !isView;
            cboDuAn.Enabled = !isView;
            cboNhanVien.Enabled = !isView;
            cboTrangThai.Enabled = !isView;
            dtpNgayBatDau.Enabled = !isView;
            dtpDeadline.Enabled = !isView;

            // Nút bấm & Màu sắc
            btnThem.Enabled = isView;
            btnThem.BackColor = isView ? Color.FromArgb(0, 123, 255) : Color.Gray;

            bool hasSelect = !string.IsNullOrEmpty(txtMaCV.Text);
            btnSua.Enabled = isView && hasSelect;
            btnSua.BackColor = (isView && hasSelect) ? Color.FromArgb(255, 193, 7) : Color.Gray;

            btnXoa.Enabled = isView && hasSelect;
            btnXoa.BackColor = (isView && hasSelect) ? Color.FromArgb(220, 53, 69) : Color.Gray;

            btnLuu.Enabled = !isView;
            btnLuu.BackColor = !isView ? Color.FromArgb(40, 167, 69) : Color.Gray;

            btnHuy.Enabled = !isView;
            btnHuy.BackColor = !isView ? Color.Orange : Color.Gray;

            btnSearch.Enabled = true;
            dgvCongViec.Enabled = isView;
        }

        

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputControls();
            SetControlsState(false);
            txtTenCV.Focus();
            cboTrangThai.SelectedItem = "Chưa bắt đầu";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCV.Text)) return;
            isAdding = false;
            SetControlsState(false);
            txtTenCV.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCV.Text)) return;
            if (MessageBox.Show("Bạn muốn xóa công việc này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "DELETE FROM CongViec WHERE MaCV = @ma";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaCV.Text));
                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Đã xóa!");
                            LoadDanhSachCongViec();
                            ClearInputControls();
                            SetControlsState(true);
                        }
                        catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                    }
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(txtTenCV.Text)) { MessageBox.Show("Nhập tên công việc!"); txtTenCV.Focus(); return; }
            if (cboDuAn.SelectedIndex < 0) { MessageBox.Show("Chọn dự án!"); return; }
            if (cboTrangThai.SelectedIndex < 0) { MessageBox.Show("Chọn trạng thái!"); return; }

           
            if (!int.TryParse(txtTienDo.Text, out int tienDo) || tienDo < 0 || tienDo > 100)
            {
                MessageBox.Show("Tiến độ phải là số từ 0 đến 100!", "Lỗi nhập liệu");
                txtTienDo.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = isAdding
                    ? @"INSERT INTO CongViec (TenCV, MoTa, MaDA, MaNVPhuTrach, NgayBatDau, Deadline, TienDo, TrangThai) 
                        VALUES (@ten, @mota, @mada, @manv, @bd, @dl, @tiendo, @tt)"
                    : @"UPDATE CongViec SET TenCV=@ten, MoTa=@mota, MaDA=@mada, MaNVPhuTrach=@manv, 
                        NgayBatDau=@bd, Deadline=@dl, TienDo=@tiendo, TrangThai=@tt WHERE MaCV=@macv";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", txtTenCV.Text.Trim());
                    cmd.Parameters.AddWithValue("@mota", txtMoTa.Text.Trim());
                    cmd.Parameters.AddWithValue("@mada", cboDuAn.SelectedValue);

                   
                    if (cboNhanVien.SelectedIndex >= 0)
                        cmd.Parameters.AddWithValue("@manv", cboNhanVien.SelectedValue);
                    else
                        cmd.Parameters.AddWithValue("@manv", DBNull.Value);

                    cmd.Parameters.AddWithValue("@bd", dtpNgayBatDau.Value);
                    cmd.Parameters.AddWithValue("@dl", dtpDeadline.Value);
                    cmd.Parameters.AddWithValue("@tiendo", tienDo);
                    cmd.Parameters.AddWithValue("@tt", cboTrangThai.Text);

                    if (!isAdding) cmd.Parameters.AddWithValue("@macv", int.Parse(txtMaCV.Text));

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show(isAdding ? "Thêm thành công!" : "Cập nhật thành công!");
                        LoadDanhSachCongViec();
                        ClearInputControls();
                        SetControlsState(true);
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi SQL: " + ex.Message); }
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearInputControls();
            SetControlsState(true);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string tk = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(tk)) { LoadDanhSachCongViec(); return; }

            
            string query = @"
                SELECT CV.MaCV, CV.TenCV, CV.MoTa, CV.MaDA, DA.TenDA, 
                       CV.MaNVPhuTrach, NV.HoTen as TenNguoiLam,
                       CV.NgayBatDau, CV.Deadline, CV.TienDo, CV.TrangThai
                FROM CongViec CV
                LEFT JOIN DuAn DA ON CV.MaDA = DA.MaDA
                LEFT JOIN NhanVien NV ON CV.MaNVPhuTrach = NV.MaNV
                WHERE CV.TenCV LIKE @tk OR DA.TenDA LIKE @tk OR NV.HoTen LIKE @tk";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tk", "%" + tk + "%");
                    try
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCongViec.DataSource = dt;
                        if (dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy!");
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi tìm: " + ex.Message); }
                }
            }
        }

        private void dgvCongViec_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !btnThem.Enabled) return;
            try
            {
                DataGridViewRow row = dgvCongViec.Rows[e.RowIndex];
                txtMaCV.Text = row.Cells["MaCV"].Value?.ToString();
                txtTenCV.Text = row.Cells["TenCV"].Value?.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
                txtTienDo.Text = row.Cells["TienDo"].Value?.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString();

                if (row.Cells["NgayBatDau"].Value != DBNull.Value)
                    dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
                if (row.Cells["Deadline"].Value != DBNull.Value)
                    dtpDeadline.Value = Convert.ToDateTime(row.Cells["Deadline"].Value);

                if (row.Cells["MaDA"].Value != DBNull.Value)
                    cboDuAn.SelectedValue = row.Cells["MaDA"].Value;

                if (row.Cells["MaNVPhuTrach"].Value != DBNull.Value)
                    cboNhanVien.SelectedValue = row.Cells["MaNVPhuTrach"].Value;
                else
                    cboNhanVien.SelectedIndex = -1;

                SetControlsState(true);
            }
            catch { }
        }

        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

    
        private void ApplyModernStyle()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Xóa màu nền của tất cả control
            foreach (Control c in this.Controls)
            {
                if (c is Label) { c.BackColor = Color.Transparent; c.ForeColor = Color.Black; }
                if (c is TextBox || c is ComboBox || c is DateTimePicker) c.BackColor = Color.White;
            }

            StyleButton(btnThem, Color.FromArgb(0, 123, 255));
            StyleButton(btnSua, Color.FromArgb(255, 193, 7));
            StyleButton(btnXoa, Color.FromArgb(220, 53, 69));
            StyleButton(btnLuu, Color.FromArgb(40, 167, 69));
            StyleButton(btnHuy, Color.FromArgb(108, 117, 125));
            StyleButton(btnSearch, Color.Red);
        
         

            dgvCongViec.BackgroundColor = Color.White;
            dgvCongViec.BorderStyle = BorderStyle.None;
            dgvCongViec.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvCongViec.EnableHeadersVisualStyles = false;
            dgvCongViec.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvCongViec.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCongViec.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvCongViec.ColumnHeadersHeight = 40;
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Size = new Size(90, 35);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
           
            XuatExcel.Export(dgvCongViec, "CongViec", "BÁO CÁO TIẾN ĐỘ CÔNG VIỆC");
        }

        private void dgvCongViec_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}