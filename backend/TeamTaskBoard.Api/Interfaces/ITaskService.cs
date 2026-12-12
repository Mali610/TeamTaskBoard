
using TeamTaskBoard.Api.DTOs;

namespace TeamTaskBoard.Api.Interfaces;

public interface ITaskService
{
    Task<List<TaskResponseDto>?> GetTasksAsync(
        int projectId,
        string firebaseUid,
        string? status,
        string? priority,
        string? search,
        int page,
        int pageSize
    );

    Task<TaskResponseDto?> CreateTaskAsync(
        int projectId,
        string firebaseUid,
        CreateTaskDto dto
    );

    Task<TaskResponseDto?> UpdateTaskAsync(
        int taskId,
        string firebaseUid,
        CreateTaskDto dto
    );

    Task<bool> DeleteTaskAsync(
        int taskId,
        string firebaseUid
    );
}
