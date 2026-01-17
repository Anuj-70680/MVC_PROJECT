using MVC_PROJECT.Models;

namespace MVC_PROJECT.Repository
{

    public class EmployeeRepository : IEmployeeRepository
    {
        public static List<Employee> _employees = new List<Employee>();
        static EmployeeRepository()
        {
            Employee objEmployee1 = new Employee();
            objEmployee1.Id = 1;
            objEmployee1.Name = "John Doe";
            objEmployee1.Salary = 50000;
            objEmployee1.City = " Delhi";
            _employees.Add(objEmployee1);

            _employees.Add(new Employee()
            {
                Id = 2,
                Name = "Jane Smith",
                Salary = 60000,
                City = " Noida"
            });
            _employees.Add(new Employee()
            {
                Id = 3,
                Name = "Mike Johnson",
                Salary = 55000,
                City = " Mumbai"
            });
        }
      
        public void DeleteEmployee(int id)
        {
           Employee employee= _employees.First(item=>item.Id==id);
            _employees.Remove(employee);
        }

        public List<Employee> GetEmployees()
        {
            return _employees;
        }

        public Employee GetEmployeeById(int id)
        {
            // use linq query
            Employee employee=_employees.First(item=>item.Id==id);
            return employee;
        }

        public void UpdateEmployee(Employee employee)
        {
            //use linq query
            Employee emp= _employees.First(item=>item.Id==employee.Id);
            emp.Name=employee.Name;
            emp.Salary=employee.Salary;
            emp.City=employee.City;

        }

        public void CreateEmployee(Employee employee)
        {
            _employees.Add(employee);
           
        }
    }
}
