using Microsoft.EntityFrameworkCore;
using Todo.Domain.Entities;
using Todo.Domain.Repositories;
using Todo.Infrastructure.Data;

namespace Todo.Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly TodoDbContext _db;

        public TodoRepository(TodoDbContext db)
        {
            _db = db;
        }

        public async Task<TodoItem?> GetByIdAsync(Guid id)
        {
            return await _db.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<TodoItem>> GetAllAsync()
        {
            return await _db.TodoItems.ToListAsync();
        }

        public async Task AddAsync(TodoItem item)
        {
            _db.TodoItems.Add(item);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(TodoItem item)
        {
            _db.TodoItems.Update(item);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
            if (entity != null)
            {
                _db.TodoItems.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }
    }
}
