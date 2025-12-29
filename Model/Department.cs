using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EmployeeDepartmentManagement.Model
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        [JsonIgnore]//swagger la dakhavayacha nahi

        //navigation property
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }

    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public decimal Salary { get; set; }
        public string ImagePath { get; set; }

        //foreign key 
        //here we are defining DId as foreign key referencing Department
        public int DeptId { get; set; }

        //navigation property
        public Department? Department { get; set; }
    }
}
