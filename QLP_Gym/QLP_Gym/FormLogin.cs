using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLP_Gym
{
    public partial class FormLogin : Form
    {
        // kết nối đến cơ sở dữ liệu SQL Server chuỗi
        private readonly string connectionString = @"Data Source=DESKTOP-USTA6DK\SQLEXPRESS02;Initial Catalog=QL_PhongGym;Integrated Security=True";

        public FormLogin()
        {
            // load giao diện
            InitializeComponent();
            this.AcceptButton = btnDangNhap;
        }

        // xử lý sự kiện khi nhấn nút đăng nhập
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // kiểm tra tên đăng nhập và mật khẩu có trống không
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                // Thong báo lỗi nếu tên đăng nhập trống
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }
            // Kiem tra mật khẩu có trống không
            if (string.IsNullOrWhiteSpace(txtPwd.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPwd.Focus();
                return;
            }
            // Thực hiện kết nối và kiểm tra thông tin đăng nhập
            try
            {
                // Tạo kết nối đến cơ sở dữ liệu
                using (var conn = new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    conn.Open();
                    var cmd = new SqlCommand("SELECT COUNT(*) FROM UserAdmin WHERE TenTk = @TenTk AND MatKhau = @MatKhau", conn);
                    // Thêm tham số để tránh SQL Injection
                    cmd.Parameters.AddWithValue("@TenTk", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtPwd.Text);
                    // Thực thi câu lệnh và lấy kết quả
                    int count = (int)cmd.ExecuteScalar();
                    // Kiểm tra kết quả
                    if (count > 0)
                    {
                        // Đăng nhập thành công
                        MessageBox.Show("Đăng nhập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        FrormHome mainForm = new FrormHome();
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPwd.Clear();
                        txtName.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Xử lý sự kiện khi nhấn phím Enter trong ô mật khẩu 
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
                e.Handled = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
