using ToDoApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ToDoApi.Repositories
{
    public interface ITasksRepository
    {
        Task<List<Tasks>> GetAllAsync(int userId);
        Task<Tasks?> GetByIdAsync(int id);
        Task<int> AddAsync(Tasks task);
        Task<bool> UpdateAsync(Tasks task);
        Task<bool> DeleteAsync(int id);
    }
}
