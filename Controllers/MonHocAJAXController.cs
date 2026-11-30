using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnTap1.Models;

namespace OnTap1.Controllers
{
    public class MonHocAJAXController : Controller
    {
        private qlhvContext db = new qlhvContext();
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> XemDS_MonHoc()
        {
            List<Monhoc> list= await db.Monhocs.ToListAsync();
            return PartialView(list);
        }
        public async Task<IActionResult> Xoa_MonHoc(string id)
        {
            Monhoc? mh = await db.Monhocs.FindAsync(id);
            if (mh == null) return Json(new { success = false, message = "Không tìm thấy môn học!" });
            try
            {
                db.Monhocs.Remove(mh);
                await db.SaveChangesAsync();
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (DbUpdateException)
            {
                return Json(new { success = false, message = "Môn học này không thể xóa do còn tồn tại quan hệ với bảng khác." });
            }
        }
        public async Task<IActionResult> Them_MonHoc([FromBody] Monhoc data)
        {
            try
            {
                db.Monhocs.Add(data);
                await db.SaveChangesAsync();
                return Json(new { success = true, message= "Thêm thành công!" });
            }
            catch (DbUpdateException)
            {
                return Json(new { success = false, message= "Thêm thất bại!" });
            }
        }
    }
}
