using Todo.Application.Services;
using Todo.Domain.Entities;
using Todo.Domain.Repositories;

namespace Todo.Application.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repository;

        public TodoService(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<TodoItem> CreateAsync(string title, string description)
        {
            var item = new TodoItem(title, description);
            await _repository.AddAsync(item);
            return item;
        }

        public Task<List<TodoItem>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<TodoItem?> GetByIdAsync(Guid id)
        {
            return _repository.GetByIdAsync(id);
        }

        public async Task<bool> MarkCompletedAsync(Guid id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null)
                return false;

            item.MarkCompleted();
            await _repository.UpdateAsync(item);
            return true;
        }

        public async Task<bool> UpdateAsync(Guid id, string title, string description)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null)
                return false;

            item.Update(title, description);
            await _repository.UpdateAsync(item);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null)
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
