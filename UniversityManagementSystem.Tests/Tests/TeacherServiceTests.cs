using Xunit;
using UniversityManagementSystem.Core.Entities;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Tests
{
    public class TeacherServiceTests
    {
        private CourseService _courseService;
        private TeacherService _teacherService;
        private Teacher _teacher;

        public TeacherServiceTests()
        {
            _courseService = new CourseService();
            _teacherService = new TeacherService(_courseService);
            
            _teacher = new Teacher("T001", "Dr. Smith", "smith@university.com", "Computer Science");
            _courseService.AddTeacher(_teacher);

            // Добавляем курсы для преподавателя
            var onlineCourse = new OnlineCourse("CS101", "Online Programming", "Desc", 3, "Platform", "Link");
            var offlineCourse = new OfflineCourse("CS102", "Offline Programming", "Desc", 4, "Room", "Building", "Schedule", 30);
            
            _courseService.AddCourse(onlineCourse);
            _courseService.AddCourse(offlineCourse);
            
            _courseService.AssignTeacherToCourse("T001", "CS101");
            _courseService.AssignTeacherToCourse("T001", "CS102");

            // Добавляем студентов
            var student1 = new Student("S001", "John Doe", "john@student.com", 2);
            var student2 = new Student("S002", "Jane Doe", "jane@student.com", 2);
            
            _courseService.AddStudent(student1);
            _courseService.AddStudent(student2);
            
            _courseService.EnrollStudentInCourse("S001", "CS101");
            _courseService.EnrollStudentInCourse("S002", "CS101");
            _courseService.EnrollStudentInCourse("S001", "CS102");
        }

        [Fact]
        public void GetTeacherCourses_ShouldReturnAllTeacherCourses()
        {
            // Act
            var courses = _teacherService.GetTeacherCourses("T001");

            // Assert
            Assert.Equal(2, courses.Count);
        }

        [Fact]
        public void GetTeacherCoursesByType_ShouldFilterCorrectly()
        {
            // Act
            var onlineCourses = _teacherService.GetTeacherCoursesByType("T001", CourseType.Online);
            var offlineCourses = _teacherService.GetTeacherCoursesByType("T001", CourseType.Offline);

            // Assert
            Assert.Single(onlineCourses);
            Assert.Single(offlineCourses);
            Assert.Equal("Online Programming", onlineCourses[0].Name);
            Assert.Equal("Offline Programming", offlineCourses[0].Name);
        }

        [Fact]
        public void GetTeacherStudentCount_ShouldReturnCorrectCount()
        {
            // Act
            var studentCount = _teacherService.GetTeacherStudentCount("T001");

            // Assert
            Assert.Equal(3, studentCount); // 2 в CS101 + 1 в CS102
        }

        [Fact]
        public void GetTeacherWorkload_ShouldReturnCorrectInformation()
        {
            // Act
            var workload = _teacherService.GetTeacherWorkload("T001");

            // Assert
            Assert.Contains("Courses: 2", workload);
            Assert.Contains("Total Credits: 7", workload); // 3 + 4
            Assert.Contains("Total Students: 3", workload);
        }
    }
}