using UniversityManagementSystem.Core.Enums;

namespace UniversityManagementSystem.Core.Entities
{
    public class OnlineCourse : Course
    {
        public string Platform { get; set; }
        public string MeetingLink { get; set; }
        public bool RequiresWebcam { get; set; }

        public OnlineCourse(string courseId, string name, string description, int credits, 
                          string platform, string meetingLink, bool requiresWebcam = false)
            : base(courseId, name, description, credits)
        {
            Type = CourseType.Online;
            Platform = platform;
            MeetingLink = meetingLink;
            RequiresWebcam = requiresWebcam;
        }

        public override string GetCourseInfo()
        {
            return base.GetCourseInfo() + 
                   $"\nPlatform: {Platform}\n" +
                   $"Meeting Link: {MeetingLink}\n" +
                   $"Requires Webcam: {RequiresWebcam}";
        }

        public void SendOnlineMaterials()
        {
            Console.WriteLine($"Sending online materials for course {Name} to {EnrolledStudents.Count} students");
        }
    }
}