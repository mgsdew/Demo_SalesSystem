import { useState, useEffect, useRef } from 'react';
import { userService } from '../services/api';

function UserManagement() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [deleteDialog, setDeleteDialog] = useState({ open: false, user: null });
  const [editDialog, setEditDialog] = useState({ open: false, user: null });
  const [editForm, setEditForm] = useState({
    firstName: '',
    lastName: '',
    email: '',
    isActive: true,
  });
  const [toasts, setToasts] = useState([]);
  const toastTimersRef = useRef([]);

  const isAdminRole = (role) => role === 1 || role === 'Admin';

  const dismissToast = (id) => {
    setToasts((prev) => prev.filter((toast) => toast.id !== id));
  };

  const addToast = (message, type = 'info') => {
    const id = Date.now() + Math.random();

    setToasts((prev) => [...prev, { id, message, type }]);

    const timerId = setTimeout(() => {
      dismissToast(id);
      toastTimersRef.current = toastTimersRef.current.filter((timer) => timer !== timerId);
    }, 3500);

    toastTimersRef.current.push(timerId);
  };

  const getAuthConfig = () => {
    const token = localStorage.getItem('token');
    if (!token) {
      return null;
    }

    return {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    };
  };

  const fetchUsers = async () => {
    setLoading(true);
    try {
      const authConfig = getAuthConfig();
      if (!authConfig) {
        addToast('Session token is missing. Please login again.', 'error');
        setLoading(false);
        return;
      }

      const response = await userService.getAllUsers(authConfig);
      console.log('Fetched users:', response.data);
      setUsers(response.data);
    } catch (err) {
      console.error('Error fetching users:', err);
      addToast('Failed to load users. Please try again.', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchUsers();

    return () => {
      toastTimersRef.current.forEach((timerId) => clearTimeout(timerId));
      toastTimersRef.current = [];
    };
  }, []);

  const handleDeleteClick = (user) => {
    setDeleteDialog({ open: true, user });
  };

  const handleEditClick = (user) => {
    setEditDialog({ open: true, user });
    setEditForm({
      firstName: user.firstName || '',
      lastName: user.lastName || '',
      email: user.email || '',
      isActive: user.isActive ?? true,
    });
  };

  const handleEditFieldChange = (field, value) => {
    setEditForm((prev) => ({
      ...prev,
      [field]: value,
    }));
  };

  const handleEditCancel = () => {
    setEditDialog({ open: false, user: null });
  };

  const handleEditSave = async () => {
    try {
      const authConfig = getAuthConfig();
      if (!authConfig) {
        addToast('Session token is missing. Please login again.', 'error');
        setEditDialog({ open: false, user: null });
        return;
      }

      await userService.partialUpdateUser(
        editDialog.user.username,
        {
          firstName: editForm.firstName.trim(),
          lastName: editForm.lastName.trim(),
          email: editForm.email.trim(),
          isActive: editForm.isActive,
        },
        authConfig
      );

      addToast(`User "${editDialog.user.username}" updated successfully`, 'success');
      setEditDialog({ open: false, user: null });
      fetchUsers();
    } catch (err) {
      console.error('Error updating user:', err);
      addToast('Failed to update user. Please try again.', 'error');
      setEditDialog({ open: false, user: null });
    }
  };

  const handleDeleteConfirm = async () => {
    try {
      const authConfig = getAuthConfig();
      if (!authConfig) {
        addToast('Session token is missing. Please login again.', 'error');
        setDeleteDialog({ open: false, user: null });
        return;
      }

      await userService.deleteUser(deleteDialog.user.username, authConfig);
      addToast(`User "${deleteDialog.user.username}" deleted successfully`, 'success');
      setDeleteDialog({ open: false, user: null });
      fetchUsers();
    } catch (err) {
      console.error('Error deleting user:', err);
      addToast('Failed to delete user. Please try again.', 'error');
      setDeleteDialog({ open: false, user: null });
    }
  };

  const handleDeleteCancel = () => {
    setDeleteDialog({ open: false, user: null });
  };

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-4xl font-bold">User Management</h1>
          <p className="text-base-content">Manage system users and their profile details</p>
        </div>
        <button className="btn btn-primary btn-circle" onClick={fetchUsers}>
          <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M4 4v5h5M20 20v-5h-5M4 4l16 16" /></svg>
        </button>
      </div>

      {toasts.length > 0 && (
        <div className="toast toast-top toast-end z-50">
          {toasts.map((toast) => (
            <div
              key={toast.id}
              className={`alert shadow-lg ${toast.type === 'success' ? 'alert-success' : toast.type === 'error' ? 'alert-error' : 'alert-info'}`}
            >
              <span>{toast.message}</span>
              <button className="btn btn-xs btn-ghost" onClick={() => dismissToast(toast.id)}>
                x
              </button>
            </div>
          ))}
        </div>
      )}

      {loading ? (
        <div className="flex justify-center py-4">
          <span className="loading loading-lg"></span>
        </div>
      ) : (
        <div className="overflow-x-auto">
          <table className="table w-full">
            <thead>
              <tr>
                <th>Username</th>
                <th>Full Name</th>
                <th>Email</th>
                <th>Role</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {users.map((user) => (
                <tr key={user.username}>
                  <td>{user.username}</td>
                  <td>{user.fullName}</td>
                  <td>{user.email}</td>
                  <td>
                    <div className={`badge ${isAdminRole(user.role) ? 'badge-primary' : 'badge-secondary'}`}>
                      {isAdminRole(user.role) ? 'Admin' : 'User'}
                    </div>
                  </td>
                  <td className="space-x-2">
                    <button className="btn" onClick={() => handleEditClick(user)}>
                      Edit
                    </button>
                    {!isAdminRole(user.role) && (
                      <button className="btn btn-error" onClick={() => handleDeleteClick(user)}>
                        Delete
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {deleteDialog.open && (
        <div className="modal modal-open">
          <div className="modal-box">
            <h3 className="font-bold text-lg">Delete User</h3>
            <p className="py-4">{`Are you sure you want to delete user "${deleteDialog.user.username}"?`}</p>
            <div className="modal-action">
              <button className="btn" onClick={handleDeleteCancel}>Cancel</button>
              <button className="btn btn-error" onClick={handleDeleteConfirm}>Delete</button>
            </div>
          </div>
        </div>
      )}

      {editDialog.open && (
        <div className="modal modal-open">
          <div className="modal-box">
            <h3 className="font-bold text-lg">Edit User</h3>
            <p className="py-2 text-sm text-base-content/70">
              {`Editing ${editDialog.user.username} (${isAdminRole(editDialog.user.role) ? 'Admin' : 'User'})`}
            </p>

            <div className="space-y-3 mt-2">
              <label className="form-control w-full">
                <span className="label-text">First Name</span>
                <input
                  type="text"
                  className="input input-bordered w-full"
                  value={editForm.firstName}
                  onChange={(e) => handleEditFieldChange('firstName', e.target.value)}
                />
              </label>

              <label className="form-control w-full">
                <span className="label-text">Last Name</span>
                <input
                  type="text"
                  className="input input-bordered w-full"
                  value={editForm.lastName}
                  onChange={(e) => handleEditFieldChange('lastName', e.target.value)}
                />
              </label>

              <label className="form-control w-full">
                <span className="label-text">Email</span>
                <input
                  type="email"
                  className="input input-bordered w-full"
                  value={editForm.email}
                  onChange={(e) => handleEditFieldChange('email', e.target.value)}
                />
              </label>

              <label className="label cursor-pointer justify-start gap-3">
                <input
                  type="checkbox"
                  className="checkbox"
                  checked={editForm.isActive}
                  onChange={(e) => handleEditFieldChange('isActive', e.target.checked)}
                />
                <span className="label-text">Active user</span>
              </label>
            </div>

            <div className="modal-action">
              <button className="btn" onClick={handleEditCancel}>Cancel</button>
              <button className="btn btn-primary" onClick={handleEditSave}>Save</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default UserManagement;

