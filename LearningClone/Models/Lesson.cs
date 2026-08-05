namespace LearningClone.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        public int CourseId { get; set; }

        public string Title { get; set; }

        public string VideoId { get; set; }

        public int Order { get; set; }
    }
}
