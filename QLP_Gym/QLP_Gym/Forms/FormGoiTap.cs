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
    public partial class FormGoiTap : Form
    {
        private readonly string connectionString = @"Data Source=DESKTOP-USTA6DK\SQLEXPRESS02;Initial Catalog=QL_PhongGym;Integrated Security=True;";
        public FormGoiTap()
        {
            InitializeComponent();
            this.Load += FormGoiTap_Load;
        }

        private void FormGoiTap_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaGT, TenGT, Gia, ThoiHan FROM GoiTap ORDER BY MaGT", conn);
                var dt = new DataTable();
                da.Fill(dt);
                dataGT.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu gói tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(txtTenGT.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên gói tập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtGiaGT.Text) || !decimal.TryParse(txtGiaGT.Text, out decimal gia))
            {
                MessageBox.Show("Vui lòng nhập Giá hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("INSERT INTO GoiTap (TenGT, Gia, ThoiHan) VALUES (@TenGT, @Gia, @ThoiHan)", conn);
                cmd.Parameters.AddWithValue("@TenGT", txtTenGT.Text.Trim());
                cmd.Parameters.AddWithValue("@Gia", gia);
                cmd.Parameters.AddWithValue("@ThoiHan", dateGT.Value.Date);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm gói tập thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnKhoiTao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm gói tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoiTao_Click(object sender, EventArgs e)
        {
            txtMaGT.Text = "";
            txtMaGT.ReadOnly = true;
            btnThem.Enabled = true;
            txtTenGT.Text = "";
            txtGiaGT.Text = "";
            dateGT.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtTenGT.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên gói tập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtGiaGT.Text) || !decimal.TryParse(txtGiaGT.Text, out decimal gia))
            {
                MessageBox.Show("Vui lòng nhập Giá hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("UPDATE GoiTap SET TenGT = @TenGT, Gia = @Gia, ThoiHan = @ThoiHan WHERE MaGT = @MaGT", conn);
                cmd.Parameters.AddWithValue("@MaGT", int.Parse(txtMaGT.Text.Trim()));
                cmd.Parameters.AddWithValue("@TenGT", txtTenGT.Text.Trim());
                cmd.Parameters.AddWithValue("@Gia", gia);
                cmd.Parameters.AddWithValue("@ThoiHan", dateGT.Value.Date);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                    MessageBox.Show("Cập nhật gói tập thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không tìm thấy gói tập để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                btnKhoiTao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật gói tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaGT.Text))
            {
                MessageBox.Show("Vui lòng chọn gói tập cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa gói tập này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("DELETE FROM GoiTap WHERE MaGT = @MaGT", conn);
                cmd.Parameters.AddWithValue("@MaGT", int.Parse(txtMaGT.Text.Trim()));
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Xóa gói tập thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnKhoiTao_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy gói tập để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa gói tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dataGT.Rows[e.RowIndex];
                txtMaGT.Text = row.Cells["MaGT"].Value?.ToString() ?? "";
                txtMaGT.ReadOnly = true;
                btnThem.Enabled = false;
                txtTenGT.Text = row.Cells["TenGT"].Value?.ToString() ?? "";
                txtGiaGT.Text = row.Cells["Gia"].Value?.ToString() ?? "";
                
                if (DateTime.TryParse(row.Cells["ThoiHan"].Value?.ToString(), out DateTime thoiHan))
                    dateGT.Value = thoiHan;
                else
                    dateGT.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormGoiTap_Load_1(object sender, EventArgs e)
        {

        }
    }
}
