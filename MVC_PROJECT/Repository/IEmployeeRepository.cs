using MVC_PROJECT.Models;

namespace MVC_PROJECT.Repository
{
    public interface IEmployeeRepository
    {
        public List<Employee> GetEmployees();
        public Employee GetEmployeeById(int id);
        public void UpdateEmployee(Employee employee );
        public void CreateEmployee(Employee employee);

        public void DeleteEmployee(int id);



    }
}
