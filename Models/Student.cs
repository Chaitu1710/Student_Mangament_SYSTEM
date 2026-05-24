using System.ComponentModel.DataAnnotations;

namespace StudentManagmentSystem.Models
{
    public class Student
    {
        public int id { get; set; }

     

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]

        public string name { get; set; }


        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Enter valid phone number")]

        public string phone { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid email address")]

        public string email { get; set; }

        

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address too long")]

        public string address { get; set; }

        
        [Required(ErrorMessage = "Course is required")]

        public string course { get; set; }


        [Required(ErrorMessage = "Date of birth is required")]

        public string dateofbirth { get; set; }

        
        public DateTime CreatedAt { get; set; }
    }
}