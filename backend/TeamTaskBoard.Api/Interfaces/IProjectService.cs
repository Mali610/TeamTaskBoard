
using TeamTaskBoard.Api.DTOs;

namespace TeamTaskBoard.Api.Interfaces;

public interface IProjectService
{
    Task<List<ProjectResponseDto>> GetProjectsAsync(
        string firebaseUid
    );

    Task<ProjectResponseDto> CreateProjectAsync(
        string firebaseUid,
        string email,
        CreateProjectDto dto
    );
}
