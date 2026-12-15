
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class MovieController : Controller
{
    public IActionResult Index()
    {
        return Content("Danh sách phim - Người dùng đã đăng nhập");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return Content("Trang thêm phim - Chỉ Admin được truy cập");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        return Content("Trang sửa phim - ID: " + id);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        return Content("Trang xóa phim - ID: " + id);
    }
}
