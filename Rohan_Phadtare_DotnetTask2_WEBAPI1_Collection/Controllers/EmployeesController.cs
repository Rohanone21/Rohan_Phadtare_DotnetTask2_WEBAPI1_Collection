using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rohan_Phadtare_DotnetTask2_WEBAPI1_Collection.Data;
using Rohan_Phadtare_DotnetTask2_WEBAPI1_Collection.Models;
using System.ComponentModel.DataAnnotations;

namespace Rohan_Phadtare_DotnetTask2_WEBAPI1_Collection.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

   
    public class EmployeesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAllEmployees()
        {
            return Ok(EmployeeStore.Employees);
        }

       
        [HttpGet("{id:int}", Name = "GetEmployeeById")]
        public ActionResult<Employee> GetEmployeeById([FromRoute] int id)
        {
            var emp = EmployeeStore.GetById(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

     

        [HttpGet("bydept")]
        public ActionResult<IEnumerable<Employee>> GetEmployeesByDept([FromQuery] string department)
        {
            if (string.IsNullOrWhiteSpace(department))
                return BadRequest("Please provide department as a query parameter, e.g. ?department=IT");

            var result = EmployeeStore.Employees
                .Where(e => string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }
      

        [HttpPost]
        public ActionResult<Employee> AddEmployee([FromBody] Employee employee)
        {
            if (employee == null) return BadRequest();

            if (!ModelState.IsValid) return BadRequest(ModelState);

           
            if (EmployeeStore.GetById(employee.Id) != null)
            {
                return Conflict($"Employee with Id {employee.Id} already exists.");
            }

            EmployeeStore.Add(employee);
          
            return CreatedAtRoute("GetEmployeeById", new { id = employee.Id }, employee);
        }

       
        [HttpPut("{id:int}")]
        public ActionResult UpdateEmployee([FromRoute] int id, [FromBody] Employee updated)
        {
            if (updated == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existing = EmployeeStore.GetById(id);
            if (existing == null) return NotFound();

            existing.Name = updated.Name;
            existing.Department = updated.Department;
            existing.MobileNo = updated.MobileNo;
            existing.Email = updated.Email;

            return NoContent();
        }

        
        public class EmailPatchModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        [HttpPatch("{id:int}/email")]
        public ActionResult UpdateEmployeeEmail([FromRoute] int id, [FromBody] EmailPatchModel patch)
        {
            if (patch == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = EmployeeStore.GetById(id);
            if (existing == null) return NotFound();

            existing.Email = patch.Email;
            return NoContent();
        }

        
        [HttpDelete("{id:int}")]
        public ActionResult DeleteEmployee([FromRoute] int id)
        {
            var removed = EmployeeStore.Remove(id);
            if (!removed) return NotFound();
            return NoContent();
        }

        [HttpHead]
        public IActionResult HeadEmployees()
        {
      
            return Ok(); 
        }

       
        [HttpOptions]
        public IActionResult Options()
        {
          
            Response.Headers.Add("Allow", "GET,POST,PUT,PATCH,DELETE,HEAD,OPTIONS");
            return Ok();
        }

    }
}
