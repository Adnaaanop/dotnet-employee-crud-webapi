using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        // dummy employee
        private static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Adnan", Salary = 50000 },
            new Employee { Id = 2, Name = "Asif", Salary = 60000 },
            new Employee { Id = 3, Name = "Shameela", Salary = 55000 }
        };

        // GET: employees
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAllEmployees()
        {
            return Ok(employees);
        }

        // GET: employees by {id}
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
                if (emp == null)
                return NotFound();

            return Ok(emp);
        }


        // POST: employees
        [HttpPost]
        public ActionResult<Employee> CreateEmployee(Employee newEmp)
        {
            newEmp.Id = employees.Max(e => e.Id) + 1;
            employees.Add(newEmp);
            return CreatedAtAction(nameof(GetEmployeeById),new {id=newEmp.Id},newEmp);
        }


        // PUT: employees
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id,Employee updateEmp)
        {
            var emp=employees.FirstOrDefault(e => e.Id == id);
            if(emp == null)
                return NotFound();

            emp.Name = updateEmp.Name;
            emp.Salary = updateEmp.Salary;

            return NoContent();
        }


        // DELETE: employees
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = employees.FirstOrDefault(e=>e.Id == id);
            if (emp == null)
            {
                return NotFound();
            }
            employees.Remove(emp);
            return NoContent();
        }
    }
}
