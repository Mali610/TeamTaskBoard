using TeamTaskBoard.Api.DTOs;

namespace TeamTaskBoard.Api.Interfaces;

public interface IReportService
{
    Task<List<OverdueByUserReportDto>> GetOverdueByUserAsync(
        string firebaseUid
    );
}
