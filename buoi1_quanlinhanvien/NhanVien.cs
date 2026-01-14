namespace buoi1_quanlinhanvien
{
    using System;

    namespace Payroll.Core
    {
        public class NhanVien
        {
            #region ===== THONG TIN CO BAN =====

            public string MaNhanVien { get; set; }
            public string HoTen { get; set; }
            public DateTime NgaySinh { get; set; }
            public string DiaChi { get; set; }
            public string SoDienThoai { get; set; }
            public DateTime NgayVaoCongTy { get; set; }

            #endregion

            #region ===== THONG TIN CONG VIEC =====

            public string PhongBan { get; set; }
            public string ChucVu { get; set; }
            public string HinhThucLamViec { get; set; }   // Thuc tap, Fulltime, Parttime...
            public string Level { get; set; }

            #endregion

            #region ===== HOC VAN - BANG CAP - CHUYEN MON =====

            public string HocVan { get; set; }            // 12/12, Cao dang...
            public double HeSoHocVan { get; set; } = 1.0;

            public string BangCap { get; set; }           // Cu nhan, Ky su...
            public double HeSoBangCap { get; set; } = 1.0;

            public string ChuyenMon { get; set; }         // Java, ASP, Marketing...
            public double HeSoChuyenMon { get; set; } = 1.0;

            #endregion

            #region ===== CAU HINH LUONG =====

            public double LuongCoBan { get; set; }        // Luong theo hop dong/cong ty
            public double HeSoLevel { get; set; } = 1.0;
            public double HeSoHinhThuc { get; set; } = 1.0; // Anh huong theo hinh thuc lam viec
            public double PhuCap { get; set; }

            // Muc giam tru ban than 2025: 11 trieu
            public double GiamTruBanThan { get; set; } = 11000000;

            #endregion
            // Thay the SoNgayNghiKhongLuong bang TongSoNgayDaNghi
            // Day la so lieu thuc te tu bang cham cong
            public int TongSoNgayDaNghi { get; set; }

            #region ===== THAM NIEN =====

            public double HeSoThamNienMoiNam { get; set; } = 0.1;
            public double TranThamNien { get; set; }          // Muc tran he so theo chuyen mon
            public double LuongThamChieu { get; set; }        // Luong co so nha nuoc (de tinh tham nien)

            #endregion

            #region ===== CONG - PHAT SINH =====

            // So ngay/gio lam viec tieu chuan 
            public int SoNgayLamViecThang { get; set; } = 22;
            public int SoGioLamViecNgay { get; set; } = 8;

            //public int SoNgayNghiKhongLuong { get; set; }

            // Input gio tang ca
            public double SoGioTangCa { get; set; }       // OT thuong (toi, t7, cn)
            public double SoGioTangCaLeTet { get; set; }  // OT Le, Tet

            public double Thuong { get; set; }
            public double Phat { get; set; }

            private double _tamUng;
            public double TamUng
            {
                get { return _tamUng; }
                set { _tamUng = value; }
            }

            #endregion

            #region ===== CONSTRUCTOR =====

            public NhanVien()
            {
            }

            public NhanVien(
                string maNhanVien,
                string hoTen,
                DateTime ngaySinh,
                DateTime ngayVaoCongTy,
                double luongCoBan)
            {
                this.MaNhanVien = maNhanVien;
                this.HoTen = hoTen;
                this.NgaySinh = ngaySinh;
                this.NgayVaoCongTy = ngayVaoCongTy;
                this.LuongCoBan = luongCoBan;
            }

            #endregion

            #region ===== TINH THAM NIEN =====

            public int TinhSoNamThamNien()
            {
                DateTime homNay = DateTime.Today;
                int soNam = homNay.Year - NgayVaoCongTy.Year;

                if (NgayVaoCongTy.Date > homNay.AddYears(-soNam))
                {
                    soNam--;
                }

                return Math.Max(0, soNam);
            }

            public double TinhLuongThamNien()
            {
                int soNam = TinhSoNamThamNien();
                // Tham nien moi nam tang 0.1 * Luong co so nha nuoc
                double heSo = soNam * HeSoThamNienMoiNam;

                // Khong vuot qua tran tham nien cua chuyen mon [cite: 37]
                if (TranThamNien > 0 && heSo > TranThamNien)
                {
                    heSo = TranThamNien;
                }

                return heSo * LuongThamChieu;
            }

            #endregion

            #region ===== CORE TINH LUONG (Yeu cau Tuan 1) =====

            // 1. TinhLuongGross 
            public double TinhLuongGross()
            {
                // Luong Gross = (Luong Co Ban * Cac He So) + Phu Cap + Luong Tham Nien
                return (LuongCoBan * HeSoLevel * HeSoHocVan * HeSoBangCap * HeSoChuyenMon * HeSoHinhThuc)
                     + PhuCap
                     + TinhLuongThamNien();
            }

            // 6. TinhLuongNgay 
            public double TinhLuongNgay()
            {
                // Tinh tren Gross de tru luong nghi cho chinh xac
                return TinhLuongGross() / SoNgayLamViecThang;
            }

            // 7. TinhLuongGio 
            public double TinhLuongGio()
            {
                return TinhLuongNgay() / SoGioLamViecNgay;
            }

            // 2. TinhBH 
            // Bao gom BHXH (8%), BHYT (1.5%), BHTN (1%), BH Tai nan (0% voi NLD)
            public double TinhBH()
            {
                double luongGross = TinhLuongGross();

                double bhxh = luongGross * 0.08;
                double bhyt = luongGross * 0.015;
                double bhtn = luongGross * 0.01;
                double bhTaiNan = 0; // Nguoi lao dong khong dong khoan nay, nhung can liet ke

                return bhxh + bhyt + bhtn + bhTaiNan;
            }
            // 3. TinhThueTNCN 
            public double TinhThueTNCN()
            {
                double thuNhapChiuThue = TinhLuongGross() - TinhBH() - GiamTruBanThan;

                if (thuNhapChiuThue <= 0)
                    return 0;

                double thue = 0;
                double conLai = thuNhapChiuThue;

                // Bac 1: den 5 trieu (5%)
                double bac1 = Math.Min(conLai, 5000000);
                thue += bac1 * 0.05;
                conLai -= bac1;
                if (conLai <= 0) return thue;

                // Bac 2: 5 - 10 trieu (10%)
                double bac2 = Math.Min(conLai, 5000000);
                thue += bac2 * 0.10;
                conLai -= bac2;
                if (conLai <= 0) return thue;

                // Bac 3: 10 - 18 trieu (15%)
                double bac3 = Math.Min(conLai, 8000000);
                thue += bac3 * 0.15;
                conLai -= bac3;
                if (conLai <= 0) return thue;

                // Bac 4: 18 - 32 trieu (20%)
                double bac4 = Math.Min(conLai, 14000000);
                thue += bac4 * 0.20;
                conLai -= bac4;
                if (conLai <= 0) return thue;

                // Bac 5: 32 - 52 trieu (25%)
                double bac5 = Math.Min(conLai, 20000000);
                thue += bac5 * 0.25;
                conLai -= bac5;
                if (conLai <= 0) return thue;

                // Bac 6: 52 - 80 trieu (30%)
                double bac6 = Math.Min(conLai, 28000000);
                thue += bac6 * 0.30;
                conLai -= bac6;
                if (conLai <= 0) return thue;

                // Bac 7: tren 80 trieu (35%)
                thue += conLai * 0.35;

                return thue;
            }

            // 4. TinhThucNet 
            // Net thuc te = Gross - BH - Thue
            public double TinhThucNet()
            {
                return TinhLuongGross() - TinhBH() - TinhThueTNCN();
            }

            // 8. TinhOverTime 
            // Tang ca thuong: he so 1.5 
            public double TinhOverTime()
            {
                return SoGioTangCa * TinhLuongGio() * 1.5;
            }

            // 9. TinhLamLeTet [cite: 54]
            // Tang ca Le Tet: he so 3.0 
            public double TinhLamLeTet()
            {
                return SoGioTangCaLeTet * TinhLuongGio() * 3.0;
            }
            #region ===== LOGIC PHEP NAM & TRU LUONG =====

            // 1. Ham tinh tong quy phep cua nam (12 + tham nien, max 22)
            public int TinhTongPhepNam()
            {
                // Moi nam so ngay phep co ban la 12 
                int phepCoBan = 12;

                // Tham nien moi nam tang 1 
                int thamNien = TinhSoNamThamNien();
                int tongPhep = phepCoBan + thamNien;

                // Khong vuot qua 22 ngay 
                if (tongPhep > 22)
                {
                    tongPhep = 22;
                }

                return tongPhep;
            }

            // 2. Ham tinh so ngay vuot muc (se bi tru luong)
            // Input: tongNgayDaNghi la tong so ngay nhan vien da nghi trong nam
            public int TinhSoNgayBiTruLuong(int tongNgayDaNghi)
            {
                int phepDuocHuong = TinhTongPhepNam();

                // Neu nghi it hon hoac bang phep duoc huong -> Khong bi tru (tra ve 0)
                if (tongNgayDaNghi <= phepDuocHuong)
                {
                    return 0;
                }

                // Nguoc lai: tra ve so ngay vuot 
                return tongNgayDaNghi - phepDuocHuong;
            }

            #endregion
            // 5. TinhThucLanh 
            // Thuc lanh = Net + OverTime + Thuong - NgayKhongLuong - Phat - TamUng
            public double TinhThucLanh()
            {
                // --- BƯỚC 1: TÍNH CÁC KHOẢN THU NHẬP ---
                double luongNet = TinhThucNet();       // Da tru Thue, BH [cite: 49]
                double luongOT = TinhOverTime();       // [cite: 53]
                double luongLeTet = TinhLamLeTet();    // [cite: 54]

                // --- BƯỚC 2: TÍNH TRỪ LƯƠNG NGHỈ LỐ ---
                // Goi ham rieng de lay so ngay bi phat
                int soNgayBiTru = TinhSoNgayBiTruLuong(this.TongSoNgayDaNghi);

                // Tinh ra tien (Ngay bi tru * Luong 1 ngay)
                double tienTruNghi = TinhLuongNgay() * soNgayBiTru; // [cite: 50]

                // --- BƯỚC 3: TỔNG HỢP ---
                double thuNhapTruocTamUng = luongNet + luongOT + luongLeTet + Thuong - tienTruNghi - Phat;

                // Kiem tra tam ung (khong qua 50% thuc lanh) [cite: 38]
                if (TamUng > thuNhapTruocTamUng * 0.5)
                {
                    // Logic xu ly canh bao tuy chon
                }

                return thuNhapTruocTamUng - TamUng; // [cite: 50]
            }

            #endregion
        }

    }
}
