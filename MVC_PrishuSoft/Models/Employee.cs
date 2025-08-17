using System.ComponentModel.DataAnnotations;

namespace MVC_Prishusoft.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First name must contain only letters")]
        public string Firstname { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last name must contain only letters")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits and numbers only")]
        public string PhoneNumber { get; set; }

        public int DesignationIdRef { get; set; }
        public int GradeIdRef { get; set; }
    }
}
