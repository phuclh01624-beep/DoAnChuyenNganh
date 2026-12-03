using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

public class BepController : Controller
{
    private readonly AppDbContext _context;

    public BepController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Hiển thị giao diện Bếp (Không cần truyền Model, AJAX sẽ tự lo)
    public IActionResult Index()
    {
        return View();
    }

    // 2. API: Cập nhật trạng thái cho TỪNG MÓN (Moi -> DangLam -> Xong)
    [HttpPost]
    public async Task<IActionResult> CapNhatTrangThaiMon(int maDonHang, int maMon, string trangThai)
    {
        string trangThaiCu = trangThai == "DangLam" ? "Moi" : "DangLam";

        var chiTiet = await _context.ChiTietDonHangs
            .FirstOrDefaultAsync(ct => ct.MaDonHang == maDonHang && ct.MaMon == maMon && (ct.TrangThai == trangThaiCu || string.IsNullOrEmpty(ct.TrangThai)));

        if (chiTiet != null)
        {
            chiTiet.TrangThai = trangThai;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        return Json(new { success = false, message = "Không tìm thấy món ăn phù hợp!" });
    }

    [HttpGet]
    public async Task<IActionResult> GetData()
    {
        var donHangs = await _context.DonHangs
            .Include(d => d.Ban)
            .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.MonAn)
            .Where(d => d.TrangThai == "DangPhucVu" && d.ChiTietDonHangs.Any())
            .ToListAsync();

        var dsMon = donHangs.SelectMany(d => d.ChiTietDonHangs.Select(ct => {

            // Lấy thời gian của Món. Nếu dữ liệu cũ bị Null thì lấy tạm thời gian của Đơn
            DateTime thoiGianThucTe = ct.ThoiGianDat ?? d.NgayGioDatHang;

            return new
            {
                maDonHang = d.MaDonHang,
                tenBan = d.Ban != null ? d.Ban.TenBan : "Bàn ?",

                // TÍNH PHÚT CHỜ DỰA TRÊN THỜI GIAN GỌI TỪNG MÓN
                phutCho = (int)(DateTime.Now - thoiGianThucTe).TotalMinutes,

                // Thuộc tính ẩn dùng để sắp xếp
                thoiGianDat = thoiGianThucTe,

                maMon = ct.MaMon,
                tenMon = ct.MonAn != null ? ct.MonAn.TenMon : "Món ?",
                soLuong = ct.SoLuong,
                trangThaiMon = string.IsNullOrEmpty(ct.TrangThai) ? "Moi" : ct.TrangThai,

                // 1: Đang nấu, 2: Mới gọi, 3: Xong
                uuTien = (ct.TrangThai == "DangLam") ? 1 :
                         (string.IsNullOrEmpty(ct.TrangThai) || ct.TrangThai == "Moi") ? 2 : 3
            };
        }))
        .Where(m => m.trangThaiMon != "DaPhucVu")
        .OrderBy(m => m.uuTien)
        // ĐÃ SỬA LẠI SẮP XẾP: Cùng ưu tiên thì ai GỌI TRƯỚC (Thời gian nhỏ hơn) xếp lên trước!
        .ThenBy(m => m.thoiGianDat)
        .ToList();

        return Json(new
        {
            soMonMoi = dsMon.Count(x => x.trangThaiMon == "Moi"),
            soMonDangLam = dsMon.Count(x => x.trangThaiMon == "DangLam"),
            soMonHoanThanh = dsMon.Count(x => x.trangThaiMon == "Xong"),
            tongMon = dsMon.Count,
            dsMon = dsMon
        });
    }
}