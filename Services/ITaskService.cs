using TodoApi.Models;
using TodoApi.Models.Enums;

namespace TodoApi.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync();

    Task<TaskItem?> GetByIdAsync(Guid id);

    Task<IEnumerable<TaskItem>> GetByFilterAsync(
        TaskItemStatus? status,
        DateTime? dueDate);

    Task<TaskItem> CreateAsync(TaskItem task);

    Task<bool> UpdateAsync(Guid id, TaskItem task);

    Task<bool> DeleteAsync(Guid id);
}