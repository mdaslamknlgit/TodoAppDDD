using Todo.Domain.Entities;

namespace Todo.Application.Services
{
    public interface ITodoService
    {
        Task<TodoItem> CreateAsync(string title, string description);
        Task<List<TodoItem>> GetAllAsync();
        Task<TodoItem?> GetByIdAsync(Guid id);
        Task<bool> MarkCompletedAsync(Guid id);
        Task<bool> UpdateAsync(Guid id, string title, string description);
        Task<bool> DeleteAsync(Guid id);
    }
}
