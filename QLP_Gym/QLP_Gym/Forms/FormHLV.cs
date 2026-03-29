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
    public partial class FormHLV : Form
    {
        private readonly string connectionString = @"Data Source=DESKTOP-USTA6DK\SQLEXPRESS02;Initial Catalog=QL_PhongGym;Integrated Security=True;";
        private int currentMaHLV = -1;

        public FormHLV()
        {
            InitializeComponent();
            this.Load += FormHLV_Load;
        }

        private void FormHLV_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaHLV, TenHLV FROM HLV ORDER BY MaHLV", conn);
                var dt = new DataTable();
                da.Fill(dt);
                dataHLV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu HLV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Thêm 
        private void button1_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(txtTenHLV.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên HLV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("INSERT INTO HLV ( TenHLV) VALUES ( @TenHLV)", conn);
                cmd.Parameters.AddWithValue("@TenHLV", txtTenHLV.Text.Trim());
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm HLV thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnKhoiTao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm HLV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoiTao_Click(object sender, EventArgs e)
        {
            txtMaHLV.Text = "";
            txtMaHLV.ReadOnly = true;
            btnThemHV_Click.Enabled = true;
            txtTenHLV.Text = "";
            currentMaHLV = -1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentMaHLV == -1)
            {
                MessageBox.Show("Vui lòng chọn HLV cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenHLV.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên HLV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("UPDATE HLV SET TenHLV = @TenHLV WHERE MaHLV = @MaHLV", conn);
                cmd.Parameters.AddWithValue("@MaHLV", currentMaHLV);
                cmd.Parameters.AddWithValue("@TenHLV", txtTenHLV.Text.Trim());
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                    MessageBox.Show("Cập nhật HLV thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không tìm thấy HLV để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                btnKhoiTao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật HLV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentMaHLV == -1)
            {
                MessageBox.Show("Vui lòng chọn HLV cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa HLV này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("DELETE FROM HLV WHERE MaHLV = @MaHLV", conn);
                cmd.Parameters.AddWithValue("@MaHLV", currentMaHLV);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Xóa HLV thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnKhoiTao_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy HLV để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa HLV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataHLV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dataHLV.Rows[e.RowIndex];
                
                if (int.TryParse(row.Cells["MaHLV"].Value?.ToString(), out int maHLV))
                    currentMaHLV = maHLV;
                else
                    currentMaHLV = -1;

                txtMaHLV.Text = currentMaHLV.ToString();
                txtMaHLV.ReadOnly = true;
                btnThemHV_Click.Enabled = false;
                txtTenHLV.Text = row.Cells["TenHLV"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
    }
}
