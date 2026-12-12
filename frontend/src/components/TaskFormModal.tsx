import { useState, type FormEvent } from 'react';
import type {
  TaskInput,
  TaskItem,
  TaskPriority,
  TaskStatus,
} from '../types/models';

interface TaskFormModalProps {
  initialTask: TaskItem | null;
  onClose: () => void;
  onSubmit: (input: TaskInput) => Promise<void>;
}

function getTodayDateString(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

export function TaskFormModal({
  initialTask,
  onClose,
  onSubmit,
}: TaskFormModalProps) {
  const existingDueDate = initialTask?.dueDate
    ? initialTask.dueDate.slice(0, 10)
    : '';

  const [title, setTitle] = useState(initialTask?.title ?? '');
  const [description, setDescription] = useState(
    initialTask?.description ?? ''
  );
  const [status, setStatus] = useState<TaskStatus>(
    initialTask?.status ?? 'To Do'
  );
  const [priority, setPriority] = useState<TaskPriority>(
    initialTask?.priority ?? 'Medium'
  );
  const [dueDate, setDueDate] = useState(existingDueDate);
  const [assignee, setAssignee] = useState(initialTask?.assignee ?? '');

  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);

    if (title.trim().length < 2) {
      setError('Task title is required (minimum 2 characters).');
      return;
    }

    const today = getTodayDateString();
    const dueDateChanged = dueDate !== existingDueDate;
    if (dueDate && (!initialTask || dueDateChanged) && dueDate < today) {
      setError('Due date cannot be in the past.');
      return;
    }

    if (assignee.trim() && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(assignee.trim())) {
      setError('Assignee must be a valid email address.');
      return;
    }

    setSaving(true);
    try {
      await onSubmit({
        title: title.trim(),
        description: description.trim() || undefined,
        status,
        priority,
        dueDate: dueDate || null,
        assignee: assignee.trim() || undefined,
      });
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to save task.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div
        className="card modal-card"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="modal-header">
          <h2>{initialTask ? 'Edit Task' : 'New Task'}</h2>
          <button
            type="button"
            className="btn btn-secondary btn-sm"
            onClick={onClose}
          >
            Close
          </button>
        </div>

        {error && <div className="error-banner">{error}</div>}

        <form className="form-stack" onSubmit={handleSubmit} noValidate>
          <div className="field">
            <label htmlFor="task-title">Title *</label>
            <input
              id="task-title"
              type="text"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              placeholder="What needs to be done?"
              maxLength={200}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="task-desc">Description</label>
            <textarea
              id="task-desc"
              rows={3}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Add details (optional)"
              maxLength={2000}
            />
          </div>

          <div className="form-row">
            <div className="field">
              <label htmlFor="task-status">Status</label>
              <select
                id="task-status"
                value={status}
                onChange={(e) => setStatus(e.target.value as TaskStatus)}
              >
                <option value="To Do">To Do</option>
                <option value="In Progress">In Progress</option>
                <option value="Done">Done</option>
              </select>
            </div>

            <div className="field">
              <label htmlFor="task-priority">Priority</label>
              <select
                id="task-priority"
                value={priority}
                onChange={(e) => setPriority(e.target.value as TaskPriority)}
              >
                <option value="Low">Low</option>
                <option value="Medium">Medium</option>
                <option value="High">High</option>
              </select>
            </div>
          </div>

          <div className="form-row">
            <div className="field">
              <label htmlFor="task-due">Due Date</label>
              <input
                id="task-due"
                type="date"
                value={dueDate}
                min={initialTask && existingDueDate ? undefined : getTodayDateString()}
                onChange={(e) => setDueDate(e.target.value)}
              />
            </div>

            <div className="field">
              <label htmlFor="task-assignee">Assignee (email)</label>
              <input
                id="task-assignee"
                type="email"
                value={assignee}
                onChange={(e) => setAssignee(e.target.value)}
                placeholder="teammate@example.com"
                maxLength={255}
              />
            </div>
          </div>

          <div className="modal-footer">
            <button
              type="button"
              className="btn btn-secondary"
              onClick={onClose}
            >
              Cancel
            </button>
            <button
              type="submit"
              className="btn btn-primary"
              disabled={saving}
            >
              {saving ? 'Saving...' : initialTask ? 'Save Changes' : 'Add Task'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
