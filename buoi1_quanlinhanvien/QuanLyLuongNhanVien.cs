namespace buoi1_quanlinhanvien
{
    using System;

    namespace Payroll.Core
    {
        public class QuanLyLuongNhanVien
        {
            // ===== Chuyen doi phong ban =====
            public void ChuyenPhongBan(NhanVien nv, string phongBanMoi)
            {
                if (nv == null || string.IsNullOrEmpty(phongBanMoi))
                    return;

                nv.PhongBan = phongBanMoi;
            }

            // ===== Chuyen doi chuc vu =====
            public void ChuyenChucVu(NhanVien nv, string chucVuMoi)
            {
                if (nv == null || string.IsNullOrEmpty(chucVuMoi))
                    return;

                nv.ChucVu = chucVuMoi;
            }

            // ===== Cap nhat muc luong =====
            public void CapNhatLuong(NhanVien nv, double luongMoi)
            {
                if (nv == null || luongMoi <= 0)
                    return;

                nv.LuongCoBan = luongMoi;
            }

            // ===== Cap nhat level =====
            public void CapNhatLevel(NhanVien nv, string levelMoi, double heSoLevelMoi)
            {
                if (nv == null)
                    return;

                nv.Level = levelMoi;
                nv.HeSoLevel = heSoLevelMoi;
            }

            // ===== Dieu chinh he so =====
            public void DieuChinhHeSo(NhanVien nv, double heSoHocVanMoi, double heSoBangCapMoi, double heSoChuyenMonMoi)
            {
                if (nv == null)
                    return;

                nv.HeSoHocVan = heSoHocVanMoi;
                nv.HeSoBangCap = heSoBangCapMoi;
                nv.HeSoChuyenMon = heSoChuyenMonMoi;
            }
        }
    }
}