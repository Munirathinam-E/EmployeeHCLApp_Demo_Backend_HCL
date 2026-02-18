namespace EmployeeHCLApp.Models
{
    public class Employee
    {
        public required int Id { get; set; }
        public required string EmpName { get; set; }
        public required string Department { get; set; }
        public required double Salary { get; set; }

    }
}
