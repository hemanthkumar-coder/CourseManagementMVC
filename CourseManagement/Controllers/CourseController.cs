using CourseManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace CourseManagement.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        public CourseController(ICourseService courseService,IEnrollmentService enrollmentService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var notRegisteredCourses = await _enrollmentService.GetUserNotRegisteredCourses(userId);
                return View(notRegisteredCourses);
            }
            var courses = await _courseService.GetAllAsync();
            return View(courses);
        }


        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        
        public async Task<IActionResult> Enroll(int id)
        {
            if (!User.Identity?.IsAuthenticated??true)
            {
                return RedirectToAction("Index", "Home");
            }
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _enrollmentService.EnrollAsync(userId, id);
            TempData["message"] = "Course Enrolled Successfully";
            return RedirectToAction("MyCourses");
        }

        [Authorize]
        public async Task<IActionResult> MyCourses()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var courses = await _enrollmentService.GetUserCoursesAsync(userId);
            return View(courses);
        }
    }
}
