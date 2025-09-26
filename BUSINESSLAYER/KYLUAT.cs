using BUSINESSLAYER.DTO;
using DATALAYER;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BUSINESSLAYER
{
    public class KYLUAT
    {
        QuanLyNhanSuEntities db = new QuanLyNhanSuEntities();

        public List<KYLUAT_DTO> getList()
        {
            var lst = db.tb_KYLUAT.ToList();
            var result = from kl in lst
                         join nv in db.tb_NHANVIEN on kl.MANV equals nv.MANV
                         select new KYLUAT_DTO
                         {
                             SOQD = kl.SOQD,
                             NGAY = kl.NGAY ?? DateTime.Now,
                             LYDO = kl.LYDO,
                             NOIDUNG = kl.NOIDUNG,
                             MANV = kl.MANV ?? 0,
                             HOTENNV = nv.HOTEN
                         };

            return result.ToList();
        }

        public tb_KYLUAT getItem(string soqd)
        {
            return db.tb_KYLUAT.FirstOrDefault(x => x.SOQD == soqd);
        }

        public tb_KYLUAT Add(tb_KYLUAT kl)
        {
            if (string.IsNullOrWhiteSpace(kl.SOQD))
                throw new Exception("SOQD không được để trống.");

            if (db.tb_KYLUAT.Any(x => x.SOQD == kl.SOQD))
                throw new Exception("SOQD đã tồn tại.");

            kl.CREATED_DATE = DateTime.Now;
            db.tb_KYLUAT.Add(kl);
            db.SaveChanges();
            return kl;
        }

        public tb_KYLUAT Update(tb_KYLUAT kl)
        {
            var _kl = db.tb_KYLUAT.FirstOrDefault(x => x.SOQD == kl.SOQD);
            if (_kl != null)
            {
                _kl.NGAY = kl.NGAY;
                _kl.LYDO = kl.LYDO;
                _kl.NOIDUNG = kl.NOIDUNG;
                _kl.MANV = kl.MANV;
                _kl.UPDATED_DATE = DateTime.Now;
                db.SaveChanges();
            }
            return kl;
        }

        public void Delete(string soqd)
        {
            var _kl = db.tb_KYLUAT.FirstOrDefault(x => x.SOQD == soqd);
            if (_kl != null)
            {
                db.tb_KYLUAT.Remove(_kl);
                db.SaveChanges();
            }
        }
    }
}
