using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLNHANSU
{
    public partial class frmDoiMatKhau : Form
    {
        private Label lblTitle;
        private Label lblMatKhauCu;
        private Label lblMatKhauMoi;
        private Label lblXacNhan;
        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhanMatKhauMoi;
        private Button btnDoiMatKhau;

        public frmDoiMatKhau()
        {
            InitializeComponents();
        }

        public static class DBHelper
        {
            public static string strConnection = "Data Source=.;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
        }

        private void InitializeComponents()
        {
            this.Text = "Đổi Mật Khẩu";
            this.Size = new Size(500, 360); // Form to hơn
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            lblTitle = new Label()
            {
                Text = "ĐỔI MẬT KHẨU",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                AutoSize = true,
                Location = new Point(160, 20)
            };

            int labelX = 40;
            int textboxX = 250; // Lùi xa hơn để tránh bị đè
            int topStart = 80;
            int spacing = 50;

            lblMatKhauCu = new Label() { Text = "Mật khẩu cũ:", Location = new Point(labelX, topStart), AutoSize = true };
            txtMatKhauCu = new TextBox() { Location = new Point(textboxX, topStart - 3), Width = 180, UseSystemPasswordChar = true };

            lblMatKhauMoi = new Label() { Text = "Mật khẩu mới:", Location = new Point(labelX, topStart + spacing), AutoSize = true };
            txtMatKhauMoi = new TextBox() { Location = new Point(textboxX, topStart + spacing - 3), Width = 180, UseSystemPasswordChar = true };

            lblXacNhan = new Label() { Text = "Xác nhận mật khẩu mới:", Location = new Point(labelX, topStart + spacing * 2), AutoSize = true };
            txtXacNhanMatKhauMoi = new TextBox() { Location = new Point(textboxX, topStart + spacing * 2 - 3), Width = 180, UseSystemPasswordChar = true };

            btnDoiMatKhau = new Button()
            {
                Text = "Đổi mật khẩu",
                Location = new Point(170, topStart + spacing * 3 + 5),
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnDoiMatKhau.FlatAppearance.BorderSize = 0;
            btnDoiMatKhau.Click += BtnDoiMatKhau_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblMatKhauCu);
            this.Controls.Add(txtMatKhauCu);
            this.Controls.Add(lblMatKhauMoi);
            this.Controls.Add(txtMatKhauMoi);
            this.Controls.Add(lblXacNhan);
            this.Controls.Add(txtXacNhanMatKhauMoi);
            this.Controls.Add(btnDoiMatKhau);
        }


        private void BtnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string matKhauCu = txtMatKhauCu.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMatKhauMoi = txtXacNhanMatKhauMoi.Text.Trim();

            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhauMoi != xacNhanMatKhauMoi)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBHelper.strConnection))
            {
                try
                {
                    conn.Open();

                    string sqlCheck = "SELECT COUNT(*) FROM tb_NguoiDung WHERE USERNAME = @username AND PASSWORD = @password";
                    SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@username", Program.userName);
                    cmdCheck.Parameters.AddWithValue("@password", matKhauCu);

                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Mật khẩu cũ không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string sqlUpdate = "UPDATE tb_NguoiDung SET PASSWORD = @newPassword WHERE USERNAME = @username";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@newPassword", matKhauMoi);
                    cmdUpdate.Parameters.AddWithValue("@username", Program.userName);

                    cmdUpdate.ExecuteNonQuery();

                    MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
