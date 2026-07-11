namespace StudentManagementPortal.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public double OverallAttendanceRate { get; set; }
        public List<TopStudentReportDto> TopStudentsReport { get; set; } = new();
    }

    public class TopStudentReportDto
    {
        public string StudentName { get; set; } = string.Empty;
        public double AveragePercentage { get; set; }
    }
}