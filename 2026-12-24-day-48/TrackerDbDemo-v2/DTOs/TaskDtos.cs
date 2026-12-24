using TrackerDbDemo.Models;
using TaskStatus = TrackerDbDemo.Models.TaskStatus;

namespace TrackerDbDemo.DTOs;

public record CreateTaskRequest(string Title, TaskStatus Status, DateTime? DueDate, int ProjectId);

public record UpdateTaskRequest(string Title, TaskStatus Status, DateTime? DueDate);

public record AssigneeDto(int UserId, string FullName, string Email, DateTime AssignedAt);

public record TaskDto(
    int Id,
    string Title,
    TaskStatus Status,
    DateTime? DueDate,
    int ProjectId,
    string ProjectName,
    List<AssigneeDto> Assignees
);
