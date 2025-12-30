using CourseManagement.Data;
using CourseManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly AppDbContext _context;

        public EnrollmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task EnrollAsync(int userId, int courseId)
        {
            var exists = await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (exists) return;

            _context.Enrollments.Add(new Enrollment
            {
                UserId = userId,
                CourseId = courseId
            });

            await _context.SaveChangesAsync();
        }

        public async Task<List<Course>> GetUserCoursesAsync(int userId)
        {
            return await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Select(e => e.Course)
                .ToListAsync();
        }

        public async Task<List<Course>> GetUserNotRegisteredCourses(int userId)
        {
            var enrolledCourseIds = _context.Enrollments
       .Where(e => e.UserId == userId)
       .Select(e => e.CourseId);

            return await _context.Courses
                .Where(c => !enrolledCourseIds.Contains(c.Id)&&!c.IsDeleted)
                .ToListAsync();
        }
    }
}
