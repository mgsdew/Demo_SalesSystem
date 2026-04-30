function Home({ user }) {
  const isAdmin = user?.role == 1; // Assuming role '1' is admin, 0 is regular user

  const stats = [
    {
      title: 'Card Validations',
      value: '1,234',
      icon: <svg xmlns="http://www.w3.org/2000/svg" className="h-8 w-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M3 10h18M7 15h1m4 0h1m-7 4h12a3 3 0 003-3V8a3 3 0 00-3-3H6a3 3 0 00-3 3v8a3 3 0 003 3z" /></svg>,
      color: 'text-primary',
      bgColor: 'bg-primary-content',
    },
    {
      title: 'Total Users',
      value: '56',
      icon: <svg xmlns="http://www.w3.org/2000/svg" className="h-8 w-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.653-.28-1.25-.743-1.679M12 12a3 3 0 100-6 3 3 0 000 6zm-4 6h.01M16 12a3 3 0 100-6 3 3 0 000 6z" /></svg>,
      color: 'text-success',
      bgColor: 'bg-success-content',
      adminOnly: true,
    },
    {
      title: 'Success Rate',
      value: '98.5%',
      icon: <svg xmlns="http://www.w3.org/2000/svg" className="h-8 w-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M13 7h8m0 0v8m0-8l-8 8-4-4-6 6" /></svg>,
      color: 'text-info',
      bgColor: 'bg-info-content',
    },
    {
      title: 'Active Sessions',
      value: '12',
      icon: <svg xmlns="http://www.w3.org/2000/svg" className="h-8 w-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" /></svg>,
      color: 'text-warning',
      bgColor: 'bg-warning-content',
      adminOnly: true,
    },
  ];

  const filteredStats = stats.filter((stat) => !stat.adminOnly || isAdmin);

  return (
    <div>
      <h1 className="text-4xl font-bold mb-2">Welcome, {user?.fullName || user?.username}!</h1>
      <p className="text-base-content mb-8">
        {isAdmin
          ? 'You have administrative access to manage users and monitor system health.'
          : 'Manage your card validations and view your activity.'}
      </p>

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        {filteredStats.map((stat, index) => (
          <div className="card shadow-lg bg-base-100" key={index}>
            <div className="card-body flex-row items-center">
              <div className={`p-3 rounded-full ${stat.bgColor} ${stat.color}`}>
                {stat.icon}
              </div>
              <div className="ml-4">
                <h2 className="card-title text-3xl font-bold">{stat.value}</h2>
                <p className="text-base-content">{stat.title}</p>
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-4 mt-8">
        <div className="card shadow-lg bg-base-100 lg:col-span-2">
          <div className="card-body">
            <h2 className="card-title">Recent Activity</h2>
            <p>Activity chart will be here.</p>
          </div>
        </div>
        <div className="card shadow-lg bg-base-100">
          <div className="card-body">
            <h2 className="card-title">Notifications</h2>
            <p>Notifications will be here.</p>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Home;

