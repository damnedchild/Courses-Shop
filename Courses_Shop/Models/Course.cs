namespace Courses_Shop.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public decimal? MonthlyPrice { get; set; }
        public int DurationMonths { get; set; }
    }
}