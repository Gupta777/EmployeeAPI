
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeAPI.Data;
using EmployeeAPI.Models;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/employees
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();

            return Ok(employees);
        }

        // GET: api/employees/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // POST: api/employees
        [HttpPost]
       
[HttpPost]
public async Task<IActionResult> AddEmployee(
    CreateEmployeeDto dto)
{
    // Check duplicate email
    var emailExists = await _context.Employees
        .AnyAsync(e => e.Email == dto.Email);

    if (emailExists)
    {
        return BadRequest("Email already exists");
    }

    // Map DTO to Employee entity
    var employee = new Employee
    {
        Name = dto.Name,
        Email = dto.Email,
        Department = dto.Department,
        Salary = dto.Salary
    };

    _context.Employees.Add(employee);

    await _context.SaveChangesAsync();

    return CreatedAtAction(
        nameof(GetEmployee),
        new { id = employee.Id },
        employee
    );
}

        // PUT: api/employees/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(
            int id, Employee employee)
        {
            if (id != employee.Id)
                return BadRequest("ID mismatch");

            var existingEmployee = await _context.Employees
                .FindAsync(id);

            if (existingEmployee == null)
                return NotFound("Employee not found");

            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;

            await _context.SaveChangesAsync();

            return Ok(existingEmployee);
        }

        // DELETE: api/employees/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return Ok("Employee deleted successfully");
        }

        // GET: api/employees/search?department=IT
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees(
            string department)
        {
            var employees = await _context.Employees
                .Where(e => e.Department == department)
                .ToListAsync();

            return Ok(employees);
        }
    }
}
