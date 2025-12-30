using CourseManagement.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/courses")]
public class CourseApiController : ControllerBase
{
    public readonly ICourseService _courseService;
    public CourseApiController(ICourseService courseService)
    {
        _courseService = courseService;
    }
    [HttpGet]
    public async Task<IActionResult> GetCourses()
    {
        var courses = await _courseService.GetAllAsync();
        return Ok(courses);
    }
}
