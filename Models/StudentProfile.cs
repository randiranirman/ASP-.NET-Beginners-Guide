using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class StudentProfile
    {

         public int Id { get; set; }
        public  int StudentID { get; set; }
         public Student Student { get; set; }
        [StringLength(500)]
        public string Address { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public string EmergencyContact { get; set; }
    }
}
