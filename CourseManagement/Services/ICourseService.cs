using CourseManagement.Models;

namespace CourseManagement.Services
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllAsync(bool includeDeleted = false);
        Task<Course?> GetByIdAsync(int id);
        Task CreateAsync(Course course);
        Task UpdateAsync(Course course);
        Task SoftDeleteAsync(int id);
    }
}
