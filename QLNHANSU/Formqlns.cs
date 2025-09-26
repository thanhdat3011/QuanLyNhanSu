using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using QLNHANSU.Chamcong; // Make sure this namespace is correctly referenced
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLNHANSU
{
    public partial class qlns : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private DevExpress.XtraBars.BarStaticItem barStaticTitle;

        public qlns()
        {
            InitializeComponent();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("WXI");

            // Đặt form là MDI container
            this.IsMdiContainer = true;

            // Thêm hình ảnh nền vào MDI client area
            AddBackgroundImageToMdiClient();

            // Hiển thị thông tin chào mừng
        }

        /// <summary>
        /// Thêm hình ảnh nền vào khu vực MDI client của form.
        /// </summary>
        private void AddBackgroundImageToMdiClient()
        {
            // Tạo một PictureBox để chứa hình ảnh nền
            PictureBox backgroundPictureBox = new PictureBox();
            backgroundPictureBox.Dock = DockStyle.Fill; // Chiếm toàn bộ không gian
            backgroundPictureBox.SizeMode = PictureBoxSizeMode.StretchImage; // Co giãn hình ảnh cho vừa

            

            // Thêm PictureBox vào Controls của MDI client area
            // MdiClient là control tự động được tạo khi IsMdiContainer = true
            this.Controls.Add(backgroundPictureBox);
            // Đảm bảo PictureBox nằm phía sau các control khác (nếu có)
            backgroundPictureBox.SendToBack();
        }

        /// <summary>
        /// Hiển thị thông báo chào mừng người dùng đã đăng nhập.
        /// </summary>
       


        void openForm(Type typeForm)
        {
            foreach (var frm in MdiChildren)
            {
                if (frm.GetType() == typeForm)
                {
                    frm.Activate();
                    return;
                }
            }
            Form f = (Form)Activator.CreateInstance(typeForm);
            f.MdiParent = this;
            f.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Không cần thêm logic vào đây nếu đã xử lý trong constructor
        }

        private void btnDanToc_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmdantoc));
        }

        private void btnTonGIao_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmtongiao));
        }

        private void btnTrinhDo_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmtrinhdo));
        }

        private void btnPhongBan_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmphongban));
        }

        private void btnCongTy_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmcongty));
        }

        private void btnBoPhan_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmbophan));
        }

        private void btnChucVu_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmchucvu));
        }

        private void btnNhanVien_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmnhanvien));
        }

        private void aaa_ItemClick(object sender, ItemClickEventArgs e)
        {
            Application.Exit();
        }

        private void btnExit_ItemClick(object sender, ItemClickEventArgs e)
        {
            Application.Exit();
        }

        private void btnHopDong_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmhopdonglaodong));
        }

        private void btnThoiViec_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmNHANVIEN_THOIVIEC));
        }

        private void btnKhenThuong_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmkhenthuong));
        }

        private void btnDieuChuyen_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmNHANVIEN_DIEUCHUYEN));
        }

        private void btnQuanLyLuong_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmQuanLyLuong));
        }

        private void btnLoaiCa_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmloaica));
        }

        private void btnLoaiCong_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmloaicong));
        }

        private void btnBangCong_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmbangcong));
        }

        private void btnDoiMatKhau_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Ensure frmDoiMatKhau is defined in your project.
            frmDoiMatKhau frm = new frmDoiMatKhau();
            frm.ShowDialog();
        }

        private void btnKyLuat_ItemClick(object sender, ItemClickEventArgs e)
        {
            openForm(typeof(frmkyluat));
        }
    }
}
