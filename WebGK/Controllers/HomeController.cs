using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebGK.Models;

namespace WebGK.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private const int PageSize = 5;

        public HomeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalCourses = await _context.Courses.CountAsync();

            var courses = await _context.Courses
                .OrderBy(c => c.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCourses / PageSize);

            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("STUDENT"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var enrolledCourseIds = await _context.Enrollments
                        .Where(e => e.UserId == user.Id)
                        .Select(e => e.CourseId)
                        .ToListAsync();

                    ViewBag.EnrolledCourseIds = enrolledCourseIds;
                }
            }

            return View(courses);
        }
    }
}