using CourseManagement.Data;
using CourseManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetPagedAsync(string? search, int page, int pageSize)
        {
            var query = _context.Courses.Where(c => !c.IsDeleted);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Title.Contains(search));

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Course>> GetAllAsync(bool includeDeleted = false)
        {
            var query = _context.Courses.AsQueryable();

            if (!includeDeleted)
                query = query.Where(c => !c.IsDeleted);

            return await query.ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task CreateAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            var existingCourse = await _context.Courses.FindAsync(course.Id);
            if (course.Title != null) existingCourse.Title = course.Title;
            existingCourse.Description = course.Description;
            existingCourse.Price = course.Price;
            existingCourse.DurationInHours = course.DurationInHours;
            existingCourse.IsDeleted = false;
            _context.Courses.Update(existingCourse);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return;

            course.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}
