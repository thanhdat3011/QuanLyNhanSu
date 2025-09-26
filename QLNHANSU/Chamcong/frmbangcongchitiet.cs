using DATALAYER; 
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLNHANSU.Chamcong
{
    public partial class frmbangcongchitiet : DevExpress.XtraEditors.XtraForm
    {
  
        private ComboBoxEdit cboChucVu;
        private GridControl gridControl1;
        private GridView gridView1;

        private List<NhanVien> danhSachNhanVien;
        private Dictionary<string, decimal> luongTheoChucVu;
        private DataTable table; 

        public frmbangcongchitiet()
        {
            InitializeComponent();

           
            cboChucVu = new ComboBoxEdit
            {
                Location = new Point(20, 20),
                Width = 300,
                Properties = { TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor }
            };
            this.Controls.Add(cboChucVu);

            gridControl1 = new GridControl
            {
                Location = new Point(0, 60),
                Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 60),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.Controls.Add(gridControl1);


            gridView1 = new GridView(gridControl1);
            gridControl1.MainView = gridView1;


            gridView1.RowClick += GridView1_RowClick;


            this.Load += frmbangcongchitiet_Load;
        }

        private void frmbangcongchitiet_Load(object sender, EventArgs e)
        {
            this.Text = "Bảng công chi tiết";
            this.WindowState = FormWindowState.Maximized; 

            InitLuongChucVu();
            InitControlsLogic();
            LoadNhanVien();
            LoadGridData();
        }

        private void InitLuongChucVu()
        {
            luongTheoChucVu = new Dictionary<string, decimal>()
            {
                { "Giám Đốc Điều Hành", 1000000 },
                { "CFO – Giám Đốc Tài Chính", 900000 },
                { "CEO – Giám Đốc Điều Hành", 1000000 },
                { "Thư ký", 400000 },
                { "Nhân viên", 300000 },
                { "Quản Lý", 600000 },
                { "Leader", 550000 },
                { "Trưởng Phòng", 650000 },
                { "Intern", 150000 },
            };
        }

        private void InitControlsLogic()
        {
            cboChucVu.Properties.Items.Add("Tất cả");
            cboChucVu.Properties.Items.AddRange(luongTheoChucVu.Keys.ToArray());
            cboChucVu.SelectedIndexChanged += (s, e) => LoadGridData();
            cboChucVu.SelectedIndex = 0;
        }

        private void LoadNhanVien()
        {
            try
            {
                using (var db = new QuanLyNhanSuEntities())
                {
                    
                    var queryResult = (from nv in db.tb_NHANVIEN
                                       join cv in db.tb_CHUCVU on nv.IDCV equals cv.IDCV
                                       select new
                                       {
                                           nv.HOTEN,
                                           cv.TENCV
                                       }).ToList(); 

                    
                    danhSachNhanVien = queryResult.Select(item => new NhanVien
                    {
                        HoTen = item.HOTEN,
                        ChucVu = item.TENCV,
                    
                        LuongNgay = luongTheoChucVu.ContainsKey(item.TENCV) ? luongTheoChucVu[item.TENCV] : 0,
                        DiLam = new bool[30] 
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                danhSachNhanVien = new List<NhanVien>(); 
            }
        }

        private void LoadGridData()
        {
            gridView1.Columns.Clear();

            table = new DataTable(); 
            table.Columns.Add("Họ tên", typeof(string));
            table.Columns.Add("Chức vụ", typeof(string));

            for (int i = 1; i <= 30; i++)
                table.Columns.Add($"Ngày {i}", typeof(bool));

            table.Columns.Add("Tổng ngày", typeof(int));
            table.Columns.Add("Tổng lương", typeof(decimal));

            string chucvuLoc = cboChucVu.SelectedItem?.ToString() ?? "Tất cả";
            List<NhanVien> nvLoc;

            
            if (danhSachNhanVien == null)
            {
                nvLoc = new List<NhanVien>(); 
            }
            else
            {
                nvLoc = chucvuLoc == "Tất cả" ? danhSachNhanVien : danhSachNhanVien.Where(nv => nv.ChucVu == chucvuLoc).ToList();
            }

            
            if (!nvLoc.Any())
            {
                gridControl1.DataSource = table; 
                ConfigureGridViewAppearance(); 
                return;
            }

    
            foreach (var nv in nvLoc)
            {
               
                if (nv.DiLam == null || nv.DiLam.Length != 30)
                {
                    nv.DiLam = new bool[30];
                }

           
                for (int i = 0; i < 30; i++)
                {
                    nv.DiLam[i] = false;
                }

                var row = table.NewRow();
                row["Họ tên"] = nv.HoTen;
                row["Chức vụ"] = nv.ChucVu;

                int tongNgay = 0;
                for (int i = 0; i < 30; i++)
                {
                    bool dilam = nv.DiLam[i];
                    row[$"Ngày {i + 1}"] = dilam;
                    if (dilam) tongNgay++;
                }

                row["Tổng ngày"] = tongNgay;

               
                if (nv.ChucVu == "CEO – Giám Đốc Điều Hành")
                {
                    row["Tổng lương"] = 0; 
                }
                else
                {
                    row["Tổng lương"] = tongNgay * nv.LuongNgay;
                }

                table.Rows.Add(row);
            }

            gridControl1.DataSource = table; 
            gridView1.OptionsBehavior.Editable = true; 

           
            for (int i = 2; i < 32; i++)
            {
                gridView1.Columns[i].ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            }

           
            gridView1.CellValueChanged -= GridView1_CellValueChanged;
            gridView1.CellValueChanged += GridView1_CellValueChanged;

            ConfigureGridViewAppearance(); 
        }

       
        private void ConfigureGridViewAppearance()
        {
            gridView1.OptionsView.ColumnAutoWidth = false;
            foreach (DevExpress.XtraGrid.Columns.GridColumn col in gridView1.Columns)
            {
                col.MinWidth = 50; 
                col.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap; 
            }

            gridView1.BestFitColumns(); 
            gridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True; 
        }
        private void UpdateRowTotals(int rowHandle)
        {
            if (rowHandle < 0) return;

            int count = 0;
            for (int i = 2; i <= 31; i++)
            {
                var val = table.Rows[rowHandle][gridView1.Columns[i].FieldName];
                if (val != DBNull.Value && (bool)val)
                    count++;
            }


            string chucvu = gridView1.GetRowCellValue(rowHandle, "Chức vụ")?.ToString();
            decimal luongNgay = 0;

            if (chucvu == "CEO – Giám Đốc Điều Hành")
            {
                gridView1.SetRowCellValue(rowHandle, "Tổng ngày", count); 
                gridView1.SetRowCellValue(rowHandle, "Tổng lương", 0); 
            }
            else
            {
                if (chucvu != null && luongTheoChucVu.ContainsKey(chucvu))
                {
                    luongNgay = luongTheoChucVu[chucvu];
                }
                gridView1.SetRowCellValue(rowHandle, "Tổng ngày", count);
                gridView1.SetRowCellValue(rowHandle, "Tổng lương", count * luongNgay);
            }
        }

        private void GridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.AbsoluteIndex >= 2 && e.Column.AbsoluteIndex <= 31)
            {
                UpdateRowTotals(e.RowHandle); 
            }
        }

        private void GridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                string ngayCanTich = "Ngày 1";

                object currentVal = gridView1.GetRowCellValue(e.RowHandle, ngayCanTich);


                if (currentVal == null || !(bool)currentVal)
                {
                    gridView1.SetRowCellValue(e.RowHandle, ngayCanTich, true);
                }
                UpdateRowTotals(e.RowHandle);
            }
        }

        public class NhanVien
        {
            public string HoTen { get; set; }
            public string ChucVu { get; set; }
            public decimal LuongNgay { get; set; }
            public bool[] DiLam { get; set; } = new bool[30];
        }
    }
}