using Microsoft.AspNetCore.Mvc;
using PayrollWeb.Data; // Để dùng PayrollContext
using buoi1_quanlinhanvien.Payroll.Core; // Để dùng NhanVien
using System.Linq; // Để dùng .ToList()

namespace PayrollWeb.Controllers
{
    public class TestLuongController : Controller
    {
        private readonly PayrollContext _context;

        // Constructor Injection: Nhận kết nối DB vào Controller
        public TestLuongController(PayrollContext context)
        {
            _context = context;
        }

        // 1. Hiển thị danh sách (Lấy từ SQL Server)
        public IActionResult Index()
        {
            // SELECT * FROM NhanVien
            var danhSachNV = _context.NhanVien.ToList();
            return View(danhSachNV);
        }

        // 2. Màn hình Thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // 3. Xử lý Thêm mới (Lưu vào SQL Server)
        [HttpPost]
        public IActionResult Create(NhanVien nv)
        {
            // Set giá trị mặc định nếu null
            if (nv.NgayVaoCongTy == DateTime.MinValue) nv.NgayVaoCongTy = DateTime.Now;
            if (nv.NgaySinh == DateTime.MinValue) nv.NgaySinh = DateTime.Now.AddYears(-20);

            // Kiểm tra trùng mã NV
            if (_context.NhanVien.Any(x => x.MaNhanVien == nv.MaNhanVien))
            {
                ModelState.AddModelError("", "Mã nhân viên đã tồn tại!");
                return View(nv);
            }

            // INSERT INTO NhanVien...
            _context.NhanVien.Add(nv);
            _context.SaveChanges(); // Lệnh này mới thực sự lưu xuống DB

            return RedirectToAction("Index");
        }

        // 4. Xóa nhân viên (Từ SQL Server)
        public IActionResult Delete(string id)
        {
            var nv = _context.NhanVien.Find(id);
            if (nv != null)
            {
                _context.NhanVien.Remove(nv);
                _context.SaveChanges(); // DELETE FROM NhanVien...
            }
            return RedirectToAction("Index");
        }
    }
}