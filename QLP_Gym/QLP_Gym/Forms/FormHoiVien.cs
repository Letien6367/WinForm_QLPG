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

namespace QLP_Gym.Forms
{
    public partial class FormHoiVien : Form
    {
        private readonly string connectionString = @"Data Source=DESKTOP-USTA6DK\SQLEXPRESS02;Initial Catalog=QL_PhongGym;Integrated Security=True;";
        private int currentMaHV = -1;

        public FormHoiVien()
        {
            InitializeComponent();
            this.Load += FormHoiVien_Load;
        }

        private void FormHoiVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaHV, TenHV, NgaySinh FROM HoiVien ORDER BY MaHV", conn);
                var dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu hội viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemHV_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(txtTenHV.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên hội viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("INSERT INTO HoiVien (TenHV, NgaySinh) VALUES ( @TenHV, @NgaySinh)", conn);
                cmd.Parameters.AddWithValue("@TenHV", txtTenHV.Text.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", dateHV.Value.Date);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm hội viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnKhoiTao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hội viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoiTao_Click(object sender, EventArgs e)
        {
            txtMaHV.Text = "";
            txtMaHV.ReadOnly = true;
            btnThemHV.Enabled = true;
            txtTenHV.Text = "";
            dateHV.Value = DateTime.Now;
            currentMaHV = -1;
        }

        private void btnSuaHV_Click(object sender, EventArgs e)
        {
            if (currentMaHV == -1)
            {
                MessageBox.Show("Vui lòng chọn hội viên cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenHV.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên hội viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("UPDATE HoiVien SET TenHV = @TenHV, NgaySinh = @NgaySinh WHERE MaHV = @MaHV", conn);
                cmd.Parameters.AddWithValue("@MaHV", currentMaHV);
                cmd.Parameters.AddWithValue("@TenHV", txtTenHV.Text.Trim());
                cmd.Parameters.AddWithValue("@NgaySinh", dateHV.Value.Date);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                    MessageBox.Show("Cập nhật hội viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không tìm thấy hội viên để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                btnKhoiTao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hội viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaHV_Click(object sender, EventArgs e)
        {
            if (currentMaHV == -1)
            {
                MessageBox.Show("Vui lòng chọn hội viên cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa hội viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("DELETE FROM HoiVien WHERE MaHV = @MaHV", conn);
                cmd.Parameters.AddWithValue("@MaHV", currentMaHV);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Xóa hội viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnKhoiTao_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hội viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hội viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dataGridView1.Rows[e.RowIndex];
                
                if (int.TryParse(row.Cells["MaHV"].Value?.ToString(), out int maHV))
                    currentMaHV = maHV;
                else
                    currentMaHV = -1;

                txtMaHV.Text = currentMaHV.ToString();
                txtMaHV.ReadOnly = true;
                btnThemHV.Enabled = false;
                txtTenHV.Text = row.Cells["TenHV"].Value?.ToString() ?? "";
                
                if (DateTime.TryParse(row.Cells["NgaySinh"].Value?.ToString(), out DateTime ngaySinh))
                    dateHV.Value = ngaySinh;
                else
                    dateHV.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormHoiVien_Load_1(object sender, EventArgs e)
        {

        }
    }
}
