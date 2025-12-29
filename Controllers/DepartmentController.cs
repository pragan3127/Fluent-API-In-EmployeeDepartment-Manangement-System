using EmployeeDepartmentManagement.Model;
using EmployeeDepartmentManagement.Repository;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EmployeeDepartmentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {

        private readonly DepartmentRepository repo;

        public DepartmentController(DepartmentRepository repo)
        {
            this.repo = repo;
        }

        [HttpPost("Add")]

        public async Task <IActionResult> AddDepartment(string dName)
        {
            Department department = new Department()
            {
                DeptName = dName
            };
          Department res = await repo.AddDepartment(department);
            if(res != null)
            {
                return Ok(new { Message = "Department is Added Successfully", Status = true,Data= res });
            }
            return BadRequest("Department is Already Exists.");
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllDepartment()
        {
            var res = await repo.GetAllDepartments();
            return Ok(res);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var res = await repo.GetDepartmentById(id);
            if(res != null)
            {
                return Ok(res);
            }
            return NotFound("Department not Found.");
        }

        [HttpDelete("Delete")]

        public async Task<IActionResult> DeleteDepartment(int id)
        {
            bool isDeleted = await this.repo.DeleteDepartment(id);
            return isDeleted ?
                  Ok(isDeleted) :
                  BadRequest("Department not Found to Delete");
        }

        [HttpPut("Update/{id}")]

        public async Task<IActionResult> UpdateDepartment(int id,string dName)
        {
            Department update = new Department
            {
                DeptId = id,
                DeptName= dName
            };
            var res = await this.repo.UpdateDepartment(id, update);
            return res != null ?
                  Ok(res) :
                  NotFound("Department Not Found");
        }
    }
}
