import { useEffect, useState } from 'react';
import { Navbar } from '../components/Navbar';
import { fetchOverdueReport } from '../services/api';
import type { OverdueReportItem } from '../types/models';

export function OverdueReportPage() {
  const [rows, setRows] = useState<OverdueReportItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  async function reloadReport() {
    setLoading(true);
    setError(null);
    try {
      const data = await fetchOverdueReport();
      setRows(data);
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Failed to load overdue report.'
      );
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    let active = true;
    fetchOverdueReport()
      .then((data) => {
        if (!active) return;
        setRows(data);
        setError(null);
        setLoading(false);
      })
      .catch((err: unknown) => {
        if (!active) return;
        setError(
          err instanceof Error ? err.message : 'Failed to load overdue report.'
        );
        setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  const totalOverdue = rows.reduce((sum, r) => sum + r.overdueCount, 0);

  return (
    <>
      <Navbar />
      <main className="container">
        <div className="page-header">
          <div>
            <h1>Overdue Tasks by Team Member</h1>
            <p style={{ margin: '0.25rem 0 0', color: 'var(--muted)' }}>
              Counts all not-done tasks with a due date before today across your
              projects.
            </p>
          </div>
          <button
            type="button"
            className="btn btn-secondary"
            onClick={() => void reloadReport()}
            disabled={loading}
          >
            Refresh
          </button>
        </div>

        {error && <div className="error-banner">{error}</div>}

        <div className="card">
          {loading ? (
            <div className="center-state">Loading overdue report...</div>
          ) : rows.length === 0 ? (
            <div className="empty-state">
              No overdue tasks found across your projects.
            </div>
          ) : (
            <>
              <p style={{ marginTop: 0, fontWeight: 600 }}>
                Total overdue tasks: {totalOverdue}
              </p>
              <table className="report-table">
                <thead>
                  <tr>
                    <th>Assignee</th>
                    <th>Overdue Tasks</th>
                  </tr>
                </thead>
                <tbody>
                  {rows.map((row) => (
                    <tr key={row.assignee}>
                      <td>{row.assignee}</td>
                      <td>
                        <span className="badge badge-high">
                          {row.overdueCount}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </>
          )}
        </div>
      </main>
    </>
  );
}
