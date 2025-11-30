using UniversityManagementSystem.Core.Entities;
using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Services
{
    public class TeacherService
    {
        private readonly CourseService _courseService;

        public TeacherService(CourseService courseService)
        {
            _courseService = courseService;
        }

        public List<Course> GetTeacherCourses(string teacherId)
        {
            return _courseService.GetCoursesByTeacher(teacherId);
        }

        public List<Course> GetTeacherCoursesByType(string teacherId, CourseType courseType)
        {
            var teacherCourses = GetTeacherCourses(teacherId);
            return teacherCourses.Where(c => c.Type == courseType).ToList();
        }

        public int GetTeacherStudentCount(string teacherId)
        {
            var teacherCourses = GetTeacherCourses(teacherId);
            return teacherCourses.Sum(course => course.EnrolledStudents.Count);
        }

        public string GetTeacherWorkload(string teacherId)
        {
            var teacherCourses = GetTeacherCourses(teacherId);
            var totalCredits = teacherCourses.Sum(course => course.Credits);
            var totalStudents = GetTeacherStudentCount(teacherId);

            return $"Teacher Workload:\n" +
                   $"Courses: {teacherCourses.Count}\n" +
                   $"Total Credits: {totalCredits}\n" +
                   $"Total Students: {totalStudents}";
        }

        public List<Teacher> GetTeachersByDepartment(string department)
        {
            // Для этого метода нужно добавить доступ к списку преподавателей в CourseService
            // В реальной системе мы бы добавили соответствующий метод
            throw new NotImplementedException("This method requires access to the teachers list");
        }
    }
}