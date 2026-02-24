using backend_task.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend_task.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // Add specific repositories if needed, or use generic
        IGenericRepository<Student> Students { get; }
        IGenericRepository<Course> Courses { get; }
        IGenericRepository<User> Users { get; }
        
        Task<int> CompleteAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
