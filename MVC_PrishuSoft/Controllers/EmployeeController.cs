using Microsoft.AspNetCore.Mvc;
using MVC_Prishusoft.Models;
using MVC_PrishuSoft.Services;

namespace MVC_PrishuSoft.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _employeeServices;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IEmployeeServices employeeServices, ILogger<EmployeeController> logger)
        {
            _employeeServices = employeeServices;
            _logger = logger;
        }

        // List all employees
        public IActionResult Index()
        {
            var employees = _employeeServices.GetAllEmployees();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Designations = _employeeServices.GetDesignations();
            ViewBag.Grades = _employeeServices.GetGrades(0); 
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _employeeServices.AddEmployee(emp);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error adding employee");
                    ModelState.AddModelError("", "Unable to save employee.");
                }
            }

            // reload dropdowns if error/invalid
            ViewBag.Designations = _employeeServices.GetDesignations();
            ViewBag.Grades = _employeeServices.GetGrades(0);
            return View(emp);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var emp = _employeeServices.GetEmployeeById(id);
            if (emp == null)
            {
                return NotFound();
            }

            ViewBag.Designations = _employeeServices.GetDesignations();
            ViewBag.Grades = _employeeServices.GetGrades(emp.DesignationIdRef);

            return View(emp);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _employeeServices.UpdateEmployee(emp);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating employee");
                    ModelState.AddModelError("", "Unable to update employee.");
                }
            }

            ViewBag.Designations = _employeeServices.GetDesignations();
            ViewBag.Grades = _employeeServices.GetGrades(emp.DesignationIdRef);
            return View(emp);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var emp = _employeeServices.GetEmployeeById(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

        // POST: Delete confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _employeeServices.DeleteEmployee(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee");
                return RedirectToAction(nameof(Index));
            }
        }

        // AJAX: Get Grades by Designation
        public JsonResult GetGrades(int designationId)
        {
            var grades = _employeeServices.GetGrades(designationId);

            var gradeList = new List<object>();
            foreach (System.Data.DataRow row in grades.Rows)
            {
                gradeList.Add(new
                {
                    id = (int)row["Id"],
                    gradeName = row["GradeName"].ToString()
                });
            }

            return Json(gradeList);
        }
    }
}