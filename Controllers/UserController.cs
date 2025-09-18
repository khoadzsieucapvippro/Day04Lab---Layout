using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Day04Lab_Layout.Models;

namespace YourProject.Controllers
{
    public class UserController : Controller
    {
        private static readonly List<User> _users = new List<User>
        {
            new User { Id = 1, FullName = "Nguyen Van An", Email = "a@example.com", Role = "Admin", Status = "Hoạt động", CreatedAt = DateTime.Now.AddMonths(-6), AvatarUrl = "/images/admin-avatar.png" },
            new User { Id = 2, FullName = "Trần Thị Bich", Email = "b@example.com", Role = "User", Status = "Khoá", CreatedAt = DateTime.Now.AddMonths(-3), AvatarUrl = "/images/user2.png" },
            new User { Id = 3, FullName = "Lê Văn Quan", Email = "c@example.com", Role = "Moderator", Status = "Chờ duyệt", CreatedAt = DateTime.Now.AddMonths(-1), AvatarUrl = "/images/user3.png" },
        };

        public IActionResult Index()
        {
            return View(_users);
        }

        public IActionResult Details(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }
    }
}
