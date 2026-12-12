namespace TeamTaskBoard.Api.DTOs;

public class OverdueByUserReportDto
{
    public string Assignee { get; set; } = string.Empty;

    public long OverdueCount { get; set; }
}
