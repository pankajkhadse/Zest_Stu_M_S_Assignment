import React from 'react';

const StudentFilters = ({
  filterCourse,
  setFilterCourse,
  filterAgeRange,
  setFilterAgeRange,
  includeDeleted,
  setIncludeDeleted,
}) => {
  return (
    <div className="grid grid-cols-1 gap-4 p-4 mb-6 bg-white rounded-lg shadow md:grid-cols-4">
      <div>
        <label className="block text-sm font-medium text-gray-700">
          Filter by Course
        </label>
        <input
          type="text"
          value={filterCourse}
          onChange={(e) => setFilterCourse(e.target.value)}
          className="input-field mt-1"
          placeholder="Search course..."
        />
      </div>

      <div>
        <label className="block text-sm font-medium text-gray-700">
          Min Age
        </label>
        <input
          type="number"
          value={filterAgeRange.min}
          onChange={(e) =>
            setFilterAgeRange({ ...filterAgeRange, min: e.target.value })
          }
          className="input-field mt-1"
          placeholder="Min age"
          min="1"
          max="120"
        />
      </div>

      <div>
        <label className="block text-sm font-medium text-gray-700">
          Max Age
        </label>
        <input
          type="number"
          value={filterAgeRange.max}
          onChange={(e) =>
            setFilterAgeRange({ ...filterAgeRange, max: e.target.value })
          }
          className="input-field mt-1"
          placeholder="Max age"
          min="1"
          max="120"
        />
      </div>

      <div className="flex items-end">
        <label className="flex items-center space-x-2">
          <input
            type="checkbox"
            checked={includeDeleted}
            onChange={(e) => setIncludeDeleted(e.target.checked)}
            className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
          />
          <span className="text-sm text-gray-700">Show deleted students</span>
        </label>
      </div>
    </div>
  );
};

export default StudentFilters;