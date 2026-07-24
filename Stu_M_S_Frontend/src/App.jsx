import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { Toaster } from 'react-hot-toast';
import { AuthProvider, useAuth } from './context/AuthContext';
import Layout from './components/common/Layout';
import Login from './components/auth/Login';
import Register from './components/auth/Register';
import StudentList from './components/students/StudentList';
import StudentDetails from './components/students/StudentDetails';
import AddStudent from './components/students/AddStudent'; // ✅ Import
import EditStudent from './components/students/EditStudent'; // ✅ Import
import Dashboard from './components/dashboard/Dashboard';
import LoadingSpinner from './components/common/LoadingSpinner';

const PrivateRoute = ({ children }) => {
  const { isAuthenticated, loading } = useAuth();

  if (loading) {
    return <LoadingSpinner />;
  }

  return isAuthenticated ? children : <Navigate to="/login" />;
};

const AppRoutes = () => {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/register" element={<Register />} />
      <Route
        path="/"
        element={
          <PrivateRoute>
            <Layout>
              <Dashboard />
            </Layout>
          </PrivateRoute>
        }
      />
      <Route
        path="/students"
        element={
          <PrivateRoute>
            <Layout>
              <StudentList />
            </Layout>
          </PrivateRoute>
        }
      />
      {/* ✅ Add Student Route */}
      <Route
        path="/students/add"
        element={
          <PrivateRoute>
            <Layout>
              <AddStudent />
            </Layout>
          </PrivateRoute>
        }
      />
      {/* ✅ Edit Student Route */}
      <Route
        path="/students/edit/:id"
        element={
          <PrivateRoute>
            <Layout>
              <EditStudent />
            </Layout>
          </PrivateRoute>
        }
      />
      {/* ✅ Student Details Route */}
      <Route
        path="/students/:id"
        element={
          <PrivateRoute>
            <Layout>
              <StudentDetails />
            </Layout>
          </PrivateRoute>
        }
      />
      <Route
        path="/statistics"
        element={
          <PrivateRoute>
            <Layout>
              <Dashboard />
            </Layout>
          </PrivateRoute>
        }
      />
      <Route path="*" element={<Navigate to="/" />} />
    </Routes>
  );
};

const App = () => {
  return (
    <AuthProvider>
      <Router>
        <AppRoutes />
        <Toaster
          position="top-right"
          toastOptions={{
            duration: 3000,
            style: {
              background: '#363636',
              color: '#fff',
            },
          }}
        />
      </Router>
    </AuthProvider>
  );
};

export default App;