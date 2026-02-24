using AutoMapper;
using backend_task.DTOs;
using backend_task.Models;
using backend_task.Repositories;
using Microsoft.Extensions.Logging;

namespace backend_task.Services
{
    public class UserService(IUnitOfWork _unitOfWork, IMapper _mapper, ILogger<UserService> _logger) : IUserService
    {

        public async Task<UserResponseDTO> RegisterUserAsync(UserRegisterDTO userDto)
        {
            var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Email == userDto.Email);
            if (existingUsers.Any())
            {
                throw new InvalidOperationException("User with this email already exists.");
            }

            var user = _mapper.Map<User>(userDto);
            // In a real application, you would hash the password here (e.g., BCrypt).
            user.Password = userDto.Password; 

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("New user registered: {Email}", user.Email);
            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<UserResponseDTO?> LoginUserAsync(UserLoginDTO loginDto)
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == loginDto.Email && u.Password == loginDto.Password);
            var user = users.FirstOrDefault();
            
            if (user == null)
            {
                _logger.LogWarning("Failed login attempt for email: {Email}", loginDto.Email);
                return null;
            }

            _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);
            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<UserResponseDTO?> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return null;
            return _mapper.Map<UserResponseDTO>(user);
        }
    }
}
