import { useState } from 'react';
import { Outlet, useLocation, Link } from 'react-router-dom';

const DashboardLayout = ({ user, onLogout, sessionWarning }) => {
  const [isSidebarOpen, setSidebarOpen] = useState(false);
  const location = useLocation();

  const handleLogout = () => {
    onLogout();
  };

  const userRole = Number(user?.role) === 1 ? 'Admin' : 'User';

  const menuItems = [
    { text: 'Dashboard', path: '/dashboard', roles: ['User', 'Admin'] }, 
    { text: 'Card Validator', path: '/dashboard/card-validator', roles: ['User', 'Admin'] },
    { text: 'User Management', path: '/dashboard/users', roles: ['Admin'] },
    { text: 'Health Monitor', path: '/dashboard/health', roles: ['Admin'] },
  ];

  const filteredMenuItems = menuItems.filter((item) => item.roles.includes(userRole));

  return (
    <div className="drawer drawer-mobile">
      <input id="my-drawer-2" type="checkbox" className="drawer-toggle" checked={isSidebarOpen} onChange={() => setSidebarOpen(!isSidebarOpen)} />
      <div className="drawer-content flex flex-col">
        {/* Navbar */}
        <div className="navbar bg-base-100 shadow-lg">
          <div className="flex-none">
            <label htmlFor="my-drawer-2" className="btn btn-square btn-ghost drawer-button lg:hidden">
              <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" className="inline-block w-6 h-6 stroke-current"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M4 6h16M4 12h16M4 18h16"></path></svg>
            </label>
          </div>

           <div className="navbar-start">
              <button className="btn btn-ghost text-xl"><Link to="/dashboard">Sales System</Link></button>
            </div>

            <div className="navbar-center hidden lg:flex">
              <ul className="menu menu-horizontal px-1">
                 {filteredMenuItems.map((item) => (
                    <li key={item.text}>
                      <Link
                        to={item.path}
                        className={location.pathname === item.path ? 'active' : ''}
                        onClick={() => setSidebarOpen(false)}
                      >
                        {item.text}
                      </Link>
                    </li>
                  ))}
              </ul>
            </div>
            <div className="navbar-end">
              <div className="dropdown dropdown-end">
                <label tabIndex={0} className="btn btn-ghost btn-circle avatar">
                  <div className="w-10 rounded-full">
                    <img src={`https://i.pravatar.cc/150?u=${user?.username}`} />
                  </div>
                </label>
                <ul tabIndex={0} className="menu menu-compact dropdown-content mt-3 p-2 shadow bg-base-100 rounded-box w-52">
                  <li className="p-2">
                    <p className="font-bold">{user?.fullName}</p>
                    <p className="text-sm text-gray-500">{user?.email}</p>
                  </li>
                  <li className="divider"></li>
                  <li><a onClick={handleLogout}>Logout</a></li>
                </ul>
              </div>
            </div>
        </div>

        {/* Page content here */}
        <main className="flex-1 p-4 lg:p-8 bg-base-200">
          {sessionWarning && (
            <div className="alert alert-warning shadow-lg mb-4">
              <div>
                <svg xmlns="http://www.w3.org/2000/svg" className="stroke-current flex-shrink-0 h-6 w-6" fill="none" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" /></svg>
                <span>{sessionWarning}</span>
              </div>
            </div>
          )}
          <Outlet />
        </main>
      </div>
      <div className="drawer-side">
        <label htmlFor="my-drawer-2" className="drawer-overlay"></label>
        <ul className="menu p-4 w-80 bg-base-100 text-base-content">
          {/* Sidebar content here */}
          <li className="text-xl font-bold p-4">Sales System</li>
          {filteredMenuItems.map((item) => (
            <li key={item.text}>
              <Link
                to={item.path}
                className={location.pathname === item.path ? 'active' : ''}
                onClick={() => setSidebarOpen(false)}
              >
                {item.text}
              </Link>
            </li>
          ))}
        </ul>
      </div>
    </div>
  );
};

export default DashboardLayout;

