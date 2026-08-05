using LearningClone.Models;

namespace LearningClone.Data
{
    public static class DummyData
    {
        public static List<Course> GetCourses()
        {
            return new List<Course>
            {
                new Course
                {
                    Id = 1,
                    Title = "ASP.NET Core MVC",
                    Description = "Learn ASP.NET Core MVC from scratch.",
                    Thumbnail = "/images/courses/aspnet.jpg",
                    Duration = "12 Hours",
                    Level = "Beginner"
                },

                new Course
                {
                    Id = 2,
                    Title = "HTML & CSS",
                    Description = "Complete HTML & CSS Bootcamp.",
                    Thumbnail = "/images/courses/htmlcss.jpg",
                    Duration = "8 Hours",
                    Level = "Beginner"
                },

                new Course
                {
                    Id = 3,
                    Title = "JavaScript Masterclass",
                    Description = "Learn Modern JavaScript.",
                    Thumbnail = "/images/courses/javascript.jpg",
                    Duration = "15 Hours",
                    Level = "Intermediate"
                }
            };
        }
    }
}