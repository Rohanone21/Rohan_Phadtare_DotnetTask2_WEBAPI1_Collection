
using Rohan_Phadtare_DotnetTask2_WEBAPI1_Collection.Models;
namespace Rohan_Phadtare_DotnetTask2_WEBAPI1_Collection.Data
{
    public class EmployeeStore
    {
        private static readonly List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Rohan", Department = "IT", MobileNo = "9876543210", Email = "rohan@example.com" },
            new Employee { Id = 2, Name = "Neha", Department = "HR", MobileNo = "9123456780", Email = "neha@example.com" }
        };

        public static List<Employee> Employees => _employees;

        public static Employee GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public static void Add(Employee e) => _employees.Add(e);

        public static bool Remove(int id)
        {
            var emp = GetById(id);
            if (emp == null) return false;
            _employees.Remove(emp);
            return true;
        }
    }
}
