import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaTimes, FaSpinner } from 'react-icons/fa';
import { studentApi } from '../../api/studentApi';
import toast from 'react-hot-toast';

const AddStudent = () => {
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    name: '',
    email: '',
    age: '',
    course: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
    setError('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    // Validation
    if (!formData.name || !formData.email || !formData.age || !formData.course) {
      setError('All fields are required');
      return;
    }

    if (parseInt(formData.age) < 1 || parseInt(formData.age) > 120) {
      setError('Age must be between 1 and 120');
      return;
    }

    setLoading(true);
    setError('');

    try {
      const response = await studentApi.create(formData);
      if (response.success) {
        toast.success('Student created successfully');
        navigate('/students');
      } else {
        setError(response.message || 'Failed to create student');
        toast.error(response.message || 'Failed to create student');
      }
    } catch (error) {
      setError('Failed to create student');
      toast.error('Failed to create student');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-2xl p-6 mx-auto">
      <div className="card">
        <div className="flex items-center justify-between mb-6">
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Add New Student</h1>
            <p className="text-sm text-gray-500">Fill in the details to add a new student</p>
          </div>
          <button
            onClick={() => navigate('/students')}
            className="p-2 text-gray-500 transition-colors rounded-lg hover:bg-gray-100"
          >
            <FaTimes size={20} />
          </button>
        </div>

        {error && (
          <div className="p-3 mb-4 text-sm text-red-700 bg-red-100 rounded-lg">
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700">
              Full Name *
            </label>
            <input
              type="text"
              name="name"
              value={formData.name}
              onChange={handleChange}
              required
              className="input-field mt-1"
              placeholder="Enter student name"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">
              Email *
            </label>
            <input
              type="email"
              name="email"
              value={formData.email}
              onChange={handleChange}
              required
              className="input-field mt-1"
              placeholder="Enter student email"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">
              Age *
            </label>
            <input
              type="number"
              name="age"
              value={formData.age}
              onChange={handleChange}
              required
              min="1"
              max="120"
              className="input-field mt-1"
              placeholder="Enter age (1-120)"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700">
              Course *
            </label>
            <input
              type="text"
              name="course"
              value={formData.course}
              onChange={handleChange}
              required
              className="input-field mt-1"
              placeholder="Enter course name"
            />
          </div>

          <div className="flex gap-3 pt-4">
            <button
              type="submit"
              disabled={loading}
              className="flex-1 btn-primary disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {loading ? (
                <span className="flex items-center justify-center">
                  <FaSpinner className="mr-2 animate-spin" />
                  Creating...
                </span>
              ) : (
                'Create Student'
              )}
            </button>
            <button
              type="button"
              onClick={() => navigate('/students')}
              className="flex-1 btn-secondary"
            >
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AddStudent;