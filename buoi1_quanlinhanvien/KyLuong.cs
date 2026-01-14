namespace buoi1_quanlinhanvien
{
    using System;

    namespace Payroll.Core
    {
        public class KyLuong
        {
            // ===== Thong tin ky luong (PascalCase) =====
            public int Thang { get; set; }
            public int Nam { get; set; }

            public DateTime NgayBatDau { get; set; }
            public DateTime NgayKetThuc { get; set; }

            public bool DaChotLuong { get; set; }

            // ===== Constructor =====
            public KyLuong()
            {
            }

            public KyLuong(int thang, int nam)
            {
                this.Thang = thang;
                this.Nam = nam;

                NgayBatDau = new DateTime(nam, thang, 1);
                NgayKetThuc = NgayBatDau.AddMonths(1).AddDays(-1);
                DaChotLuong = false;
            }

            // ===== Nghiep vu =====

            // Kiem tra ky luong hop le
            public bool KiemTraKyLuong()
            {
                return Thang >= 1 && Thang <= 12 && Nam > 2000;
            }

            // Chot ky luong
            public void ChotKyLuong()
            {
                DaChotLuong = true;
            }

            // Mo lai ky luong (neu can dieu chinh)
            public void MoKhoaKyLuong()
            {
                DaChotLuong = false;
            }
        }
    }
}