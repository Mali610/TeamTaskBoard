import { useEffect, useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { Navbar } from '../components/Navbar';
import { createProject, fetchProjects } from '../services/api';
import type { Project } from '../types/models';

export function ProjectsPage() {
  const [projects, setProjects] = useState<Project[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [formError, setFormError] = useState<string | null>(null);
  const [creating, setCreating] = useState(false);

  async function reloadProjects() {
    setLoading(true);
    setError(null);
    try {
      const data = await fetchProjects();
      setProjects(data);
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Failed to load projects.'
      );
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    let active = true;
    fetchProjects()
      .then((data) => {
        if (!active) return;
        setProjects(data);
        setError(null);
        setLoading(false);
      })
      .catch((err: unknown) => {
        if (!active) return;
        setError(
          err instanceof Error ? err.message : 'Failed to load projects.'
        );
        setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  async function handleCreateProject(e: FormEvent) {
    e.preventDefault();
    setFormError(null);

    if (name.trim().length < 2) {
      setFormError('Project name must be at least 2 characters.');
      return;
    }

    setCreating(true);
    try {
      const created = await createProject({
        name: name.trim(),
        description: description.trim() || undefined,
      });
      setProjects((prev) => [created, ...prev]);
      setName('');
      setDescription('');
    } catch (err) {
      setFormError(
        err instanceof Error ? err.message : 'Failed to create project.'
      );
    } finally {
      setCreating(false);
    }
  }

  return (
    <>
      <Navbar />
      <main className="container">
        <div className="page-header">
          <h1>Your Projects</h1>
        </div>

        <section className="card" style={{ marginBottom: '1.5rem' }}>
          <h2 style={{ marginTop: 0, fontSize: '1.1rem' }}>Create a Project</h2>
          {formError && <div className="error-banner">{formError}</div>}

          <form className="form-stack" onSubmit={handleCreateProject}>
            <div className="form-row">
              <div className="field">
                <label htmlFor="project-name">Project Name *</label>
                <input
                  id="project-name"
                  type="text"
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  placeholder="e.g. Website Redesign"
                  maxLength={150}
                  required
                />
              </div>

              <div className="field">
                <label htmlFor="project-desc">Description</label>
                <input
                  id="project-desc"
                  type="text"
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  placeholder="Short summary (optional)"
                  maxLength={2000}
                />
              </div>
            </div>

            <div>
              <button
                type="submit"
                className="btn btn-primary"
                disabled={creating}
              >
                {creating ? 'Creating...' : 'Create Project'}
              </button>
            </div>
          </form>
        </section>

        {error && (
          <div className="error-banner">
            {error}{' '}
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => void reloadProjects()}
              style={{ marginLeft: '0.5rem' }}
            >
              Retry
            </button>
          </div>
        )}

        {loading ? (
          <div className="center-state">Loading projects...</div>
        ) : projects.length === 0 ? (
          <div className="card empty-state">
            No projects yet. Create your first project above to get started.
          </div>
        ) : (
          <div className="projects-grid">
            {projects.map((project) => (
              <article key={project.id} className="card project-card">
                <div>
                  <h3>{project.name}</h3>
                  <p>{project.description || 'No description provided.'}</p>
                </div>
                <div
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                  }}
                >
                  <span className="project-meta">
                    Created {new Date(project.createdAt).toLocaleDateString()}
                  </span>
                  <Link
                    to={`/projects/${project.id}`}
                    state={{ projectName: project.name }}
                    className="btn btn-primary btn-sm"
                  >
                    Open Board
                  </Link>
                </div>
              </article>
            ))}
          </div>
        )}
      </main>
    </>
  );
}
