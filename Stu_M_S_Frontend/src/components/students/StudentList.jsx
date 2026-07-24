import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { useStudents } from '../../hooks/useStudents';
import StudentCard from './StudentCard';
import StudentFilters from './StudentFilters';
import LoadingSpinner from '../common/LoadingSpinner';
import { FaPlus } from 'react-icons/fa';

const StudentList = () => {
  const {
    students,
    loading,
    includeDeleted,
    setIncludeDeleted,
    softDeleteStudent,
    permanentDeleteStudent,
    restoreStudent,
  } = useStudents();

  const [filterCourse, setFilterCourse] = useState('');
  const [filterAgeRange, setFilterAgeRange] = useState({ min: '', max: '' });

  const filteredStudents = students.filter((student) => {
    let match = true;
    if (filterCourse) {
      match = match && student.course.toLowerCase().includes(filterCourse.toLowerCase());
    }
    if (filterAgeRange.min) {
      match = match && student.age >= parseInt(filterAgeRange.min);
    }
    if (filterAgeRange.max) {
      match = match && student.age <= parseInt(filterAgeRange.max);
    }
    return match;
  });

  if (loading) {
    return <LoadingSpinner />;
  }

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Students</h1>
          <p className="text-sm text-gray-600">
            Total: {filteredStudents.length} students
          </p>
        </div>
        <Link
          to="/students/add"
          className="flex items-center btn-primary"
        >
          <FaPlus className="mr-2" />
          Add Student
        </Link>
      </div>

      <StudentFilters
        filterCourse={filterCourse}
        setFilterCourse={setFilterCourse}
        filterAgeRange={filterAgeRange}
        setFilterAgeRange={setFilterAgeRange}
        includeDeleted={includeDeleted}
        setIncludeDeleted={setIncludeDeleted}
      />

      {filteredStudents.length === 0 ? (
        <div className="py-12 text-center card">
          <p className="text-gray-500">No students found</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3">
          {filteredStudents.map((student) => (
            <StudentCard
              key={student.id}
              student={student}
              onSoftDelete={softDeleteStudent}
              onPermanentDelete={permanentDeleteStudent}
              onRestore={restoreStudent}
            />
          ))}
        </div>
      )}
    </div>
  );
};

export default StudentList;