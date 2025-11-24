namespace WEBAPIC.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string Name { get; set; }
        public int Credit { get; set; }

        public bool Active { get; set; } = true;

        public List<Enrollment> Enrollments { get; set; }
    }
}
