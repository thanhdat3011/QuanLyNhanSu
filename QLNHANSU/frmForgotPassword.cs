using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLNHANSU
{
    public partial class frmForgotPassword : Form
    {
        private Label lblTitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnSubmit;
        private Button btnCancel;
        private Label lblMessage;

        public frmForgotPassword()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {

            this.Text = "Forgot Password";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Font mainFont = new Font("Segoe UI", 10);


            lblTitle = new Label();
            lblTitle.Text = "Forgot your password?";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(80, 20);
            this.Controls.Add(lblTitle);


            lblEmail = new Label();
            lblEmail.Text = "Enter your email:";
            lblEmail.Font = mainFont;
            lblEmail.Location = new Point(50, 70);
            lblEmail.Size = new Size(300, 20);
            this.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Font = mainFont;
            txtEmail.Size = new Size(280, 25);
            txtEmail.Location = new Point(50, 95);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtEmail);


            btnSubmit = new Button();
            btnSubmit.Text = "Submit";
            btnSubmit.Font = mainFont;
            btnSubmit.Size = new Size(100, 35);
            btnSubmit.Location = new Point(50, 140);
            btnSubmit.BackColor = Color.FromArgb(0, 102, 204);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);


            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = mainFont;
            btnCancel.Size = new Size(100, 35);
            btnCancel.Location = new Point(170, 140);
            btnCancel.BackColor = Color.LightGray;
            btnCancel.ForeColor = Color.Black;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);


            lblMessage = new Label();
            lblMessage.Font = mainFont;
            lblMessage.Location = new Point(50, 190);
            lblMessage.Size = new Size(300, 30);
            lblMessage.ForeColor = Color.Red;
            this.Controls.Add(lblMessage);
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                lblMessage.Text = "Please enter your email address.";
                return;
            }

            if (email == "user@example.com")
            {
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "A reset link has been sent to your email.";
            }
            else
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Email not found in the system.";
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
