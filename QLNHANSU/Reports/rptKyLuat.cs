using DevExpress.XtraReports.UI;
using System;
using System.Drawing;
using BUSINESSLAYER.DTO;
using DevExpress.XtraPrinting;
namespace QLNHANSU.Reports
{
    public partial class rptKyLuat : DevExpress.XtraReports.UI.XtraReport
    {
        // Các label để in thông tin
        XRLabel lblTieuDe, lblSoQD, lblNgay, lblLyDo, lblNoiDung, lblNhanVien;

        public rptKyLuat(KYLUAT_DTO data)
        {
            // Cấu hình chung cho report
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
            this.Margins = new System.Drawing.Printing.Margins(50, 50, 50, 50);

            // Tạo Detail Band
            DetailBand detailBand = new DetailBand() { HeightF = 300 };
            this.Bands.Add(detailBand);

            // Tạo tiêu đề
            lblTieuDe = new XRLabel()
            {
                Text = "QUYẾT ĐỊNH KỶ LUẬT",
                BoundsF = new RectangleF(0, 0, 650, 40),
                Font = new Font("Times New Roman", 18, FontStyle.Bold),
                TextAlignment = TextAlignment.MiddleCenter
            };
            detailBand.Controls.Add(lblTieuDe);

            // Label: Số quyết định
            lblSoQD = new XRLabel()
            {
                Text = "Số quyết định: " + (data.SOQD ?? "[null]"),
                BoundsF = new RectangleF(0, 60, 700, 30),
                Font = new Font("Times New Roman", 12, FontStyle.Bold),
                BackColor = Color.LightYellow,
                Borders = BorderSide.All,
                TextAlignment = TextAlignment.MiddleLeft,
            };
            detailBand.Controls.Add(lblSoQD);

            // Label: Ngày
            lblNgay = new XRLabel()
            {
                Text = "Ngày: " + data.NGAY.ToString("dd/MM/yyyy"),
                BoundsF = new RectangleF(0, 90, 650, 25),
                Font = new Font("Times New Roman", 12),
            };
            detailBand.Controls.Add(lblNgay);

            // Label: Nhân viên
            lblNhanVien = new XRLabel()
            {
                Text = "Nhân viên: " + (data.HOTENNV ?? "[null]"),
                BoundsF = new RectangleF(0, 120, 700, 30),
                Font = new Font("Times New Roman", 12),
                BackColor = Color.LightCyan,
                Borders = BorderSide.All,
                TextAlignment = TextAlignment.MiddleLeft,
            };
            detailBand.Controls.Add(lblNhanVien);

            // Label: Lý do
            lblLyDo = new XRLabel()
            {
                Text = "Lý do: " + data.LYDO,
                BoundsF = new RectangleF(0, 150, 650, 25),
                Font = new Font("Times New Roman", 12),
            };
            detailBand.Controls.Add(lblLyDo);

            // Label: Nội dung
            lblNoiDung = new XRLabel()
            {
                Text = "Nội dung: " + data.NOIDUNG,
                BoundsF = new RectangleF(0, 180, 650, 80),
                Font = new Font("Times New Roman", 12),
                Multiline = true
            };
            detailBand.Controls.Add(lblNoiDung);
        }
    }
}
