using BUSINESSLAYER.DTO;
using DATALAYER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESSLAYER
{
    public class KHENTHUONG_KYLUAT
    {
        QuanLyNhanSuEntities db = new QuanLyNhanSuEntities();
        public tb_KHENTHUONG_KILUAT getItem(string soQD)
        {
            return db.tb_KHENTHUONG_KILUAT.FirstOrDefault(x => x.SOQUYETDINH == soQD);
        }
        public List<tb_KHENTHUONG_KILUAT> getList(int loai)
        {
            return db.tb_KHENTHUONG_KILUAT.Where(x => x.LOAI == loai).ToList();
        }
        public List<KHENTHUONG_KYLUAT_DTO> getListFull(int loai)
        {
            var lstKT = db.tb_KHENTHUONG_KILUAT.Where(x => x.LOAI == loai).ToList();
            var lstDTO = new List<KHENTHUONG_KYLUAT_DTO>();
            foreach (var item in lstKT)
            {
                var nv = db.tb_NHANVIEN.FirstOrDefault(n => n.MANV == item.MANV);
                var dto = new KHENTHUONG_KYLUAT_DTO
                {
                    SOQUYETDINH = item.SOQUYETDINH,
                    TUNGAY = item.TUNGAY,
                    DENNGAY = item.DENNGAY,
                    NOIDUNG = item.NOIDUNG,
                    LOAI = item.LOAI,
                    LYDO = item.LYDO,
                    NGAY = item.NGAY,
                    MANV = item.MANV,
                    HOTEN = nv != null ? nv.HOTEN : "",

                    CREATED_BY = item.CREATED_BY,
                    CREATED_DATE = item.CREATED_DATE,
                    UPDATED_BY = item.UPDATED_BY,
                    UPDATED_DATE = item.UPDATED_DATE,
                    DELETED_BY = item.DELETED_BY,
                    DELETED_DATE = item.DELETED_DATE
                };
                lstDTO.Add(dto);
            }
            return lstDTO;
        }


        public tb_KHENTHUONG_KILUAT Add(tb_KHENTHUONG_KILUAT kt)
        {
            try
            {
                var exist = db.tb_KHENTHUONG_KILUAT .FirstOrDefault(x => x.SOQUYETDINH == kt.SOQUYETDINH && x.DELETED_DATE == null);

                if (exist != null)
                    throw new Exception($"Số quyết định \"{kt.SOQUYETDINH}\" đã tồn tại!");

                db.tb_KHENTHUONG_KILUAT.Add(kt);
                db.SaveChanges();
                return kt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm mới: " + ex.Message);
            }
        }


        public tb_KHENTHUONG_KILUAT Update(tb_KHENTHUONG_KILUAT kt)
        {
            try
            {
                tb_KHENTHUONG_KILUAT _kt = db.tb_KHENTHUONG_KILUAT.FirstOrDefault(x => x.SOQUYETDINH == kt.SOQUYETDINH);
                _kt.NGAY = kt.NGAY;
                _kt.TUNGAY = kt.TUNGAY;
                _kt.DENNGAY = kt.DENNGAY;
                _kt.LYDO = kt.LYDO;
                _kt.NOIDUNG = kt.NOIDUNG;
                _kt.LOAI = kt.LOAI;
                _kt.MANV = kt.MANV;
                _kt.UPDATED_BY = kt.UPDATED_BY;
                _kt.UPDATED_DATE = kt.UPDATED_DATE;

                db.SaveChanges();
                return kt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }

        }
        public void Delete(string soQD , int maNV)
        {
            try
            {
                tb_KHENTHUONG_KILUAT _kt = db.tb_KHENTHUONG_KILUAT.FirstOrDefault(x => x.SOQUYETDINH == soQD);
                _kt.DELETED_BY = maNV;
                _kt.DELETED_DATE = DateTime.Now;

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
        }
        public string MaxSoQuyetDinh(int loai)
        {
            // Lấy danh sách dữ liệu từ cơ sở dữ liệu trước, sau đó xử lý trong bộ nhớ
            var danhSach = db.tb_KHENTHUONG_KILUAT
                .Where(x => x.LOAI == loai && x.DELETED_DATE == null)
                .Select(x => x.SOQUYETDINH)
                .ToList(); // Chuyển dữ liệu về client để xử lý

            // Tìm số lớn nhất từ danh sách
            int maxNumber = 0;
            if (danhSach.Any())
            {
                maxNumber = danhSach
                    .Select(x => int.Parse(x.Split('/')[0])) // Xử lý Split và Parse trong bộ nhớ
                    .Max();
            }

            // Tăng số lên 1 và tạo số quyết định mới
            return (maxNumber + 1).ToString("D5") + "/" + DateTime.Now.Year + (loai == 1 ? "/QĐKT" : "/QĐKL");
        }

    }
}
