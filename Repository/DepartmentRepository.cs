using EmployeeDepartmentManagement.Data;
using EmployeeDepartmentManagement.Model;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmployeeDepartmentManagement.Repository
{
    public class DepartmentRepository
    {
        private readonly EmpDeptDbContext db;
        public DepartmentRepository(EmpDeptDbContext db)
        {
            this.db = db;
            
        }

        public async Task<Department> AddDepartment(Department department)
        {
           var exist = await this.db.TblDepartment.FirstOrDefaultAsync(ob => ob.DeptName == department.DeptName);
            if(exist == null)
            {
                var result= await this.db.TblDepartment.AddAsync(department);
                await this.db.SaveChangesAsync();
                return result.Entity;
            }
            return null;
        }

        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await this.db.TblDepartment.ToListAsync();
        }

        public async Task<Department> GetDepartmentById(int id)
        {
            return await this.db.TblDepartment.FirstOrDefaultAsync(ob => ob.DeptId == id);
        }


        public async Task<bool> DeleteDepartment(int id)
        {
            var exist = await this.db.TblDepartment.FirstOrDefaultAsync(ob => ob.DeptId == id);
            if (exist != null)
            {
                this.db.TblDepartment.Remove(exist);
                await this.db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Department> UpdateDepartment(int id,Department dept)
        {
            Department exist = await this.db.TblDepartment.FirstOrDefaultAsync(ob => ob.DeptId == id);
            if (exist != null)
            {
                exist.DeptName = dept.DeptName;
                this.db.TblDepartment.Update(exist);
                await this.db.SaveChangesAsync();
                return exist;

            }
            return null;
        }
    }

}
