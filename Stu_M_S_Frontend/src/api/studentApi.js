import axiosInstance from './axiosConfig';

export const studentApi = {
  getAll: async (includeDeleted = false) => {
    const response = await axiosInstance.get('/api/student', {
      params: { includeDeleted },
    });
    return response.data;
  },

  getById: async (id) => {
    const response = await axiosInstance.get(`/api/student/${id}`);
    return response.data;
  },

  create: async (studentData) => {
    const response = await axiosInstance.post('/api/student', studentData);
    return response.data;
  },

  update: async (id, studentData) => {
    const response = await axiosInstance.put(`/api/student/${id}`, studentData);
    return response.data;
  },

  softDelete: async (id) => {
    const response = await axiosInstance.delete(`/api/student/soft-delete/${id}`);
    return response.data;
  },

  permanentDelete: async (id) => {
    const response = await axiosInstance.delete(`/api/student/permanent-delete/${id}`);
    return response.data;
  },

  restore: async (id) => {
    const response = await axiosInstance.put(`/api/student/restore/${id}`);
    return response.data;
  },

  getByCourse: async (course) => {
    const response = await axiosInstance.get(`/api/student/course/${course}`);
    return response.data;
  },

  getByAgeRange: async (minAge, maxAge) => {
    const response = await axiosInstance.get('/api/student/age-range', {
      params: { minAge, maxAge },
    });
    return response.data;
  },

  getStatistics: async () => {
    const response = await axiosInstance.get('/api/student/statistics');
    return response.data;
  },
};