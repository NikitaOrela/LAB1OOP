using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Core.Entities
{
    public abstract class Course
    {
        public string CourseId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }
        public CourseType Type { get; protected set; }
        public Teacher? AssignedTeacher { get; set; } 
        public List<Student> EnrolledStudents { get; set; }

        protected Course(string courseId, string name, string description, int credits)
        {
            CourseId = courseId;
            Name = name;
            Description = description;
            Credits = credits;
            EnrolledStudents = new List<Student>();
        }

        public virtual void EnrollStudent(Student student)
        {
            if (!EnrolledStudents.Contains(student))
            {
                EnrolledStudents.Add(student);
                student.EnrolledCourses.Add(this);
            }
        }

        public virtual void RemoveStudent(Student student)
        {
            if (EnrolledStudents.Contains(student))
            {
                EnrolledStudents.Remove(student);
                student.EnrolledCourses.Remove(this);
            }
        }

        public virtual void AssignTeacher(Teacher teacher)
        {
            AssignedTeacher = teacher;
            if (!teacher.AssignedCourses.Contains(this))
            {
                teacher.AssignedCourses.Add(this);
            }
        }

        public virtual string GetCourseInfo()
        {
            return $"Course: {Name} ({CourseId})\n" +
                   $"Description: {Description}\n" +
                   $"Credits: {Credits}\n" +
                   $"Type: {Type}\n" +
                   $"Teacher: {AssignedTeacher?.Name ?? "Not assigned"}\n" +
                   $"Enrolled Students: {EnrolledStudents.Count}";
        }
    }
}