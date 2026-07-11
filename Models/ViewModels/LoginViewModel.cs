using System.ComponentModel.DataAnnotations;

namespace StudentManagementPortal.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Faculty ID is required")]
        public string FacultyId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}