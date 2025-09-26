using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DATALAYER;
using BUSINESSLAYER;

namespace QLNHANSU
{
    public partial class frmkhenthuong : DevExpress.XtraEditors.XtraForm
    {
        public frmkhenthuong()
        {
            InitializeComponent();
        }
        bool _them;
        string _soQD;
        NHANVIEN _nhanvien;
        KHENTHUONG_KYLUAT _ktkl;

        private void frmkhenthuong_Load(object sender, EventArgs e)
        {
            _ktkl = new KHENTHUONG_KYLUAT();
            _nhanvien = new NHANVIEN();
            _them = false;
            loadData();
            loadNhanVien();
            _showHide(true);
            splitContainer1.Panel1Collapsed = true;
        }
        private void _showHide(bool kt)
        {
            btnLuu.Enabled = !kt;
            btnHuy.Enabled = !kt;
            btnThem.Enabled = kt;
            btnSua.Enabled = kt;
            btnXoa.Enabled = kt;
            btnDong.Enabled = kt;
            btnIn.Enabled = kt;
            gcDanhSach.Enabled = kt;
            txtSoQD.Enabled = _them;
            txtNoiDung.Enabled = !kt;
            txtLyDo.Enabled = !kt;
            slkNhanVien.Enabled = !kt;
        }
        private void _reset()
        {
            txtSoQD.Text = string.Empty;
            txtLyDo.Text = string.Empty;
            txtNoiDung.Text = string.Empty;
            //dtNgayBatDau.Value = DateTime.Now;
            //dtNgayBatDau.Value = dtNgayBatDau.Value.AddMonths(6);
        }
        private void loadData()
        {
            gcDanhSach.DataSource = _ktkl.getListFull(1);
            gvDanhSach.OptionsBehavior.Editable = false;
        }
        void loadNhanVien()
        {
            slkNhanVien.Properties.DataSource = _nhanvien.getList();
            slkNhanVien.Properties.ValueMember = "MANV";
            slkNhanVien.Properties.DisplayMember = "HOTEN";
        }
        private void btnThem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _showHide(false);
            _them = true;
            _reset();
            splitContainer1.Panel1Collapsed = false;
            txtSoQD.Enabled = true; // Bật lại để hiển thị giá trị
        }
        private void btnSua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _them = false;
            _showHide(false);
            splitContainer1.Panel1Collapsed = false;
        }

        private void btnXoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _ktkl.Delete(_soQD,1);
                loadData();
            }
        }

      private void btnLuu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
{
    try
    {
        if (_them)
        {
            SaveData(); // --> Sử dụng hàm đã viết để sinh số tự động và lưu
        }
        else
        {
            var kt = _ktkl.getItem(_soQD);
            if (kt != null)
            {
                kt.NGAY = dtNgay.Value;
                kt.LYDO = txtLyDo.Text.Trim();
                kt.NOIDUNG = txtNoiDung.Text.Trim();
                kt.MANV = int.Parse(slkNhanVien.EditValue.ToString());
                kt.UPDATED_BY = 1;
                kt.UPDATED_DATE = DateTime.Now;
                _ktkl.Update(kt);
            }
        }

        MessageBox.Show("Lưu thành công!");
        loadData();
        _showHide(true);
        splitContainer1.Panel1Collapsed = true;
    }
    catch (Exception ex)
    {
        MessageBox.Show("Lỗi: " + ex.Message);
    }
}



        private void btnHuy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _them = false;
            _showHide(true);
            splitContainer1.Panel1Collapsed = true;
        }

        private void btnIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void btnDong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }
        void SaveData()
        {
            if (_them)
            {
                var maxSoQD = _ktkl.MaxSoQuyetDinh(1);
                int so = string.IsNullOrEmpty(maxSoQD) ? 1 : int.Parse(maxSoQD.Split('/')[0]);
                var soQuyetDinhMoi = (so + 1).ToString("00000") + @"/2025/QĐKT";

                // Kiểm tra trùng lặp (đã có trong Add, nhưng kiểm tra trước để thông báo)
                if (_ktkl.getItem(soQuyetDinhMoi) != null)
                {
                    MessageBox.Show("Số quyết định đã tồn tại!");
                    return;
                }

                txtSoQD.Text = soQuyetDinhMoi;
                _soQD = soQuyetDinhMoi;

                tb_KHENTHUONG_KILUAT kt = new tb_KHENTHUONG_KILUAT();
                kt.SOQUYETDINH = soQuyetDinhMoi;
                kt.NGAY = dtNgay.Value;
                kt.LYDO = txtLyDo.Text;
                kt.NOIDUNG = txtNoiDung.Text;
                kt.MANV = int.Parse(slkNhanVien.EditValue.ToString());
                kt.CREATED_BY = 1;
                kt.CREATED_DATE = DateTime.Now;
                kt.LOAI = 1;
                _ktkl.Add(kt);

                // Làm mới dữ liệu sau khi thêm
                loadData();
            }
            else
            {
                var kt = _ktkl.getItem(_soQD);
                if (kt != null)
                {
                    kt.NGAY = dtNgay.Value;
                    kt.LYDO = txtLyDo.Text;
                    kt.NOIDUNG = txtNoiDung.Text;
                    kt.MANV = int.Parse(slkNhanVien.EditValue.ToString());
                    kt.LOAI = 1;
                    kt.UPDATED_BY = 1;
                    kt.UPDATED_DATE = DateTime.Now;
                    _ktkl.Update(kt);
                }
            }
        }



        private void gvDanhSach_Click(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount > 0)
            {
                _soQD = (gvDanhSach.GetFocusedRowCellValue("SOQUYETDINH").ToString());
                var kt = _ktkl.getItem(_soQD);
                txtSoQD.Text = _soQD;
                //dtNgayBatDau.Value = hd.NGAYBATDAU.Value;
                //dtNgayKetThuc.Value = hd.NGAYKETTHUC.Value;\
                dtNgay.Value = kt.NGAY.Value;
                slkNhanVien.EditValue = kt.MANV;
                txtNoiDung.Text = kt.NOIDUNG;
                txtLyDo.Text = kt.LYDO;
            }
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl2_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}