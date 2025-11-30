using UniversityManagementSystem.Core.Entities;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.Core.Enums;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== University Management System ===\n");

        var courseService = new CourseService();
        var teacherService = new TeacherService(courseService);

        // Создаем преподавателей
        var mathTeacher = new Teacher("T001", "Dr. Mathematics", "math@university.com", "Mathematics");
        var csTeacher = new Teacher("T002", "Dr. Computer", "cs@university.com", "Computer Science");

        courseService.AddTeacher(mathTeacher);
        courseService.AddTeacher(csTeacher);

        // Создаем курсы
        var onlineMath = new OnlineCourse("MATH101", "Calculus I", "Introduction to calculus", 
                                        4, "University Platform", "https://meet.example.com/math", true);
        
        var offlineCS = new OfflineCourse("CS201", "Data Structures", "Advanced data structures", 
                                        3, "Room 301", "Science Building", "Mon-Wed-Fri 10:00", 25);

        var onlineProgramming = new OnlineCourse("CS101", "Programming Basics", "Learn programming fundamentals", 
                                               3, "Moodle", "https://meet.example.com/programming");

        courseService.AddCourse(onlineMath);
        courseService.AddCourse(offlineCS);
        courseService.AddCourse(onlineProgramming);

        // Назначаем преподавателей
        courseService.AssignTeacherToCourse("T001", "MATH101");
        courseService.AssignTeacherToCourse("T002", "CS201");
        courseService.AssignTeacherToCourse("T002", "CS101");

        // Создаем студентов
        var student1 = new Student("S001", "Alice Johnson", "alice@student.com", 1);
        var student2 = new Student("S002", "Bob Smith", "bob@student.com", 2);
        var student3 = new Student("S003", "Charlie Brown", "charlie@student.com", 1);

        courseService.AddStudent(student1);
        courseService.AddStudent(student2);
        courseService.AddStudent(student3);

        // Записываем студентов на курсы
        courseService.EnrollStudentInCourse("S001", "MATH101");
        courseService.EnrollStudentInCourse("S001", "CS101");
        courseService.EnrollStudentInCourse("S002", "CS201");
        courseService.EnrollStudentInCourse("S003", "MATH101");
        courseService.EnrollStudentInCourse("S003", "CS101");

        // Демонстрация функциональности
        Console.WriteLine("=== System Statistics ===");
        Console.WriteLine(courseService.GetSystemStatistics());
        
        Console.WriteLine("\n=== Teacher Information ===");
        Console.WriteLine(csTeacher.GetTeacherInfo());
        
        Console.WriteLine("\n=== Courses by Dr. Computer ===");
        var csCourses = courseService.GetCoursesByTeacher("T002");
        foreach (var course in csCourses)
        {
            Console.WriteLine($"- {course.Name} ({course.Type})");
        }

        Console.WriteLine("\n=== Teacher Workload ===");
        Console.WriteLine(teacherService.GetTeacherWorkload("T002"));

        Console.WriteLine("\n=== Online Course Details ===");
        Console.WriteLine(onlineMath.GetCourseInfo());

        Console.WriteLine("\n=== Student Information ===");
        Console.WriteLine(student1.GetStudentInfo());
        Console.WriteLine($"Total Credits: {student1.GetTotalCredits()}");

        // Демонстрация специфических методов
        Console.WriteLine("\n=== Course Specific Features ===");
        onlineMath.SendOnlineMaterials();
        offlineCS.ReserveClassroom();
    }
}