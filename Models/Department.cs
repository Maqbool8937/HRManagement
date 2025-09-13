using System.ComponentModel.DataAnnotations;

namespace HRManagement.Models
{
    public class Department
    {
        [Key]
        public int Dept_Id { get; set; }
        [Required, StringLength(100)]
        public string DepartmentName { get; set; }
    }
}
