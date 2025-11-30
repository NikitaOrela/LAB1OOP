using Xunit;
using UniversityManagementSystem.Core.Entities;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Tests
{
    public class CourseServiceTests
    {
        private CourseService _courseService;
        private Teacher _teacher;
        private Student _student;

        public CourseServiceTests()
        {
            _courseService = new CourseService();
            _teacher = new Teacher("T001", "Dr. Smith", "smith@university.com", "Computer Science");
            _student = new Student("S001", "John Doe", "john@student.com", 2);
            
            _courseService.AddTeacher(_teacher);
            _courseService.AddStudent(_student);
        }

        [Fact]
        public void AddCourse_ShouldAddCourseSuccessfully()
        {
            // Arrange
            var course = new OnlineCourse("CS101", "Programming Basics", "Introduction to programming", 
                                        3, "Moodle", "https://meet.example.com");

            // Act
            _courseService.AddCourse(course);

            // Assert
            var retrievedCourse = _courseService.GetCourseById("CS101");
            Assert.NotNull(retrievedCourse);
            Assert.Equal("Programming Basics", retrievedCourse.Name);
        }

        [Fact]
        public void AddCourse_WithDuplicateId_ShouldThrowException()
        {
            // Arrange
            var course1 = new OnlineCourse("CS101", "Course 1", "Description", 3, "Platform", "Link");
            var course2 = new OfflineCourse("CS101", "Course 2", "Description", 3, "Room", "Building", "Schedule", 30);

            // Act & Assert
            _courseService.AddCourse(course1);
            Assert.Throws<ArgumentException>(() => _courseService.AddCourse(course2));
        }

        [Fact]
        public void RemoveCourse_ShouldRemoveCourseAndCleanupRelations()
        {
            // Arrange
            var course = new OnlineCourse("CS101", "Programming", "Desc", 3, "Platform", "Link");
            _courseService.AddCourse(course);
            _courseService.AssignTeacherToCourse("T001", "CS101");
            _courseService.EnrollStudentInCourse("S001", "CS101");

            // Act
            var result = _courseService.RemoveCourse("CS101");

            // Assert
            Assert.True(result);
            Assert.Null(_courseService.GetCourseById("CS101"));
            Assert.DoesNotContain(course, _teacher.AssignedCourses);
            Assert.DoesNotContain(course, _student.EnrolledCourses);
        }

        [Fact]
        public void AssignTeacherToCourse_ShouldAssignTeacherSuccessfully()
        {
            // Arrange
            var course = new OnlineCourse("CS101", "Programming", "Desc", 3, "Platform", "Link");
            _courseService.AddCourse(course);

            // Act
            _courseService.AssignTeacherToCourse("T001", "CS101");

            // Assert
            var retrievedCourse = _courseService.GetCourseById("CS101");
            Assert.NotNull(retrievedCourse);
            Assert.NotNull(retrievedCourse.AssignedTeacher);
            Assert.Equal("T001", retrievedCourse.AssignedTeacher.TeacherId);
            Assert.Contains(course, _teacher.AssignedCourses);
        }

        [Fact]
        public void EnrollStudentInCourse_ShouldEnrollStudentSuccessfully()
        {
            // Arrange
            var course = new OnlineCourse("CS101", "Programming", "Desc", 3, "Platform", "Link");
            _courseService.AddCourse(course);

            // Act
            _courseService.EnrollStudentInCourse("S001", "CS101");

            // Assert
            var retrievedCourse = _courseService.GetCourseById("CS101");
            Assert.NotNull(retrievedCourse);
            Assert.Contains(_student, retrievedCourse.EnrolledStudents);
            Assert.Contains(course, _student.EnrolledCourses);
        }

        [Fact]
        public void OfflineCourse_EnrollStudentBeyondCapacity_ShouldThrowException()
        {
            // Arrange
            var course = new OfflineCourse("CS101", "Programming", "Desc", 3, "Room", "Building", "Schedule", 1);
            _courseService.AddCourse(course);

            var student2 = new Student("S002", "Jane Doe", "jane@student.com", 2);
            _courseService.AddStudent(student2);

            // Act
            _courseService.EnrollStudentInCourse("S001", "CS101");

            // Assert
            var exception = Assert.Throws<InvalidOperationException>(() => _courseService.EnrollStudentInCourse("S002", "CS101"));
            Assert.Contains("maximum capacity", exception.Message);
        }

        [Fact]
        public void GetCoursesByTeacher_ShouldReturnCorrectCourses()
        {
            // Arrange
            var course1 = new OnlineCourse("CS101", "Course 1", "Desc", 3, "Platform", "Link");
            var course2 = new OfflineCourse("CS102", "Course 2", "Desc", 4, "Room", "Building", "Schedule", 30);
            
            _courseService.AddCourse(course1);
            _courseService.AddCourse(course2);
            _courseService.AssignTeacherToCourse("T001", "CS101");
            _courseService.AssignTeacherToCourse("T001", "CS102");

            // Act
            var teacherCourses = _courseService.GetCoursesByTeacher("T001");

            // Assert
            Assert.Equal(2, teacherCourses.Count);
            Assert.Contains(course1, teacherCourses);
            Assert.Contains(course2, teacherCourses);
        }

        [Fact]
        public void GetCoursesByType_ShouldFilterCoursesCorrectly()
        {
            // Arrange
            var onlineCourse = new OnlineCourse("CS101", "Online Course", "Desc", 3, "Platform", "Link");
            var offlineCourse = new OfflineCourse("CS102", "Offline Course", "Desc", 4, "Room", "Building", "Schedule", 30);
            
            _courseService.AddCourse(onlineCourse);
            _courseService.AddCourse(offlineCourse);

            // Act
            var onlineCourses = _courseService.GetCoursesByType(CourseType.Online);
            var offlineCourses = _courseService.GetCoursesByType(CourseType.Offline);

            // Assert
            Assert.Single(onlineCourses);
            Assert.Single(offlineCourses);
            Assert.Equal("Online Course", onlineCourses[0].Name);
            Assert.Equal("Offline Course", offlineCourses[0].Name);
        }

        [Fact]
        public void GetTeacherById_ShouldReturnNullForNonExistentTeacher()
        {
            // Act
            var teacher = _courseService.GetTeacherById("NON_EXISTENT");

            // Assert
            Assert.Null(teacher);
        }

        [Fact]
        public void GetCourseById_ShouldReturnNullForNonExistentCourse()
        {
            // Act
            var course = _courseService.GetCourseById("NON_EXISTENT");

            // Assert
            Assert.Null(course);
        }
    }
}