using backend_task.DTOs;

namespace backend_task.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDTO>> GetAllStudentsAsync();
        Task<StudentResponseDTO?> GetStudentByIdAsync(int id);
        Task<StudentResponseDTO> CreateStudentAsync(StudentCreateDTO studentDto);
        Task UpdateStudentAsync(int id, StudentUpdateDTO studentDto);
        Task DeleteStudentAsync(int id);
    }
}
