using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuseumApp.Data;
using MuseumApp.Models;

namespace MuseumApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController(MuseumDbContext db) : ControllerBase
    {
        private static readonly PasswordHasher<Employee> Hasher = new();

        private static EmployeeDto ToDto(Employee e) => new(e.EmployeeId, e.Name, e.Email, e.Role, e.Login);

        // GET: api/employees
        [HttpGet]
        public async Task<List<EmployeeDto>> GetAll() =>
            await db.Employees.AsNoTracking()
                .OrderBy(e => e.EmployeeId)
                .Select(e => new EmployeeDto(e.EmployeeId, e.Name, e.Email, e.Role, e.Login))
                .ToListAsync();

        // GET: api/employees/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            var e = await db.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.EmployeeId == id);
            return e is null ? NotFound(new { message = "Працівника не знайдено" }) : ToDto(e);
        }

        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeCreateDto dto)
        {
            if (await db.Employees.AnyAsync(x => x.Login == dto.Login || x.Email == dto.Email))
            {
                return Conflict(new { message = "Працівник з таким логіном або email вже існує" });
            }

            var employee = new Employee
            {
                Name = dto.Name!,
                Email = dto.Email!,
                Role = dto.Role!,
                Login = dto.Login!
            };
            employee.PasswordHash = Hasher.HashPassword(employee, dto.Password!);

            db.Employees.Add(employee);
            await db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = employee.EmployeeId }, ToDto(employee));
        }
    }
}
