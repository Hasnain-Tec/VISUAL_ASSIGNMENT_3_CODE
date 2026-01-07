using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Assignment3.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // Fixes the "Name" error

        // Initialize the list to prevent null errors
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }

    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty; // Fixes the "FullName" error

        public int DepartmentId { get; set; }

        // Use null! to tell EF Core this will be loaded later
        public virtual Department Department { get; set; } = null!;
    }
}