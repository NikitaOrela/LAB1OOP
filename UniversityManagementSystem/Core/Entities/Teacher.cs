using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Core.Entities
{
    public class Teacher
    {
        public string TeacherId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public List<Course> AssignedCourses { get; set; }

        public Teacher(string teacherId, string name, string email, string department)
        {
            TeacherId = teacherId;
            Name = name;
            Email = email;
            Department = department;
            AssignedCourses = new List<Course>();
        }

        public void AssignToCourse(Course course)
        {
            if (!AssignedCourses.Contains(course))
            {
                AssignedCourses.Add(course);
                course.AssignedTeacher = this;
            }
        }

        public void RemoveFromCourse(Course course)
        {
            if (AssignedCourses.Contains(course))
            {
                AssignedCourses.Remove(course);
                if (course.AssignedTeacher == this)
                {
                    course.AssignedTeacher = null;  // Это теперь допустимо
                }
            }
        }

        public string GetTeacherInfo()
        {
            return $"Teacher: {Name} ({TeacherId})\n" +
                   $"Email: {Email}\n" +
                   $"Department: {Department}\n" +
                   $"Assigned Courses: {AssignedCourses.Count}";
        }

        public List<Course> GetCoursesByType(CourseType courseType)
        {
            return AssignedCourses.Where(c => c.Type == courseType).ToList();
        }
    }
}