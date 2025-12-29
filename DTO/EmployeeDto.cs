namespace EmployeeDepartmentManagement.DTO

{
    public class EmployeeDto
    {
        public string EmpName { get; set; }
        public decimal Salary { get; set; }
        public IFormFile Image { get; set; }
        //IFormFile multiple type cha data asel tr ha interface use karto
        public int DeptId { get; set; }
    }
}
