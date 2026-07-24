import { useState, useEffect, useCallback } from 'react';
import { studentApi } from '../api/studentApi';
import toast from 'react-hot-toast';

export const useStudents = () => {
  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [includeDeleted, setIncludeDeleted] = useState(false);

  const fetchStudents = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await studentApi.getAll(includeDeleted);
      if (response.success) {
        setStudents(response.data || []);
      } else {
        setError(response.message);
        toast.error(response.message || 'Failed to load students');
      }
    } catch (err) {
      setError('Failed to load students');
      toast.error('Failed to load students');
    } finally {
      setLoading(false);
    }
  }, [includeDeleted]);

  useEffect(() => {
    fetchStudents();
  }, [fetchStudents]);

  const createStudent = async (studentData) => {
    try {
      const response = await studentApi.create(studentData);
      if (response.success) {
        toast.success('Student created successfully');
        await fetchStudents();
        return { success: true, data: response.data };
      } else {
        toast.error(response.message || 'Failed to create student');
        return { success: false, message: response.message };
      }
    } catch (error) {
      toast.error('Failed to create student');
      return { success: false, message: error.message };
    }
  };

  const updateStudent = async (id, studentData) => {
    try {
      const response = await studentApi.update(id, studentData);
      if (response.success) {
        toast.success('Student updated successfully');
        await fetchStudents();
        return { success: true, data: response.data };
      } else {
        toast.error(response.message || 'Failed to update student');
        return { success: false, message: response.message };
      }
    } catch (error) {
      toast.error('Failed to update student');
      return { success: false, message: error.message };
    }
  };

  const softDeleteStudent = async (id) => {
    try {
      const response = await studentApi.softDelete(id);
      if (response.success) {
        toast.success('Student deleted successfully');
        await fetchStudents();
        return { success: true };
      } else {
        toast.error(response.message || 'Failed to delete student');
        return { success: false, message: response.message };
      }
    } catch (error) {
      toast.error('Failed to delete student');
      return { success: false, message: error.message };
    }
  };

  const permanentDeleteStudent = async (id) => {
    try {
      const response = await studentApi.permanentDelete(id);
      if (response.success) {
        toast.success('Student permanently deleted');
        await fetchStudents();
        return { success: true };
      } else {
        toast.error(response.message || 'Failed to permanently delete student');
        return { success: false, message: response.message };
      }
    } catch (error) {
      toast.error('Failed to permanently delete student');
      return { success: false, message: error.message };
    }
  };

  const restoreStudent = async (id) => {
    try {
      const response = await studentApi.restore(id);
      if (response.success) {
        toast.success('Student restored successfully');
        await fetchStudents();
        return { success: true };
      } else {
        toast.error(response.message || 'Failed to restore student');
        return { success: false, message: response.message };
      }
    } catch (error) {
      toast.error('Failed to restore student');
      return { success: false, message: error.message };
    }
  };

  return {
    students,
    loading,
    error,
    includeDeleted,
    setIncludeDeleted,
    fetchStudents,
    createStudent,
    updateStudent,
    softDeleteStudent,
    permanentDeleteStudent,
    restoreStudent,
  };
};