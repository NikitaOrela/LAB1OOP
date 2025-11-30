using UniversityManagementSystem.Core.Entities;
using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Services
{
    public class CourseService
    {
        private List<Course> _courses;
        private List<Teacher> _teachers;
        private List<Student> _students;

        public CourseService()
        {
            _courses = new List<Course>();
            _teachers = new List<Teacher>();
            _students = new List<Student>();
        }

        // Курсы
        public void AddCourse(Course course)
        {
            if (_courses.Any(c => c.CourseId == course.CourseId))
            {
                throw new ArgumentException($"Course with ID {course.CourseId} already exists");
            }
            _courses.Add(course);
        }

        public bool RemoveCourse(string courseId)
        {
            var course = _courses.FirstOrDefault(c => c.CourseId == courseId);
            if (course != null)
            {
                // Удаляем курс у преподавателя
                if (course.AssignedTeacher != null)
                {
                    course.AssignedTeacher.AssignedCourses.Remove(course);
                }

                // Удаляем курс у студентов
                foreach (var student in course.EnrolledStudents.ToList())
                {
                    course.RemoveStudent(student);
                }

                _courses.Remove(course);
                return true;
            }
            return false;
        }

        public Course? GetCourseById(string courseId)  // Добавляем ?
        {
            return _courses.FirstOrDefault(c => c.CourseId == courseId);
        }

        public List<Course> GetAllCourses()
        {
            return new List<Course>(_courses);
        }

        public List<Course> GetCoursesByType(CourseType courseType)
        {
            return _courses.Where(c => c.Type == courseType).ToList();
        }

        // Преподаватели
        public void AddTeacher(Teacher teacher)
        {
            if (_teachers.Any(t => t.TeacherId == teacher.TeacherId))
            {
                throw new ArgumentException($"Teacher with ID {teacher.TeacherId} already exists");
            }
            _teachers.Add(teacher);
        }

        public bool RemoveTeacher(string teacherId)
        {
            var teacher = _teachers.FirstOrDefault(t => t.TeacherId == teacherId);
            if (teacher != null)
            {
                // Убираем преподавателя с курсов
                foreach (var course in teacher.AssignedCourses.ToList())
                {
                    course.AssignedTeacher = null;  // Это теперь допустимо
                }
                _teachers.Remove(teacher);
                return true;
            }
            return false;
        }

        public Teacher? GetTeacherById(string teacherId)  // Добавляем ?
        {
            return _teachers.FirstOrDefault(t => t.TeacherId == teacherId);
        }

        public List<Course> GetCoursesByTeacher(string teacherId)
        {
            var teacher = GetTeacherById(teacherId);
            return teacher?.AssignedCourses ?? new List<Course>();
        }

        public void AssignTeacherToCourse(string teacherId, string courseId)
        {
            var teacher = GetTeacherById(teacherId);
            var course = GetCourseById(courseId);

            if (teacher == null)
                throw new ArgumentException($"Teacher with ID {teacherId} not found");

            if (course == null)
                throw new ArgumentException($"Course with ID {courseId} not found");

            course.AssignTeacher(teacher);
        }

        // Студенты
        public void AddStudent(Student student)
        {
            if (_students.Any(s => s.StudentId == student.StudentId))
            {
                throw new ArgumentException($"Student with ID {student.StudentId} already exists");
            }
            _students.Add(student);
        }

        public bool RemoveStudent(string studentId)
        {
            var student = _students.FirstOrDefault(s => s.StudentId == studentId);
            if (student != null)
            {
                // Убираем студента с курсов
                foreach (var course in student.EnrolledCourses.ToList())
                {
                    course.RemoveStudent(student);
                }
                _students.Remove(student);
                return true;
            }
            return false;
        }

        public Student? GetStudentById(string studentId)  // Добавляем ?
        {
            return _students.FirstOrDefault(s => s.StudentId == studentId);
        }

        public void EnrollStudentInCourse(string studentId, string courseId)
        {
            var student = GetStudentById(studentId);
            var course = GetCourseById(courseId);

            if (student == null)
                throw new ArgumentException($"Student with ID {studentId} not found");

            if (course == null)
                throw new ArgumentException($"Course with ID {courseId} not found");

            course.EnrollStudent(student);
        }

        // Статистика
        public int GetTotalCourses() => _courses.Count;
        public int GetTotalTeachers() => _teachers.Count;
        public int GetTotalStudents() => _students.Count;

        public string GetSystemStatistics()
        {
            return $"System Statistics:\n" +
                   $"Total Courses: {GetTotalCourses()}\n" +
                   $"Total Teachers: {GetTotalTeachers()}\n" +
                   $"Total Students: {GetTotalStudents()}\n" +
                   $"Online Courses: {GetCoursesByType(CourseType.Online).Count}\n" +
                   $"Offline Courses: {GetCoursesByType(CourseType.Offline).Count}";
        }
    }
}