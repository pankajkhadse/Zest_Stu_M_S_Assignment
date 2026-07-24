import React, { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { studentApi } from '../../api/studentApi';
import { FaArrowLeft, FaEdit, FaTrash, FaUndo, FaUserGraduate, FaEnvelope, FaCalendar, FaBook, FaIdCard, FaUser, FaPhone, FaCheck, FaTimes, FaSpinner } from 'react-icons/fa';
import { format } from 'date-fns';
import toast from 'react-hot-toast';

const StudentDetails = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const [student, setStudent] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showDeleteModal, setShowDeleteModal] = useState(false);
  const [showRestoreModal, setShowRestoreModal] = useState(false);
  const [actionLoading, setActionLoading] = useState(false);

  useEffect(() => {
    fetchStudentDetails();
  }, [id]);

  const fetchStudentDetails = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await studentApi.getById(id);
      if (response.success) {
        setStudent(response.data);
      } else {
        setError(response.message || 'Failed to load student details');
        toast.error(response.message || 'Failed to load student details');
      }
    } catch (err) {
      setError('Failed to load student details');
      toast.error('Failed to load student details');
    } finally {
      setLoading(false);
    }
  };

  const handleSoftDelete = async () => {
    setActionLoading(true);
    try {
      const response = await studentApi.softDelete(id);
      if (response.success) {
        toast.success('Student deleted successfully');
        setShowDeleteModal(false);
        await fetchStudentDetails();
      } else {
        toast.error(response.message || 'Failed to delete student');
      }
    } catch (error) {
      toast.error('Failed to delete student');
    } finally {
      setActionLoading(false);
    }
  };

  const handleRestore = async () => {
    setActionLoading(true);
    try {
      const response = await studentApi.restore(id);
      if (response.success) {
        toast.success('Student restored successfully');
        setShowRestoreModal(false);
        await fetchStudentDetails();
      } else {
        toast.error(response.message || 'Failed to restore student');
      }
    } catch (error) {
      toast.error('Failed to restore student');
    } finally {
      setActionLoading(false);
    }
  };

  const handlePermanentDelete = async () => {
    setActionLoading(true);
    try {
      const response = await studentApi.permanentDelete(id);
      if (response.success) {
        toast.success('Student permanently deleted');
        navigate('/students');
      } else {
        toast.error(response.message || 'Failed to permanently delete student');
      }
    } catch (error) {
      toast.error('Failed to permanently delete student');
    } finally {
      setActionLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <div className="flex flex-col items-center space-y-4">
          <FaSpinner className="w-12 h-12 text-blue-600 animate-spin" />
          <p className="text-gray-500">Loading student details...</p>
        </div>
      </div>
    );
  }

  if (error || !student) {
    return (
      <div className="p-6">
        <div className="text-center py-12">
          <div className="text-6xl mb-4">😕</div>
          <h2 className="text-2xl font-semibold text-gray-700 mb-2">Student Not Found</h2>
          <p className="text-gray-500 mb-6">{error || 'The student you are looking for does not exist.'}</p>
          <Link to="/students" className="btn-primary inline-flex items-center">
            <FaArrowLeft className="mr-2" />
            Back to Students
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="p-6">
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center space-x-4">
          <button
            onClick={() => navigate('/students')}
            className="p-2 text-gray-600 transition-colors rounded-lg hover:bg-gray-100"
          >
            <FaArrowLeft size={20} />
          </button>
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Student Details</h1>
            <p className="text-sm text-gray-500">View and manage student information</p>
          </div>
        </div>
        <div className="flex space-x-3">
          {!student.isDeleted ? (
            <>
              <Link
                to={`/students/edit/${student.id}`}
                className="flex items-center px-4 py-2 text-white transition-colors bg-blue-600 rounded-lg hover:bg-blue-700"
              >
                <FaEdit className="mr-2" />
                Edit
              </Link>
              <button
                onClick={() => setShowDeleteModal(true)}
                className="flex items-center px-4 py-2 text-white transition-colors bg-red-600 rounded-lg hover:bg-red-700"
              >
                <FaTrash className="mr-2" />
                Delete
              </button>
            </>
          ) : (
            <>
              <button
                onClick={() => setShowRestoreModal(true)}
                className="flex items-center px-4 py-2 text-white transition-colors bg-green-600 rounded-lg hover:bg-green-700"
              >
                <FaUndo className="mr-2" />
                Restore
              </button>
              <button
                onClick={handlePermanentDelete}
                disabled={actionLoading}
                className="flex items-center px-4 py-2 text-white transition-colors bg-red-700 rounded-lg hover:bg-red-800 disabled:opacity-50"
              >
                {actionLoading ? <FaSpinner className="mr-2 animate-spin" /> : <FaTrash className="mr-2" />}
                Permanent Delete
              </button>
            </>
          )}
        </div>
      </div>

      {/* Status Banner */}
      {student.isDeleted && (
        <div className="p-4 mb-6 text-red-700 bg-red-100 border-l-4 border-red-500 rounded-lg">
          <p className="font-semibold">⚠️ This student has been deleted</p>
          <p className="text-sm">Deleted on {format(new Date(student.deletedAt), 'PPP')}</p>
        </div>
      )}

      {/* Main Content */}
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        {/* Profile Card */}
        <div className="lg:col-span-1">
          <div className="card">
            <div className="flex flex-col items-center text-center">
              <div className="flex items-center justify-center w-24 h-24 bg-blue-100 rounded-full">
                <FaUserGraduate className="text-4xl text-blue-600" />
              </div>
              <h2 className="mt-4 text-xl font-bold text-gray-900">{student.name}</h2>
              <p className="text-gray-500">{student.email}</p>
              <div className="flex items-center mt-2 space-x-2">
                <span className={`px-3 py-1 text-xs font-semibold rounded-full ${
                  student.isActive ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'
                }`}>
                  {student.isActive ? 'Active' : 'Inactive'}
                </span>
                {student.isDeleted && (
                  <span className="px-3 py-1 text-xs font-semibold text-red-700 bg-red-100 rounded-full">
                    Deleted
                  </span>
                )}
              </div>
            </div>

            <div className="mt-6 pt-6 border-t border-gray-200">
              <div className="space-y-3">
                <div className="flex items-center justify-between">
                  <span className="text-sm text-gray-500">Created</span>
                  <span className="text-sm font-medium text-gray-900">
                    {format(new Date(student.createdDate), 'PPP')}
                  </span>
                </div>
                {student.updatedDate && (
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-gray-500">Last Updated</span>
                    <span className="text-sm font-medium text-gray-900">
                      {format(new Date(student.updatedDate), 'PPP')}
                    </span>
                  </div>
                )}
                {student.createdByUserName && (
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-gray-500">Created By</span>
                    <span className="text-sm font-medium text-gray-900">
                      {student.createdByUserName}
                    </span>
                  </div>
                )}
              </div>
            </div>
          </div>
        </div>

        {/* Information Cards */}
        <div className="lg:col-span-2">
          <div className="grid grid-cols-1 gap-6 md:grid-cols-2">
            {/* Personal Information */}
            <div className="card">
              <h3 className="flex items-center mb-4 text-lg font-semibold text-gray-900">
                <FaUser className="mr-2 text-blue-600" />
                Personal Information
              </h3>
              <div className="space-y-3">
                <div>
                  <label className="text-xs font-medium text-gray-500 uppercase">Full Name</label>
                  <p className="text-gray-900">{student.name}</p>
                </div>
                <div>
                  <label className="text-xs font-medium text-gray-500 uppercase">Age</label>
                  <p className="text-gray-900">{student.age} years</p>
                </div>
                <div>
                  <label className="text-xs font-medium text-gray-500 uppercase">Email</label>
                  <div className="flex items-center">
                    <FaEnvelope className="mr-2 text-gray-400" />
                    <a href={`mailto:${student.email}`} className="text-blue-600 hover:underline">
                      {student.email}
                    </a>
                  </div>
                </div>
              </div>
            </div>

            {/* Academic Information */}
            <div className="card">
              <h3 className="flex items-center mb-4 text-lg font-semibold text-gray-900">
                <FaBook className="mr-2 text-blue-600" />
                Academic Information
              </h3>
              <div className="space-y-3">
                <div>
                  <label className="text-xs font-medium text-gray-500 uppercase">Course</label>
                  <div className="flex items-center">
                    <FaBook className="mr-2 text-gray-400" />
                    <p className="text-gray-900">{student.course}</p>
                  </div>
                </div>
                <div>
                  <label className="text-xs font-medium text-gray-500 uppercase">Student ID</label>
                  <div className="flex items-center">
                    <FaIdCard className="mr-2 text-gray-400" />
                    <p className="text-gray-900 font-mono">{student.id}</p>
                  </div>
                </div>
                <div>
                  <label className="text-xs font-medium text-gray-500 uppercase">Status</label>
                  <div className="flex items-center">
                    {student.isActive ? (
                      <FaCheck className="mr-2 text-green-500" />
                    ) : (
                      <FaTimes className="mr-2 text-red-500" />
                    )}
                    <p className="text-gray-900">{student.isActive ? 'Active' : 'Inactive'}</p>
                  </div>
                </div>
              </div>
            </div>

            {/* Statistics */}
            <div className="md:col-span-2">
              <div className="card">
                <h3 className="flex items-center mb-4 text-lg font-semibold text-gray-900">
                  <FaCalendar className="mr-2 text-blue-600" />
                  Timeline
                </h3>
                <div className="relative">
                  <div className="absolute left-4 top-0 h-full w-0.5 bg-gray-200"></div>
                  <div className="space-y-6">
                    <div className="relative pl-10">
                      <div className="absolute left-2 top-1 w-4 h-4 bg-green-500 rounded-full border-2 border-white"></div>
                      <div>
                        <p className="text-sm font-medium text-gray-900">Student Created</p>
                        <p className="text-sm text-gray-500">
                          {format(new Date(student.createdDate), 'PPP p')}
                        </p>
                        {student.createdByUserName && (
                          <p className="text-xs text-gray-400">by {student.createdByUserName}</p>
                        )}
                      </div>
                    </div>
                    {student.updatedDate && (
                      <div className="relative pl-10">
                        <div className="absolute left-2 top-1 w-4 h-4 bg-blue-500 rounded-full border-2 border-white"></div>
                        <div>
                          <p className="text-sm font-medium text-gray-900">Last Updated</p>
                          <p className="text-sm text-gray-500">
                            {format(new Date(student.updatedDate), 'PPP p')}
                          </p>
                        </div>
                      </div>
                    )}
                    {student.deletedAt && (
                      <div className="relative pl-10">
                        <div className="absolute left-2 top-1 w-4 h-4 bg-red-500 rounded-full border-2 border-white"></div>
                        <div>
                          <p className="text-sm font-medium text-gray-900">Deleted</p>
                          <p className="text-sm text-gray-500">
                            {format(new Date(student.deletedAt), 'PPP p')}
                          </p>
                        </div>
                      </div>
                    )}
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Delete Confirmation Modal */}
      {showDeleteModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-50">
          <div className="w-full max-w-md p-6 bg-white rounded-lg shadow-xl">
            <div className="text-center">
              <div className="flex items-center justify-center w-16 h-16 mx-auto mb-4 bg-red-100 rounded-full">
                <FaTrash className="text-2xl text-red-600" />
              </div>
              <h2 className="text-xl font-bold text-gray-900">Delete Student</h2>
              <p className="mt-2 text-gray-600">
                Are you sure you want to delete <strong>{student.name}</strong>? 
                This action can be undone later.
              </p>
              <div className="flex gap-3 mt-6">
                <button
                  onClick={() => setShowDeleteModal(false)}
                  className="flex-1 px-4 py-2 text-gray-700 transition-colors bg-gray-100 rounded-lg hover:bg-gray-200"
                >
                  Cancel
                </button>
                <button
                  onClick={handleSoftDelete}
                  disabled={actionLoading}
                  className="flex-1 px-4 py-2 text-white transition-colors bg-red-600 rounded-lg hover:bg-red-700 disabled:opacity-50"
                >
                  {actionLoading ? (
                    <FaSpinner className="mx-auto animate-spin" />
                  ) : (
                    'Delete'
                  )}
                </button>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Restore Confirmation Modal */}
      {showRestoreModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-50">
          <div className="w-full max-w-md p-6 bg-white rounded-lg shadow-xl">
            <div className="text-center">
              <div className="flex items-center justify-center w-16 h-16 mx-auto mb-4 bg-green-100 rounded-full">
                <FaUndo className="text-2xl text-green-600" />
              </div>
              <h2 className="text-xl font-bold text-gray-900">Restore Student</h2>
              <p className="mt-2 text-gray-600">
                Are you sure you want to restore <strong>{student.name}</strong>?
              </p>
              <div className="flex gap-3 mt-6">
                <button
                  onClick={() => setShowRestoreModal(false)}
                  className="flex-1 px-4 py-2 text-gray-700 transition-colors bg-gray-100 rounded-lg hover:bg-gray-200"
                >
                  Cancel
                </button>
                <button
                  onClick={handleRestore}
                  disabled={actionLoading}
                  className="flex-1 px-4 py-2 text-white transition-colors bg-green-600 rounded-lg hover:bg-green-700 disabled:opacity-50"
                >
                  {actionLoading ? (
                    <FaSpinner className="mx-auto animate-spin" />
                  ) : (
                    'Restore'
                  )}
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default StudentDetails;