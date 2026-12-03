using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btll
{
    public partial class Formmain : Form
    {
        public bool isExit = true;
        public event EventHandler Logout;

        private string UserRole { get; set; } 
        private int EmployeeID { get; set; } 

       
        public Formmain()
        {
            InitializeComponent();
        }

        
        public Formmain(string quyen, int maNV)
        {
            InitializeComponent();
            this.Text = "Quản lý công việc cho công ty"; 
            this.UserRole = quyen;
            this.EmployeeID = maNV;

          
            PhanQuyenChucNang();
        }

        private void Formmain_Load(object sender, EventArgs e)
        {
           
        }

       
        private void PhanQuyenChucNang()
        {
            
            if (string.Equals(this.UserRole, "NhanVien", StringComparison.OrdinalIgnoreCase))
            {
                
                btnQuanLyNhanVien.Visible = false; 
                btnQuanLyTaiKhoan.Visible = false; 
                btnPhanCong.Visible = false;       
            }
           
        }

        
        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

       

        private void btnQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormUsercs>();
        }

        private void btnQuanLyNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormNhanVien>();
        }

        private void btnDuAn_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormDuAn>();
        }

        private void btnCongViec_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormCongViec>();
        }

        private void btnPhanCong_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormPhanCong>();
        }

      
        private void OpenChildForm<T>() where T : Form, new()
        {
            T form = Application.OpenForms.OfType<T>().FirstOrDefault();

            if (form == null)
            {
                form = new T();
                form.FormClosed += ChildForm_FormClosed;
                form.Show();
                this.Hide();
            }
            else
            {
                form.BringToFront();
            }
        }

       

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
          
            Logout?.Invoke(this, new EventArgs());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Formmain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isExit)
            {
                if (MessageBox.Show("Bạn muốn thoát hệ thống", "Cảnh báo", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    e.Cancel = true;
            }
        }

        private void Formmain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (isExit)
                Application.Exit();
        }

      
        private void label1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

      
        private void FUser_FormClosed(object sender, FormClosedEventArgs e) { this.Show(); }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormPhongBan>();
        }
    }
}