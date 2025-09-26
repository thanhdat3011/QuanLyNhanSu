using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLNHANSU
{
    public partial class FormChiTietNhanVien : Form
    {
        public FormChiTietNhanVien(string hoTen, string gioiTinh, DateTime ngaySinh, string dienThoai, string cccd,
            string diaChi, string chucVu, string trinhDo, string phongBan, string boPhan,
            string danToc, string tonGiao, byte[] hinhAnh)
        {
            this.Text = "Chi tiết nhân viên";
            this.Size = new Size(880, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Main container
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(20),
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // ==== ẢNH NHÂN VIÊN ====
            PictureBox pictureNhanVien = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                BackColor = Color.White,
            };
            if (hinhAnh != null)
            {
                using (MemoryStream ms = new MemoryStream(hinhAnh))
                {
                    pictureNhanVien.Image = Image.FromStream(ms);
                }
            }

            GroupBox grpImage = new GroupBox
            {
                Text = "Ảnh nhân viên",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 300,
                Padding = new Padding(10),
            };
            grpImage.Controls.Add(pictureNhanVien);
            mainLayout.Controls.Add(grpImage, 0, 0);

            // ==== THÔNG TIN NHÂN VIÊN ====
            TableLayoutPanel infoLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                AutoSize = true,
                Dock = DockStyle.Top,
                Padding = new Padding(10),
                Margin = new Padding(0, 30, 0, 0) // ← xích toàn bộ xuống 30px
            };
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            // Cột trái
            AddInfo(infoLayout, "Họ tên:", hoTen, 0, 0);
            AddInfo(infoLayout, "Ngày sinh:", ngaySinh.ToString("dd/MM/yyyy"), 0, 1);   
            AddInfo(infoLayout, "CCCD:", cccd, 0, 2);
            AddInfo(infoLayout, "Chức vụ:", chucVu, 0, 3);
            AddInfo(infoLayout, "Phòng ban:", phongBan, 0, 4);
            AddInfo(infoLayout, "Dân tộc:", danToc, 0, 5);

            // Cột phải
            string gioiTinhText = gioiTinh == "1" ? "Nam" :
                        gioiTinh == "0" ? "Nữ" :
                        "Không xác định";

            AddInfo(infoLayout, "Giới tính:", gioiTinhText, 1, 0);

            AddInfo(infoLayout, "Điện thoại:", dienThoai, 1, 1);
            AddInfo(infoLayout, "Địa chỉ:", diaChi, 1, 2);
            AddInfo(infoLayout, "Trình độ:", trinhDo, 1, 3);
            AddInfo(infoLayout, "Bộ phận:", boPhan, 1, 4);
            AddInfo(infoLayout, "Tôn giáo:", tonGiao, 1, 5);

            mainLayout.Controls.Add(infoLayout, 1, 0);
            this.Controls.Add(mainLayout);
        }

        private void AddInfo(TableLayoutPanel panel, string label, string value, int col, int row)
        {
            Label lblTitle = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,


                Margin = new Padding(3)
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Margin = new Padding(3)
            };

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Dock = DockStyle.Top
            };
            flow.Controls.Add(lblTitle);
            flow.Controls.Add(lblValue);

            panel.Controls.Add(flow, col, row);
        }

        private void FormChiTietNhanVien_Load(object sender, EventArgs e)
        {

        }
    }
}
