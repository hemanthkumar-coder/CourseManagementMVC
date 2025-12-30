using CourseManagement.Models;

namespace CourseManagement.Services
{
    public interface IEnrollmentService
    {
        Task EnrollAsync(int userId, int courseId);
        Task<List<Course>> GetUserCoursesAsync(int userId);

        Task<List<Course>> GetUserNotRegisteredCourses(int userId);
    }
}
