using DevExpress.Internal.WinApi.Windows.UI.Notifications;
using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Security.Cryptography;
using System.Text;


namespace QLNHANSU
{
    public partial class Login : XtraForm
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private PanelControl panelLeft;
        private PanelControl panelRight;
        private LinkLabel linkForgotPassword;
        private PictureBox picEye;
        private bool isPasswordVisible = false;

        public Login()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.AutoScroll = false;
            Login_Load(null, null);
            InitializeEyeIcon();
            txtPassword.PasswordChar = '*';
        }

        private void InitializeEyeIcon()
        {
            picEye = new PictureBox();
            picEye.Size = new Size(24, 24);
            picEye.Location = new Point(txtPassword.Right - picEye.Width - 10, txtPassword.Top + (txtPassword.Height - picEye.Height) / 2);
            picEye.SizeMode = PictureBoxSizeMode.StretchImage;
            picEye.Cursor = Cursors.Hand;

            try
            {
                picEye.Image = Image.FromFile(Application.StartupPath + @"\pictures\eye_close.png");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu tượng mắt: " + ex.Message, "Lỗi tải ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            picEye.Click += PicEye_Click;

            panelRight.Controls.Add(picEye);
            picEye.BringToFront();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            Width = 1000;
            Height = 600;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            panelRight = new PanelControl
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            Controls.Add(panelRight);

            panelLeft = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 500,
                BackColor = Color.FromArgb(0, 51, 102),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            Controls.Add(panelLeft);

            Label leftPanelTitle = new Label
            {
                Text = "QUẢN LÝ NHÂN SỰ",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point((panelLeft.Width - TextRenderer.MeasureText("QUẢN LÝ NHÂN SỰ", new Font("Segoe UI", 20, FontStyle.Bold)).Width) / 2, 100)
            };
            panelLeft.Controls.Add(leftPanelTitle);

            string[] names = { "ĐỖ THẾ THÀNH ĐẠT"};
            int startY = 200;
            int yOffset = 35;

            for (int i = 0; i < names.Length; i++)
            {
                Label nameLabel = new Label
                {
                    Text = names[i],
                    Font = new Font("Segoe UI", 16, FontStyle.Regular),
                    ForeColor = Color.White,
                    AutoSize = true,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point((panelLeft.Width - TextRenderer.MeasureText(names[i], new Font("Segoe UI", 16, FontStyle.Regular)).Width) / 2, startY + (i * yOffset))
                };
                panelLeft.Controls.Add(nameLabel);
            }


            int x = 100;
            int width = 300;
            int yCurr = 60;

            panelRight.Controls.Add(new Label
            {
                Text = "Sign in",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(x, yCurr)
            });

            yCurr += 60;
            panelRight.Controls.Add(new Label
            {
                Text = "or create an account",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(x, yCurr)
            });

            yCurr += 50;
            txtEmail = new TextBox
            {
                Text = "Email",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 12),
                Width = width,
                Height = 38,
                Location = new Point(x, yCurr),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            txtEmail.GotFocus += (s, _) => { if (txtEmail.Text == "Email") { txtEmail.Text = ""; txtEmail.ForeColor = Color.Black; } };
            txtEmail.LostFocus += (s, _) => { if (string.IsNullOrWhiteSpace(txtEmail.Text)) { txtEmail.Text = "Email"; txtEmail.ForeColor = Color.Gray; } };
            panelRight.Controls.Add(txtEmail);

            yCurr += 60;
            txtPassword = new TextBox
            {
                Text = "Password",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 12),
                Width = width,
                Height = 38,
                Location = new Point(x, yCurr),
                UseSystemPasswordChar = false,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };

            txtPassword.GotFocus += (s, _) =>
            {
                if (txtPassword.Text == "Password")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.UseSystemPasswordChar = true;
                }
            };
            txtPassword.LostFocus += (s, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.Text = "Password";
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.UseSystemPasswordChar = false;
                }
            };
            panelRight.Controls.Add(txtPassword);

            yCurr += 70;
            Button btnLogin = new Button
            {
                Text = "Sign in",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = width,
                Height = 45,
                Location = new Point(x, yCurr)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            panelRight.Controls.Add(btnLogin);

            yCurr += 60;
            panelRight.Controls.Add(new Label { BackColor = Color.LightGray, Height = 1, Width = 120, Location = new Point(x, yCurr + 10) });
            panelRight.Controls.Add(new Label { Text = "or", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, AutoSize = true, Location = new Point(x + 140, yCurr) });
            panelRight.Controls.Add(new Label { BackColor = Color.LightGray, Height = 1, Width = 120, Location = new Point(x + 170, yCurr + 10) });

            yCurr += 50;
            linkForgotPassword = new LinkLabel
            {
                Text = "Forgot your password?",
                Font = new Font("Segoe UI", 11),
                LinkColor = Color.FromArgb(0, 122, 204),
                AutoSize = true,
                Location = new Point(x, yCurr)
            };
            linkForgotPassword.LinkClicked += linkForgotPassword_LinkClicked;
            panelRight.Controls.Add(linkForgotPassword);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "admin" && password == "111")
            {

                Program.userName = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmForgotPassword forgotForm = new frmForgotPassword();
            forgotForm.ShowDialog();
        }
        private string HashSHA256(string text)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        private void PicEye_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
                txtPassword.UseSystemPasswordChar = true;
                try
                {
                    picEye.Image = Image.FromFile(Application.StartupPath + @"\pictures\eye_close.png");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải biểu tượng eye_close: " + ex.Message, "Lỗi tải ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                isPasswordVisible = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false;
                try
                {
                    picEye.Image = Image.FromFile(Application.StartupPath + @"\pictures\eye_open.png");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải biểu tượng eye_open: " + ex.Message, "Lỗi tải ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                isPasswordVisible = true;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1038, 631);
            this.Name = "Login";
            this.Load += new System.EventHandler(this.Login_Load_1);
            this.ResumeLayout(false);
        }

        private void Login_Load_1(object sender, EventArgs e)
        {
        }
    }


}
