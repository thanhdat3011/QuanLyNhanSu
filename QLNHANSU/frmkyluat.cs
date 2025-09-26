using BUSINESSLAYER;
using DATALAYER;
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
using QLNHANSU.Reports;
using BUSINESSLAYER.DTO;
using DevExpress.XtraReports.UI;

namespace QLNHANSU
{
    public partial class frmkyluat : DevExpress.XtraEditors.XtraForm
    {
        KYLUAT _kyluat;
        bool _them;
        string _soqd;

        public frmkyluat()
        {
            InitializeComponent();
        }
        void loadData()
        {
            gcDanhSach.DataSource = _kyluat.getList();
            gvDanhSach.OptionsBehavior.Editable = false;
        }
        void LoadNhanVien()
        {
            slkNHANVIEN.Properties.DataSource = new NHANVIEN().getlistFull(); // danh sách nhân viên
            slkNHANVIEN.Properties.ValueMember = "MANV";     // cột dùng để lấy giá trị
            slkNHANVIEN.Properties.DisplayMember = "HOTEN";  // cột hiển thị tên nhân viên

            // Cấu hình hiển thị thêm nếu cần
            slkNHANVIEN.Properties.PopulateViewColumns();
            slkNHANVIEN.Properties.View.Columns["MANV"].Caption = "Mã NV";
            slkNHANVIEN.Properties.View.Columns["HOTEN"].Caption = "Họ tên";
        }
        private void frmkyluat_Load(object sender, EventArgs e)
        {
            _kyluat = new KYLUAT();
            loadData();
            LoadNhanVien(); // Combobox nhân viên
            _enabled(false);
        }
        void _enabled(bool t)
        {
            txtSoQD.Enabled = false;
            txtLyDo.Enabled = t;
            txtNoiDung.Enabled = t;
            slkNHANVIEN.Enabled = t;
            dtNgay.Enabled = t;

            btnLuu.Enabled = t;
            btnHuy.Enabled = t;

            btnThem.Enabled = !t;
            btnSua.Enabled = !t;
            btnXoa.Enabled = !t;
            btnIn.Enabled = !t;
            btnDong.Enabled = !t;
        }

        private void btnThem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _them = true;
            _enabled(true); 

            txtSoQD.Text = "";
            txtLyDo.Text = "";
            txtNoiDung.Text = "";
            txtSoQD.Enabled = true;
            dtNgay.Value = DateTime.Now;

            slkNHANVIEN.EditValue = null; 
        }

        private void btnSua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gvDanhSach.RowCount > 0)
            {
                _them = false;
                _soqd = gvDanhSach.GetFocusedRowCellValue("SOQD").ToString();
                var obj = _kyluat.getItem(_soqd);
                txtSoQD.Text = obj.SOQD;
                dtNgay.Value = obj.NGAY ?? DateTime.Now;
                txtLyDo.Text = obj.LYDO;
                txtNoiDung.Text = obj.NOIDUNG;
                slkNHANVIEN.EditValue = obj.MANV;
                _enabled(true);
            }
        }

        private void btnXoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gvDanhSach.RowCount > 0)
            {
                var soqd = gvDanhSach.GetFocusedRowCellValue("SOQD").ToString();
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _kyluat.Delete(soqd);
                    loadData();
                }
            }
        }

        private void btnLuu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoQD.Text))
            {
                MessageBox.Show("Vui lòng nhập Số Quyết Định (SOQD).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (slkNHANVIEN.EditValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soqd = txtSoQD.Text.Trim();

            if (_them)
            {
                // Kiểm tra trùng mã SOQD
                if (_kyluat.getItem(soqd) != null)
                {
                    MessageBox.Show("Số quyết định đã tồn tại. Vui lòng nhập mã khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var kl = new tb_KYLUAT
                {
                    SOQD = soqd,
                    NGAY = dtNgay.Value,
                    LYDO = txtLyDo.Text.Trim(),
                    NOIDUNG = txtNoiDung.Text.Trim(),
                    MANV = int.Parse(slkNHANVIEN.EditValue.ToString())
                };
                _kyluat.Add(kl);
            }
            else
            {
                var kl = _kyluat.getItem(_soqd);
                if (kl != null)
                {
                    kl.NGAY = dtNgay.Value;
                    kl.LYDO = txtLyDo.Text.Trim();
                    kl.NOIDUNG = txtNoiDung.Text.Trim();
                    kl.MANV = int.Parse(slkNHANVIEN.EditValue.ToString());
                    _kyluat.Update(kl);
                }
            }

            loadData();
            _enabled(false);
        }




        private void btnHuy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _enabled(false);
        }

        private void btnIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            string soqd = gvDanhSach.GetFocusedRowCellValue("SOQD").ToString();
            var obj = _kyluat.getItem(soqd);
            if (obj != null)
            {
                var nv = new NHANVIEN().getItem(obj.MANV.Value);
                var dto = new KYLUAT_DTO
                {
                    SOQD = obj.SOQD,
                    NGAY = obj.NGAY ?? DateTime.Now,
                    LYDO = obj.LYDO,
                    NOIDUNG = obj.NOIDUNG,
                    MANV = obj.MANV ?? 0,
                    HOTENNV = nv.HOTEN
                };
                MessageBox.Show("SOQD: " + dto.SOQD + "\nHOTENNV: " + dto.HOTENNV);
                var rpt = new rptKyLuat(dto);
                rpt.ShowPreviewDialog();
            }
        }

        private void btnDong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void gvDanhSach_Click(object sender, EventArgs e)
        {

        }
        public KYLUAT_DTO ConvertToDTO(tb_KYLUAT kl)
        {
            var nv = new NHANVIEN().getItem(kl.MANV ?? 0);
            return new KYLUAT_DTO
            {
                SOQD = kl.SOQD,
                NGAY = kl.NGAY ?? DateTime.Now,
                LYDO = kl.LYDO,
                NOIDUNG = kl.NOIDUNG,
                MANV = kl.MANV ?? 0,
                HOTENNV = nv?.HOTEN
            };
        }

    }
}