using HRManagement.Data;
using HRManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRManagement.Controllers
{
    public class EmployeeController : Controller
    {
        // Create database instance
        private readonly HRManagementDbContext db;
        public EmployeeController(HRManagementDbContext context)
        {
            this.db = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var Employees = await db.Employees.Include(e => e.Department).ToListAsync();
            return View(Employees);
        }

        [HttpGet]
        public async Task<IActionResult> Create ()
        {
            ViewBag.Departments = await db.Departments.ToListAsync();

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Save(Employee Obj)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.Departments = await db.Departments.ToListAsync();

                return View(Obj);
            }
            db.Employees.Add(Obj);
            await db.SaveChangesAsync();
            TempData["Success"] = "Employee added Successfully!";
            return RedirectToAction("Index");


           
        }
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var Employee = await db.Employees.Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Emp_Id == id);
            if(Employee == null)
            {
                return NotFound();

            }

            return View(Employee);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            ViewBag.Departments = await db.Departments.ToListAsync();

            if (id == null)
            {
                return NotFound();
            }
            var Employee = await db.Employees.Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Emp_Id == id);
            if (Employee == null)
            {
                return NotFound();

            }

            return View(Employee);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var employee = await db.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            db.Employees.Remove(employee);
            await db.SaveChangesAsync();
            TempData["Success"] = "Employee Deleted Successfully";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await db.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Emp_Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            // Load departments for dropdown
            ViewBag.Departments = await db.Departments.ToListAsync();

            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee Obj)
        {
            if(ModelState.IsValid)
            {
                db.Employees.Update(Obj);
                await db.SaveChangesAsync();
                TempData["Success"] = "Employee Updated Successfully!";
                return RedirectToAction("Index");
            }
            ViewBag.Departments = await db.Departments.ToListAsync();

            return View(Obj);

        }


    }
}
