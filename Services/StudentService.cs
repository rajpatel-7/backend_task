using AutoMapper;
using backend_task.DTOs;
using backend_task.Models;
using backend_task.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace backend_task.Services
{
    public class StudentService(IUnitOfWork _unitOfWork, IMapper _mapper, ILogger<StudentService> _logger, IMemoryCache _cache) : IStudentService
    {
        private const string CacheKey = "StudentsList";

        public async Task<IEnumerable<StudentResponseDTO>> GetAllStudentsAsync()
        {
            if (_cache.TryGetValue(CacheKey, out IEnumerable<StudentResponseDTO>? cachedStudents))
            {
                _logger.LogInformation("Students retrieved from cache.");
                return cachedStudents!;
            }

            _logger.LogInformation("Retrieving students from database.");
            var students = await _unitOfWork.Students.GetAllAsync();
            var mappedStudents = _mapper.Map<IEnumerable<StudentResponseDTO>>(students);

            _cache.Set(CacheKey, mappedStudents, TimeSpan.FromMinutes(10)); // Cache for 10 minutes
            return mappedStudents;
        }

        public async Task<StudentResponseDTO?> GetStudentByIdAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return null;
            return _mapper.Map<StudentResponseDTO>(student);
        }

        public async Task<StudentResponseDTO> CreateStudentAsync(StudentCreateDTO studentDto)
        {
            var student = _mapper.Map<Student>(studentDto);

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _unitOfWork.Students.AddAsync(student);
                await _unitOfWork.CompleteAsync();
                await transaction.CommitAsync();

                _cache.Remove(CacheKey); // Invalidate cache
                _logger.LogInformation("Student created with ID {Id}", student.Id);
                
                return _mapper.Map<StudentResponseDTO>(student);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error occurred while creating a student.");
                throw;
            }
        }

        public async Task UpdateStudentAsync(int id, StudentUpdateDTO studentDto)
        {
            var existingStudent = await _unitOfWork.Students.GetByIdAsync(id);
            if (existingStudent == null) throw new KeyNotFoundException("Student not found.");

            _mapper.Map(studentDto, existingStudent);

            _unitOfWork.Students.Update(existingStudent);
            await _unitOfWork.CompleteAsync();
            _cache.Remove(CacheKey);
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) throw new KeyNotFoundException("Student not found.");

            _unitOfWork.Students.Remove(student);
            await _unitOfWork.CompleteAsync();
            _cache.Remove(CacheKey);
        }
    }
}
