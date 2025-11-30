using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Core.Entities
{
    public class Student
    {
        public string StudentId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Year { get; set; }
        public List<Course> EnrolledCourses { get; set; }

        public Student(string studentId, string name, string email, int year)
        {
            StudentId = studentId;
            Name = name;
            Email = email;
            Year = year;
            EnrolledCourses = new List<Course>();
        }

        public void EnrollInCourse(Course course)
        {
            if (!EnrolledCourses.Contains(course))
            {
                course.EnrollStudent(this);
            }
        }

        public void DropCourse(Course course)
        {
            if (EnrolledCourses.Contains(course))
            {
                course.RemoveStudent(this);
            }
        }

        public string GetStudentInfo()
        {
            return $"Student: {Name} ({StudentId})\n" +
                   $"Email: {Email}\n" +
                   $"Year: {Year}\n" +
                   $"Enrolled Courses: {EnrolledCourses.Count}";
        }

        public int GetTotalCredits()
        {
            return EnrolledCourses.Sum(course => course.Credits);
        }
    }
}