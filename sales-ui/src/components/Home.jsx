import {
  Container,
  Grid,
  Card,
  CardContent,
  Typography,
  Box,
} from '@mui/material';
import {
  Dashboard as DashboardIcon,
  CreditCard,
  People,
  TrendingUp,
} from '@mui/icons-material';

function Home({ user }) {
  const isAdmin = user?.role?.toLowerCase() === 'admin';

  const stats = [
    {
      title: 'Card Validations',
      value: '1,234',
      icon: <CreditCard sx={{ fontSize: 40 }} />,
      color: 'primary.main',
      bgColor: 'primary.light',
    },
    {
      title: 'Total Users',
      value: '56',
      icon: <People sx={{ fontSize: 40 }} />,
      color: 'success.main',
      bgColor: 'success.light',
      adminOnly: true,
    },
    {
      title: 'Success Rate',
      value: '98.5%',
      icon: <TrendingUp sx={{ fontSize: 40 }} />,
      color: 'info.main',
      bgColor: 'info.light',
    },
    {
      title: 'Active Sessions',
      value: '12',
      icon: <DashboardIcon sx={{ fontSize: 40 }} />,
      color: 'warning.main',
      bgColor: 'warning.light',
      adminOnly: true,
    },
  ];

  const filteredStats = stats.filter((stat) => !stat.adminOnly || isAdmin);

  return (
    <Container maxWidth="lg">
      <Typography variant="h4" gutterBottom fontWeight="bold">
        Welcome, {user?.fullName || user?.username}!
      </Typography>
      <Typography variant="body1" color="text.secondary" paragraph>
        {isAdmin
          ? 'You have administrative access to manage users and monitor system health.'
          : 'Manage your card validations and view your activity.'}
      </Typography>

      <Grid container spacing={3} sx={{ mt: 2 }}>
        {filteredStats.map((stat, index) => (
          <Grid item xs={12} sm={6} md={3} key={index}>
            <Card elevation={2}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                  <Box
                    sx={{
                      p: 1.5,
                      borderRadius: 2,
                      bgcolor: stat.bgColor,
                      color: stat.color,
                      mr: 2,
                    }}
                  >
                    {stat.icon}
                  </Box>
                  <Box>
                    <Typography variant="h4" fontWeight="bold">
                      {stat.value}
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                      {stat.title}
                    </Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        ))}
      </Grid>

      <Grid container spacing={3} sx={{ mt: 3 }}>
        <Grid item xs={12} md={8}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Quick Start Guide
              </Typography>
              <Typography variant="body2" color="text.secondary" paragraph>
                Get started with the Sales System:
              </Typography>
              <Box component="ul" sx={{ pl: 2 }}>
                <li>
                  <Typography variant="body2">
                    Use the <strong>Card Validator</strong> to validate credit card numbers
                  </Typography>
                </li>
                {isAdmin && (
                  <>
                    <li>
                      <Typography variant="body2">
                        Manage users in the <strong>User Management</strong> section
                      </Typography>
                    </li>
                    <li>
                      <Typography variant="body2">
                        Monitor system health in the <strong>Health Monitor</strong>
                      </Typography>
                    </li>
                  </>
                )}
                <li>
                  <Typography variant="body2">
                    Your session will automatically expire after 60 minutes of inactivity
                  </Typography>
                </li>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} md={4}>
          <Card sx={{ bgcolor: 'primary.main', color: 'white' }}>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Account Information
              </Typography>
              <Typography variant="body2" paragraph>
                <strong>Username:</strong> {user?.username}
              </Typography>
              <Typography variant="body2" paragraph>
                <strong>Email:</strong> {user?.email}
              </Typography>
              <Typography variant="body2" paragraph>
                <strong>Role:</strong> {user?.role}
              </Typography>
              <Typography variant="body2">
                <strong>Status:</strong> Active
              </Typography>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Container>
  );
}

export default Home;
