namespace WebApplication1.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        // Foreign Key for One-to-Many relationship
        public int StudentId { get; set; }

        public string Semester { get; set; }

        public int Year { get; set; }

        public string Status { get; set; }

        // Navigation property
        public Student Student { get; set; }
    }
}
