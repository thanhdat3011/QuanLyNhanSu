using BUSINESSLAYER;
using BUSINESSLAYER.DTO;
using DATALAYER;
using DevExpress.XtraEditors;
using QLNHANSU.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraReports.UI;

namespace QLNHANSU
{
    public partial class frmnhanvien : DevExpress.XtraEditors.XtraForm
    {
        public frmnhanvien()
        {
            InitializeComponent();
        }
        private NHANVIEN _nhanvien;
        private DANTOC _dantoc;
        private TONGIAO _tongiao;
        private CHUCVU _chucvu;
        private TRINHDO _trinhdo;
        private PHONGBAN _phongban;
        private BOPHAN _bophan;
        private bool _them;
        private int _id;
        List<NHANVIEN_DTO> _lstNVDTO;
        private void frmnhanvien_Load(object sender, EventArgs e)
        {
            _them = false;
            _nhanvien = new NHANVIEN();
            _dantoc = new DANTOC();
            _tongiao= new TONGIAO();
            _chucvu= new CHUCVU();
            _trinhdo= new TRINHDO();
            _phongban= new PHONGBAN();
            _bophan= new BOPHAN();
            _showHide(true);
            loadData();
            loadCombo();
            splitContainer1.Panel1Collapsed = true;
        }
        private void loadCombo()
        {
            cbxBoPhan.DataSource = _bophan.getList();
            cbxBoPhan.DisplayMember = "TENBP";
            cbxBoPhan.ValueMember = "IDBP";

            cbxPhongBan.DataSource = _phongban.getList();
            cbxPhongBan.DisplayMember = "TENPB";
            cbxPhongBan.ValueMember = "IDPB";

            cbxTrinhDo.DataSource = _trinhdo.getList();
            cbxTrinhDo.DisplayMember = "TENTD";
            cbxTrinhDo.ValueMember = "IDTD";

            cbxChucVu.DataSource = _chucvu.getList();
            cbxChucVu.DisplayMember = "TENCV";
            cbxChucVu.ValueMember = "IDCV";

            cbxDanToc.DataSource = _dantoc.getList();
            cbxDanToc.DisplayMember = "TENDT";
            cbxDanToc.ValueMember = "ID";

            cbxTonGiao.DataSource = _tongiao.getList();
            cbxTonGiao.DisplayMember = "TENTG";
            cbxTonGiao.ValueMember = "ID";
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
            txtHoTen.Enabled = !kt;
            txtHoTen.Enabled = !kt;
            txtCCCD.Enabled = !kt;
            txtDienThoai.Enabled = !kt;
            txtDiaChi.Enabled = !kt;
            cbxGioiTinh.Enabled = !kt;
            //picHinhAnh.Enabled = !kt;
            cbxBoPhan.Enabled = !kt;
            cbxPhongBan.Enabled = !kt;
            cbxTrinhDo.Enabled = !kt;
            cbxChucVu.Enabled = !kt;
            cbxDanToc.Enabled = !kt;
            cbxTonGiao.Enabled = !kt;
            btnHinhAnh.Enabled = !kt;
            dtNgaySinh.Enabled = !kt;
        }
        private void _reset()
        {
            txtHoTen.Text = string.Empty;
            txtCCCD.Text = string.Empty;
            txtDienThoai.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            cbxGioiTinh.Text = string.Empty;
        }
        private void loadData()
        {
            gcDanhSach.DataSource = _nhanvien.getlistFull();
            gvDanhSach.OptionsBehavior.Editable = false;
            _lstNVDTO = _nhanvien.getlistFull();    
        }
        private void btnThem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _showHide(false);
            _them = true;
            _reset();
            splitContainer1.Panel1Collapsed = false;
        } 

        private void btnSua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _them = false;
            _showHide(false);
            splitContainer1.Panel1Collapsed = false;
        }

        private void btnXoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (_id == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _nhanvien.Delete(_id);
                    loadData();
                    _id = 0; // reset sau khi xóa
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SaveData();
            loadData();
            _them = false;
            _showHide(true);
            splitContainer1.Panel1Collapsed = true;
        }

        private void btnHuy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            _them = false;
            _showHide(true);
            splitContainer1.Panel1Collapsed = true;
        }

        private void btnIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            rptDanhSachNhanVien rpt = new rptDanhSachNhanVien(_lstNVDTO);
            rpt.ShowRibbonPreview();
        }

        private void btnDong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }
        void SaveData()
        {
            if (_them)
            {
                tb_NHANVIEN nv = new tb_NHANVIEN();
                nv.HOTEN = txtHoTen.Text;
                nv.GIOITINH = cbxGioiTinh.Text.Trim() == "Nam" ? "Nam" :
                cbxGioiTinh.Text.Trim() == "Nữ" ? "Nữ" : "Không xác định";
                nv.NGAYSINH = dtNgaySinh.Value;
                nv.DIENTHOAI = txtDienThoai.Text;
                nv.CCCD = txtCCCD.Text;
                nv.DIACHI = txtDiaChi.Text;
                nv.HINHANH = ImageTobase64(picHinhAnh.Image, picHinhAnh.Image.RawFormat);
                nv.IDBP = int.Parse(cbxBoPhan.SelectedValue.ToString());
                nv.IDPB = int.Parse(cbxPhongBan.SelectedValue.ToString());
                nv.IDTD = int.Parse(cbxTrinhDo.SelectedValue.ToString());
                nv.IDCV = int.Parse(cbxChucVu.SelectedValue.ToString());
                nv.IDDT = int.Parse(cbxDanToc.SelectedValue.ToString());
                nv.IDTG = int.Parse(cbxTonGiao.SelectedValue.ToString());
                nv.MACTY = 1;
                _nhanvien.Add(nv);
            }
            else
            {
                var nv = _nhanvien.getItem(_id);
                nv.HOTEN = txtHoTen.Text;
                nv.GIOITINH = cbxGioiTinh.Text.Trim() == "Nam" ? "Nam" :
                cbxGioiTinh.Text.Trim() == "Nữ" ? "Nữ" : "Không xác định";
                nv.NGAYSINH = dtNgaySinh.Value;
                nv.DIENTHOAI = txtDienThoai.Text;
                nv.CCCD = txtCCCD.Text;
                nv.DIACHI = txtDiaChi.Text;
                nv.HINHANH = ImageTobase64(picHinhAnh.Image, picHinhAnh.Image.RawFormat);
                nv.IDBP = int.Parse(cbxBoPhan.SelectedValue.ToString());
                nv.IDPB = int.Parse(cbxPhongBan.SelectedValue.ToString());
                nv.IDTD = int.Parse(cbxTrinhDo.SelectedValue.ToString());
                nv.IDCV = int.Parse(cbxChucVu.SelectedValue.ToString());
                nv.IDDT = int.Parse(cbxDanToc.SelectedValue.ToString());
                nv.IDTG = int.Parse(cbxTonGiao.SelectedValue.ToString());
                nv.MACTY = 1;
                _nhanvien.Update(nv);
            }

        }

        private void gvDanhSach_Click(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount > 0)
            {
                _id = int.Parse(gvDanhSach.GetFocusedRowCellValue("MANV").ToString());
                var nv = _nhanvien.getItem(_id);
                txtHoTen.Text = nv.HOTEN;
                cbxGioiTinh.Text=nv.GIOITINH;
                dtNgaySinh.Value=nv.NGAYSINH.Value;
                txtDienThoai.Text=nv.DIENTHOAI;
                txtCCCD.Text= nv. CCCD;
                txtDiaChi.Text= nv.DIACHI;
                cbxBoPhan.SelectedValue = nv.IDBP;
                cbxPhongBan.SelectedValue = nv.IDPB;
                cbxTrinhDo.SelectedValue = nv.IDTD;
                cbxChucVu.SelectedValue = nv.IDCV;
                cbxDanToc.SelectedValue = nv.IDDT;
                cbxTonGiao.SelectedValue = nv.IDTG;
                //nv.MACTY = 1;
            }
        }
        
        public byte[] ImageTobase64(Image image, System.Drawing.Imaging.ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, format);
                byte[] imageBytes = ms.ToArray();

                return imageBytes;

            }
        } 
      

        private void btnHinhAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile= new OpenFileDialog();
            openFile.Filter = "All files (*.*)|*.*"; // Cho phép chọn tất cả các loại file
            openFile.Title = "Chọn hình ảnh";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                picHinhAnh.Image = Image.FromFile(openFile.FileName);
                picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            }    
        }

        private void chkGioiTinh_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvDanhSach_DoubleClick_1(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount > 0)
            {
                int id = int.Parse(gvDanhSach.GetFocusedRowCellValue("MANV").ToString());
                var nv = _nhanvien.getItem(id);

                if (nv != null)
                {
                    string hoTen = nv.HOTEN;
                    string gioiTinh = cbxGioiTinh.Text;
                    DateTime ngaySinh = nv.NGAYSINH ?? DateTime.MinValue;
                    string dienThoai = nv.DIENTHOAI;
                    string cccd = nv.CCCD;
                    string diaChi = nv.DIACHI;
                    string chucVu = _chucvu.getItem(nv.IDCV.Value)?.TENCV;
                    string trinhDo = _trinhdo.getItem(nv.IDTD.Value)?.TENTD;
                    string phongBan = _phongban.getItem(nv.IDPB.Value)?.TENPB;
                    string boPhan = _bophan.getItem(nv.IDBP.Value)?.TENBP;
                    string danToc = _dantoc.getItem(nv.IDDT.Value)?.TENDT;
                    string tonGiao = _tongiao.getItem(nv.IDTG.Value)?.TENTG;
                    byte[] hinhAnh = nv.HINHANH;

                    FormChiTietNhanVien frm = new FormChiTietNhanVien(
                        hoTen, gioiTinh, ngaySinh, dienThoai, cccd,
                        diaChi, chucVu, trinhDo, phongBan, boPhan,
                        danToc, tonGiao, hinhAnh
                    );
                    frm.ShowDialog();
                }
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}