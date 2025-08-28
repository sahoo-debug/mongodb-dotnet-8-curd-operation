using Microsoft.AspNetCore.Mvc;
using mongodb_dotnet_8_curd_operation.IServices;
using mongodb_dotnet_8_curd_operation.Models;

namespace mongodb_dotnet_8_curd_operation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }
        
        [HttpGet]
        public ActionResult<List<Employee>> Get()
        {
            return employeeService.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<Employee> Get(string id)
        {
            var employee = employeeService.Get(id);
            if (employee == null)
            {
                return NotFound($"Employee with Id = {id} not found");
            }
            return employee;
        }

        [HttpPost]
        public ActionResult<Employee> Post([FromBody] Employee employee)
        {
            employeeService.Create(employee);
            return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
        }

        [HttpPut("{id}")]
        public ActionResult Put(string id, [FromBody] Employee employee)
        {
            var existingEmployee = employeeService.Get(id);
            if (existingEmployee == null)
            {
                return NotFound($"Employee with Id = {id} not found");
            }
            employeeService.Update(id, employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            var employee = employeeService.Get(id);
            if (employee == null)
            {
                return NotFound($"Employee with Id = {id} not found");
            }
            employeeService.Remove(employee.Id);
            return Ok($"Employee with Id = {id} deleted");
        }
    }
}
