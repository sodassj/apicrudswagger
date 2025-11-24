using System.ComponentModel.DataAnnotations;

namespace WEBAPIC.Models
{
    public class Student
    {
        public int StudentID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }
        public bool Active { get; set; } = true;

        public List<Enrollment> Enrollments { get; set; }
        public List<Grade> Grades { get; set; }
    }
}
