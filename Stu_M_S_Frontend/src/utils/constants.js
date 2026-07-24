export const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7295';

export const ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  REGISTER: '/register',
  STUDENTS: '/students',
  STATISTICS: '/statistics',
};

export const COURSES = [
  'Computer Science',
  'Data Science',
  'Artificial Intelligence',
  'Software Engineering',
  'Information Technology',
  'Cybersecurity',
  'Cloud Computing',
  'Digital Marketing',
];

export const PAGINATION = {
  DEFAULT_PAGE: 1,
  DEFAULT_LIMIT: 10,
};