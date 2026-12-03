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
    public partial class FormPhongBan : Form
    {
       
        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";
        private bool isAdding = false; 

        public FormPhongBan()
        {
            InitializeComponent();

            
            dgvPhongBan.CellClick += dgvPhongBan_CellClick;

            
            LoadDanhSachPhongBan();
            ClearInputControls();
            ApplyModernStyle();     
            SetControlsState(true); 
        }

        
        private void FormPhongBan_Load(object sender, EventArgs e) { }

       
        private void LoadDanhSachPhongBan()
        {
            string query = "SELECT MaPhongBan, TenPhongBan FROM PhongBan";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPhongBan.DataSource = dt;

                   
                    dgvPhongBan.Columns["MaPhongBan"].HeaderText = "Mã Phòng";
                    dgvPhongBan.Columns["TenPhongBan"].HeaderText = "Tên Phòng Ban";

                    dgvPhongBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
            }
        }

      
        private void ClearInputControls()
        {
            txtMaPB.Clear();
            txtTenPB.Clear();
        }

        private void SetControlsState(bool isView)
        {
            
            txtMaPB.Enabled = true;
            txtTenPB.Enabled = true;

            
            btnThem.Enabled = isView;
            btnThem.BackColor = isView ? Color.FromArgb(0, 123, 255) : Color.Gray;

            bool hasSelect = !string.IsNullOrEmpty(txtMaPB.Text);

            btnSua.Enabled = isView && hasSelect;
            btnSua.BackColor = (isView && hasSelect) ? Color.FromArgb(255, 193, 7) : Color.Gray;

            btnXoa.Enabled = isView && hasSelect;
            btnXoa.BackColor = (isView && hasSelect) ? Color.FromArgb(220, 53, 69) : Color.Gray;

            
            btnLuu.Enabled = !isView;
            btnLuu.BackColor = !isView ? Color.FromArgb(40, 167, 69) : Color.Gray;

            btnHuy.Enabled = !isView;
            btnHuy.BackColor = !isView ? Color.Orange : Color.Gray;

            btnSearch.Enabled = true; 
            dgvPhongBan.Enabled = isView;
        }

       

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputControls();
            txtTenPB.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPB.Text)) return;
            isAdding = false;
            SetControlsState(false);
            txtMaPB.Enabled = false; 
            txtTenPB.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPB.Text)) return;

           
            if (CheckPhongBanHasNhanVien(txtMaPB.Text))
            {
                MessageBox.Show("Phòng ban này đang có nhân viên, không thể xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa phòng ban này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "DELETE FROM PhongBan WHERE MaPhongBan = @ma";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaPB.Text));
                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Đã xóa!");
                            LoadDanhSachPhongBan();
                            ClearInputControls();
                            SetControlsState(true);
                        }
                        catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                    }
                }
            }
        }

        
        private bool CheckPhongBanHasNhanVien(string maPB)
        {
            string query = "SELECT COUNT(*) FROM NhanVien WHERE MaPhongBan = @ma";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", int.Parse(maPB));
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPB.Text)) { MessageBox.Show("Nhập tên phòng ban!"); txtTenPB.Focus(); return; }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "";
                if (isAdding)
                {
                    query = "INSERT INTO PhongBan (TenPhongBan) VALUES (@ten)";
                }
                else
                {
                    query = "UPDATE PhongBan SET TenPhongBan=@ten WHERE MaPhongBan=@ma";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", txtTenPB.Text.Trim());

                    if (!isAdding) cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaPB.Text));

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show(isAdding ? "Thêm thành công!" : "Cập nhật thành công!");
                        LoadDanhSachPhongBan();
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
            string timMa = txtMaPB.Text.Trim();
            string timTen = txtTenPB.Text.Trim();

            if (string.IsNullOrEmpty(timMa) && string.IsNullOrEmpty(timTen))
            {
                LoadDanhSachPhongBan();
                return;
            }

            string query = "SELECT MaPhongBan, TenPhongBan FROM PhongBan WHERE 1=1";
            List<SqlParameter> parameters = new List<SqlParameter>();

            
            if (!string.IsNullOrEmpty(timMa))
            {
                if (int.TryParse(timMa, out int maPB))
                {
                    query += " AND MaPhongBan = @ma";
                    parameters.Add(new SqlParameter("@ma", maPB));
                }
            }

            
            if (!string.IsNullOrEmpty(timTen))
            {
                query += " AND TenPhongBan LIKE @ten";
                parameters.Add(new SqlParameter("@ten", "%" + timTen + "%"));
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    try
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPhongBan.DataSource = dt;
                        if (dt.Rows.Count == 0) MessageBox.Show("Không tìm thấy!");
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi tìm: " + ex.Message); }
                }
            }
        }

        private void dgvPhongBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !btnThem.Enabled) return;
            try
            {
                DataGridViewRow row = dgvPhongBan.Rows[e.RowIndex];
                txtMaPB.Text = row.Cells["MaPhongBan"].Value?.ToString();
                txtTenPB.Text = row.Cells["TenPhongBan"].Value?.ToString();
                SetControlsState(true);
            }
            catch { }
        }

        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void ApplyModernStyle()
        {
           
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

           
            foreach (Control c in this.Controls)
            {
              
                if (c is TextBox) c.BackColor = Color.White;
            }

            StyleButton(btnThem, Color.FromArgb(0, 123, 255));
            StyleButton(btnSua, Color.FromArgb(255, 193, 7));
            StyleButton(btnXoa, Color.FromArgb(220, 53, 69));
            StyleButton(btnLuu, Color.FromArgb(40, 167, 69));
            StyleButton(btnHuy, Color.FromArgb(108, 117, 125));
    
     
          

            
            dgvPhongBan.BackgroundColor = Color.Aqua;
            dgvPhongBan.BorderStyle = BorderStyle.None;
            dgvPhongBan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvPhongBan.EnableHeadersVisualStyles = false;
            dgvPhongBan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvPhongBan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhongBan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPhongBan.ColumnHeadersHeight = 40;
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

       
        private void dgvPhongBan_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvPhongBan_CellClick(sender, e); }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
          
            XuatExcel.Export(dgvPhongBan, "PhongBan", "DANH SÁCH PHÒNG BAN");
        }
    }
}