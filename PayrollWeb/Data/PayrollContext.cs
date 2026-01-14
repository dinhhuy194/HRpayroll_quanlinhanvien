// Using thư viện chứa class NhanVien gốc của bạn
using buoi1_quanlinhanvien.Payroll.Core;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PayrollWeb.Data
{
    public class PayrollContext : DbContext
    {
        public PayrollContext(DbContextOptions<PayrollContext> options)
            : base(options)
        {
        }

        // Ánh xạ bảng NhanVien trong SQL vào code
        public DbSet<NhanVien> NhanVien { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình Khóa chính (Vì class trong thư viện rời thường không có [Key])
            modelBuilder.Entity<NhanVien>().HasKey(nv => nv.MaNhanVien);

            // Đảm bảo tên bảng khớp với SQL
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
        }
    }
}