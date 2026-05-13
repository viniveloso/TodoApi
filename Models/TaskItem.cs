using System.ComponentModel.DataAnnotations;
using TodoApi.Models.Enums;


namespace TodoApi.Models;

public class TaskItem
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pendente;

    public DateTime DueDate { get; set; }
}