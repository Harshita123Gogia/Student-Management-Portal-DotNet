namespace StudentManagementPortal.Models
{
    public class Mark
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public string Subject { get; set; } = string.Empty;
        public int MarksObtained { get; set; }
        public int TotalMarks { get; set; }
        public string ExamType { get; set; } = string.Empty;
    }
}