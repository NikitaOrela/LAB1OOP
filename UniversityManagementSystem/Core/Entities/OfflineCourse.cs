using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Core.Entities
{
    public class OfflineCourse : Course
    {
        public string Classroom { get; set; }
        public string Building { get; set; }
        public string Schedule { get; set; }
        public int MaxCapacity { get; set; }

        public OfflineCourse(string courseId, string name, string description, int credits,
                           string classroom, string building, string schedule, int maxCapacity)
            : base(courseId, name, description, credits)
        {
            Type = CourseType.Offline;
            Classroom = classroom;
            Building = building;
            Schedule = schedule;
            MaxCapacity = maxCapacity;
        }

        public override void EnrollStudent(Student student)
        {
            if (EnrolledStudents.Count >= MaxCapacity)
            {
                throw new InvalidOperationException($"Course {Name} has reached maximum capacity of {MaxCapacity} students");
            }
            base.EnrollStudent(student);
        }

        public override string GetCourseInfo()
        {
            return base.GetCourseInfo() +
                   $"\nClassroom: {Classroom}\n" +
                   $"Building: {Building}\n" +
                   $"Schedule: {Schedule}\n" +
                   $"Capacity: {EnrolledStudents.Count}/{MaxCapacity}";
        }

        public void ReserveClassroom()
        {
            Console.WriteLine($"Classroom {Classroom} in {Building} reserved for course {Name}");
        }
    }
}