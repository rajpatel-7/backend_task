using backend_task.DTOs;

namespace backend_task.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseResponseDTO>> GetAllCoursesAsync();
        Task<CourseResponseDTO?> GetCourseByIdAsync(int id);
        Task<CourseResponseDTO> CreateCourseAsync(CourseCreateDTO courseDto);
        Task UpdateCourseAsync(int id, CourseUpdateDTO courseDto);
        Task DeleteCourseAsync(int id);
    }
}
