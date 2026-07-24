import React, { useState, useEffect } from 'react';
import { studentApi } from '../../api/studentApi';
import { FaUserGraduate, FaUserCheck, FaUserTimes, FaChartLine } from 'react-icons/fa';

const Dashboard = () => {
  const [stats, setStats] = useState({
    totalStudents: 0,
    activeStudents: 0,
    deletedStudents: 0,
    courseDistribution: [],
    averageAge: 0,
  });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchStats();
  }, []);

  const fetchStats = async () => {
    try {
      const response = await studentApi.getStatistics();
      if (response.success) {
        setStats(response.data);
      }
    } catch (error) {
      console.error('Failed to fetch stats:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-gray-500">Loading statistics...</div>
      </div>
    );
  }

  const statCards = [
    {
      title: 'Total Students',
      value: stats.totalStudents,
      icon: FaUserGraduate,
      color: 'bg-blue-500',
    },
    {
      title: 'Active Students',
      value: stats.activeStudents,
      icon: FaUserCheck,
      color: 'bg-green-500',
    },
    {
      title: 'Deleted Students',
      value: stats.deletedStudents,
      icon: FaUserTimes,
      color: 'bg-red-500',
    },
    {
      title: 'Average Age',
      value: stats.averageAge?.toFixed(1) || 0,
      icon: FaChartLine,
      color: 'bg-purple-500',
    },
  ];

  return (
    <div className="p-6">
      <h1 className="mb-6 text-2xl font-bold text-gray-900">Dashboard</h1>

      <div className="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-4">
        {statCards.map((stat, index) => (
          <div key={index} className="card">
            <div className="flex items-center">
              <div className={`p-3 rounded-lg ${stat.color}`}>
                <stat.icon className="text-white" size={24} />
              </div>
              <div className="ml-4">
                <p className="text-sm text-gray-600">{stat.title}</p>
                <p className="text-2xl font-bold text-gray-900">{stat.value}</p>
              </div>
            </div>
          </div>
        ))}
      </div>

      {stats.courseDistribution && stats.courseDistribution.length > 0 && (
        <div className="mt-8 card">
          <h2 className="mb-4 text-lg font-semibold text-gray-900">
            Course Distribution
          </h2>
          <div className="space-y-3">
            {stats.courseDistribution.map((course) => (
              <div key={course.course}>
                <div className="flex justify-between text-sm">
                  <span className="text-gray-700">{course.course}</span>
                  <span className="text-gray-900">{course.count} students</span>
                </div>
                <div className="w-full h-2 mt-1 bg-gray-200 rounded-full">
                  <div
                    className="h-2 bg-blue-500 rounded-full"
                    style={{
                      width: `${(course.count / stats.totalStudents) * 100}%`,
                    }}
                  />
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
};

export default Dashboard;