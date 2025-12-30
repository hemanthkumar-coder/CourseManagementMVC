using CourseManagement.Models;
using CourseManagement.Services;
using CourseManagement.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace CourseManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCourseController : Controller
    {
        private readonly ICourseService _courseService;

        public AdminCourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllAsync(includeDeleted: true);
            return View(courses);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Course course, IFormFile image)
        {

            if (image != null)
            {
                var imageUrl = await UtiityClass.SaveImage(image);
                course.ImageUrl = "/uploads/" + imageUrl;
            }
            

            await _courseService.CreateAsync(course);
            TempData["message"] = "Course Created";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            
            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Course course)
        {
            if (!ModelState.IsValid)
                return View(course);
            
            await _courseService.UpdateAsync(course);
            TempData["message"] = "Course Edited";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _courseService.SoftDeleteAsync(id);
            TempData["Message"] = "Course Deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
