namespace StudentManagementPortal.Models
{
    public class Faculty
    {
        public int Id { get; set; }
        public string FacultyId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}