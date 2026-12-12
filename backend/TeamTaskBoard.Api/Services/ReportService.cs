using Microsoft.EntityFrameworkCore;
using TeamTaskBoard.Api.Data;
using TeamTaskBoard.Api.DTOs;
using TeamTaskBoard.Api.Interfaces;

namespace TeamTaskBoard.Api.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OverdueByUserReportDto>> GetOverdueByUserAsync(
        string firebaseUid)
    {
        // Single SQL query using INNER JOIN and GROUP BY.
        // EF Core automatically turns {firebaseUid} into a safe SQL parameter
        // to prevent SQL injection.
        return await _context.Database
            .SqlQuery<OverdueByUserReportDto>($@"
                SELECT
                    COALESCE(NULLIF(TRIM(t.assignee), ''), 'Unassigned') AS Assignee,
                    COUNT(*) AS OverdueCount
                FROM tasks t
                INNER JOIN projects p ON t.project_id = p.id
                INNER JOIN users u ON p.owner_id = u.id
                WHERE u.firebase_uid = {firebaseUid}
                  AND t.status <> 'Done'
                  AND t.due_date IS NOT NULL
                  AND t.due_date < UTC_DATE()
                GROUP BY COALESCE(NULLIF(TRIM(t.assignee), ''), 'Unassigned')
                ORDER BY OverdueCount DESC, Assignee ASC
            ")
            .ToListAsync();
    }
}
