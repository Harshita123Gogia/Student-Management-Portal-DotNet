using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementPortal.Data;
using StudentManagementPortal.Models.ViewModels;

namespace StudentManagementPortal.Controllers
{
    [Authorize(Roles = "Faculty")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                TotalStudents = await _context.Students.CountAsync(),
                OverallAttendanceRate = await _context.MinusAttendancesCount()
            };

            viewModel.OverallAttendanceRate = await _context.Attendances.AnyAsync()
                ? (double)await _context.Attendances.CountAsync(a => a.IsPresent) / await _context.Attendances.CountAsync() * 100
                : 0;

            viewModel.TopStudentsReport = await _context.Marks
                .GroupBy(m => m.Student!.FirstName)
                .Select(g => new TopStudentReportDto
                {
                    StudentName = g.Key,
                    AveragePercentage = g.Average(m => ((double)m.MarksObtained / m.TotalMarks) * 100)
                })
                .OrderByDescending(r => r.AveragePercentage)
                .Take(5)
                .ToListAsync();

            return View(viewModel);
        }
    }
    
    // Extension helper layout for empty condition guard clauses
    public static class ContextExtensions {
        public static async Task<int> MinusAttendancesCount(this ApplicationDbContext context) => await context.Attendances.CountAsync();
    }
}