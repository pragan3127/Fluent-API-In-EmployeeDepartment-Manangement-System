using EmployeeDepartmentManagement.DTO;
using EmployeeDepartmentManagement.Helper;
using EmployeeDepartmentManagement.Model;
using EmployeeDepartmentManagement.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeDepartmentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository repo;
        //constructor
        public EmployeeController(EmployeeRepository repo)
        {
            this.repo = repo;
        }

        [HttpPost("Add")]

        public async Task<IActionResult> AddEmployee([FromForm] EmployeeDto dto)
        {
            string name = ImageHelper.SaveImage(dto.Image);
            Employee emp = new Employee()
            {
                EmpName = dto.EmpName,
                Salary = dto.Salary,
                DeptId = dto.DeptId,
                ImagePath = name
            };
            var res = await this.repo.AddEmployee(emp);
            if (res != null)
            {
                return Ok(res);
            }
            return BadRequest("Employee already exists");
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromForm] EmployeeDto dto)
        {
            string name = ImageHelper.SaveImage(dto.Image);
            Employee emp = new Employee()
            {
                EmpName = dto.EmpName,
                Salary = dto.Salary,
                DeptId = dto.DeptId,
                ImagePath = name
            };
            var res = await this.repo.UpdateEmployee(id, emp);
            if (res != null)
            {
                return Ok(res);
            }
            return NotFound("Employee not found");
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var res = await this.repo.GetAllEmployees();
            return Ok(res);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var res = await this.repo.GetEmployeeById(id);
            if (res != null)
            {
                return Ok(res);
            }
            return NotFound("Employee not found");
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var res = await this.repo.DeleteEmployee(id);
            if (res)
            {
                return Ok("Employee deleted successfully");
            }
            return NotFound("Employee not found");
        }
    }
}
