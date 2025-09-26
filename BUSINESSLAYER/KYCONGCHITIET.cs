using DATALAYER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESSLAYER
{
    public class KYCONGCHITIET
    {
        QuanLyNhanSuEntities db = new QuanLyNhanSuEntities();

        public List<tb_KYCONGCHITIET> getList(int makycong)
        {
            return db.tb_KYCONGCHITIET.Where(x => x.MAKYCONG == makycong).ToList();


        }
        public int phatSinhKyCongChiTiet(int macty, int thang, int nam)
        {
            var lstNV = db.tb_NHANVIEN.Where(n => n.MACTY == macty).ToList();
            if (lstNV.Count == 0) return 0;

            int makycong = nam * 100 + thang;

            var oldData = db.tb_KYCONGCHITIET.Where(x => x.MAKYCONG == makycong).ToList();
            if (oldData.Any())
            {
                db.tb_KYCONGCHITIET.RemoveRange(oldData);
                db.SaveChanges();
            }

            int songay = GetDayNumber(thang, nam);

            foreach (var nv in lstNV)
            {
                var kycongchitiet = new tb_KYCONGCHITIET
                {
                    MAKYCONG = makycong,
                    MANV = nv.MANV,
                    HOTEN = nv.HOTEN,
                    MACTY = nv.MACTY
                };

                for (int i = 1; i <= 31; i++)
                {
                    string value = "";
                    if (i <= songay)
                    {
                        var date = new DateTime(nam, thang, i);
                        switch (date.DayOfWeek)
                        {
                            case DayOfWeek.Sunday: value = "CN"; break;
                            case DayOfWeek.Saturday: value = "T7"; break;
                            default: value = "X"; break;
                        }
                    }

                    var prop = typeof(tb_KYCONGCHITIET).GetProperty($"D{i}");
                    if (prop != null && prop.CanWrite)
                        prop.SetValue(kycongchitiet, value);
                }

                db.tb_KYCONGCHITIET.Add(kycongchitiet);
            }

            return db.SaveChanges(); // Trả về số dòng đã thêm
        }


        private int GetDayNumber(int thang, int nam)
        {
            int dayNumber = 0;
            switch (thang)
            {
                case 2:
                    dayNumber = (nam % 4 == 0 && nam % 100 != 0) || nam % 400 == 0 ? 29 : 28;
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    dayNumber = 30;
                    break;
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    dayNumber = 31;
                    break;
            }
            return dayNumber;
        }
    }
}
