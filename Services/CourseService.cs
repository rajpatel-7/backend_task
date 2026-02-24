using AutoMapper;
using backend_task.DTOs;
using backend_task.Models;
using backend_task.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace backend_task.Services
{
    public class CourseService(IUnitOfWork _unitOfWork, IMapper _mapper, ILogger<CourseService> _logger, IMemoryCache _cache) : ICourseService
    {
        private const string CacheKey = "CoursesList";

        public async Task<IEnumerable<CourseResponseDTO>> GetAllCoursesAsync()
        {
            if (_cache.TryGetValue(CacheKey, out IEnumerable<CourseResponseDTO>? cachedCourses))
            {
                return cachedCourses!;
            }

            var courses = await _unitOfWork.Courses.GetAllAsync();
            var mappedCourses = _mapper.Map<IEnumerable<CourseResponseDTO>>(courses);

            _cache.Set(CacheKey, mappedCourses, TimeSpan.FromMinutes(10));
            return mappedCourses;
        }

        public async Task<CourseResponseDTO?> GetCourseByIdAsync(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null) return null;
            return _mapper.Map<CourseResponseDTO>(course);
        }

        public async Task<CourseResponseDTO> CreateCourseAsync(CourseCreateDTO courseDto)
        {
            var course = _mapper.Map<Course>(courseDto);

            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.CompleteAsync();
            _cache.Remove(CacheKey);
            
            return _mapper.Map<CourseResponseDTO>(course);
        }

        public async Task UpdateCourseAsync(int id, CourseUpdateDTO courseDto)
        {
            var existingCourse = await _unitOfWork.Courses.GetByIdAsync(id);
            if (existingCourse == null) throw new KeyNotFoundException("Course not found.");

            _mapper.Map(courseDto, existingCourse);

            _unitOfWork.Courses.Update(existingCourse);
            await _unitOfWork.CompleteAsync();
            _cache.Remove(CacheKey);
        }

        public async Task DeleteCourseAsync(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);
            if (course == null) throw new KeyNotFoundException("Course not found.");

            _unitOfWork.Courses.Remove(course);
            await _unitOfWork.CompleteAsync();
            _cache.Remove(CacheKey);
        }
    }
}
