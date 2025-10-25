namespace WebApplication1.Dto
{
    public class StudentProfileDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string EmergencyContact { get; set; }
    }


    public class CreateStudentProfileDto
    {
        public int StudentId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string EmergencyContact { get; set; }
    }


    public class UpdateStudentProfileDto
    {
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string EmergencyContact { get; set; }
    }
}
