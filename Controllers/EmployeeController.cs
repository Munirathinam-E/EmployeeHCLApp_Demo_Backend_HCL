using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using EmployeeHCLApp.Models;
namespace EmployeeHCLApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private IConfiguration configuration;
        MySqlConnection connection;
        public EmployeeController(IConfiguration configuration)
        {
            this.configuration = configuration;
            connection = new MySqlConnection(configuration.GetConnectionString("DefaultConnection"));
            connection.Open();
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            string query = "select * from employees";
            var cmd = new MySqlCommand(query,connection);
            var reader = cmd.ExecuteReader();
            List<Employee> employees = new List<Employee>();
            while (reader.Read())
            {
                Employee emp = new Employee
                {
                    Id = reader.GetInt32("Id"),
                    EmpName = reader.GetString("EmpName"),
                    Department = reader.GetString("Department"),
                    Salary = reader.GetDouble("Salary")
                };
                employees.Add(emp);
            }
            return Ok(employees);
        }
    }
}
