using TodoApi.Models;
using TodoApi.Models.Enums;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<TaskItem>> GetByFilterAsync(
        TaskItemStatus? status,
        DateTime? dueDate)
    {
        return await _repository.GetByFilterAsync(status, dueDate);
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        task.Id = Guid.NewGuid();

        await _repository.AddAsync(task);

        await _repository.SaveChangesAsync();

        return task;
    }

    public async Task<bool> UpdateAsync(Guid id, TaskItem task)
    {
        var existingTask = await _repository.GetByIdAsync(id);

        if (existingTask is null)
            return false;

        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.Status = task.Status;
        existingTask.DueDate = task.DueDate;

        _repository.Update(existingTask);

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existingTask = await _repository.GetByIdAsync(id);

        if (existingTask is null)
            return false;

        _repository.Delete(existingTask);

        await _repository.SaveChangesAsync();

        return true;
    }
}