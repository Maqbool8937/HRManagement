using HRManagement.Data;
using HRManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRManagement.Controllers
{
    public class DepartmentController : Controller
    {
        // creating instance 
        private readonly HRManagementDbContext db;
        public DepartmentController(HRManagementDbContext context)
        {
            this.db = context;
        }
        public async Task<IActionResult> Index()
        {
            var Department = await db.Departments.ToListAsync();
            return View(Department);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Department dept)
        {
            if (ModelState.IsValid)
            {
                await db.Departments.AddAsync(dept);
                await db.SaveChangesAsync();
                TempData["Success"] = "Department Added Successfully";
                return RedirectToAction("Index");
            }
            return View(dept);
        }
    }
}
