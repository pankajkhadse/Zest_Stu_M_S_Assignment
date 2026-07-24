import React from 'react';
import { NavLink } from 'react-router-dom';
import { FaHome, FaUserGraduate, FaChartBar, FaCog } from 'react-icons/fa';

const Sidebar = () => {
  const menuItems = [
    { path: '/', icon: FaHome, label: 'Dashboard' },
    { path: '/students', icon: FaUserGraduate, label: 'Students' },
    { path: '/statistics', icon: FaChartBar, label: 'Statistics' },
  ];

  return (
    <aside className="fixed left-0 w-64 h-full bg-white shadow-lg top-16">
      <nav className="p-4">
        <ul className="space-y-2">
          {menuItems.map((item) => (
            <li key={item.path}>
              <NavLink
                to={item.path}
                className={({ isActive }) =>
                  `flex items-center px-4 py-3 rounded-lg transition-colors duration-200 ${
                    isActive
                      ? 'bg-blue-50 text-blue-600'
                      : 'text-gray-600 hover:bg-gray-50'
                  }`
                }
              >
                <item.icon className="w-5 h-5 mr-3" />
                {item.label}
              </NavLink>
            </li>
          ))}
        </ul>
      </nav>
    </aside>
  );
};

export default Sidebar;