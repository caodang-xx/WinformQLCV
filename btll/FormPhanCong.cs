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
    public partial class FormPhanCong : Form
    {
       
        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";
        private bool isAdding = false;

        public FormPhanCong()
        {
            InitializeComponent();
            dgvPhanCong.CellClick += dgvPhanCong_CellClick; 

           
            LoadComboBoxCongViec();
            LoadComboBoxNhanVien();
            LoadDanhSachPhanCong();

            ClearInputControls();
            ApplyModernStyle();     
            SetControlsState(true); 
        }

        
        private void FormPhanCong_Load(object sender, EventArgs e) { }
        private void LoadComboBoxCongViec()
        {
            
            string query = "SELECT MaCV, TenCV FROM CongViec";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboCongViec.DataSource = dt;
                    cboCongViec.DisplayMember = "TenCV"; 
                    cboCongViec.ValueMember = "MaCV";    
                    cboCongViec.SelectedIndex = -1;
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

        private void LoadDanhSachPhanCong()
        {
            
            string query = @"
                SELECT PC.MaPC, 
                       PC.MaCV, CV.TenCV, 
                       PC.MaNV, NV.HoTen, 
                       PC.VaiTro, PC.GhiChu
                FROM PhanCongCongViec PC
                JOIN CongViec CV ON PC.MaCV = CV.MaCV
                JOIN NhanVien NV ON PC.MaNV = NV.MaNV";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPhanCong.DataSource = dt;

                    
                    dgvPhanCong.Columns["MaPC"].HeaderText = "Mã PC";
                    dgvPhanCong.Columns["TenCV"].HeaderText = "Tên Công Việc";
                    dgvPhanCong.Columns["HoTen"].HeaderText = "Nhân Viên Thực Hiện";
                    dgvPhanCong.Columns["VaiTro"].HeaderText = "Vai Trò";
                    dgvPhanCong.Columns["GhiChu"].HeaderText = "Ghi Chú";

                    if (dgvPhanCong.Columns.Contains("MaCV")) dgvPhanCong.Columns["MaCV"].Visible = false;
                    if (dgvPhanCong.Columns.Contains("MaNV")) dgvPhanCong.Columns["MaNV"].Visible = false;

                    dgvPhanCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
            }
        }

       

        private void ClearInputControls()
        {
            txtMaPC.Clear();
            cboCongViec.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            txtVaiTro.Clear();
            txtGhiChu.Clear();
        }

        private void SetControlsState(bool isView)
        {
            
            cboCongViec.Enabled = !isView;
            cboNhanVien.Enabled = !isView;
            txtVaiTro.Enabled = !isView;
            txtGhiChu.Enabled = !isView;

            
            btnThem.Enabled = isView;
            btnThem.BackColor = isView ? Color.FromArgb(0, 123, 255) : Color.Gray;

            bool hasSelect = !string.IsNullOrEmpty(txtMaPC.Text);
            btnSua.Enabled = isView && hasSelect;
            btnSua.BackColor = (isView && hasSelect) ? Color.FromArgb(255, 193, 7) : Color.Gray;

            btnXoa.Enabled = isView && hasSelect;
            btnXoa.BackColor = (isView && hasSelect) ? Color.FromArgb(220, 53, 69) : Color.Gray;

            btnLuu.Enabled = !isView;
            btnLuu.BackColor = !isView ? Color.FromArgb(40, 167, 69) : Color.Gray;

            btnHuy.Enabled = !isView;
            btnHuy.BackColor = !isView ? Color.Orange : Color.Gray;

            btnSearch.Enabled = true;
            dgvPhanCong.Enabled = isView;
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputControls();
            SetControlsState(false);
            cboCongViec.Focus(); 
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPC.Text)) return;
            isAdding = false;
            SetControlsState(false);
            cboCongViec.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPC.Text)) return;

            if (MessageBox.Show("Bạn muốn xóa phân công này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "DELETE FROM PhanCongCongViec WHERE MaPC = @ma";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaPC.Text));
                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Đã xóa!");
                            LoadDanhSachPhanCong();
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
           
            if (cboCongViec.SelectedIndex < 0) { MessageBox.Show("Chưa chọn công việc!"); return; }
            if (cboNhanVien.SelectedIndex < 0) { MessageBox.Show("Chưa chọn nhân viên!"); return; }
            if (string.IsNullOrWhiteSpace(txtVaiTro.Text)) { MessageBox.Show("Nhập vai trò!"); txtVaiTro.Focus(); return; }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = isAdding
                    ? "INSERT INTO PhanCongCongViec (MaCV, MaNV, VaiTro, GhiChu) VALUES (@macv, @manv, @vaitro, @ghichu)"
                    : "UPDATE PhanCongCongViec SET MaCV=@macv, MaNV=@manv, VaiTro=@vaitro, GhiChu=@ghichu WHERE MaPC=@mapc";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@macv", cboCongViec.SelectedValue);
                    cmd.Parameters.AddWithValue("@manv", cboNhanVien.SelectedValue);
                    cmd.Parameters.AddWithValue("@vaitro", txtVaiTro.Text.Trim());
                    cmd.Parameters.AddWithValue("@ghichu", txtGhiChu.Text.Trim());

                    if (!isAdding) cmd.Parameters.AddWithValue("@mapc", int.Parse(txtMaPC.Text));

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show(isAdding ? "Phân công thành công!" : "Cập nhật thành công!");
                        LoadDanhSachPhanCong();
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
            if (string.IsNullOrEmpty(tk)) { LoadDanhSachPhanCong(); return; }

            
            string query = @"
                SELECT PC.MaPC, PC.MaCV, CV.TenCV, PC.MaNV, NV.HoTen, PC.VaiTro, PC.GhiChu
                FROM PhanCongCongViec PC
                JOIN CongViec CV ON PC.MaCV = CV.MaCV
                JOIN NhanVien NV ON PC.MaNV = NV.MaNV
                WHERE CV.TenCV LIKE @tk OR NV.HoTen LIKE @tk OR PC.VaiTro LIKE @tk";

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
                        dgvPhanCong.DataSource = dt;
                        if (dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy!");
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi tìm: " + ex.Message); }
                }
            }
        }

        private void dgvPhanCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !btnThem.Enabled) return;
            try
            {
                DataGridViewRow row = dgvPhanCong.Rows[e.RowIndex];
                txtMaPC.Text = row.Cells["MaPC"].Value?.ToString();
                txtVaiTro.Text = row.Cells["VaiTro"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();

                
                if (row.Cells["MaCV"].Value != DBNull.Value)
                    cboCongViec.SelectedValue = row.Cells["MaCV"].Value;

                if (row.Cells["MaNV"].Value != DBNull.Value)
                    cboNhanVien.SelectedValue = row.Cells["MaNV"].Value;

                SetControlsState(true);
            }
            catch { }
        }

        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void ApplyModernStyle()
        {
            this.BackColor = Color.LightYellow;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

           
            foreach (Control c in this.Controls)
            {
                if (c is Label) { c.BackColor = Color.Transparent; c.ForeColor = Color.Black; }
                if (c is TextBox || c is ComboBox) c.BackColor = Color.White;
            }

           
            StyleButton(btnThem, Color.FromArgb(0, 123, 255));
            StyleButton(btnSua, Color.FromArgb(255, 193, 7));
            StyleButton(btnXoa, Color.FromArgb(220, 53, 69));
            StyleButton(btnLuu, Color.FromArgb(40, 167, 69));
            StyleButton(btnHuy, Color.FromArgb(108, 117, 125));
         

            
            dgvPhanCong.BackgroundColor = Color.Aqua;
            dgvPhanCong.BorderStyle = BorderStyle.None;
            dgvPhanCong.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvPhanCong.EnableHeadersVisualStyles = false;
            dgvPhanCong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvPhanCong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhanCong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPhanCong.ColumnHeadersHeight = 40;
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

        
        private void dgvPhanCong_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvPhanCong_CellClick(sender, e); }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPhanCong_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormPhanCong_Load_1(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            XuatExcel.Export(dgvPhanCong, "PhanCong", "BẢNG PHÂN CÔNG CÔNG VIỆC");
        }
    }
}