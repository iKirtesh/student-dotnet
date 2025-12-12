using System.ComponentModel.DataAnnotations;

namespace Student.Models
{
    public class Student
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; }
        
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        
        [StringLength(10, ErrorMessage = "Phone number cannot be longer than 10 digits")]
        public string PhoneNumber { get; set; }
    }
}
