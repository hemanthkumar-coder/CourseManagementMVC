using static System.Net.Mime.MediaTypeNames;

namespace CourseManagement.Utility
{
    public class UtiityClass
    {
        public async  static Task<string> SaveImage(IFormFile file)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine("wwwroot/uploads", fileName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }
    }
}
