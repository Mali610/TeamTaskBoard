import { useEffect, useState, type FormEvent } from 'react';
import {
  addDoc,
  collection,
  onSnapshot,
  orderBy,
  query,
  serverTimestamp,
} from 'firebase/firestore';
import { useAuth } from '../context/useAuth';
import { db } from '../lib/firebase';
import type { TaskComment, TaskItem } from '../types/models';

interface TaskDetailsPanelProps {
  task: TaskItem;
  onClose: () => void;
}

export function TaskDetailsPanel({ task, onClose }: TaskDetailsPanelProps) {
  const { user } = useAuth();
  const [comments, setComments] = useState<TaskComment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [newComment, setNewComment] = useState('');
  const [sending, setSending] = useState(false);

  // Live Firestore listener on tasks/{taskId}/comments subcollection.
  useEffect(() => {
    const commentsRef = collection(db, 'tasks', String(task.id), 'comments');
    const commentsQuery = query(commentsRef, orderBy('createdAt', 'asc'));

    const unsubscribe = onSnapshot(
      commentsQuery,
      (snapshot) => {
        const loaded: TaskComment[] = snapshot.docs.map((doc) => {
          const data = doc.data();
          return {
            id: doc.id,
            text: typeof data.text === 'string' ? data.text : '',
            authorEmail:
              typeof data.authorEmail === 'string'
                ? data.authorEmail
                : 'Unknown',
            authorUid: typeof data.authorUid === 'string' ? data.authorUid : '',
            createdAt: data.createdAt?.toDate ? data.createdAt.toDate() : null,
          };
        });
        setComments(loaded);
        setError(null);
        setLoading(false);
      },
      (err) => {
        setError(err.message || 'Failed to subscribe to comments.');
        setLoading(false);
      }
    );

    // Stop listening when the panel closes or task changes.
    return () => unsubscribe();
  }, [task.id]);

  async function handleAddComment(e: FormEvent) {
    e.preventDefault();
    const trimmed = newComment.trim();
    if (!trimmed || !user) return;

    setSending(true);
    setError(null);
    try {
      const commentsRef = collection(db, 'tasks', String(task.id), 'comments');
      await addDoc(commentsRef, {
        text: trimmed,
        authorEmail: user.email ?? 'Anonymous',
        authorUid: user.uid,
        createdAt: serverTimestamp(),
      });
      setNewComment('');
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Failed to post comment.'
      );
    } finally {
      setSending(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div
        className="card modal-card"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="modal-header">
          <h2>{task.title}</h2>
          <button
            type="button"
            className="btn btn-secondary btn-sm"
            onClick={onClose}
          >
            Close
          </button>
        </div>

        <div className="task-meta" style={{ marginBottom: '0.75rem' }}>
          <span className={`badge badge-${task.priority.toLowerCase()}`}>
            {task.priority}
          </span>
          <span>Status: {task.status}</span>
          {task.dueDate && <span>Due: {task.dueDate.slice(0, 10)}</span>}
          {task.assignee && <span>Assignee: {task.assignee}</span>}
        </div>

        <p style={{ marginTop: 0, color: 'var(--muted)', fontSize: '0.92rem' }}>
          {task.description || 'No description provided.'}
        </p>

        <hr style={{ border: 'none', borderTop: '1px solid var(--border)' }} />

        <h3 style={{ margin: '0.75rem 0 0.25rem', fontSize: '1rem' }}>
          Live Comments
        </h3>

        {error && <div className="error-banner">{error}</div>}

        {loading ? (
          <div className="center-state" style={{ padding: '1rem' }}>
            Loading comments...
          </div>
        ) : comments.length === 0 ? (
          <div className="empty-state" style={{ padding: '1rem' }}>
            No comments yet. Start the discussion below.
          </div>
        ) : (
          <div className="comments-list">
            {comments.map((comment) => (
              <div key={comment.id} className="comment-item">
                <div className="comment-meta">
                  <strong>{comment.authorEmail}</strong>
                  <span>
                    {comment.createdAt
                      ? comment.createdAt.toLocaleString()
                      : 'Just now'}
                  </span>
                </div>
                <p className="comment-text">{comment.text}</p>
              </div>
            ))}
          </div>
        )}

        <form className="form-stack" onSubmit={handleAddComment}>
          <div className="field">
            <label htmlFor="new-comment">Add a comment</label>
            <textarea
              id="new-comment"
              rows={2}
              value={newComment}
              onChange={(e) => setNewComment(e.target.value)}
              placeholder="Write a comment... (updates live for everyone)"
              required
            />
          </div>
          <div className="modal-footer">
            <button
              type="submit"
              className="btn btn-primary"
              disabled={sending || !newComment.trim()}
            >
              {sending ? 'Posting...' : 'Post Comment'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
