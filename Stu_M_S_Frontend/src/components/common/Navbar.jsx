import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { FaUserCircle, FaSignOutAlt, FaBars } from 'react-icons/fa';

const Navbar = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [isMenuOpen, setIsMenuOpen] = useState(false);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="fixed top-0 left-0 right-0 z-50 bg-blue-600 shadow-lg">
      <div className="px-4 mx-auto max-w-7xl sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          <div className="flex items-center">
            <button
              className="p-2 text-white lg:hidden"
              onClick={() => setIsMenuOpen(!isMenuOpen)}
            >
              <FaBars size={20} />
            </button>
            <Link to="/" className="text-xl font-bold text-white">
              🎓 Student MS
            </Link>
          </div>

          <div className="flex items-center space-x-4">
            <span className="text-sm text-blue-100">
              Welcome, {user?.userName || 'Admin'}
            </span>
            <button
              onClick={handleLogout}
              className="flex items-center px-3 py-2 text-sm text-white transition-colors rounded-lg hover:bg-blue-700"
            >
              <FaSignOutAlt className="mr-2" />
              Logout
            </button>
          </div>
        </div>
      </div>
    </nav>
  );
};

export default Navbar;