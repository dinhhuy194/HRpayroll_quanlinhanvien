namespace buoi1_quanlinhanvien
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Payroll.Core
    {
        public class BangLuong
        {
            // ===== Thong tin bang luong (Sửa thành PascalCase) =====
            public KyLuong KyLuong { get; set; }

            public List<NhanVien> DanhSachNhanVien { get; set; }

            // ===== Constructor =====
            public BangLuong()
            {
                DanhSachNhanVien = new List<NhanVien>();
            }

            public BangLuong(KyLuong kyLuong)
            {
                this.KyLuong = kyLuong;
                DanhSachNhanVien = new List<NhanVien>();
            }

            // ===== Quan ly nhan vien (Sửa tên hàm) =====
            public void ThemNhanVien(NhanVien nv)
            {
                if (nv != null && !DanhSachNhanVien.Contains(nv))
                {
                    DanhSachNhanVien.Add(nv);
                }
            }

            public void XoaNhanVien(string maNhanVien)
            {
                var nv = DanhSachNhanVien.FirstOrDefault(x => x.MaNhanVien == maNhanVien);

                if (nv != null)
                    DanhSachNhanVien.Remove(nv);
            }

            // ===== Tong hop luong (Sửa tên hàm) =====
            public double TongLuongGross()
            {
                double tong = 0;
                foreach (var nv in DanhSachNhanVien)
                {
                    tong += nv.TinhLuongGross();
                }
                return tong;
            }

            public double TongBaoHiem()
            {
                double tong = 0;
                foreach (var nv in DanhSachNhanVien)
                {
                    tong += nv.TinhBH();
                }
                return tong;
            }

            public double TongThueTNCN()
            {
                double tong = 0;
                foreach (var nv in DanhSachNhanVien)
                {
                    tong += nv.TinhThueTNCN();
                }
                return tong;
            }

            public double TongLuongThucLanh()
            {
                double tong = 0;
                foreach (var nv in DanhSachNhanVien)
                {
                    tong += nv.TinhThucLanh();
                }
                return tong;
            }
        }
    }
}