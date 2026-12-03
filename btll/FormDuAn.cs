using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; // Thư viện màu sắc
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace btll
{
    public partial class FormDuAn : Form
    {
        // 1. Kết nối CSDL
        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";
        private bool isAdding = false;

        public FormDuAn()
        {
            InitializeComponent();
            dgvDuAn.CellClick += dgvDuAn_CellClick;
        }

       
        private void FormDuAn_Load(object sender, EventArgs e)
        {
            LoadComboBoxChuNhiem();
            LoadComboBoxTrangThai();
            LoadDanhSachDuAn();

            ClearInputControls();

            
            ApplyModernStyle();

          
            SetControlsState(true);
        }

        private void LoadComboBoxChuNhiem()
        {
            string query = "SELECT MaNV, HoTen FROM NhanVien WHERE TrangThai = 1";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboChuNhiem.DataSource = dt;
                    cboChuNhiem.DisplayMember = "HoTen";
                    cboChuNhiem.ValueMember = "MaNV";
                    cboChuNhiem.SelectedIndex = -1;
                }
                catch { }
            }
        }

        private void LoadComboBoxTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Mới tạo");
            cboTrangThai.Items.Add("Đang thực hiện");
            cboTrangThai.Items.Add("Tạm dừng");
            cboTrangThai.Items.Add("Hoàn thành");
            cboTrangThai.Items.Add("Đã hủy");
            cboTrangThai.SelectedIndex = -1;
        }

        private void LoadDanhSachDuAn()
        {
            string query = @"
                SELECT DA.MaDA, DA.TenDA, DA.MoTa, DA.NgayBatDau, 
                       DA.NgayKetThucDuKien, DA.NgayKetThucThucTe, 
                       DA.TrangThai, DA.MaChuNhiem, NV.HoTen as TenChuNhiem
                FROM DuAn DA
                LEFT JOIN NhanVien NV ON DA.MaChuNhiem = NV.MaNV";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDuAn.DataSource = dt;

                    dgvDuAn.Columns["MaDA"].HeaderText = "Mã DA";
                    dgvDuAn.Columns["TenDA"].HeaderText = "Tên Dự Án";
                    dgvDuAn.Columns["MoTa"].HeaderText = "Mô Tả";
                    dgvDuAn.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
                    dgvDuAn.Columns["NgayKetThucDuKien"].HeaderText = "Kết Thúc DK";
                    dgvDuAn.Columns["NgayKetThucThucTe"].HeaderText = "Kết Thúc TT";
                    dgvDuAn.Columns["TrangThai"].HeaderText = "Trạng Thái";
                    dgvDuAn.Columns["TenChuNhiem"].HeaderText = "Chủ Nhiệm";

                    if (dgvDuAn.Columns.Contains("MaChuNhiem"))
                        dgvDuAn.Columns["MaChuNhiem"].Visible = false;

                    dgvDuAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
            }
        }

        
        private void ClearInputControls()
        {
            txtMaDA.Clear();
            txtTenDA.Clear();
            txtMoTa.Clear();
            cboChuNhiem.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;

            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThucDuKien.Value = DateTime.Now.AddMonths(1);
            dtpNgayKetThucThucTe.Value = DateTime.Now;
            dtpNgayKetThucThucTe.Checked = false; 
        }

       
        private void SetControlsState(bool isView)
        {
            
            txtTenDA.Enabled = !isView;
            txtMoTa.Enabled = !isView;
            cboChuNhiem.Enabled = !isView;
            cboTrangThai.Enabled = !isView;
            dtpNgayBatDau.Enabled = !isView;
            dtpNgayKetThucDuKien.Enabled = !isView;
            dtpNgayKetThucThucTe.Enabled = !isView;

            
            btnThem.Enabled = isView;
            btnThem.BackColor = isView ? Color.FromArgb(0, 123, 255) : Color.Gray;

          
            bool hasSelect = !string.IsNullOrEmpty(txtMaDA.Text);

            btnSua.Enabled = isView && hasSelect;
            btnSua.BackColor = (isView && hasSelect) ? Color.FromArgb(255, 193, 7) : Color.Gray;

            btnXoa.Enabled = isView && hasSelect;
            btnXoa.BackColor = (isView && hasSelect) ? Color.FromArgb(220, 53, 69) : Color.Gray;

           
            btnLuu.Enabled = !isView;
            btnLuu.BackColor = !isView ? Color.FromArgb(40, 167, 69) : Color.Gray;

            btnHuy.Enabled = !isView;
            btnHuy.BackColor = !isView ? Color.FromArgb(108, 117, 125) : Color.Gray;

           
            btnSearch.Enabled = true;
            txtSearch.Enabled = true;
            dgvDuAn.Enabled = isView;
        }

       

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputControls();
            SetControlsState(false);
            txtTenDA.Focus();
            cboTrangThai.SelectedItem = "Mới tạo";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDA.Text)) return;
            isAdding = false;
            SetControlsState(false);
            txtTenDA.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDA.Text)) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa dự án này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "DELETE FROM DuAn WHERE MaDA = @ma";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaDA.Text));
                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Đã xóa dự án!");
                            LoadDanhSachDuAn();
                            ClearInputControls();
                            SetControlsState(true);
                        }
                        catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
                    }
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDA.Text)) { MessageBox.Show("Nhập tên dự án!"); txtTenDA.Focus(); return; }
            if (cboChuNhiem.SelectedIndex < 0) { MessageBox.Show("Chọn chủ nhiệm dự án!"); return; }
            if (cboTrangThai.SelectedIndex < 0) { MessageBox.Show("Chọn trạng thái!"); return; }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = isAdding
                    ? @"INSERT INTO DuAn (TenDA, MoTa, NgayBatDau, NgayKetThucDuKien, NgayKetThucThucTe, TrangThai, MaChuNhiem) VALUES (@ten, @mota, @bd, @ktdk, @kttt, @tt, @cn)"
                    : @"UPDATE DuAn SET TenDA=@ten, MoTa=@mota, NgayBatDau=@bd, NgayKetThucDuKien=@ktdk, NgayKetThucThucTe=@kttt, TrangThai=@tt, MaChuNhiem=@cn WHERE MaDA=@ma";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", txtTenDA.Text.Trim());
                    cmd.Parameters.AddWithValue("@mota", txtMoTa.Text.Trim());
                    cmd.Parameters.AddWithValue("@bd", dtpNgayBatDau.Value);
                    cmd.Parameters.AddWithValue("@ktdk", dtpNgayKetThucDuKien.Value);

                    // Xử lý ngày thực tế (Có Checkbox)
                    if (dtpNgayKetThucThucTe.Checked)
                        cmd.Parameters.AddWithValue("@kttt", dtpNgayKetThucThucTe.Value);
                    else
                        cmd.Parameters.AddWithValue("@kttt", DBNull.Value);

                    cmd.Parameters.AddWithValue("@tt", cboTrangThai.Text);
                    cmd.Parameters.AddWithValue("@cn", cboChuNhiem.SelectedValue);

                    if (!isAdding) cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaDA.Text));

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show(isAdding ? "Thêm thành công!" : "Cập nhật thành công!");
                        LoadDanhSachDuAn();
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
            string tuKhoa = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa)) { LoadDanhSachDuAn(); return; }

            string query = @"
                SELECT DA.MaDA, DA.TenDA, DA.MoTa, DA.NgayBatDau, 
                       DA.NgayKetThucDuKien, DA.NgayKetThucThucTe, 
                       DA.TrangThai, DA.MaChuNhiem, NV.HoTen as TenChuNhiem
                FROM DuAn DA
                LEFT JOIN NhanVien NV ON DA.MaChuNhiem = NV.MaNV
                WHERE DA.TenDA LIKE @tk OR DA.TrangThai LIKE @tk OR NV.HoTen LIKE @tk";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");
                    try
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvDuAn.DataSource = dt;
                        if (dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy!");
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi tìm: " + ex.Message); }
                }
            }
        }

        private void dgvDuAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !btnThem.Enabled) return;
            try
            {
                DataGridViewRow row = dgvDuAn.Rows[e.RowIndex];
                txtMaDA.Text = row.Cells["MaDA"].Value?.ToString();
                txtTenDA.Text = row.Cells["TenDA"].Value?.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString();

                if (row.Cells["NgayBatDau"].Value != DBNull.Value)
                    dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
                if (row.Cells["NgayKetThucDuKien"].Value != DBNull.Value)
                    dtpNgayKetThucDuKien.Value = Convert.ToDateTime(row.Cells["NgayKetThucDuKien"].Value);

                if (row.Cells["NgayKetThucThucTe"].Value != DBNull.Value)
                {
                    dtpNgayKetThucThucTe.Value = Convert.ToDateTime(row.Cells["NgayKetThucThucTe"].Value);
                    dtpNgayKetThucThucTe.Checked = true;
                }
                else
                {
                    dtpNgayKetThucThucTe.Checked = false;
                }

                if (row.Cells["MaChuNhiem"].Value != DBNull.Value)
                    cboChuNhiem.SelectedValue = row.Cells["MaChuNhiem"].Value;

                SetControlsState(true);
            }
            catch { }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void ApplyModernStyle()
        {
            
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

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
            StyleButton(btnSearch, Color.Purple); 
           
            btnThoat.ForeColor = Color.Black;
            btnThoat.FlatStyle = FlatStyle.Standard; 

            
            dgvDuAn.BackgroundColor = Color.White;
            dgvDuAn.BorderStyle = BorderStyle.None;
            dgvDuAn.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvDuAn.EnableHeadersVisualStyles = false;
            dgvDuAn.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvDuAn.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDuAn.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDuAn.ColumnHeadersHeight = 40;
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

        
        private void dgvDuAn_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvDuAn_CellClick(sender, e); }
        private void dgvDuAn_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { dgvDuAn_CellClick(sender, e); }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            XuatExcel.Export(dgvDuAn, "DuAn", "BÁO CÁO DANH SÁCH DỰ ÁN");
        }
    }
}