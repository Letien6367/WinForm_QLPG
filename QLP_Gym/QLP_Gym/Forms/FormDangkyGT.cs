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
    public partial class FormDangkyGT : Form
    {
        private readonly string connectionString = @"Data Source=DESKTOP-USTA6DK\SQLEXPRESS02;Initial Catalog=QL_PhongGym;Integrated Security=True";
        public FormDangkyGT()
        {
            InitializeComponent();
            this.Load += FormDangkyGT_Load;
        }
        private void FormDangkyGT_Load(object sender, EventArgs e)
        {
            LoadComboBoxHV();
            LoadComboBoxGT();
            LoadData();
        }

        private void LoadComboBoxHV()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaHV, TenHV FROM HoiVien", conn);
                var dt = new DataTable();
                da.Fill(dt);
                comboBoxHV.DisplayMember = "TenHV";
                comboBoxHV.ValueMember = "MaHV";
                comboBoxHV.DataSource = dt;
                comboBoxHV.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách học viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadComboBoxGT()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaGT, TenGT FROM GoiTap", conn);
                var dt = new DataTable();
                da.Fill(dt);
                comboBoxGT.DisplayMember = "TenGT";
                comboBoxGT.ValueMember = "MaGT";
                comboBoxGT.DataSource = dt;
                comboBoxGT.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách gói tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadData()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter(
                    @"SELECT dk.MaDK, hv.TenHV, gt.TenGT, dk.NgayDK, dk.MaHV, dk.MaGT
                      FROM DangKy dk
                      LEFT JOIN HoiVien hv ON dk.MaHV = hv.MaHV
                      LEFT JOIN GoiTap gt ON dk.MaGT = gt.MaGT
                      ORDER BY dk.MaDK", conn);
                var dt = new DataTable();
                da.Fill(dt);
                dataDKGT.DataSource = dt;
                // Ẩn các cột ID
                if (dataDKGT.Columns.Contains("MaHV"))
                    dataDKGT.Columns["MaHV"].Visible = false;
                if (dataDKGT.Columns.Contains("MaGT"))
                    dataDKGT.Columns["MaGT"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (comboBoxHV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn học viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("INSERT INTO DangKy (MaHV, MaGT, NgayDK) VALUES (@MaHV, @MaGT, @NgayDK)", conn);
                cmd.Parameters.AddWithValue("@MaHV", comboBoxHV.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@MaGT", comboBoxGT.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayDK", dateDangKy.Value.Date);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm đăng ký thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnKhoitao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoitao_Click(object sender, EventArgs e)
        {
            txtMaDK.Text = "";
            txtMaDK.ReadOnly = true;  // Cho phép nhập MaDK khi thêm
            comboBoxHV.SelectedIndex = -1;
            comboBoxGT.SelectedIndex = -1;
            btnThem.Enabled = true; // Kích hoạt nút Thêm
            dateDangKy.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            if (comboBoxHV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn học viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("UPDATE DangKy SET MaHV = @MaHV, MaGT = @MaGT, NgayDK = @NgayDK WHERE MaDK = @MaDK", conn);
                cmd.Parameters.AddWithValue("@MaDK", txtMaDK.Text.Trim());
                cmd.Parameters.AddWithValue("@MaHV", comboBoxHV.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@MaGT", comboBoxGT.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayDK", dateDangKy.Value.Date);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                    MessageBox.Show("Cập nhật đăng ký thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không tìm thấy đăng ký để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                btnKhoitao_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDK.Text))
            {
                MessageBox.Show("Vui lòng chọn Mã đăng ký cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa đăng ký này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("DELETE FROM DangKy WHERE MaDK = @MaDK", conn);
                cmd.Parameters.AddWithValue("@MaDK", txtMaDK.Text.Trim());
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Xóa đăng ký thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaDK.Text = "";
                    comboBoxHV.SelectedIndex = -1;
                    dateDangKy.Value = DateTime.Now;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy đăng ký để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dataDKGT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dataDKGT.Rows[e.RowIndex];
                txtMaDK.Text = row.Cells["MaDK"].Value?.ToString() ?? "";
                txtMaDK.ReadOnly = true;  // Không cho phép sửa MaDK
                btnThem.Enabled = false; // Vô hiệu hóa nút Thêm khi đang chọn dòng để sửa/xóa

                // Lấy MaHV từ cột ẩn để set SelectedValue
                var maHVVal = row.Cells["MaHV"].Value;
                if (maHVVal != null && maHVVal != DBNull.Value)
                {
                    try
                    {
                        comboBoxHV.SelectedValue = maHVVal.ToString();
                    }
                    catch
                    {
                        comboBoxHV.SelectedIndex = -1;
                    }
                }
                else
                {
                    comboBoxHV.SelectedIndex = -1;
                }
                
                // Lấy MaGT từ cột ẩn để set SelectedValue
                var maGTVal = row.Cells["MaGT"].Value;
                if (maGTVal != null && maGTVal != DBNull.Value)
                {
                    try
                    {
                        comboBoxGT.SelectedValue = maGTVal.ToString();
                    }
                    catch
                    {
                        comboBoxGT.SelectedIndex = -1;
                    }
                }
                else
                {
                    comboBoxGT.SelectedIndex = -1;
                }
                
                // Lấy NgayDK
                if (DateTime.TryParse(row.Cells["NgayDK"].Value?.ToString(), out DateTime ngay))
                    dateDangKy.Value = ngay;
                else
                    dateDangKy.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
