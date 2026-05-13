using TodoApi.Models;
using TodoApi.Models.Enums;

namespace TodoApi.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync();

    Task<TaskItem?> GetByIdAsync(Guid id);

    Task<IEnumerable<TaskItem>> GetByFilterAsync(
        TaskItemStatus? status,
        DateTime? dueDate);

    Task AddAsync(TaskItem task);

    void Update(TaskItem task);

    void Delete(TaskItem task);

    Task SaveChangesAsync();
}