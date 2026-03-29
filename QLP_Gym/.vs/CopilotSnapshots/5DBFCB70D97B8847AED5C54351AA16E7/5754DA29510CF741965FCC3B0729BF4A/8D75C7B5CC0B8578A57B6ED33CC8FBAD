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
    public partial class FromLichtap : Form
    {
        private readonly string connectionString = @"Data Source=DESKTOP-USTA6DK\SQLEXPRESS02;Initial Catalog=QL_PhongGym;Integrated Security=True;";
        private int currentMaLich = -1;

        public FromLichtap()
        {
            InitializeComponent();
            this.Load += FromLichtap_Load;
        }

        private void FromLichtap_Load(object sender, EventArgs e)
        {
            LoadListBoxHV();
            LoadListBoxHLV();
            LoadData();
        }

        private void LoadListBoxHV()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaHV, TenHV FROM HoiVien", conn);
                var dt = new DataTable();
                da.Fill(dt);
                comboBoxMaHV.DisplayMember = "TenHV";
                comboBoxMaHV.ValueMember = "MaHV";
                comboBoxMaHV.DataSource = dt;
                comboBoxMaHV.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách hội viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadListBoxHLV()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT MaHLV, TenHLV FROM HLV", conn);
                var dt = new DataTable();
                da.Fill(dt);
                comboBoxMaHLV.DisplayMember = "TenHLV";
                comboBoxMaHLV.ValueMember = "MaHLV";
                comboBoxMaHLV.DataSource = dt;
                comboBoxMaHLV.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách HLV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter(
                    @"SELECT lt.MaLich, hv.TenHV, hlv.TenHLV, lt.NgayTap, lt.MaHV, lt.MaHLV
                      FROM LichTap lt
                      LEFT JOIN HoiVien hv ON lt.MaHV = hv.MaHV
                      LEFT JOIN HLV hlv ON lt.MaHLV = hlv.MaHLV
                      ORDER BY lt.MaLich", conn);
                var dt = new DataTable();
                da.Fill(dt);
                dataLichTap.DataSource = dt;
                // Ẩn các cột ID
                if (dataLichTap.Columns.Contains("MaHV"))
                    dataLichTap.Columns["MaHV"].Visible = false;
                if (dataLichTap.Columns.Contains("MaHLV"))
                    dataLichTap.Columns["MaHLV"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu lịch tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (comboBoxMaHV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn hội viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxMaHLV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn HLV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("INSERT INTO LichTap ( MaHV, MaHLV, NgayTap) VALUES ( @MaHV, @MaHLV, @NgayTap)", conn);             
                cmd.Parameters.AddWithValue("@MaHV", comboBoxMaHV.SelectedValue);
                cmd.Parameters.AddWithValue("@MaHLV", comboBoxMaHLV.SelectedValue);
                cmd.Parameters.AddWithValue("@NgayTap", dateLichtap.Value.Date);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm lịch tập thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                button4_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm lịch tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtMalich.Text = "";
            txtMalich.ReadOnly = true;
            btnThem.Enabled = true;
            comboBoxMaHV.SelectedIndex = -1;
            comboBoxMaHLV.SelectedIndex = -1;
            dateLichtap.Value = DateTime.Now;
            currentMaLich = -1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentMaLich == -1)
            {
                MessageBox.Show("Vui lòng chọn lịch tập cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxMaHV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn hội viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxMaHLV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn HLV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("UPDATE LichTap SET MaHV = @MaHV, MaHLV = @MaHLV, NgayTap = @NgayTap WHERE MaLich = @MaLich", conn);
                cmd.Parameters.AddWithValue("@MaLich", currentMaLich);
                cmd.Parameters.AddWithValue("@MaHV", comboBoxMaHV.SelectedValue);
                cmd.Parameters.AddWithValue("@MaHLV", comboBoxMaHLV.SelectedValue);
                cmd.Parameters.AddWithValue("@NgayTap", dateLichtap.Value.Date);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                    MessageBox.Show("Cập nhật lịch tập thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không tìm thấy lịch tập để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                button4_Click(null, null);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật lịch tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentMaLich == -1)
            {
                MessageBox.Show("Vui lòng chọn lịch tập cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa lịch tập này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var conn = new SqlConnection(connectionString);
                var cmd = new SqlCommand("DELETE FROM LichTap WHERE MaLich = @MaLich", conn);
                cmd.Parameters.AddWithValue("@MaLich", currentMaLich);
                conn.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Xóa lịch tập thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    button4_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy lịch tập để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa lịch tập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataLichTap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var row = dataLichTap.Rows[e.RowIndex];
                
                if (int.TryParse(row.Cells["MaLich"].Value?.ToString(), out int maLich))
                    currentMaLich = maLich;
                else
                    currentMaLich = -1;

                txtMalich.Text = currentMaLich.ToString();
                txtMalich.ReadOnly = true;
                btnThem.Enabled = false;
                var maHVVal = row.Cells["MaHV"].Value;
                if (maHVVal != null && maHVVal != DBNull.Value)
                {
                    try
                    {
                        comboBoxMaHV.SelectedValue = maHVVal;
                    }
                    catch
                    {
                        comboBoxMaHV.SelectedIndex = -1;
                    }
                }
                else
                {
                    comboBoxMaHV.SelectedIndex = -1;
                }

                var maHLVVal = row.Cells["MaHLV"].Value;
                if (maHLVVal != null && maHLVVal != DBNull.Value)
                {
                    try
                    {
                        comboBoxMaHLV.SelectedValue = maHLVVal;
                    }
                    catch
                    {
                        comboBoxMaHLV.SelectedIndex = -1;
                    }
                }
                else
                {
                    comboBoxMaHLV.SelectedIndex = -1;
                }

                if (DateTime.TryParse(row.Cells["NgayTap"].Value?.ToString(), out DateTime ngayTap))
                    dateLichtap.Value = ngayTap;
                else
                    dateLichtap.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
