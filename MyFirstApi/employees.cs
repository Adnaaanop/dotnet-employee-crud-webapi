using System.ComponentModel.DataAnnotations;

namespace MyFirstApi
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage="Name is required")]
        [StringLength(100,MinimumLength =2,ErrorMessage ="Name must be  2 to 100 characters")]
        public string Name { get; set; }

        [Range(5000,100000,ErrorMessage ="Salary must be between 5000€ and 100000€")]
        public double Salary { get; set; }
    }
}
