using EmployeeDepartmentManagement.Data;
using EmployeeDepartmentManagement.Helper;
using EmployeeDepartmentManagement.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Threading.Tasks;

namespace EmployeeDepartmentManagement.Repository
{
    public class EmployeeRepository
    {
        private readonly EmpDeptDbContext db;
        public EmployeeRepository(EmpDeptDbContext db)
        {
            this.db = db;
        }

        public async Task<Employee> AddEmployee(Employee employee)
        {
            Employee emp = await this.db.TblEmployee.FirstOrDefaultAsync(ob => ob.EmpName == employee.EmpName);

                if (emp != null)
            {
                return null;
            }
            EntityEntry<Employee> res = await this.db.TblEmployee.AddAsync(employee);
            await this.db.SaveChangesAsync();
            return res.Entity;
        }

        public async Task<Employee> UpdateEmployee(int id, Employee employee)
        {
            Employee exist = await this.db.TblEmployee.FirstOrDefaultAsync(ob => ob.EmpId == id);


            if (exist != null)
            {
                exist.EmpName = employee.EmpName;
                exist.Salary = employee.Salary;
                exist.ImagePath = employee.ImagePath;
                exist.DeptId = employee.DeptId;
                await this.db.SaveChangesAsync();
                return exist;
            }
            return null;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            return await this.db.TblEmployee.Include(e => e.Department).ToListAsync();
        }
        public async Task<Employee?> GetEmployeeById(int id)
        {
            Employee e = await this.db.TblEmployee.Include(e => e.Department).FirstOrDefaultAsync(ob => ob.EmpId == id);
            return e;
        }
        public async Task<bool> DeleteEmployee(int id)
        {
            Employee? emp = await this.db.TblEmployee.FirstOrDefaultAsync(ob => ob.EmpId == id);
            if (emp != null)
            {
                ImageHelper.DeleteImage(emp.ImagePath);
                this.db.TblEmployee.Remove(emp);
                await this.db.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }


}
