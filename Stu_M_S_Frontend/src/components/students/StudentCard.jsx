import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { FaEdit, FaTrash, FaUndo, FaUserGraduate, FaEye } from 'react-icons/fa';
import { format } from 'date-fns';

const StudentCard = ({
  student,
  onSoftDelete,
  onPermanentDelete,
  onRestore,
}) => {
  const [showActions, setShowActions] = useState(false);

  return (
    <div
      className={`card hover:shadow-lg transition-shadow duration-200 ${
        student.isDeleted ? 'opacity-60 bg-gray-100' : ''
      }`}
      onMouseEnter={() => setShowActions(true)}
      onMouseLeave={() => setShowActions(false)}
    >
      <div className="flex items-start justify-between">
        <Link to={`/students/${student.id}`} className="flex-1">
          <div className="flex items-center">
            <div className="flex items-center justify-center w-12 h-12 bg-blue-100 rounded-full">
              <FaUserGraduate className="text-xl text-blue-600" />
            </div>
            <div className="ml-3">
              <h3 className="text-lg font-semibold text-gray-900 hover:text-blue-600">
                {student.name}
              </h3>
              <p className="text-sm text-gray-600">{student.email}</p>
            </div>
          </div>
        </Link>
        {student.isDeleted && (
          <span className="px-2 py-1 text-xs text-red-600 bg-red-100 rounded-full">
            Deleted
          </span>
        )}
      </div>

      <div className="mt-4 space-y-2">
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Age:</span>
          <span className="font-medium text-gray-900">{student.age}</span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Course:</span>
          <span className="font-medium text-gray-900">{student.course}</span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Status:</span>
          <span
            className={`font-medium ${
              student.isActive ? 'text-green-600' : 'text-red-600'
            }`}
          >
            {student.isActive ? 'Active' : 'Inactive'}
          </span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Created:</span>
          <span className="text-gray-900">
            {format(new Date(student.createdDate), 'dd/MM/yyyy')}
          </span>
        </div>
        {student.createdByUserName && (
          <div className="flex justify-between text-sm">
            <span className="text-gray-600">Created by:</span>
            <span className="text-gray-900">{student.createdByUserName}</span>
          </div>
        )}
      </div>

      {showActions && (
        <div className="flex justify-end gap-2 mt-4 pt-4 border-t">
          <Link
            to={`/students/${student.id}`}
            className="p-2 text-blue-600 transition-colors rounded-lg hover:bg-blue-50"
            title="View Details"
          >
            <FaEye />
          </Link>
          {!student.isDeleted ? (
            <>
              <Link
                to={`/students/edit/${student.id}`}
                className="p-2 text-blue-600 transition-colors rounded-lg hover:bg-blue-50"
                title="Edit"
              >
                <FaEdit />
              </Link>
              <button
                onClick={() => onSoftDelete(student.id)}
                className="p-2 text-red-600 transition-colors rounded-lg hover:bg-red-50"
                title="Soft Delete"
              >
                <FaTrash />
              </button>
            </>
          ) : (
            <>
              <button
                onClick={() => onRestore(student.id)}
                className="p-2 text-green-600 transition-colors rounded-lg hover:bg-green-50"
                title="Restore"
              >
                <FaUndo />
              </button>
              <button
                onClick={() => {
                  if (
                    window.confirm(
                      `Are you sure you want to permanently delete ${student.name}?`
                    )
                  ) {
                    onPermanentDelete(student.id);
                  }
                }}
                className="p-2 text-red-600 transition-colors rounded-lg hover:bg-red-50"
                title="Permanent Delete"
              >
                <FaTrash className="text-red-700" />
              </button>
            </>
          )}
        </div>
      )}
    </div>
  );
};

export default StudentCard;