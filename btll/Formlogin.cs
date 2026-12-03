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
    public partial class Formlogin : System.Windows.Forms.Form
    {

        private string connectionString = "Data Source=DESKTOP-TK62Q0P;Initial Catalog=QL_TienDoCongViec;Integrated Security=True;";

        public Formlogin()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
             
                txbpass.UseSystemPasswordChar = false;
            }
            else
            {
           
                txbpass.UseSystemPasswordChar = true;
            }
        }

        private void Formlogin_Load(object sender, EventArgs e)
        {
        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txbname.Text.Trim();
            string matKhau = txbpass.Text;

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT Quyen, MaNV FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user", tenDangNhap);
                    command.Parameters.AddWithValue("@pass", matKhau);

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.Read())
                        {
                            string quyen = reader["Quyen"].ToString();
                            int maNV = Convert.ToInt32(reader["MaNV"]);

                            MessageBox.Show($"Đăng nhập thành công! Quyền: {quyen}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Formmain f = new Formmain(quyen, maNV);
                            f.Show();
                            this.Hide();
                            f.Logout += F_Logout;
                        }
                        else
                        {
                            MessageBox.Show("Tên tài khoản hoặc mật khẩu không đúng.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi kết nối hoặc truy vấn CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void F_Logout(object sender, EventArgs e)
        {
            (sender as Formmain).isExit = false;
            (sender as Formmain).Close();
            this.Show();
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Formlogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void txbname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txbpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}