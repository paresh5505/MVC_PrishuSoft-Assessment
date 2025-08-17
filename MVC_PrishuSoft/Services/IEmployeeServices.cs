using MVC_Prishusoft.Models;
using MVC_PrishuSoft.Models;
using System.Data;

namespace MVC_PrishuSoft.Services
{
    public interface IEmployeeServices
    {
        DataTable GetAllEmployees();
        Employee GetEmployeeById(int id);
        void AddEmployee(Employee emp);
        void UpdateEmployee(Employee emp);
        void DeleteEmployee(int id);
        DataTable GetDesignations();
        DataTable GetGrades(int designationId);
    }
}
