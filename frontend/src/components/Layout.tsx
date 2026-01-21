import React from 'react';
import { AppBar, Toolbar, Typography, Button, Container, Box } from '@mui/material';
import { Link as RouterLink, useLocation } from 'react-router-dom';
import { Link } from '@mui/material';

const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const location = useLocation();

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            Order Tracking System
          </Typography>
          <Button
            color="inherit"
            component={RouterLink}
            to="/orders"
            sx={{ mr: 2 }}
          >
            Заказы
          </Button>
          <Button
            color="inherit"
            component={RouterLink}
            to="/orders/create"
            sx={{ mr: 2 }}
          >
            Создать заказ
          </Button>
          <Link
            href="http://localhost:15672"
            target="_blank"
            rel="noopener noreferrer"
            color="inherit"
            sx={{ textDecoration: 'none', mr: 2 }}
          >
            <Button color="inherit">
              RabbitMQ
            </Button>
          </Link>
        </Toolbar>
      </AppBar>
      <Box component="main" sx={{ flexGrow: 1 }}>
        {children}
      </Box>
      <Box
        component="footer"
        sx={{
          py: 3,
          px: 2,
          mt: 'auto',
          backgroundColor: (theme) =>
            theme.palette.mode === 'light'
              ? theme.palette.grey[200]
              : theme.palette.grey[800],
        }}
      >
        <Container maxWidth="sm">
          <Typography variant="body2" color="text.secondary" align="center">
            Order Tracking Application • {new Date().getFullYear()}
          </Typography>
        </Container>
      </Box>
    </Box>
  );
};

export default Layout;
