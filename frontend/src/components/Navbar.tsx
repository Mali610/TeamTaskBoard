import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/useAuth';

export function Navbar() {
  const { user, logOut } = useAuth();
  const navigate = useNavigate();

  async function handleLogout() {
    await logOut();
    navigate('/login');
  }

  return (
    <header className="navbar">
      <div className="navbar-left">
        <NavLink to="/projects" className="brand">
          Team Task Board
        </NavLink>
        <nav className="nav-links">
          <NavLink
            to="/projects"
            className={({ isActive }) =>
              isActive ? 'nav-link active' : 'nav-link'
            }
          >
            Projects
          </NavLink>
          <NavLink
            to="/reports/overdue"
            className={({ isActive }) =>
              isActive ? 'nav-link active' : 'nav-link'
            }
          >
            Overdue Report
          </NavLink>
        </nav>
      </div>

      <div className="navbar-right">
        <span className="user-email">{user?.email}</span>
        <button
          type="button"
          className="btn btn-secondary btn-sm"
          onClick={handleLogout}
        >
          Log out
        </button>
      </div>
    </header>
  );
}
