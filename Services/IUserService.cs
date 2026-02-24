using backend_task.DTOs;

namespace backend_task.Services
{
    public interface IUserService
    {
        Task<UserResponseDTO> RegisterUserAsync(UserRegisterDTO userDto);
        Task<UserResponseDTO?> LoginUserAsync(UserLoginDTO loginDto);
        Task<UserResponseDTO?> GetUserByIdAsync(int id);
    }
}
