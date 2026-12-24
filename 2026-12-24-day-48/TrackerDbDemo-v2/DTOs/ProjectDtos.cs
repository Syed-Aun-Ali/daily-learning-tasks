namespace TrackerDbDemo.DTOs;

public record CreateProjectRequest(string Name, string? Description);

public record UpdateProjectRequest(string Name, string? Description);

public record ProjectSummaryDto(
    int Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    int TotalTasks,
    int CompletedTasks
);

public record ProjectDetailDto(
    int Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    List<TaskDto> Tasks
);
