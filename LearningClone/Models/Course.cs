namespace LearningClone.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Thumbnail { get; set; } = "";

        public string Duration { get; set; } = "";

        public string Level { get; set; } = "";
    }
}