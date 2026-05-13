using System.ComponentModel.DataAnnotations;
using TodoApi.Models.Enums;

namespace TodoApi.DTOs;

public class CreateTaskDto
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; }

    public DateTime DataVencimento { get; set; }
}