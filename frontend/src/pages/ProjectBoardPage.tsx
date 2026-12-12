import { useEffect, useState } from 'react';
import { Link, useLocation, useParams } from 'react-router-dom';
import { Navbar } from '../components/Navbar';
import { TaskDetailsPanel } from '../components/TaskDetailsPanel';
import { TaskFormModal } from '../components/TaskFormModal';
import {
  createTask,
  deleteTask,
  fetchTasks,
  updateTask,
} from '../services/api';
import type {
  TaskInput,
  TaskItem,
  TaskPriority,
  TaskStatus,
} from '../types/models';

const COLUMNS: TaskStatus[] = ['To Do', 'In Progress', 'Done'];
const PAGE_SIZE = 50;

function isTaskOverdue(task: TaskItem): boolean {
  if (!task.dueDate || task.status === 'Done') return false;
  const now = new Date();
  const today = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;
  return task.dueDate.slice(0, 10) < today;
}

export function ProjectBoardPage() {
  const { projectId } = useParams();
  const location = useLocation();
  const numericProjectId = Number(projectId);
  const projectName =
    (location.state as { projectName?: string } | null)?.projectName ??
    `Project #${projectId}`;

  const isValidProjectId =
    Number.isInteger(numericProjectId) && numericProjectId > 0;

  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [error, setError] = useState<string | null>(null);

  const [search, setSearch] = useState('');
  const [priorityFilter, setPriorityFilter] = useState<TaskPriority | ''>('');
  const [page, setPage] = useState(1);

  const queryKey = `${numericProjectId}|${priorityFilter}|${search}|${page}`;
  const [loadedKey, setLoadedKey] = useState<string | null>(null);
  const loading = isValidProjectId && loadedKey !== queryKey;

  const [showModal, setShowModal] = useState(false);
  const [editingTask, setEditingTask] = useState<TaskItem | null>(null);
  const [selectedTask, setSelectedTask] = useState<TaskItem | null>(null);
  const [busyTaskId, setBusyTaskId] = useState<number | null>(null);

  useEffect(() => {
    if (!isValidProjectId) {
      return;
    }

    const controller = new AbortController();

    fetchTasks(
      numericProjectId,
      {
        priority: priorityFilter,
        search,
        page,
        pageSize: PAGE_SIZE,
      },
      controller.signal
    )
      .then((data) => {
        setTasks(data);
        setError(null);
        setLoadedKey(queryKey);
      })
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === 'AbortError') {
          return;
        }
        setError(
          err instanceof Error ? err.message : 'Failed to load tasks.'
        );
        setLoadedKey(queryKey);
      });

    return () => controller.abort();
  }, [isValidProjectId, numericProjectId, priorityFilter, search, page, queryKey]);

  async function handleSaveTask(input: TaskInput) {
    if (editingTask) {
      const updated = await updateTask(editingTask.id, input);
      setTasks((prev) =>
        prev.map((t) => (t.id === updated.id ? updated : t))
      );
    } else {
      const created = await createTask(numericProjectId, input);
      setTasks((prev) => [created, ...prev]);
    }
  }

  async function handleStatusChange(task: TaskItem, newStatus: TaskStatus) {
    setBusyTaskId(task.id);
    setError(null);
    try {
      const updated = await updateTask(task.id, {
        title: task.title,
        description: task.description ?? undefined,
        status: newStatus,
        priority: task.priority,
        dueDate: task.dueDate ? task.dueDate.slice(0, 10) : null,
        assignee: task.assignee ?? undefined,
      });
      setTasks((prev) =>
        prev.map((t) => (t.id === updated.id ? updated : t))
      );
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Failed to move task.'
      );
    } finally {
      setBusyTaskId(null);
    }
  }

  async function handleDeleteTask(taskId: number) {
    if (!window.confirm('Delete this task?')) return;

    setBusyTaskId(taskId);
    setError(null);
    try {
      await deleteTask(taskId);
      setTasks((prev) => prev.filter((t) => t.id !== taskId));
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Failed to delete task.'
      );
    } finally {
      setBusyTaskId(null);
    }
  }

  return (
    <>
      <Navbar />
      <main className="container">
        <div className="page-header">
          <div>
            <Link to="/projects" style={{ fontSize: '0.85rem' }}>
              ← Back to Projects
            </Link>
            <h1>{projectName}</h1>
          </div>
          <button
            type="button"
            className="btn btn-primary"
            onClick={() => {
              setEditingTask(null);
              setShowModal(true);
            }}
          >
            + Add Task
          </button>
        </div>

        <div className="filters-bar">
          <input
            type="search"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value);
              setPage(1);
            }}
            placeholder="Search tasks by title..."
            aria-label="Search tasks by title"
          />

          <select
            value={priorityFilter}
            onChange={(e) => {
              setPriorityFilter(e.target.value as TaskPriority | '');
              setPage(1);
            }}
            aria-label="Filter by priority"
          >
            <option value="">All Priorities</option>
            <option value="High">High</option>
            <option value="Medium">Medium</option>
            <option value="Low">Low</option>
          </select>
        </div>

        {!isValidProjectId && (
          <div className="error-banner">Invalid project ID.</div>
        )}
        {error && <div className="error-banner">{error}</div>}

        {loading ? (
          <div className="center-state">Loading tasks...</div>
        ) : (
          <div className="kanban-board">
            {COLUMNS.map((columnStatus) => {
              const columnTasks = tasks.filter(
                (task) => task.status === columnStatus
              );

              return (
                <section key={columnStatus} className="kanban-column">
                  <div className="kanban-column-header">
                    <h2>{columnStatus}</h2>
                    <span className="column-count">{columnTasks.length}</span>
                  </div>

                  {columnTasks.length === 0 ? (
                    <div className="empty-state" style={{ padding: '1.25rem 0.5rem' }}>
                      No tasks in {columnStatus}
                    </div>
                  ) : (
                    <div className="task-list">
                      {columnTasks.map((task) => (
                        <article key={task.id} className="task-card">
                          <div className="task-card-top">
                            <button
                              type="button"
                              className="task-title-btn"
                              onClick={() => setSelectedTask(task)}
                            >
                              {task.title}
                            </button>
                            <span
                              className={`badge badge-${task.priority.toLowerCase()}`}
                            >
                              {task.priority}
                            </span>
                          </div>

                          {task.description && (
                            <p className="task-desc">{task.description}</p>
                          )}

                          <div className="task-meta">
                            {task.dueDate && (
                              <span
                                className={
                                  isTaskOverdue(task) ? 'overdue-tag' : ''
                                }
                              >
                                Due: {task.dueDate.slice(0, 10)}
                                {isTaskOverdue(task) ? ' (Overdue)' : ''}
                              </span>
                            )}
                            {task.assignee && (
                              <span>Assignee: {task.assignee}</span>
                            )}
                          </div>

                          <div className="task-actions">
                            <select
                              className="status-select"
                              aria-label={`Change status for ${task.title}`}
                              value={task.status}
                              disabled={busyTaskId === task.id}
                              onChange={(e) =>
                                void handleStatusChange(
                                  task,
                                  e.target.value as TaskStatus
                                )
                              }
                            >
                              {COLUMNS.map((s) => (
                                <option key={s} value={s}>
                                  {s}
                                </option>
                              ))}
                            </select>

                            <div className="task-btn-group">
                              <button
                                type="button"
                                className="btn btn-secondary btn-sm"
                                onClick={() => setSelectedTask(task)}
                              >
                                Details
                              </button>
                              <button
                                type="button"
                                className="btn btn-secondary btn-sm"
                                disabled={busyTaskId === task.id}
                                onClick={() => {
                                  setEditingTask(task);
                                  setShowModal(true);
                                }}
                              >
                                Edit
                              </button>
                              <button
                                type="button"
                                className="btn btn-danger btn-sm"
                                disabled={busyTaskId === task.id}
                                onClick={() => void handleDeleteTask(task.id)}
                              >
                                Delete
                              </button>
                            </div>
                          </div>
                        </article>
                      ))}
                    </div>
                  )}
                </section>
              );
            })}
          </div>
        )}

        {!loading && (page > 1 || tasks.length === PAGE_SIZE) && (
          <div className="pagination-bar">
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              disabled={page <= 1}
              onClick={() => setPage((p) => Math.max(1, p - 1))}
            >
              Previous
            </button>
            <span>Page {page}</span>
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              disabled={tasks.length < PAGE_SIZE}
              onClick={() => setPage((p) => p + 1)}
            >
              Next
            </button>
          </div>
        )}
      </main>

      {showModal && (
        <TaskFormModal
          initialTask={editingTask}
          onClose={() => {
            setShowModal(false);
            setEditingTask(null);
          }}
          onSubmit={handleSaveTask}
        />
      )}

      {selectedTask && (
        <TaskDetailsPanel
          key={selectedTask.id}
          task={selectedTask}
          onClose={() => setSelectedTask(null)}
        />
      )}
    </>
  );
}
