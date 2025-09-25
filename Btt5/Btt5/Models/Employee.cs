using System.ComponentModel.DataAnnotations;

namespace Btt5.Models
{
    public class Employee
    {
        [Key]   // Khóa chính
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? FullName { get; set; }  

        public string? Gender { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public decimal Salary { get; set; }

        public bool Status { get; set; }
    }
}
