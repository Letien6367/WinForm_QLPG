using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QLP_Gym
{
    public partial class FrormHome : Form
    {
        
        private Button currenButton;
        private Random random;
        private int teampIndex;
        private Form activeForm;
        public FrormHome()
        {
            InitializeComponent();
            random = new Random();
        }

        private Color SelectThemeColor()
        {
            // Nếu bị trùng màu thì chọn lại màu khác
            int index = random.Next(ThemeColor.ColorList.Count);
            while (teampIndex == index)
            {
                index = random.Next(ThemeColor.ColorList.Count);
            }
            // Lưu lại màu đã chọn đe tránh trùng lặp
            teampIndex = index;
            // Lấy màu từ danh sách màu
            string color = ThemeColor.ColorList[index];
            // Trả về màu đã chuyển đổi
            return ColorTranslator.FromHtml(color);
        }
        // Kích hoạt nút bấm
        private void ActivateButton(object btnSender)
        {
            // Kiểm tra nút bấm có null hay không
            if (btnSender != null)
            {
                // Kiểm tra nút bấm có phải là nút hiện tại không
                if (currenButton != (Button)btnSender)
                {
                    // Ẩn nút bấm hiện tại
                    DisableButton();
                    // Chọn màu chủ đề
                    Color color = SelectThemeColor();
                    // Gán màu cho nút bấm hiện tại
                    currenButton = (Button)btnSender;
                    currenButton.BackColor = color;
                    currenButton.ForeColor = Color.White;
                    currenButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    panelTitleBar.BackColor = color;
                    // Màu nền của form
                    panelLogo.BackColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                }
            }
        }
        // Vô hiệu hóa nút bấm
        private void DisableButton()
        {
            // Duyệt qua tất cả các nút bấm trong panelMenu
            foreach (Control previousBtn in panelMenu.Controls)
            {
                // Kiểm tra nếu control là nút bấm
                if (previousBtn.GetType() == typeof(Button))
                {
                    // Đặt lại màu nền, màu chữ và font chữ cho nút bấm
                    previousBtn.BackColor = Color.FromArgb(51, 51, 76);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }
        // Mở form con trong panelDesktopPane
        private void OpenChildForm(Form childForm, object btnSender)
        {
            // Đóng form con hiện tại nếu có
            if (activeForm != null)
            {
                activeForm.Close();
            }
            // Kích hoạt nút bấm
            ActivateButton(btnSender);
            // Thiết lập form con
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panelDesktopPane.Controls.Add(childForm);
            this.panelDesktopPane.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lbTitle.Text = childForm.Text;
        }
        private void btnHoivien_Click(object sender, EventArgs e)
        {
            // Mở form HoiVien khi nút btnHoivien được bấm
            OpenChildForm(new Forms.FormHoiVien(), sender);
        }

        private void btnGoitap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FormGoiTap(), sender);
        }

        private void btnHlv_Click(object sender, EventArgs e)
        {
           
            OpenChildForm(new Forms.FormHLV(), sender);
        }

        private void btnLichtap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FromLichtap(), sender);
        }

        private void btnDK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FormDangkyGT(), sender);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát ra không?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
    
}
