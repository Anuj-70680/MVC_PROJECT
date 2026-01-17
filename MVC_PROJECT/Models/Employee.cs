using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_PROJECT.Models
{
    public class Employee
    {
       
        public int Id { get; set; }
        public string Name { get; set; }=null!;
        public int Salary { get; set; }
         
        public int Age { get; set; }
        public string City { get; set; } = null!;
    }
}
