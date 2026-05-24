using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagmentSystem.Data;
using StudentManagmentSystem.Models;

namespace StudentManagmentSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            // TOTAL STUDENTS

            var totalStudents = await _context.Student.CountAsync();

            // TOTAL COURSES

            var totalCourses = await _context.Student
                .Select(s => s.course)
                .Distinct()
                .CountAsync();

            // RECENT STUDENTS

            var recentStudents = await _context.Student
                .OrderByDescending(s => s.CreatedAt)
                .Take(5)
                .ToListAsync();

            // SEND DATA TO VIEW

            ViewBag.TotalStudents = totalStudents;

            ViewBag.TotalCourses = totalCourses;

            return View(recentStudents);
        }
        // READ ALL STUDENTS


        public async Task<IActionResult> Index(string searchString, int? searchId)
        {
            // GET ALL STUDENTS

            var students = from s in _context.Student
                           select s;

            // SEARCH BY NAME

            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s =>
                    s.name.Contains(searchString));
            }

            // SEARCH BY ID

            if (searchId.HasValue)
            {
                students = students.Where(s =>
                    s.id == searchId.Value);
            }

            // RETURN FILTERED DATA

            return View(await students.ToListAsync());
        }

        // CREATE GET


        public IActionResult Create()
        {
            return View();
        }

        
        // CREATE POST
   

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.CreatedAt = DateTime.Now;

                _context.Student.Add(student);

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(student);
        }

        
        //  GET
       

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        
        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                var existingStudent = await _context.Student
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.id == student.id);

                if (existingStudent == null)
                {
                    return NotFound();
                }

                // Preserve old CreatedAt value
                student.CreatedAt = existingStudent.CreatedAt;

                _context.Student.Update(student);

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(student);
        }

        // DELETE
      

        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Student.Remove(student);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}